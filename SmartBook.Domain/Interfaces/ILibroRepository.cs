using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface ILibroRepository : IRepository<Libro>
    {
        Task<Libro?> GetByUniqueKeyAsync(string nombre, string nivel, string tipo, string edicion);
        Task<bool> ExistsByUniqueKeyAsync(string nombre, string nivel, string tipo, string edicion);
        Task<IEnumerable<Libro>> SearchAsync(string? nombre, string? nivel, string? tipo, string? editorial, string? edicion);
    }
}