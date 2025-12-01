using System.ComponentModel.DataAnnotations.Schema;

namespace SmartBook.Domain.Entities
{
    public class Libro : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;
        public string Nivel { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Editorial { get; set; } = string.Empty;
        public string Edicion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        [NotMapped]
        public int StockDisponible { get; set; }

        public virtual ICollection<Ingreso> Ingresos { get; set; } = new List<Ingreso>();
        public virtual ICollection<VentaDetalle> VentasDetalles { get; set; } = new List<VentaDetalle>();
    }
}