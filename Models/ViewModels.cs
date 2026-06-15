using System.ComponentModel.DataAnnotations;

namespace RideShare.Models
{
    /// <summary>
    /// ViewModel pour l'inscription
    /// </summary>
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le prénom est requis")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(50)]
        [Display(Name = "Nom")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le numéro de téléphone est requis")]
        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        [Display(Name = "Téléphone")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis")]
        [StringLength(100, ErrorMessage = "Le {0} doit contenir au moins {2} caractères.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le mot de passe")]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    /// <summary>
    /// ViewModel pour la connexion
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Se souvenir de moi")]
        public bool RememberMe { get; set; }
    }

    /// <summary>
    /// ViewModel pour le profil utilisateur
    /// </summary>
    public class ProfileViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Nom")]
        public string LastName { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Biographie")]
        public string? Bio { get; set; }

        [StringLength(200)]
        [Display(Name = "Localisation")]
        public string? Location { get; set; }

        [Phone]
        [Display(Name = "Téléphone")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Photo de profil")]
        public string? Avatar { get; set; }

        public int RidesGiven { get; set; }
        public int RidesTaken { get; set; }
        public decimal AverageRating { get; set; }
        public int ReviewsCount { get; set; }
    }

    /// <summary>
    /// ViewModel pour la création/modification d'un trajet
    /// </summary>
    public class RideViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La ville de départ est requise")]
        [StringLength(200)]
        [Display(Name = "Ville de départ")]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ville d'arrivée est requise")]
        [StringLength(200)]
        [Display(Name = "Ville d'arrivée")]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse de départ est requise")]
        [StringLength(500)]
        [Display(Name = "Adresse de départ complète")]
        public string OriginAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse d'arrivée est requise")]
        [StringLength(500)]
        [Display(Name = "Adresse d'arrivée complète")]
        public string DestinationAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'heure de départ est requise")]
        [Display(Name = "Date et heure de départ")]
        [DataType(DataType.DateTime)]
        public DateTime DepartureTime { get; set; }

        [Required(ErrorMessage = "L'heure d'arrivée est requise")]
        [Display(Name = "Date et heure d'arrivée")]
        [DataType(DataType.DateTime)]
        public DateTime ArrivalTime { get; set; }

        [Required(ErrorMessage = "Le prix est requis")]
        [Range(0, 10000, ErrorMessage = "Le prix doit être entre 0 et 10000")]
        [Display(Name = "Prix par siège (€)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Le nombre de places est requis")]
        [Range(1, 8, ErrorMessage = "Le nombre de places doit être entre 1 et 8")]
        [Display(Name = "Nombre de places disponibles")]
        public int TotalSeats { get; set; }

        [StringLength(1000)]
        [Display(Name = "Description du trajet")]
        public string? Description { get; set; }

        [Display(Name = "Réservation instantanée")]
        public bool InstantBooking { get; set; }

        [Display(Name = "Fumeur autorisé")]
        public bool SmokingAllowed { get; set; }

        [Display(Name = "Animaux autorisés")]
        public bool PetsAllowed { get; set; }

        [Display(Name = "Bagages autorisés")]
        public bool LuggageAllowed { get; set; }

        public int SeatsAvailable { get; set; }
    }

    /// <summary>
    /// ViewModel pour la recherche de trajets
    /// </summary>
    public class RideSearchViewModel
    {
        [Display(Name = "Départ")]
        public string? Origin { get; set; }

        [Display(Name = "Arrivée")]
        public string? Destination { get; set; }

        [Display(Name = "Date de départ")]
        [DataType(DataType.Date)]
        public DateTime? DepartureDate { get; set; }

        [Display(Name = "Places minimum")]
        [Range(1, 8)]
        public int? MinSeats { get; set; }

        [Display(Name = "Prix maximum (€)")]
        [Range(0, 10000)]
        public decimal? MaxPrice { get; set; }

        public List<Ride> Results { get; set; } = new List<Ride>();
    }

    /// <summary>
    /// ViewModel pour la création d'une réservation
    /// </summary>
    public class CreateBookingViewModel
    {
        [Required]
        public int RideId { get; set; }

        [Required(ErrorMessage = "Le nombre de places est requis")]
        [Range(1, 8, ErrorMessage = "Veuillez sélectionner entre 1 et 8 places")]
        [Display(Name = "Nombre de places")]
        public int Seats { get; set; } = 1;

        [StringLength(500)]
        [Display(Name = "Message pour le chauffeur")]
        public string? Message { get; set; }
    }

    /// <summary>
    /// ViewModel pour laisser un avis
    /// </summary>
    public class CreateReviewViewModel
    {
        [Required]
        public int RideId { get; set; }

        [Required]
        public string RevieweeId { get; set; } = string.Empty;

        [Required(ErrorMessage = "La note est requise")]
        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5")]
        [Display(Name = "Note")]
        public int Rating { get; set; }

        [StringLength(1000)]
        [Display(Name = "Commentaire")]
        public string? Comment { get; set; }
    }
}
