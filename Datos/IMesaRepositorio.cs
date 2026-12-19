using Restaurante.Entidades;
using Microsoft.EntityFrameworkCore;
namespace Restaurante.Datos
{
    public interface IMesaRepositorio
    {
        Task<List<Mesa>> ObtenerTodasAsync();
        Task<List<MesaDisponibilidadDto>> ObtenerDisponibilidadAsync();
        Task<bool> MesaDisponibleAsync(int numero);
        Task<Mesa?> ObtenerPorIdAsync(int id);
        Task<bool> ExisteNumeroAsync(int numero, int idExcluir);
        Task<int> AgregarAsync(Mesa m);
        Task<bool> ActualizarAsync(Mesa m);
        Task<bool> EliminarAsync(int id);
        Task<bool> TienePedidosAsync(int id);
    }
}