using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;
using Restaurante.Entidades;

namespace RestApi.Datos;

public class PedidoRepositorio(RestauranteContext db) : IPedidoRepositorio
{
    public Task<List<PedidoDto>> ActivosAsync() =>
        ListarAsync(p => p.Estado != "Entregado" && p.Estado != "Cancelado");

    public async Task<PedidoDto?> ObtenerDtoAsync(int id) =>
        (await ListarAsync(p => p.Id == id)).FirstOrDefault();

    public Task<Pedido?> ObtenerAsync(int id) =>
        db.Pedidos.FirstOrDefaultAsync(p => p.Id == id);

    public Task<Mesa?> ObtenerMesaPorNumeroAsync(int numero) =>
        db.Mesas.AsNoTracking().FirstOrDefaultAsync(m => m.Numero == numero);

    public Task<bool> MesaDisponibleAsync(int numero) =>
        db.Mesas.AsNoTracking().AnyAsync(m =>
            m.Numero == numero &&
            m.Estado == "Libre" &&
            !db.Pedidos.Any(p =>
                p.MesaId == m.Id &&
                p.Estado != "Entregado" &&
                p.Estado != "Cancelado"));

    // El filtro global de Plato ya deja solo los Disponible = 1
    public Task<List<Plato>> ObtenerPlatosAsync(List<int> ids) =>
        db.Platos.AsNoTracking().Where(p => ids.Contains(p.Id)).ToListAsync();

    public async Task<int> AgregarAsync(Pedido p)
    {
        db.Pedidos.Add(p);
        await db.SaveChangesAsync();
        return p.Id;
    }

    public Task GuardarAsync() => db.SaveChangesAsync();

    // Pedidos no tiene columna Total: se calcula con los detalles
    private async Task<List<PedidoDto>> ListarAsync(Expression<Func<Pedido, bool>> filtro)
    {
        var pedidos = await db.Pedidos.AsNoTracking()
            .Where(filtro)
            .OrderBy(p => p.Fecha)
            .Select(p => new
            {
                p.Id,
                Mesa = p.Mesa!.Numero,
                p.Estado,
                Detalles = p.Detalles
                    .Select(d => new { d.PlatoId, d.Cantidad, d.PrecioUnitario })
                    .ToList()
            })
            .ToListAsync();

        // Nombres de platos (IgnoreQueryFilters: un plato agotado igual se pidió)
        var ids = pedidos.SelectMany(p => p.Detalles.Select(d => d.PlatoId))
                         .Distinct().ToList();
        var nombres = await db.Platos.IgnoreQueryFilters().AsNoTracking()
            .Where(pl => ids.Contains(pl.Id))
            .ToDictionaryAsync(pl => pl.Id, pl => pl.Nombre);

        return pedidos.Select(p => new PedidoDto(
            p.Id, p.Mesa, p.Estado,
            p.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario),
            p.Detalles.Select(d => new DetalleDto(
                nombres.GetValueOrDefault(d.PlatoId, "(plato eliminado)"),
                d.Cantidad, d.PrecioUnitario)).ToList()
        )).ToList();
    }
}