using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideShare.Services;
using System.Security.Claims;

namespace RideShare.Controllers
{
    /// <summary>
    /// Contrôleur pour gérer les notifications
    /// </summary>
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly BookingService _bookingService;

        public NotificationController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        /// <summary>
        /// Récupère le nombre de notifications non lues
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Json(new { count = 0 });

            var count = await _bookingService.CountUnreadNotificationsAsync(userId);
            return Json(new { count });
        }

        /// <summary>
        /// Récupère les notifications récentes (partial view pour le dropdown)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetRecentNotifications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return PartialView("_NotificationDropdown", new List<RideShare.Models.Notification>());

            var notifications = await _bookingService.GetUserNotificationsAsync(userId);
            var recentNotifications = notifications.Take(10).ToList(); // Limite à 10 notifications récentes

            return PartialView("_NotificationDropdown", recentNotifications);
        }

        /// <summary>
        /// Marque une notification comme lue
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _bookingService.MarkNotificationAsReadAsync(id);
            return Ok();
        }

        /// <summary>
        /// Marque toutes les notifications comme lues
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Ok();

            var notifications = await _bookingService.GetUnreadNotificationsAsync(userId);
            foreach (var notification in notifications)
            {
                await _bookingService.MarkNotificationAsReadAsync(notification.Id);
            }

            return Ok();
        }

        /// <summary>
        /// Affiche toutes les notifications de l'utilisateur
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var notifications = await _bookingService.GetUserNotificationsAsync(userId);
            return View(notifications);
        }
    }
}
