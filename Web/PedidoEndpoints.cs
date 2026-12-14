using System.Security.Claims;
using RestApi.Negocio;
using Restaurante.Entidades;

namespace RestApi.Web;

public static class PedidoEndpoints
{
    public static void MapPedidoEndpoints(this IEndpointRouteBuilder app)
    {
        // PÚBLICO: el cliente envía su pedido desde el QR de la mesa → 201
        app.MapPost("/pedidos", (NuevoPedido n, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                var p = await s.CrearAsync(n);
                return Results.Created($"/pedidos/{p.Id}", p);
            })).AllowAnonymous();

        var g = app.MapGroup("/pedidos").RequireAuthorization("Personal");

        g.MapGet("/activos", async (PedidoServicio s) =>
            Results.Ok(await s.ActivosAsync()));

        g.MapGet("/{id:int}", (int id, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.ObtenerAsync(id))));

        g.MapPatch("/{id:int}/avanzar", (int id, ClaimsPrincipal user, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.AvanzarAsync(id, user.FindFirst("role")?.Value ?? ""))));

        g.MapPatch("/{id:int}/cancelar", (int id, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.CancelarAsync(id))))
         .RequireAuthorization("MeseroOAdmin");
    }
}