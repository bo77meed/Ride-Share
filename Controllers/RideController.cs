using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideShare.Models;
using RideShare.Services;
using System.Security.Claims;

namespace RideShare.Controllers
{
    [Authorize]
    public class RideController : Controller
    {
        private readonly RideService _rideService;
        private readonly BookingService _bookingService;

        public RideController(RideService rideService, BookingService bookingService)
        {
            _rideService = rideService;
            _bookingService = bookingService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: Rides
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var rides = await _rideService.GetAllRidesAsync();
            return View(rides);
        }

        // GET: Rides/Search
        [AllowAnonymous]
        public async Task<IActionResult> Search(string? origin, string? destination, DateTime? departureDate, int? minSeats, decimal? maxPrice)
        {
            var model = new RideSearchViewModel
            {
                Origin = origin,
                Destination = destination,
                DepartureDate = departureDate,
                MinSeats = minSeats,
                MaxPrice = maxPrice
            };

            // Always show results, even if no search criteria
            var results = await _rideService.SearchRidesAsync(origin, destination, departureDate, minSeats, maxPrice);
            model.Results = results.ToList();

            return View(model);
        }

        // GET: Rides/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var ride = await _rideService.GetRideByIdAsync(id);
            if (ride == null)
            {
                return NotFound();
            }

            return View(ride);
        }

        // GET: Rides/Create
        public IActionResult Create()
        {
            var model = new RideViewModel
            {
                DepartureTime = DateTime.Now.AddDays(1),
                ArrivalTime = DateTime.Now.AddDays(1).AddHours(2),
                TotalSeats = 3,
                InstantBooking = false
            };
            return View(model);
        }

        // POST: Rides/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RideViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var userId = GetCurrentUserId();
                await _rideService.CreateRideAsync(model, userId);
                TempData["SuccessMessage"] = "Trajet créé avec succès !";
                return RedirectToAction(nameof(MyRides));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Erreur lors de la création du trajet : {ex.Message}");
                return View(model);
            }
        }

        // GET: Rides/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var ride = await _rideService.GetRideByIdAsync(id);
            if (ride == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            if (!await _rideService.CanUserEditRideAsync(id, userId))
            {
                return Forbid();
            }

            var model = new RideViewModel
            {
                Id = ride.Id,
                Origin = ride.Origin,
                Destination = ride.Destination,
                OriginAddress = ride.OriginAddress,
                DestinationAddress = ride.DestinationAddress,
                DepartureTime = ride.DepartureTime,
                ArrivalTime = ride.ArrivalTime,
                Price = ride.Price,
                TotalSeats = ride.TotalSeats,
                InstantBooking = ride.InstantBooking,
                SmokingAllowed = ride.SmokingAllowed,
                PetsAllowed = ride.PetsAllowed,
                LuggageAllowed = ride.LuggageAllowed
            };

            return View(model);
        }

        // POST: Rides/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RideViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = GetCurrentUserId();
            if (!await _rideService.CanUserEditRideAsync(id, userId))
            {
                return Forbid();
            }

            try
            {
                await _rideService.UpdateRideAsync(id, model);
                TempData["SuccessMessage"] = "Trajet modifié avec succès !";
                return RedirectToAction(nameof(MyRides));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Erreur lors de la modification : {ex.Message}");
                return View(model);
            }
        }

        // POST: Rides/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            if (!await _rideService.CanUserEditRideAsync(id, userId))
            {
                return Forbid();
            }

            try
            {
                await _rideService.DeleteRideAsync(id);
                TempData["SuccessMessage"] = "Trajet supprimé avec succès !";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erreur lors de la suppression : {ex.Message}";
            }

            return RedirectToAction(nameof(MyRides));
        }

        // GET: Rides/MyRides
        public async Task<IActionResult> MyRides()
        {
            var userId = GetCurrentUserId();
            var rides = await _rideService.GetRidesByDriverIdAsync(userId);
            return View(rides);
        }

        // POST: Rides/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = GetCurrentUserId();
            if (!await _rideService.CanUserEditRideAsync(id, userId))
            {
                return Forbid();
            }

            try
            {
                await _rideService.CancelRideAsync(id);
                TempData["SuccessMessage"] = "Trajet annulé avec succès !";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erreur lors de l'annulation : {ex.Message}";
            }

            return RedirectToAction(nameof(MyRides));
        }

        // GET: Rides/Requests/5
        public async Task<IActionResult> Requests(int id)
        {
            var userId = GetCurrentUserId();
            if (!await _rideService.CanUserEditRideAsync(id, userId))
            {
                return Forbid();
            }

            var ride = await _rideService.GetRideByIdAsync(id);
            if (ride == null)
            {
                return NotFound();
            }

            return View(ride);
        }
    }
}
