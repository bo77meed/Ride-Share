using Microsoft.EntityFrameworkCore;
using RideShare.Data;
using RideShare.Models;

namespace RideShare.Services
{
    /// <summary>
    /// Service de gestion des réservations et des notifications
    /// </summary>
    public class BookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Ride)
                    .ThenInclude(r => r.Driver)
                .Include(b => b.Passenger)
                .ToListAsync();
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Ride)
                    .ThenInclude(r => r.Driver)
                .Include(b => b.Passenger)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByPassengerIdAsync(string passengerId)
        {
            return await _context.Bookings
                .Include(b => b.Ride)
                    .ThenInclude(r => r.Driver)
                .Where(b => b.PassengerId == passengerId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByRideIdAsync(int rideId)
        {
            return await _context.Bookings
                .Include(b => b.Passenger)
                .Where(b => b.RideId == rideId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<Booking> CreateBookingAsync(CreateBookingViewModel model, string passengerId)
        {
            var ride = await _context.Rides.FindAsync(model.RideId);
            if (ride == null)
            {
                throw new InvalidOperationException("Trajet non trouvé");
            }

            if (ride.SeatsAvailable < model.Seats)
            {
                throw new InvalidOperationException("Pas assez de places disponibles");
            }

            var booking = new Booking
            {
                RideId = model.RideId,
                PassengerId = passengerId,
                Seats = model.Seats,
                Message = model.Message,
                Status = ride.InstantBooking ? BookingStatus.Accepted : BookingStatus.Pending
            };

            _context.Bookings.Add(booking);

            // Mettre à jour les places disponibles si réservation instantanée
            if (ride.InstantBooking)
            {
                ride.SeatsAvailable -= model.Seats;
            }

            await _context.SaveChangesAsync();

            // Recharger le booking avec les relations pour les notifications
            var createdBooking = await _context.Bookings
                .Include(b => b.Ride)
                    .ThenInclude(r => r.Driver)
                .Include(b => b.Passenger)
                .FirstOrDefaultAsync(b => b.Id == booking.Id);

            return createdBooking ?? booking;
        }

        public async Task<bool> AcceptBookingAsync(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Ride)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return false;

            if (booking.Ride.SeatsAvailable < booking.Seats)
            {
                throw new InvalidOperationException("Pas assez de places disponibles");
            }

            booking.Status = BookingStatus.Accepted;
            booking.Ride.SeatsAvailable -= booking.Seats;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeclineBookingAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return false;

            booking.Status = BookingStatus.Declined;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelBookingAsync(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Ride)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return false;

            // Libérer les places si la réservation était acceptée
            if (booking.Status == BookingStatus.Accepted)
            {
                booking.Ride.SeatsAvailable += booking.Seats;
            }

            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CanUserBookRideAsync(int rideId, string userId)
        {
            var ride = await _context.Rides.FindAsync(rideId);
            if (ride == null) return false;

            // L'utilisateur ne peut pas réserver son propre trajet
            if (ride.DriverId == userId) return false;

            // Vérifier s'il n'a pas déjà une réservation pour ce trajet
            var existingBooking = await _context.Bookings
                .AnyAsync(b => b.RideId == rideId && b.PassengerId == userId && b.Status != BookingStatus.Cancelled);

            return !existingBooking;
        }

        public async Task<bool> CanUserManageBookingAsync(int bookingId, string userId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Ride)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null) return false;

            // L'utilisateur peut gérer la réservation s'il est le chauffeur ou le passager
            return booking.Ride.DriverId == userId || booking.PassengerId == userId;
        }

        #region Notifications

        /// <summary>
        /// Récupère toutes les notifications d'un utilisateur
        /// </summary>
        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId)
        {
            return await _context.Notifications
                .Where(n => n.RecipientId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère les notifications non lues d'un utilisateur
        /// </summary>
        public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(string userId)
        {
            return await _context.Notifications
                .Where(n => n.RecipientId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Crée une notification
        /// </summary>
        public async Task<Notification> CreateNotificationAsync(
            string recipientId,
            string? senderId,
            NotificationType type,
            string title,
            string message,
            int? rideId = null,
            int? bookingId = null)
        {
            var notification = new Notification
            {
                RecipientId = recipientId,
                SenderId = senderId,
                Type = type,
                Title = title,
                Message = message,
                RideId = rideId,
                BookingId = bookingId,
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return notification;
        }

        /// <summary>
        /// Marque une notification comme lue
        /// </summary>
        public async Task<bool> MarkNotificationAsReadAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return false;

            notification.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Compte le nombre de notifications non lues
        /// </summary>
        public async Task<int> CountUnreadNotificationsAsync(string userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.RecipientId == userId && !n.IsRead);
        }

        /// <summary>
        /// Envoie une notification pour une nouvelle demande de réservation
        /// </summary>
        public async Task NotifyNewBookingRequestAsync(Booking booking)
        {
            // Charger le ride si ce n'est pas déjà fait
            var ride = booking.Ride ?? await _context.Rides
                .Include(r => r.Driver)
                .FirstOrDefaultAsync(r => r.Id == booking.RideId);

            if (ride == null) return;

            await CreateNotificationAsync(
                ride.DriverId,
                booking.PassengerId,
                NotificationType.RideRequest,
                "Nouvelle demande de réservation",
                $"Vous avez reçu une demande de réservation pour votre trajet {ride.Origin} → {ride.Destination}",
                ride.Id,
                booking.Id);
        }

        /// <summary>
        /// Envoie une notification pour une réservation acceptée
        /// </summary>
        public async Task NotifyBookingAcceptedAsync(Booking booking)
        {
            // Charger le ride si ce n'est pas déjà fait
            var ride = booking.Ride ?? await _context.Rides.FindAsync(booking.RideId);
            if (ride == null) return;

            await CreateNotificationAsync(
                booking.PassengerId,
                ride.DriverId,
                NotificationType.RequestAccepted,
                "Réservation acceptée",
                $"Votre réservation pour le trajet {ride.Origin} → {ride.Destination} a été acceptée !",
                ride.Id,
                booking.Id);
        }

        /// <summary>
        /// Envoie une notification pour une réservation refusée
        /// </summary>
        public async Task NotifyBookingDeclinedAsync(Booking booking)
        {
            // Charger le ride si ce n'est pas déjà fait
            var ride = booking.Ride ?? await _context.Rides.FindAsync(booking.RideId);
            if (ride == null) return;

            await CreateNotificationAsync(
                booking.PassengerId,
                ride.DriverId,
                NotificationType.RequestDeclined,
                "Réservation refusée",
                $"Votre réservation pour le trajet {ride.Origin} → {ride.Destination} a été refusée.",
                ride.Id,
                booking.Id);
        }

        #endregion
    }
}
