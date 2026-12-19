using Restaurante.Entidades;
using Microsoft.EntityFrameworkCore;
using RestApi.Datos;
namespace Restaurante.Datos
{
    public class MesaRepositorio(RestauranteContext db) : IMesaRepositorio
    {
        public Task<List<Mesa>> ObtenerTodasAsync() =>
            db.Mesas.AsNoTracking()
              .OrderBy(m => m.Numero).ToListAsync();

        public Task<List<MesaDisponibilidadDto>> ObtenerDisponibilidadAsync() =>
            db.Mesas.AsNoTracking()
              .OrderBy(m => m.Numero)
              .Select(m => new MesaDisponibilidadDto(
                  m.Id,
                  m.Numero,
                  m.Estado == "Libre" &&
                  !db.Pedidos.Any(p =>
                      p.MesaId == m.Id &&
                      p.Estado != "Entregado" &&
                      p.Estado != "Cancelado")))
              .ToListAsync();

        public Task<bool> MesaDisponibleAsync(int numero) =>
            db.Mesas.AsNoTracking().AnyAsync(m =>
                m.Numero == numero &&
                m.Estado == "Libre" &&
                !db.Pedidos.Any(p =>
                    p.MesaId == m.Id &&
                    p.Estado != "Entregado" &&
                    p.Estado != "Cancelado"));

        public Task<Mesa?> ObtenerPorIdAsync(int id) =>
            db.Mesas.FindAsync(id).AsTask();

        public Task<bool> ExisteNumeroAsync(int numero,
                                             int idExcluir) =>
            db.Mesas.AnyAsync(m => m.Numero == numero
                                && m.Id != idExcluir);

        public async Task<int> AgregarAsync(Mesa m)
        {
            m.Id = 0;
            db.Mesas.Add(m);
            await db.SaveChangesAsync();
            return m.Id;           // EF Core ya lo llenó
        }
        // ...continúa →
        public async Task<bool> ActualizarAsync(Mesa m)
        {
            var actual = await db.Mesas.FindAsync(m.Id);
            if (actual is null) return false;
            actual.Numero = m.Numero;
            actual.Capacidad = m.Capacidad;
            if (!string.IsNullOrWhiteSpace(m.CodigoQR))
                actual.CodigoQR = m.CodigoQR;
            else
                m.CodigoQR = actual.CodigoQR;
            if (!string.IsNullOrWhiteSpace(m.Estado))
                actual.Estado = m.Estado;
            else
                m.Estado = actual.Estado;
            await db.SaveChangesAsync();  // solo lo que cambió
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var mesa = await db.Mesas.FindAsync(id);
            if (mesa is null) return false;
            db.Mesas.Remove(mesa);
            await db.SaveChangesAsync();
            return true;
        }

        public Task<bool> TienePedidosAsync(int id) =>
            db.Pedidos.AnyAsync(p => p.MesaId == id);
    }
}

// AsNoTracking: solo para mostrar, más rápido
// AnyAsync: se traduce a EXISTS
// IMesaRepositorio declara estos 6 métodos
