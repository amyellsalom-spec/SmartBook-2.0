using SmartBook.Application.DTOs;

namespace SmartBook.Application.Interfaces
{
    public interface ILibroService
    {
        Task<LibroDto> CreateAsync(CreateLibroDto createDto);
        Task<LibroDto?> GetByIdAsync(int id);
        Task<IEnumerable<LibroDto>> GetAllAsync();
        Task<IEnumerable<LibroDto>> SearchAsync(string? nombre, string? nivel, string? tipo, string? editorial, string? edicion);
        Task<LibroDto> UpdateAsync(int id, UpdateLibroDto updateDto);
    }
}