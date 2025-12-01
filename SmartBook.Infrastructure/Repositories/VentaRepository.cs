using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Data;

namespace SmartBook.Infrastructure.Repositories
{
    public class VentaRepository : BaseRepository<Venta>, IVentaRepository
    {
        public VentaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Venta?> GetByNumeroReciboAsync(string numeroRecibo)
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.VentasDetalles)
                .ThenInclude(vd => vd.Libro)
                .FirstOrDefaultAsync(v => v.NumeroReciboPago == numeroRecibo);
        }

        public override async Task<Venta?> GetByIdAsync(int id)
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.VentasDetalles)
                .ThenInclude(vd => vd.Libro)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<bool> ExistsByNumeroReciboAsync(string numeroRecibo)
        {
            return await _context.Ventas
                .AnyAsync(v => v.NumeroReciboPago == numeroRecibo);
        }

        public async Task<IEnumerable<Venta>> SearchAsync(DateTime? desde, DateTime? hasta, string? clienteIdentificacion, int? libroId)
        {
            var query = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.VentasDetalles)
                .ThenInclude(vd => vd.Libro)
                .AsQueryable();

            if (desde.HasValue)
                query = query.Where(v => v.Fecha >= desde.Value);

            if (hasta.HasValue)
                query = query.Where(v => v.Fecha <= hasta.Value);

            if (!string.IsNullOrWhiteSpace(clienteIdentificacion))
                query = query.Where(v => v.Cliente.Identificacion.Contains(clienteIdentificacion));

            if (libroId.HasValue)
                query = query.Where(v => v.VentasDetalles.Any(vd => vd.LibroId == libroId.Value));

            return await query
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
        }
    }
}