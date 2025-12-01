using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Data;

namespace SmartBook.Infrastructure.Repositories
{
    public class IngresoRepository : BaseRepository<Ingreso>, IIngresoRepository
    {
        public IngresoRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Ingreso?> GetByLoteAsync(string lote)
        {
            return await _context.Ingresos
                .Include(i => i.Libro)
                .FirstOrDefaultAsync(i => i.Lote == lote);
        }

        public override async Task<Ingreso?> GetByIdAsync(int id)
        {
            return await _context.Ingresos
                .Include(i => i.Libro) // ← YA TIENES ESTO
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<bool> ExistsByLoteAsync(string lote)
        {
            return await _context.Ingresos
                .AnyAsync(i => i.Lote == lote);
        }

        public async Task<string> GenerateNextLoteAsync()
        {
            var currentYear = DateTime.Now.Year;
            var lastLote = await _context.Ingresos
                .Where(i => i.Lote.StartsWith(currentYear.ToString()))
                .OrderByDescending(i => i.Lote)
                .FirstOrDefaultAsync();

            if (lastLote == null)
            {
                return $"{currentYear}-1";
            }

            var parts = lastLote.Lote.Split('-');
            if (parts.Length == 2 && int.TryParse(parts[1], out int lastNumber))
            {
                return $"{currentYear}-{lastNumber + 1}";
            }

            return $"{currentYear}-1";
        }

        public async Task<IEnumerable<Ingreso>> SearchAsync(DateTime? desde, DateTime? hasta, string? lote, int? libroId)
        {
            var query = _context.Ingresos
                .Include(i => i.Libro)
                .AsQueryable();

            if (desde.HasValue)
                query = query.Where(i => i.Fecha >= desde.Value);

            if (hasta.HasValue)
                query = query.Where(i => i.Fecha <= hasta.Value);

            if (!string.IsNullOrWhiteSpace(lote))
                query = query.Where(i => i.Lote.Contains(lote));

            if (libroId.HasValue)
                query = query.Where(i => i.LibroId == libroId.Value);

            return await query
                .OrderByDescending(i => i.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ingreso>> GetByFechaRangeAsync(DateTime desde, DateTime hasta)
        {
            return await _context.Ingresos
                .Include(i => i.Libro)
                .Where(i => i.Fecha >= desde && i.Fecha <= hasta)
                .OrderByDescending(i => i.Fecha)
                .ToListAsync();
        }

        // Método agregado
        public async Task<IEnumerable<Ingreso>> GetByLibroIdAsync(int libroId)
        {
            return await _context.Ingresos
                .Include(i => i.Libro)
                .Where(i => i.LibroId == libroId)
                .OrderByDescending(i => i.Fecha)
                .ToListAsync();
        }
    }
}