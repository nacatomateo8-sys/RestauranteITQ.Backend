using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;
using Restaurante.Entidades;

namespace RestApi.Datos;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Aquí le dices que cree una tabla para tus platos
    public DbSet<Plato> Platos { get; set; }
    public DbSet<Mesa> Mesas => Set<Mesa>();
}