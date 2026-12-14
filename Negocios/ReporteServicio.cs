// Negocios/ReporteServicio.cs
using System.Globalization;
using RestApi.Datos;
using Restaurante.Entidades;

namespace RestApi.Negocio;

public class ReporteServicio(IReporteRepositorio repo)
{
    public async Task<ReporteDiaDto> ReporteDiaAsync(string? fecha)
    {
        DateOnly f;

        if (string.IsNullOrWhiteSpace(fecha))
            f = DateOnly.FromDateTime(HoraEcuador.Ahora());   // sin fecha = hoy
        else if (!DateOnly.TryParseExact(fecha, "yyyy-MM-dd",
                     CultureInfo.InvariantCulture, DateTimeStyles.None, out f))
            throw new ArgumentException(
                "La fecha debe tener el formato AAAA-MM-DD.");  // → 400

        return await repo.ObtenerDiaAsync(f);
    }
}