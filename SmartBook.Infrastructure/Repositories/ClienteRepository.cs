using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Data;

namespace SmartBook.Infrastructure.Repositories
{
    public class ClienteRepository : BaseRepository<Cliente>, IClienteRepository
    {
        public ClienteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Cliente?> GetByIdentificacionAsync(string identificacion)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Identificacion == identificacion);
        }

        public async Task<Cliente?> GetByEmailAsync(string email)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<bool> ExistsByIdentificacionAsync(string identificacion)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Identificacion == identificacion);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Email == email);
        }

        public async Task<bool> ExistsByCelularAsync(string celular)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Celular == celular);
        }

        public async Task<IEnumerable<Cliente>> SearchAsync(string? nombres = null, string? email = null)
        {
            var query = _context.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombres))
                query = query.Where(c => c.Nombres.Contains(nombres) || c.Apellidos.Contains(nombres));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(c => c.Email.Contains(email));

            return await query.ToListAsync();
        }
    }
}