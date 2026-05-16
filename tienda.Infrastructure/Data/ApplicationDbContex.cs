
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using tienda.Domain.Entities;

namespace tienda.Infrastructure.Data
{
    public class ApplicationDbContex : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContex(DbContextOptions<ApplicationDbContex> options) : base(options){}
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Producto>(static entity =>
            {
                entity.HasKey(e => e.ProductoId);
                entity.Property(e => e.ProductoId)
                .ValueGeneratedOnAdd();

                entity.Property(e => e.NombreProducto)
                .IsRequired()
                .HasMaxLength(40);

                entity.Property(e => e.Descripcion)
                .IsRequired()
                .HasMaxLength(500);

                entity.Property(e => e.Precio)
               .IsRequired()
               .HasColumnType("decimal(11,2)");

                entity.Property(e => e.Stock)
               .IsRequired();

                entity.Property(e => e.CodigoBarra)
               .IsRequired()
               .HasMaxLength(40);

                entity.Property(e => e.Estado)
               .IsRequired()
               .HasMaxLength(8);

                entity.Property(e => e.FechaRegistro)
               .IsRequired()
               .HasColumnType("date");

                entity.HasIndex(e => e.NombreProducto).IsUnique();

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint(
                        "CK_Producto_Estado",
                        "\"Estado\" IN ('Activo', 'Inactivo')"
                    );
                });

            });

            builder.Entity<ApplicationUser>(static entity =>
            {

                entity.Property(e => e.NombreCompleto)
                .IsRequired()
                .HasMaxLength(75);
            });

            builder.Entity<Venta>(static entity =>
            {
                entity.HasKey(e => e.VentaId);

                entity.Property(e => e.VentaId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Total)
                    .IsRequired()
                    .HasColumnType("decimal(11,2)");

                entity.Property(e => e.Estado)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.MetodoPago)
                .IsRequired().HasMaxLength(20);

                entity.Property(e => e.FechaVenta)
                    .IsRequired()
                    .HasColumnType("date");

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint(
                        "CK_Venta_Estado",
                        "\"Estado\" IN ('Pendiente', 'Pagada', 'Cancelada')"
                    );
                    table.HasCheckConstraint(
                        "CK_Venta_MetodoPago",
                        "\"MetodoPago\" IN ('Efectivo', 'Tarjeta', 'Transferencia')"
);
                });


                // Relación con el modelo AplplicationUser
                entity.HasOne(e => e.Usuario)
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();
            });
            builder.Entity<DetalleVenta>(static entity =>
            {
                entity.HasKey(e => e.DetalleVentaId);

                entity.Property(e => e.DetalleVentaId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.NombreProducto)
                    .IsRequired()
                    .HasMaxLength(40);

                entity.Property(e => e.Cantidad)
                    .IsRequired();

                entity.Property(e => e.PrecioUnitario)
                    .IsRequired()
                    .HasColumnType("decimal(11,2)");

                entity.Property(e => e.Subtotal)
                    .IsRequired()
                    .HasComputedColumnSql("\"Cantidad\" * \"PrecioUnitario\"", stored: true);

                // Relación con Venta
                entity.HasOne(dv => dv.Venta)
                    .WithMany(v => v.Detalles)
                    .HasForeignKey(dv => dv.VentaId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                // Relación con Producto
                entity.HasOne(dv => dv.Producto)
                    .WithMany(p => p.Detalles)
                    .HasForeignKey(dv => dv.ProductoId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();
            });
        }
    }
}
