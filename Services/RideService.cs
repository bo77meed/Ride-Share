using Microsoft.EntityFrameworkCore;
using RideShare.Data;
using RideShare.Models;

namespace RideShare.Services
{
    /// <summary>
    /// Service de gestion des trajets
    /// </summary>
    public class RideService
    {
        private readonly ApplicationDbContext _context;

        public RideService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ride>> GetAllRidesAsync()
        {
            return await _context.Rides
                .Include(r => r.Driver)
                .Include(r => r.Bookings)
                .Where(r => r.Status == RideStatus.Upcoming && r.SeatsAvailable > 0)
                .OrderBy(r => r.DepartureTime)
                .ToListAsync();
        }

        public async Task<Ride?> GetRideByIdAsync(int id)
        {
            return await _context.Rides
                .Include(r => r.Driver)
                .Include(r => r.Bookings)
                    .ThenInclude(b => b.Passenger)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Ride>> GetRidesByDriverIdAsync(string driverId)
        {
            return await _context.Rides
                .Include(r => r.Bookings)
                .Where(r => r.DriverId == driverId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Ride> CreateRideAsync(RideViewModel model, string driverId)
        {
            var ride = new Ride
            {
                DriverId = driverId,
                Origin = model.Origin,
                Destination = model.Destination,
                OriginAddress = model.OriginAddress,
                DestinationAddress = model.DestinationAddress,
                DepartureTime = model.DepartureTime,
                ArrivalTime = model.ArrivalTime,
                Price = model.Price,
                TotalSeats = model.TotalSeats,
                SeatsAvailable = model.TotalSeats,
                InstantBooking = model.InstantBooking,
                SmokingAllowed = model.SmokingAllowed,
                PetsAllowed = model.PetsAllowed,
                LuggageAllowed = model.LuggageAllowed,
                Status = RideStatus.Upcoming
            };

            _context.Rides.Add(ride);
            await _context.SaveChangesAsync();

            return ride;
        }

        public async Task<bool> UpdateRideAsync(int id, RideViewModel model)
        {
            var ride = await _context.Rides.FindAsync(id);
            if (ride == null) return false;

            ride.Origin = model.Origin;
            ride.Destination = model.Destination;
            ride.OriginAddress = model.OriginAddress;
            ride.DestinationAddress = model.DestinationAddress;
            ride.DepartureTime = model.DepartureTime;
            ride.ArrivalTime = model.ArrivalTime;
            ride.Price = model.Price;
            ride.TotalSeats = model.TotalSeats;
            ride.InstantBooking = model.InstantBooking;
            ride.SmokingAllowed = model.SmokingAllowed;
            ride.PetsAllowed = model.PetsAllowed;
            ride.LuggageAllowed = model.LuggageAllowed;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRideAsync(int id)
        {
            var ride = await _context.Rides.FindAsync(id);
            if (ride == null) return false;

            _context.Rides.Remove(ride);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Ride>> SearchRidesAsync(
            string? origin,
            string? destination,
            DateTime? departureDate,
            int? minSeats,
            decimal? maxPrice)
        {
            var query = _context.Rides
                .Include(r => r.Driver)
                .Where(r => r.Status == RideStatus.Upcoming && r.SeatsAvailable > 0)
                .AsQueryable();

            if (!string.IsNullOrEmpty(origin))
            {
                query = query.Where(r => EF.Functions.Like(r.Origin, $"%{origin}%"));
            }

            if (!string.IsNullOrEmpty(destination))
            {
                query = query.Where(r => EF.Functions.Like(r.Destination, $"%{destination}%"));
            }

            if (departureDate.HasValue)
            {
                var startOfDay = departureDate.Value.Date;
                var endOfDay = startOfDay.AddDays(1);
                query = query.Where(r => r.DepartureTime >= startOfDay && r.DepartureTime < endOfDay);
            }

            if (minSeats.HasValue)
            {
                query = query.Where(r => r.SeatsAvailable >= minSeats.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(r => r.Price <= maxPrice.Value);
            }

            return await query.OrderBy(r => r.DepartureTime).ToListAsync();
        }

        public async Task<bool> CancelRideAsync(int id)
        {
            var ride = await _context.Rides.FindAsync(id);
            if (ride == null) return false;

            ride.Status = RideStatus.Cancelled;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> StartRideAsync(int id)
        {
            var ride = await _context.Rides.FindAsync(id);
            if (ride == null) return false;

            ride.Status = RideStatus.InProgress;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CompleteRideAsync(int id)
        {
            var ride = await _context.Rides.FindAsync(id);
            if (ride == null) return false;

            ride.Status = RideStatus.Completed;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CanUserEditRideAsync(int rideId, string userId)
        {
            var ride = await _context.Rides.FindAsync(rideId);
            return ride != null && ride.DriverId == userId;
        }
    }
}
