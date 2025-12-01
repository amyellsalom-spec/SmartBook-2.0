namespace SmartBook.Domain.Entities
{
    public class Ingreso : BaseEntity
    {
        public string Lote { get; set; } = string.Empty; // Formato: 2025-1, 2025-2
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public int LibroId { get; set; }
        public int Unidades { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }

        public virtual Libro Libro { get; set; } = null!;
    }
}