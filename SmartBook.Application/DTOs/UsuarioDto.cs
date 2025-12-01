namespace SmartBook.Application.DTOs
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = "Vendedor";
        public bool EmailConfirmado { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class CreateUsuarioDto
    {
        public string Identificacion { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Rol { get; set; } = "Vendedor";
    }

    public class UpdateUsuarioDto
    {
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public string? Rol { get; set; }
        public bool? Activo { get; set; }
    }
}