using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RideShare.Data;
using RideShare.Models;

namespace RideShare.Services
{
    /// <summary>
    /// Service de gestion des utilisateurs et de l'authentification
    /// </summary>
    public class UserService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public UserService(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        #region Authentification

        /// <summary>
        /// Inscrit un nouvel utilisateur
        /// </summary>
        public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
        {
            var user = new User
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await AssignRoleAsync(user.Id, Role.Passager);
            }

            return result;
        }

        /// <summary>
        /// Connecte un utilisateur
        /// </summary>
        public async Task<SignInResult> LoginAsync(LoginViewModel model)
        {
            return await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);
        }

        /// <summary>
        /// Déconnecte l'utilisateur actuel
        /// </summary>
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        #endregion

        #region Gestion des utilisateurs

        /// <summary>
        /// Obtient un utilisateur par son ID
        /// </summary>
        public async Task<User?> GetUserByIdAsync(string userId)
        {
            return await _userManager.FindByIdAsync(userId);
        }

        /// <summary>
        /// Obtient un utilisateur par son email
        /// </summary>
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        /// <summary>
        /// Obtient le profil complet d'un utilisateur
        /// </summary>
        public async Task<ProfileViewModel?> GetUserProfileAsync(string userId)
        {
            var user = await _context.Users
                .Include(u => u.ReviewsReceived)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            var averageRating = user.ReviewsReceived.Any() 
                ? user.ReviewsReceived.Average(r => r.Rating) 
                : 0;

            return new ProfileViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Bio = user.Bio,
                Location = user.Location,
                PhoneNumber = user.PhoneNumber,
                Avatar = user.Avatar,
                RidesGiven = user.RidesGiven,
                RidesTaken = user.RidesTaken,
                AverageRating = (decimal)averageRating,
                ReviewsCount = user.ReviewsReceived.Count
            };
        }

        /// <summary>
        /// Met à jour le profil d'un utilisateur
        /// </summary>
        public async Task<IdentityResult> UpdateProfileAsync(string userId, ProfileViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Utilisateur non trouvé" });
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Bio = model.Bio;
            user.Location = model.Location;
            user.PhoneNumber = model.PhoneNumber;
            user.Avatar = model.Avatar;

            return await _userManager.UpdateAsync(user);
        }

        /// <summary>
        /// Obtient tous les utilisateurs (admin)
        /// </summary>
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Rides)
                .Include(u => u.Bookings)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Supprime un utilisateur
        /// </summary>
        public async Task<IdentityResult> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Utilisateur non trouvé" });
            }

            return await _userManager.DeleteAsync(user);
        }

        #endregion

        #region Gestion des rôles

        /// <summary>
        /// Vérifie si un utilisateur a un rôle spécifique
        /// </summary>
        public async Task<bool> IsUserInRoleAsync(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            return await _userManager.IsInRoleAsync(user, role);
        }

        /// <summary>
        /// Assigne un rôle à un utilisateur
        /// </summary>
        public async Task<IdentityResult> AssignRoleAsync(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Utilisateur non trouvé" });
            }

            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }

            return await _userManager.AddToRoleAsync(user, role);
        }

        /// <summary>
        /// Vérifie un utilisateur (admin)
        /// </summary>
        public async Task<bool> VerifyUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            user.IsVerified = true;
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        #endregion

        #region Avis

        /// <summary>
        /// Récupère tous les avis pour un utilisateur
        /// </summary>
        public async Task<IEnumerable<Review>> GetReviewsForUserAsync(string userId)
        {
            return await _context.Reviews
                .Include(r => r.Reviewer)
                .Include(r => r.Ride)
                .Where(r => r.RevieweeId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Crée un avis
        /// </summary>
        public async Task<Review> CreateReviewAsync(CreateReviewViewModel model, string reviewerId)
        {
            var review = new Review
            {
                RideId = model.RideId,
                ReviewerId = reviewerId,
                RevieweeId = model.RevieweeId,
                Rating = model.Rating,
                Comment = model.Comment
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return review;
        }

        /// <summary>
        /// Calcule la note moyenne d'un utilisateur
        /// </summary>
        public async Task<double> GetAverageRatingForUserAsync(string userId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.RevieweeId == userId)
                .ToListAsync();

            return reviews.Any() ? reviews.Average(r => r.Rating) : 0;
        }

        #endregion
    }
}
