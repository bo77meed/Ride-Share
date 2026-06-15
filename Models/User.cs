using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RideShare.Models
{
    /// <summary>
    /// Utilisateur de l'application (hérite de IdentityUser)
    /// </summary>
    public class User : IdentityUser
    {
        [Required]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Nom")]
        public string LastName { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Photo de profil")]
        public string? Avatar { get; set; }

        [StringLength(1000)]
        [Display(Name = "Biographie")]
        public string? Bio { get; set; }

        [StringLength(200)]
        [Display(Name = "Localisation")]
        public string? Location { get; set; }

        [Display(Name = "Vérifié")]
        public bool IsVerified { get; set; } = false;

        [Display(Name = "Trajets proposés")]
        public int RidesGiven { get; set; } = 0;

        [Display(Name = "Trajets effectués")]
        public int RidesTaken { get; set; } = 0;

        [Display(Name = "Distance totale (km)")]
        public decimal TotalDistance { get; set; } = 0;

        [Display(Name = "Date d'inscription")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<Ride> Rides { get; set; } = new List<Ride>();
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<Review> ReviewsGiven { get; set; } = new List<Review>();
        public virtual ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
        public virtual ICollection<Notification> NotificationsReceived { get; set; } = new List<Notification>();
        public virtual Car? Car { get; set; }

        // Propriété calculée
        [Display(Name = "Nom complet")]
        public string FullName => $"{FirstName} {LastName}";
    }
}
