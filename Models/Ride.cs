using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideShare.Models
{
    /// <summary>
    /// Trajet proposé par un chauffeur
    /// </summary>
    public class Ride
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string DriverId { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Ville de départ")]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Ville d'arrivée")]
        public string Destination { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Display(Name = "Adresse de départ")]
        public string OriginAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Display(Name = "Adresse d'arrivée")]
        public string DestinationAddress { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Heure de départ")]
        public DateTime DepartureTime { get; set; }

        [Required]
        [Display(Name = "Heure d'arrivée")]
        public DateTime ArrivalTime { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 10000)]
        [Display(Name = "Prix par siège (€)")]
        public decimal Price { get; set; }

        [Required]
        [Range(1, 8)]
        [Display(Name = "Places totales")]
        public int TotalSeats { get; set; }

        [Required]
        [Range(0, 8)]
        [Display(Name = "Places disponibles")]
        public int SeatsAvailable { get; set; }

        [StringLength(1000)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Réservation instantanée")]
        public bool InstantBooking { get; set; } = false;

        [Display(Name = "Fumeur autorisé")]
        public bool SmokingAllowed { get; set; } = false;

        [Display(Name = "Animaux autorisés")]
        public bool PetsAllowed { get; set; } = false;

        [Display(Name = "Bagages autorisés")]
        public bool LuggageAllowed { get; set; } = false;

        [Required]
        [Display(Name = "Statut")]
        public RideStatus Status { get; set; } = RideStatus.Upcoming;

        [Display(Name = "Créé le")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Modifié le")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        [ForeignKey("DriverId")]
        public virtual User Driver { get; set; } = null!;

        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        // Propriétés calculées
        [NotMapped]
        [Display(Name = "Places réservées")]
        public int SeatsBooked => TotalSeats - SeatsAvailable;

        [NotMapped]
        [Display(Name = "Complet")]
        public bool IsFull => SeatsAvailable == 0;
    }

    /// <summary>
    /// Statut du trajet
    /// </summary>
    public enum RideStatus
    {
        [Display(Name = "À venir")]
        Upcoming = 0,

        [Display(Name = "En cours")]
        InProgress = 1,

        [Display(Name = "Terminé")]
        Completed = 2,

        [Display(Name = "Annulé")]
        Cancelled = 3
    }
}
