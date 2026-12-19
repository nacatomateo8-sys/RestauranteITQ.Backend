using RestApi.Negocio;
using RestApi.Web;
using Restaurante.Entidades;
using QRCoder;

namespace RestApi.Web;

public static class MesaEndpoints
{
    public static void MapMesaEndpoints(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/mesas")
           .RequireAuthorization("SoloAdmin");

        app.MapGet("/mesas/disponibles", async (MesaServicio s) =>
            Results.Ok(await s.DisponibilidadAsync()))
         .AllowAnonymous();

        app.MapGet("/mesas/{id:int}/qr-publico", (int id, MesaServicio s, IConfiguration cfg, HttpContext context) =>
            GenerarQrAsync(id, s, cfg, context))
         .AllowAnonymous();

        g.MapGet("", async (MesaServicio s) =>
            Results.Ok(await s.ListarAsync()));

        g.MapGet("/{id:int}", (int id, MesaServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.ObtenerAsync(id))));

        g.MapPost("", (Mesa m, MesaServicio s) =>
            Respuestas.Manejar(async () =>
            {
                m.Id = await s.CrearAsync(m);
                return Results.Created($"/mesas/{m.Id}", m);
            }));
        // ...continúa →
        g.MapPut("/{id:int}", (int id, Mesa m, MesaServicio s) =>
           Respuestas.Manejar(async () =>
           {
               m.Id = id;
               await s.ActualizarAsync(m);
               return Results.Ok(m);
           }));

        g.MapDelete("/{id:int}", (int id, MesaServicio s) =>
            Respuestas.Manejar(async () =>
            {
                await s.EliminarAsync(id);
                return Results.NoContent();
            }));
        // dentro de MapMesaEndpoints
        g.MapGet("/{id:int}/qr", (int id, MesaServicio s, IConfiguration cfg, HttpContext context) =>
            GenerarQrAsync(id, s, cfg, context));
    }

    private static async Task<IResult> GenerarQrAsync(
        int id,
        MesaServicio servicio,
        IConfiguration configuracion,
        HttpContext context) =>
        await Respuestas.Manejar(async () =>
        {
            var mesa = await servicio.ObtenerAsync(id);
            var referer = context.Request.Headers.Referer.ToString();
            var baseUrl = Uri.TryCreate(referer, UriKind.Absolute, out var uri)
                ? $"{uri.GetLeftPart(UriPartial.Authority)}/menu"
                : configuracion["App:UrlMenu"] ?? "http://localhost:4200/menu";
            var url = $"{baseUrl}?mesa={mesa.Numero}";

            using var generador = new QRCodeGenerator();
            using var datos = generador.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            var png = new PngByteQRCode(datos).GetGraphic(10);

            return Results.File(png, "image/png", $"mesa-{mesa.Numero}.png");
        });
}