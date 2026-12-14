using Microsoft.EntityFrameworkCore;
using Restaurante.Entidades;

namespace RestApi.Datos;

public static class Semilla
{
    public static async Task PrepararAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RestauranteContext>();
        var cfg = app.Configuration;

        // 1. Aplica las migraciones que falten
        await db.Database.MigrateAsync();

        // 2. Primer administrador (datos desde variables)
        if (!await db.Usuarios.AnyAsync())
        {
            var clave = cfg["Semilla:AdminPassword"]
                ?? throw new InvalidOperationException("Falta la variable Semilla__AdminPassword.");

            db.Usuarios.Add(new Usuario
            {
                Nombre = "Administrador",
                Correo = (cfg["Semilla:AdminCorreo"] ?? "admin@itq.ec").Trim().ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(clave),
                Rol = Roles.Administrador,
                Activo = true,
            });
        }

        // 3. Mesas 1 a 6 (para los QR)
        if (!await db.Mesas.AnyAsync())
        {
            for (var n = 1; n <= 6; n++)
                db.Mesas.Add(new Mesa
                {
                    Numero = n,
                    Capacidad = 4,
                    CodigoQR = $"MESA-{n:D3}",
                    Estado = "Libre",
                });
        }

        // 4. Categorías
        if (!await db.Categorias.AnyAsync())
        {
            db.Categorias.AddRange(
                new Categoria { Nombre = "Platos fuertes" },
                new Categoria { Nombre = "Bebidas" },
                new Categoria { Nombre = "Postres" });
        }

        await db.SaveChangesAsync();
    }
}