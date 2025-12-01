namespace SmartBook.Domain.Entities
{
    public class VentaDetalle : BaseEntity
    {
        public int VentaId { get; set; }
        public int LibroId { get; set; }
        public int Unidades { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Unidades * PrecioUnitario;

        public virtual Venta Venta { get; set; } = null!;
        public virtual Libro Libro { get; set; } = null!;
    }
}