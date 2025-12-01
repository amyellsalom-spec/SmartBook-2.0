namespace SmartBook.Domain.Entities
{
    public class Cliente : BaseEntity
    {
        public string Identificacion { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;

        public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();

        public int Edad => DateTime.Now.Year - FechaNacimiento.Year;
    }
}