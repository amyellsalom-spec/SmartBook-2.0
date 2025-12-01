using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;

namespace SmartBook.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Ingreso> Ingresos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<VentaDetalle> VentasDetalles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar longitudes para evitar error de índice
            modelBuilder.Entity<Libro>(entity =>
            {
                entity.Property(l => l.Nombre).HasMaxLength(100);
                entity.Property(l => l.Nivel).HasMaxLength(50);
                entity.Property(l => l.Tipo).HasMaxLength(50);
                entity.Property(l => l.Editorial).HasMaxLength(100);
                entity.Property(l => l.Edicion).HasMaxLength(20);

                entity.HasIndex(l => new { l.Nombre, l.Nivel, l.Tipo, l.Edicion })
                      .IsUnique();
            });

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.Property(c => c.Identificacion).HasMaxLength(20);
                entity.Property(c => c.Nombres).HasMaxLength(100);
                entity.Property(c => c.Apellidos).HasMaxLength(100);
                entity.Property(c => c.Email).HasMaxLength(100);
                entity.Property(c => c.Celular).HasMaxLength(15);

                entity.HasIndex(c => c.Identificacion).IsUnique();
                entity.HasIndex(c => c.Email).IsUnique();
                entity.HasIndex(c => c.Celular).IsUnique();
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.Property(u => u.Identificacion).HasMaxLength(20);
                entity.Property(u => u.Nombres).HasMaxLength(100);
                entity.Property(u => u.Apellidos).HasMaxLength(100);
                entity.Property(u => u.Email).HasMaxLength(100);
                entity.Property(u => u.Rol).HasMaxLength(20);
                entity.Property(u => u.TokenVerificacion).HasMaxLength(255);
                entity.Property(u => u.TokenResetPassword).HasMaxLength(255);

                entity.HasIndex(u => u.Identificacion).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.TokenVerificacion).IsUnique();
                entity.HasIndex(u => u.TokenResetPassword).IsUnique();
            });

            modelBuilder.Entity<Ingreso>(entity =>
            {
                entity.Property(i => i.Lote).HasMaxLength(20);
                entity.HasIndex(i => i.Lote).IsUnique();
                entity.HasIndex(i => i.LibroId);
            });

            modelBuilder.Entity<Venta>(entity =>
            {
                entity.Property(v => v.NumeroReciboPago).HasMaxLength(50);
                entity.HasIndex(v => v.NumeroReciboPago).IsUnique();
                entity.HasIndex(v => v.ClienteId);
                entity.HasIndex(v => v.UsuarioId);
            });

            // Configurar relaciones
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Usuario)
                .WithMany()
                .HasForeignKey(v => v.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VentaDetalle>()
                .HasOne(vd => vd.Venta)
                .WithMany(v => v.VentasDetalles)
                .HasForeignKey(vd => vd.VentaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<VentaDetalle>()
                .HasOne(vd => vd.Libro)
                .WithMany(l => l.VentasDetalles)
                .HasForeignKey(vd => vd.LibroId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ingreso>()
                .HasOne(i => i.Libro)
                .WithMany(l => l.Ingresos)
                .HasForeignKey(i => i.LibroId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    Identificacion = "123456789",
                    Nombres = "Admin",
                    Apellidos = "CDI",
                    Email = "admin@cecar.edu.co",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("AdminCDI123"),
                    Rol = "Admin",
                    EmailConfirmado = true,
                    FechaCreacion = DateTime.UtcNow,
                    FechaActualizacion = DateTime.UtcNow,
                    Activo = true
                }
            );
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is BaseEntity && (
                    e.State == EntityState.Added ||
                    e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                ((BaseEntity)entityEntry.Entity).FechaActualizacion = DateTime.UtcNow;

                if (entityEntry.State == EntityState.Added)
                {
                    ((BaseEntity)entityEntry.Entity).FechaCreacion = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}