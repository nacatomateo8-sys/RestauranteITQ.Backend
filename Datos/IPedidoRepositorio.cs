using RestApi.Entidades;
using Restaurante.Entidades;

namespace RestApi.Datos;

public interface IPedidoRepositorio
{
    Task<List<PedidoDto>> ActivosAsync();
    Task<PedidoDto?> ObtenerDtoAsync(int id);
    Task<Pedido?> ObtenerAsync(int id);
    Task<Mesa?> ObtenerMesaPorNumeroAsync(int numero);
    Task<bool> MesaDisponibleAsync(int numero);
    Task<List<Plato>> ObtenerPlatosAsync(List<int> ids);
    Task<int> AgregarAsync(Pedido p);
    Task GuardarAsync();
}
