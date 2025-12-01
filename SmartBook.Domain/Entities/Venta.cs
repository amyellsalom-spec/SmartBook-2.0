namespace SmartBook.Domain.Entities
{
    public class Venta : BaseEntity
    {
        public string NumeroReciboPago { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public int ClienteId { get; set; }
        public int UsuarioId { get; set; }
        public string? Observaciones { get; set; }
        public decimal Total => VentasDetalles.Sum(vd => vd.Subtotal);

        public virtual Cliente Cliente { get; set; } = null!;
        public virtual Usuario Usuario { get; set; } = null!;
        public virtual ICollection<VentaDetalle> VentasDetalles { get; set; } = new List<VentaDetalle>();
    }
}