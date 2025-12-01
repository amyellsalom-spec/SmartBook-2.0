using SmartBook.Application.DTOs;

namespace SmartBook.Application.Interfaces
{
    public interface IClienteService
    {
        Task<ClienteDto> CreateAsync(CreateClienteDto createDto);
        Task<ClienteDto?> GetByIdentificacionAsync(string identificacion);
        Task<IEnumerable<ClienteDto>> SearchAsync(string? nombres = null, string? email = null);
        Task<ClienteDto> UpdateAsync(string identificacion, UpdateClienteDto updateDto);
    }
}