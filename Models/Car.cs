using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideShare.Models
{
    /// <summary>
    /// Véhicule d'un chauffeur
    /// </summary>
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string DriverId { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Marque")]
        public string Make { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Modèle")]
        public string Model { get; set; } = string.Empty;

        [Required]
        [Range(1900, 2100)]
        [Display(Name = "Année")]
        public int Year { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Couleur")]
        public string Color { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Immatriculation")]
        public string PlateNumber { get; set; } = string.Empty;

        [Display(Name = "Créé le")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Modifié le")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        [ForeignKey("DriverId")]
        public virtual User Driver { get; set; } = null!;
    }
}
