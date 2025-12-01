namespace SmartBook.Application.DTOs
{
    public class ClienteDto
    {
        public int Id { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public int Edad { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class CreateClienteDto
    {
        public string Identificacion { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
    }

    public class UpdateClienteDto
    {
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string? Celular { get; set; }
    }
}