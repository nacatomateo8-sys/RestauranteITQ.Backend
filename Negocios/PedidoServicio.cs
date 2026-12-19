namespace RestApi.Negocio;

using RestApi.Datos;
using Restaurante.Entidades;

public class PedidoServicio(IPedidoRepositorio repo)
{
    // estado actual → (rol al que le toca, siguiente estado)
    private static readonly Dictionary<string, (string Rol, string Siguiente)> Flujo = new()
    {
        ["Pendiente"] = (Roles.Mesero, "Confirmado"),
        ["Confirmado"] = (Roles.Cocina, "EnPreparacion"),
        ["EnPreparacion"] = (Roles.Cocina, "Listo"),
        ["Listo"] = (Roles.Mesero, "Entregado"),
    };

    public Task<List<PedidoDto>> ActivosAsync() => repo.ActivosAsync();

    public async Task<PedidoDto> ObtenerAsync(int id) =>
        await repo.ObtenerDtoAsync(id)
        ?? throw new KeyNotFoundException($"No existe el pedido {id}.");          // 404

    // NUEVO: crear pedido (el precio sale de la base, no del cliente)
    public async Task<PedidoDto> CrearAsync(NuevoPedido n)
    {
        if (n is null || n.Items is null || n.Items.Count == 0)
            throw new ArgumentException("El pedido debe tener al menos un plato.");   // 400
        if (n.Items.Any(i => i is null || i.Cantidad < 1 || i.Cantidad > 20))
            throw new ArgumentException("La cantidad de cada plato va de 1 a 20.");   // 400

        var mesa = await repo.ObtenerMesaPorNumeroAsync(n.MesaNumero)
            ?? throw new KeyNotFoundException($"No existe la mesa {n.MesaNumero}.");  // 404

        if (!await repo.MesaDisponibleAsync(n.MesaNumero))
            throw new InvalidOperationException($"La mesa {n.MesaNumero} no está disponible.");

        // Si el mismo plato viene repetido, se suman las cantidades
        var items = n.Items
            .GroupBy(i => i.PlatoId)
            .Select(g => new NuevoDetalle(g.Key, g.Sum(x => x.Cantidad)))
            .ToList();

        if (items.Any(i => i.Cantidad > 20))
            throw new ArgumentException("La cantidad de cada plato va de 1 a 20.");   // 400

        var platos = await repo.ObtenerPlatosAsync(items.Select(i => i.PlatoId).ToList());

        var pedido = new Pedido
        {
            MesaId = mesa.Id,
            Fecha = HoraEcuador.Ahora(),
            Estado = "Pendiente"
        };

        foreach (var i in items)
        {
            var plato = platos.FirstOrDefault(p => p.Id == i.PlatoId)
                ?? throw new ArgumentException(
                    $"El plato {i.PlatoId} no existe o no está disponible.");         // 400

            pedido.Detalles.Add(new DetallePedido
            {
                PlatoId = plato.Id,
                Cantidad = i.Cantidad,
                PrecioUnitario = plato.Precio
            });
        }

        var id = await repo.AgregarAsync(pedido);
        return (await repo.ObtenerDtoAsync(id))!;
    }

    public async Task<PedidoDto> AvanzarAsync(int id, string rol)
    {
        var pedido = await repo.ObtenerAsync(id)
            ?? throw new KeyNotFoundException($"No existe el pedido {id}.");          // 404

        if (!Flujo.TryGetValue(pedido.Estado, out var paso))
            throw new InvalidOperationException(
                $"El pedido {id} está {pedido.Estado} y no puede avanzar.");          // 409

        // El administrador puede avanzar cualquier paso
        if (paso.Rol != rol && rol != Roles.Administrador)
            throw new UnauthorizedAccessException($"Ahora le toca a: {paso.Rol}."); // 403

        pedido.Estado = paso.Siguiente;
        await repo.GuardarAsync();
        return (await repo.ObtenerDtoAsync(id))!;
    }

    // NUEVO: cancelar (solo si aún no empezó a prepararse)
    public async Task<PedidoDto> CancelarAsync(int id)
    {
        var pedido = await repo.ObtenerAsync(id)
            ?? throw new KeyNotFoundException($"No existe el pedido {id}.");          // 404

        if (pedido.Estado is not ("Pendiente" or "Confirmado"))
            throw new InvalidOperationException(
                $"El pedido {id} está {pedido.Estado} y ya no se puede cancelar.");   // 409

        pedido.Estado = "Cancelado";
        await repo.GuardarAsync();
        return (await repo.ObtenerDtoAsync(id))!;
    }
}