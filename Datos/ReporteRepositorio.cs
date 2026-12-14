// Datos/ReporteRepositorio.cs
using Microsoft.EntityFrameworkCore;
using Restaurante.Entidades;

namespace RestApi.Datos;

public class ReporteRepositorio(RestauranteContext db) : IReporteRepositorio
{
    // Un pedido cancelado no cuenta como venta
    private const string Cancelado = "Cancelado";

    public async Task<ReporteDiaDto> ObtenerDiaAsync(DateOnly fecha)
    {
        // Rango [desde, hasta): usa índices y no depende de la hora
        var desde = fecha.ToDateTime(TimeOnly.MinValue);
        var hasta = desde.AddDays(1);

        var delDia = db.Pedidos.AsNoTracking()
            .Where(p => p.Fecha >= desde && p.Fecha < hasta);

        // 1. Pedidos por estado → GROUP BY Estado
        var porEstado = await delDia
            .GroupBy(p => p.Estado)
            .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
            .OrderByDescending(x => x.Cantidad)
            .ThenBy(x => x.Estado)
            .ToListAsync();

        // 2. Ventas: solo pedidos no cancelados
        var validos = delDia.Where(p => p.Estado != Cancelado);

        var totalPedidos = await validos.CountAsync();

        var totalVendido = await validos
            .SelectMany(p => p.Detalles)
            .SumAsync(d => (decimal?)(d.Cantidad * d.PrecioUnitario)) ?? 0m;

        // 3. Ticket promedio (evita dividir entre cero)
        var ticket = totalPedidos == 0
            ? 0m
            : Math.Round(totalVendido / totalPedidos, 2);

        // 4. Top 5 platos → JOIN + GROUP BY plato
        //    IgnoreQueryFilters: Plato tiene filtro Disponible; un plato
        //    que hoy está agotado igual se vendió y debe aparecer.
        var top5 = await (
            from d in validos.SelectMany(p => p.Detalles)
            join pl in db.Platos.IgnoreQueryFilters().AsNoTracking()
                on d.PlatoId equals pl.Id
            group d by new { pl.Id, pl.Nombre } into g
            select new
            {
                g.Key.Id,
                g.Key.Nombre,
                Cantidad = g.Sum(x => x.Cantidad),
                Total = g.Sum(x => x.Cantidad * x.PrecioUnitario)
            })
            .OrderByDescending(x => x.Cantidad)
            .ThenBy(x => x.Nombre)
            .Take(5)
            .ToListAsync();

        return new ReporteDiaDto(
            fecha,
            totalPedidos,
            totalVendido,
            ticket,
            porEstado.Select(e => new EstadoConteoDto(e.Estado, e.Cantidad)).ToList(),
            top5.Select(t => new PlatoVendidoDto(t.Id, t.Nombre, t.Cantidad, t.Total)).ToList());
    }
}