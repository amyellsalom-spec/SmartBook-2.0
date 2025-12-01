using SmartBook.Application.DTOs;

public interface IIngresoService
{
    Task<IngresoDto> CreateAsync(CreateIngresoDto createDto);
    Task<IngresoDto?> GetByIdAsync(int id);
    Task<IEnumerable<IngresoDto>> SearchAsync(DateTime? desde, DateTime? hasta, string? lote, int? libroId);
    Task<IEnumerable<IngresoDto>> GetByFechaRangeAsync(DateTime desde, DateTime hasta);
    Task<IEnumerable<IngresoDto>> GetByLibroIdAsync(int libroId); // Agregar esta línea
}