namespace SmartBook.Application.DTOs
{
    public class IngresoDto
    {
        public int Id { get; set; }
        public string Lote { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int LibroId { get; set; }
        public string LibroNombre { get; set; } = string.Empty;
        public int Unidades { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
        public string Proveedor { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }

    public class CreateIngresoDto
    {
        public int LibroId { get; set; }
        public int Unidades { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
        public string Proveedor { get; set; } = string.Empty;
    }

    public class UpdateIngresoDto
    {
        public int? Unidades { get; set; }
        public decimal? ValorCompra { get; set; }
        public decimal? ValorVentaPublico { get; set; }
        public string? Proveedor { get; set; }
    }
}