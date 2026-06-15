using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RideShare.Models;

namespace RideShare.Data
{
    /// <summary>
    /// Contexte de base de données de l'application
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Ride> Rides { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<Car> Cars { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuration des types décimaux
            builder.Entity<Ride>()
                .Property(r => r.Price)
                .HasColumnType("decimal(18,2)");

            // Configuration des relations

            // Ride -> Driver
            builder.Entity<Ride>()
                .HasOne(r => r.Driver)
                .WithMany(u => u.Rides)
                .HasForeignKey(r => r.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking -> Ride
            builder.Entity<Booking>()
                .HasOne(b => b.Ride)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RideId)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking -> Passenger
            builder.Entity<Booking>()
                .HasOne(b => b.Passenger)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review -> Ride
            builder.Entity<Review>()
                .HasOne(r => r.Ride)
                .WithMany(ride => ride.Reviews)
                .HasForeignKey(r => r.RideId)
                .OnDelete(DeleteBehavior.Cascade);

            // Review -> Reviewer
            builder.Entity<Review>()
                .HasOne(r => r.Reviewer)
                .WithMany(u => u.ReviewsGiven)
                .HasForeignKey(r => r.ReviewerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review -> Reviewee
            builder.Entity<Review>()
                .HasOne(r => r.Reviewee)
                .WithMany(u => u.ReviewsReceived)
                .HasForeignKey(r => r.RevieweeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Notification -> Recipient
            builder.Entity<Notification>()
                .HasOne(n => n.Recipient)
                .WithMany(u => u.NotificationsReceived)
                .HasForeignKey(n => n.RecipientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Notification -> Sender
            builder.Entity<Notification>()
                .HasOne(n => n.Sender)
                .WithMany()
                .HasForeignKey(n => n.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Car -> Driver
            builder.Entity<Car>()
                .HasOne(c => c.Driver)
                .WithOne(u => u.Car)
                .HasForeignKey<Car>(c => c.DriverId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configurer les types de colonnes pour les champs décimaux
            builder.Entity<Ride>()
                .Property(r => r.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<User>()
                .Property(u => u.TotalDistance)
                .HasColumnType("decimal(18,2)");

            // Index pour améliorer les performances
            builder.Entity<Ride>()
                .HasIndex(r => new { r.Origin, r.Destination, r.DepartureTime, r.Status });

            builder.Entity<Booking>()
                .HasIndex(b => new { b.RideId, b.PassengerId })
                .IsUnique();

            builder.Entity<Notification>()
                .HasIndex(n => new { n.RecipientId, n.IsRead });

            // Données de test
            SeedData(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            // Vous pouvez ajouter des données de test ici si nécessaire
        }
    }
}
