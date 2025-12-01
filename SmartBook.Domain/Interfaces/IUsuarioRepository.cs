using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Task<Usuario?> GetByIdentificacionAsync(string identificacion);
        Task<Usuario?> GetByEmailAsync(string email);
        Task<Usuario?> GetByTokenVerificacionAsync(string token);
        Task<Usuario?> GetByTokenResetAsync(string token);
        Task<bool> ExistsByIdentificacionAsync(string identificacion);
        Task<bool> ExistsByEmailAsync(string email);
        Task<IEnumerable<Usuario>> SearchAsync(string? nombres = null, string? rol = null);
    }
}