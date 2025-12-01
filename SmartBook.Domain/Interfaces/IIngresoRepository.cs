using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;

public interface IIngresoRepository : IRepository<Ingreso>
{
    Task<string> GenerateNextLoteAsync();
    Task<IEnumerable<Ingreso>> SearchAsync(DateTime? desde, DateTime? hasta, string? lote, int? libroId);
    Task<IEnumerable<Ingreso>> GetByFechaRangeAsync(DateTime desde, DateTime hasta);
    Task<IEnumerable<Ingreso>> GetByLibroIdAsync(int libroId); // Agregar esta línea
}