using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface IVentaRepository : IRepository<Venta>
    {
        Task<Venta?> GetByNumeroReciboAsync(string numeroRecibo);
        Task<bool> ExistsByNumeroReciboAsync(string numeroRecibo);
        Task<IEnumerable<Venta>> SearchAsync(DateTime? desde, DateTime? hasta, string? clienteIdentificacion, int? libroId);
    }
}