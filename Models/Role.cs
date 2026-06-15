namespace RideShare.Models
{
    /// <summary>
    /// Rôles de l'application
    /// </summary>
    public static class Role
    {
        public const string Admin = "Admin";
        public const string Chauffeur = "Chauffeur";
        public const string Passager = "Passager";

        /// <summary>
        /// Obtient tous les rôles disponibles
        /// </summary>
        public static string[] GetAllRoles()
        {
            return new[] { Admin, Chauffeur, Passager };
        }

        /// <summary>
        /// Vérifie si un rôle est valide
        /// </summary>
        public static bool IsValidRole(string role)
        {
            return role == Admin || role == Chauffeur || role == Passager;
        }
    }
}
