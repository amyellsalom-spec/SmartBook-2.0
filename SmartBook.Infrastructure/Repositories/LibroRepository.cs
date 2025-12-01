using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Data;

namespace SmartBook.Infrastructure.Repositories
{
    public class LibroRepository : BaseRepository<Libro>, ILibroRepository
    {
        public LibroRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Libro?> GetByUniqueKeyAsync(string nombre, string nivel, string tipo, string edicion)
        {
            return await _context.Libros
                .FirstOrDefaultAsync(l =>
                    l.Nombre == nombre &&
                    l.Nivel == nivel &&
                    l.Tipo == tipo &&
                    l.Edicion == edicion);
        }

        public async Task<bool> ExistsByUniqueKeyAsync(string nombre, string nivel, string tipo, string edicion)
        {
            return await _context.Libros
                .AnyAsync(l =>
                    l.Nombre == nombre &&
                    l.Nivel == nivel &&
                    l.Tipo == tipo &&
                    l.Edicion == edicion);
        }

        public async Task<IEnumerable<Libro>> SearchAsync(string? nombre, string? nivel, string? tipo, string? editorial, string? edicion)
        {
            var query = _context.Libros.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
                query = query.Where(l => l.Nombre.Contains(nombre));

            if (!string.IsNullOrWhiteSpace(nivel))
                query = query.Where(l => l.Nivel.Contains(nivel));

            if (!string.IsNullOrWhiteSpace(tipo))
                query = query.Where(l => l.Tipo.Contains(tipo));

            if (!string.IsNullOrWhiteSpace(editorial))
                query = query.Where(l => l.Editorial.Contains(editorial));

            if (!string.IsNullOrWhiteSpace(edicion))
                query = query.Where(l => l.Edicion.Contains(edicion));

            return await query.ToListAsync();
        }
    }
}