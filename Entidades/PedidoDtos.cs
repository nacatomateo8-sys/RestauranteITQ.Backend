namespace Restaurante.Entidades;

// Lo que SALE
public record DetalleDto(string Plato, int Cantidad, decimal PrecioUnitario);

public record PedidoDto(
    int Id,
    int Mesa,
    string Estado,
    decimal Total,
    List<DetalleDto> Detalles);

public record PedidoSeguimientoDto(int Id, int Mesa, string Estado);

// Lo que ENTRA al crear un pedido (el cliente solo manda plato y cantidad)
public record NuevoDetalle(int PlatoId, int Cantidad);

public record NuevoPedido(int MesaNumero, List<NuevoDetalle> Items);
