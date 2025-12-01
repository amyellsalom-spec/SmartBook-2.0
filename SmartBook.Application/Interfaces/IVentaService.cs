using SmartBook.Application.DTOs;

namespace SmartBook.Application.Interfaces
{
    public interface IVentaService
    {
        Task<VentaDto> CreateAsync(CreateVentaDto createDto, int usuarioId);
        Task<VentaDto?> GetByIdAsync(int id);
        Task<VentaDto?> GetByNumeroReciboAsync(string numeroRecibo);
        Task<IEnumerable<VentaDto>> SearchAsync(DateTime? desde, DateTime? hasta, string? clienteIdentificacion, int? libroId);
    }
}