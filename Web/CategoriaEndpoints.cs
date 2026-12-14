namespace RestApi.Web;

using RestApi.Negocio;
using Restaurante.Entidades;

public static class CategoriaEndpoints
{
    public static void MapCategoriaEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/categorias");

        // Públicos (el cliente ve el menú)
        grupo.MapGet("/", async (CategoriaServicio s) =>
            Results.Ok(await s.ObtenerTodasAsync()));

        grupo.MapGet("/{id:int}", (int id, CategoriaServicio s) =>
            Respuestas.Manejar(async () => Results.Ok(await s.ObtenerPorIdAsync(id))));

        grupo.MapGet("/{id:int}/platos", (int id, PlatoServicio s) =>
            Respuestas.Manejar(async () => Results.Ok(await s.ObtenerPorCategoriaAsync(id))));

        // Solo administrador
        grupo.MapPost("/", (Categoria c, CategoriaServicio s) =>
            Respuestas.Manejar(async () =>
            {
                c.Id = await s.AgregarAsync(c);
                return Results.Created($"/categorias/{c.Id}", c);
            })).RequireAuthorization("SoloAdmin");

        grupo.MapPut("/{id:int}", (int id, Categoria c, CategoriaServicio s) =>
            Respuestas.Manejar(async () =>
            {
                c.Id = id;
                await s.ActualizarAsync(c);
                return Results.Ok(c);
            })).RequireAuthorization("SoloAdmin");

        grupo.MapDelete("/{id:int}", (int id, CategoriaServicio s) =>
            Respuestas.Manejar(async () =>
            {
                await s.EliminarAsync(id);
                return Results.NoContent();
            })).RequireAuthorization("SoloAdmin");
    }
}