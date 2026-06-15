using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RideShare.Models;

namespace RideShare.Data
{
    /// <summary>
    /// Classe pour initialiser la base de données
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// Initialise la base de données avec des rôles uniquement
        /// </summary>
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Appliquer les migrations
            await context.Database.MigrateAsync();

            // Créer les rôles seulement
            await SeedRolesAsync(roleManager);
        }

        /// <summary>
        /// Crée les rôles de l'application
        /// </summary>
        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            var roles = Role.GetAllRoles();

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
