using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideShare.Models;
using RideShare.Services;
using System.Security.Claims;

namespace RideShare.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly BookingService _bookingService;
        private readonly RideService _rideService;

        public BookingController(
            BookingService bookingService,
            RideService rideService)
        {
            _bookingService = bookingService;
            _rideService = rideService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: Bookings/MyBookings
        public async Task<IActionResult> MyBookings()
        {
            var userId = GetCurrentUserId();
            var bookings = await _bookingService.GetBookingsByPassengerIdAsync(userId);
            return View(bookings);
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Données invalides.";
                return RedirectToAction("Details", "Rides", new { id = model.RideId });
            }

            var userId = GetCurrentUserId();

            if (!await _bookingService.CanUserBookRideAsync(model.RideId, userId))
            {
                TempData["ErrorMessage"] = "Vous ne pouvez pas réserver ce trajet.";
                return RedirectToAction("Details", "Rides", new { id = model.RideId });
            }

            try
            {
                var booking = await _bookingService.CreateBookingAsync(model, userId);
                
                // Envoyer une notification au chauffeur
                await _bookingService.NotifyNewBookingRequestAsync(booking);

                TempData["SuccessMessage"] = "Réservation créée avec succès !";
                return RedirectToAction(nameof(MyBookings));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Details", "Rides", new { id = model.RideId });
            }
        }

        // POST: Bookings/Accept/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var userId = GetCurrentUserId();

            if (!await _bookingService.CanUserManageBookingAsync(id, userId))
            {
                return Forbid();
            }

            try
            {
                await _bookingService.AcceptBookingAsync(id);
                
                // Récupérer la réservation pour envoyer une notification
                var booking = await _bookingService.GetBookingByIdAsync(id);
                if (booking != null)
                {
                    await _bookingService.NotifyBookingAcceptedAsync(booking);
                }

                TempData["SuccessMessage"] = "Réservation acceptée !";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToBack();
        }

        // POST: Bookings/Decline/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Decline(int id)
        {
            var userId = GetCurrentUserId();

            if (!await _bookingService.CanUserManageBookingAsync(id, userId))
            {
                return Forbid();
            }

            try
            {
                await _bookingService.DeclineBookingAsync(id);
                
                // Récupérer la réservation pour envoyer une notification
                var booking = await _bookingService.GetBookingByIdAsync(id);
                if (booking != null)
                {
                    await _bookingService.NotifyBookingDeclinedAsync(booking);
                }

                TempData["SuccessMessage"] = "Réservation refusée.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToBack();
        }

        // POST: Bookings/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = GetCurrentUserId();

            if (!await _bookingService.CanUserManageBookingAsync(id, userId))
            {
                return Forbid();
            }

            try
            {
                await _bookingService.CancelBookingAsync(id);
                TempData["SuccessMessage"] = "Réservation annulée.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(MyBookings));
        }

        private IActionResult RedirectToBack()
        {
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
