using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Data;

namespace SmartBook.Infrastructure.Repositories
{
    public class UsuarioRepository : BaseRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Usuario?> GetByIdentificacionAsync(string identificacion)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Identificacion == identificacion);
        }

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Usuario?> GetByTokenVerificacionAsync(string token)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.TokenVerificacion == token);
        }

        public async Task<Usuario?> GetByTokenResetAsync(string token)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.TokenResetPassword == token);
        }

        public async Task<bool> ExistsByIdentificacionAsync(string identificacion)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Identificacion == identificacion);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<Usuario>> SearchAsync(string? nombres = null, string? rol = null)
        {
            var query = _context.Usuarios.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombres))
                query = query.Where(u => u.Nombres.Contains(nombres) || u.Apellidos.Contains(nombres));

            if (!string.IsNullOrWhiteSpace(rol))
                query = query.Where(u => u.Rol == rol);

            return await query.ToListAsync();
        }
    }
}