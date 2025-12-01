namespace SmartBook.Application.DTOs
{
    public class VentaDto
    {
        public int Id { get; set; }
        public string NumeroReciboPago { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string ClienteIdentificacion { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public decimal Total { get; set; }
        public List<VentaDetalleDto> Detalles { get; set; } = new();
        public DateTime FechaCreacion { get; set; }
    }

    public class VentaDetalleDto
    {
        public int LibroId { get; set; }
        public string LibroNombre { get; set; } = string.Empty;
        public string LibroNivel { get; set; } = string.Empty;
        public string LibroTipo { get; set; } = string.Empty;
        public int Unidades { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class CreateVentaDto
    {
        public string NumeroReciboPago { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public string? Observaciones { get; set; }
        public List<CreateVentaDetalleDto> Detalles { get; set; } = new();
    }

    public class CreateVentaDetalleDto
    {
        public int LibroId { get; set; }
        public int Unidades { get; set; }
    }
}