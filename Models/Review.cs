using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideShare.Models
{
    /// <summary>
    /// Avis laissé par un utilisateur à un autre après un trajet
    /// </summary>
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RideId { get; set; }

        [Required]
        public string ReviewerId { get; set; } = string.Empty;

        [Required]
        public string RevieweeId { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        [Display(Name = "Note")]
        public int Rating { get; set; }

        [StringLength(1000)]
        [Display(Name = "Commentaire")]
        public string? Comment { get; set; }

        [Display(Name = "Créé le")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("RideId")]
        public virtual Ride Ride { get; set; } = null!;

        [ForeignKey("ReviewerId")]
        public virtual User Reviewer { get; set; } = null!;

        [ForeignKey("RevieweeId")]
        public virtual User Reviewee { get; set; } = null!;
    }
}
