namespace SmartBook.Domain.Entities
{
    public class Usuario : BaseEntity
    {
        public string Identificacion { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Rol { get; set; } = "Vendedor"; // Admin/Vendedor
        public bool EmailConfirmado { get; set; } = false;
        public string? TokenVerificacion { get; set; }
        public DateTime? TokenExpiracion { get; set; }
        public string? TokenResetPassword { get; set; }
        public DateTime? TokenResetExpiracion { get; set; }
    }
}