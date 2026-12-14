using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;
using Restaurante.Entidades;

namespace RestApi.Datos;

public class RestauranteContext : DbContext
{
    public RestauranteContext(DbContextOptions<RestauranteContext> options)
        : base(options)
    {
    }

    public DbSet<Plato> Platos => Set<Plato>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Mesa> Mesas => Set<Mesa>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Restaurante.Entidades.Pedido> Pedidos => Set<Restaurante.Entidades.Pedido>();
    public DbSet<Restaurante.Entidades.DetallePedido> Detalles => Set<Restaurante.Entidades.DetallePedido>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Categoria>(e =>
        {
            e.Property(c => c.Nombre).HasMaxLength(100);
        });

        mb.Entity<Plato>(e =>
        {
            e.Property(p => p.Nombre).HasMaxLength(100);
            e.Property(p => p.Precio).HasPrecision(10, 2);
            e.Property(p => p.Descripcion).HasMaxLength(300).IsRequired(false);
            e.Property(p => p.Disponible).HasDefaultValue(true);
            e.Ignore(p => p.Categoria);   // viene del JOIN
            e.HasOne<Categoria>().WithMany().HasForeignKey(p => p.CategoriaId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(p => p.Disponible);
        });

        mb.Entity<Mesa>(e =>
        {
            e.HasIndex(m => m.Numero).IsUnique();
            e.Property(m => m.CodigoQR).HasMaxLength(100);
            e.Property(m => m.Estado).HasMaxLength(20);
        });

        mb.Entity<Usuario>(e =>
        {
            e.HasIndex(u => u.Correo).IsUnique();
            e.Property(u => u.Nombre).HasMaxLength(100);
            e.Property(u => u.Correo).HasMaxLength(150);
            e.Property(u => u.Rol).HasMaxLength(20);
        });

        mb.Entity<Restaurante.Entidades.DetallePedido>(e =>
        {
            e.ToTable("DetallesPedido");
            e.Property(d => d.PrecioUnitario).HasPrecision(10, 2);
        });

        mb.Entity<Restaurante.Entidades.Pedido>(e =>
        {
            e.Property(p => p.Estado).HasMaxLength(20);
            e.HasIndex(p => p.Fecha);
            e.HasMany(p => p.Detalles)
             .WithOne(d => d.Pedido)
             .HasForeignKey(d => d.PedidoId);
        });
    }
}