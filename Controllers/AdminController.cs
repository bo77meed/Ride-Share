using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideShare.Data;
using RideShare.Models;
using RideShare.Services;

namespace RideShare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly RideService _rideService;
        private readonly BookingService _bookingService;

        public AdminController(
            ApplicationDbContext context,
            UserManager<User> userManager,
            RideService rideService,
            BookingService bookingService)
        {
            _context = context;
            _userManager = userManager;
            _rideService = rideService;
            _bookingService = bookingService;
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            var stats = new AdminDashboardViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalRides = await _context.Rides.CountAsync(),
                TotalBookings = await _context.Bookings.CountAsync(),
                ActiveRides = await _context.Rides.CountAsync(r => r.Status == RideStatus.Upcoming),
                CompletedRides = await _context.Rides.CountAsync(r => r.Status == RideStatus.Completed),
                PendingBookings = await _context.Bookings.CountAsync(b => b.Status == BookingStatus.Pending)
            };

            return View(stats);
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .Include(u => u.Rides)
                .Include(u => u.Bookings)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return View(users);
        }

        // GET: Admin/Rides
        public async Task<IActionResult> Rides()
        {
            var rides = await _context.Rides
                .Include(r => r.Driver)
                .Include(r => r.Bookings)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(rides);
        }

        // GET: Admin/Bookings
        public async Task<IActionResult> Bookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Ride)
                    .ThenInclude(r => r.Driver)
                .Include(b => b.Passenger)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(bookings);
        }

        // POST: Admin/VerifyUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsVerified = true;
            await _userManager.UpdateAsync(user);

            TempData["SuccessMessage"] = $"Utilisateur {user.FullName} vérifié avec succès.";
            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/PromoteToDriver/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PromoteToDriver(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (!await _userManager.IsInRoleAsync(user, "Chauffeur"))
            {
                await _userManager.AddToRoleAsync(user, "Chauffeur");
                TempData["SuccessMessage"] = $"{user.FullName} promu en tant que chauffeur.";
            }
            else
            {
                TempData["ErrorMessage"] = "L'utilisateur est déjà chauffeur.";
            }

            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/DeleteUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Utilisateur supprimé avec succès.";
            }
            else
            {
                TempData["ErrorMessage"] = "Erreur lors de la suppression de l'utilisateur.";
            }

            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/DeleteRide/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRide(int id)
        {
            try
            {
                await _rideService.DeleteRideAsync(id);
                TempData["SuccessMessage"] = "Trajet supprimé avec succès.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erreur : {ex.Message}";
            }

            return RedirectToAction(nameof(Rides));
        }
    }

    // ViewModel pour le tableau de bord admin
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalRides { get; set; }
        public int TotalBookings { get; set; }
        public int ActiveRides { get; set; }
        public int CompletedRides { get; set; }
        public int PendingBookings { get; set; }
    }
}
