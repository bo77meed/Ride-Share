using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideShare.Models
{
    /// <summary>
    /// Notification envoyée à un utilisateur
    /// </summary>
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string RecipientId { get; set; } = string.Empty;

        public string? SenderId { get; set; }

        [Required]
        [Display(Name = "Type")]
        public NotificationType Type { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Titre")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        [Display(Name = "Message")]
        public string Message { get; set; } = string.Empty;

        public int? RideId { get; set; }

        public int? BookingId { get; set; }

        [Display(Name = "Lu")]
        public bool IsRead { get; set; } = false;

        [Display(Name = "Créé le")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("RecipientId")]
        public virtual User Recipient { get; set; } = null!;

        [ForeignKey("SenderId")]
        public virtual User? Sender { get; set; }

        [ForeignKey("RideId")]
        public virtual Ride? Ride { get; set; }

        [ForeignKey("BookingId")]
        public virtual Booking? Booking { get; set; }
    }

    /// <summary>
    /// Type de notification
    /// </summary>
    public enum NotificationType
    {
        [Display(Name = "Nouvelle demande")]
        RideRequest = 0,

        [Display(Name = "Demande acceptée")]
        RequestAccepted = 1,

        [Display(Name = "Demande refusée")]
        RequestDeclined = 2,

        [Display(Name = "Réservation annulée")]
        BookingCancelled = 3,

        [Display(Name = "Trajet annulé")]
        RideCancelled = 4,

        [Display(Name = "Nouvel avis")]
        NewReview = 5,

        [Display(Name = "Autre")]
        Other = 6
    }
}
