using RestApi.Entidades;

namespace RestApi.Datos;

public interface IPlatoRepositorio
{
    Task<List<Plato>> ObtenerTodosAsync();
    Task<Plato?> ObtenerPorIdAsync(int id);
    Task<List<Plato>> ObtenerPorCategoriaAsync(int categoriaId);
    Task<int> AgregarAsync(Plato p);
    Task<int> ActualizarAsync(Plato p);
    Task<bool> EliminarAsync(int id);
}
