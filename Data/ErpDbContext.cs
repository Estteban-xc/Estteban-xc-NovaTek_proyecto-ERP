using Microsoft.EntityFrameworkCore;
using ERP_UMB.Models;

namespace ERP_UMB.Data
{
    public class ErpDbContext : DbContext
    {
        public ErpDbContext(DbContextOptions<ErpDbContext> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<MovimientoStock> MovimientosStock { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Producto ──────────────────────────────────────────────
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("Productos");
                entity.HasKey(p => p.Id);

                // IMEI único (criterio de aceptación: no permitir mismo IMEI)
                entity.HasIndex(p => p.IMEI)
                      .IsUnique()
                      .HasDatabaseName("UQ_Productos_IMEI");

                entity.Property(p => p.Precio)
                      .HasColumnType("decimal(18,2)");

                // Relación con Proveedor (opcional)
                entity.HasOne(p => p.Proveedor)
                      .WithMany(pr => pr.Productos)
                      .HasForeignKey(p => p.ProveedorId)
                      .OnDelete(DeleteBehavior.SetNull);

                // Ignorar propiedades calculadas
                entity.Ignore(p => p.EstadoStock);
                entity.Ignore(p => p.ClaseEstado);
            });

            // ── Proveedor ─────────────────────────────────────────────
            modelBuilder.Entity<Proveedor>(entity =>
            {
                entity.ToTable("Proveedores");
                entity.HasKey(pr => pr.Id);

                // NIT único
                entity.HasIndex(pr => pr.NIT)
                      .IsUnique()
                      .HasDatabaseName("UQ_Proveedores_NIT");

                entity.Ignore(pr => pr.EstadoTexto);
                entity.Ignore(pr => pr.ClaseEstado);
            });

            // ── MovimientoStock ───────────────────────────────────────
            modelBuilder.Entity<MovimientoStock>(entity =>
            {
                entity.ToTable("MovimientosStock");
                entity.HasKey(m => m.Id);

                entity.HasOne(m => m.Producto)
                      .WithMany(p => p.Movimientos)
                      .HasForeignKey(m => m.ProductoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
