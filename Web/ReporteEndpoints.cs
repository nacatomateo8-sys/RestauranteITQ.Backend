using RestApi.Negocio;

namespace RestApi.Web;

public static class ReporteEndpoints
{
    public static void MapReporteEndpoints(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/reportes")
                   .RequireAuthorization("SoloAdmin");

        g.MapGet("/dia", (string? fecha, ReporteServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.ReporteDiaAsync(fecha))));
    }
}