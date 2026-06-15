using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideShare.Models
{
    /// <summary>
    /// Réservation d'un trajet par un passager
    /// </summary>
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RideId { get; set; }

        [Required]
        public string PassengerId { get; set; } = string.Empty;

        [Required]
        [Range(1, 8)]
        [Display(Name = "Nombre de places")]
        public int Seats { get; set; } = 1;

        [StringLength(500)]
        [Display(Name = "Message")]
        public string? Message { get; set; }

        [Required]
        [Display(Name = "Statut")]
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        [Display(Name = "Créé le")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Modifié le")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        [ForeignKey("RideId")]
        public virtual Ride Ride { get; set; } = null!;

        [ForeignKey("PassengerId")]
        public virtual User Passenger { get; set; } = null!;
    }

    /// <summary>
    /// Statut de la réservation
    /// </summary>
    public enum BookingStatus
    {
        [Display(Name = "En attente")]
        Pending = 0,

        [Display(Name = "Acceptée")]
        Accepted = 1,

        [Display(Name = "Refusée")]
        Declined = 2,

        [Display(Name = "Annulée")]
        Cancelled = 3
    }
}
