// Entidades/ReporteDtos.cs
namespace Restaurante.Entidades;

public record PlatoVendidoDto(
    int PlatoId,
    string Nombre,
    int Cantidad,
    decimal Total);

public record EstadoConteoDto(
    string Estado,
    int Cantidad);

public record ReporteDiaDto(
    DateOnly Fecha,
    int TotalPedidos,
    decimal TotalVendido,
    decimal TicketPromedio,
    List<EstadoConteoDto> PedidosPorEstado,
    List<PlatoVendidoDto> Top5Platos);