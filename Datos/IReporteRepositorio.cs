using Restaurante.Entidades;

namespace RestApi.Datos;

public interface IReporteRepositorio
{
    Task<ReporteDiaDto> ObtenerDiaAsync(DateOnly fecha);
}
