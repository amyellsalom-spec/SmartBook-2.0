using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface IClienteRepository : IRepository<Cliente>
    {
        Task<Cliente?> GetByIdentificacionAsync(string identificacion);
        Task<Cliente?> GetByEmailAsync(string email);
        Task<bool> ExistsByIdentificacionAsync(string identificacion);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByCelularAsync(string celular);
        Task<IEnumerable<Cliente>> SearchAsync(string? nombres = null, string? email = null);
    }
}