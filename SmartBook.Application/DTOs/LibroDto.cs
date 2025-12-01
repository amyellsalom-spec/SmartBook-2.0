using System.ComponentModel.DataAnnotations.Schema;

namespace SmartBook.Application.DTOs
{
    public class LibroDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Nivel { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Editorial { get; set; } = string.Empty;
        public string Edicion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        [NotMapped]
        public int StockDisponible { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class CreateLibroDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Nivel { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Editorial { get; set; } = string.Empty;
        public string Edicion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }

    public class UpdateLibroDto
    {
        public string? Nombre { get; set; }
        public string? Nivel { get; set; }
        public string? Tipo { get; set; }
        public string? Editorial { get; set; }
        public string? Edicion { get; set; }
        public decimal? Precio { get; set; }
    }
}