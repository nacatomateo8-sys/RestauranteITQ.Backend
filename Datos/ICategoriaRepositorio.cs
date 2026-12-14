using Restaurante.Entidades;

namespace RestApi.Datos;

public interface ICategoriaRepositorio
{
    Task<List<Categoria>> ObtenerTodasAsync();
    Task<Categoria?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteNombreAsync(string nombre, int idExcluir = 0);
    Task<int> AgregarAsync(Categoria c);
    Task<int> ActualizarAsync(Categoria c);
    Task<int> EliminarAsync(int id);
    Task<int> ContarPlatosAsync(int id);
}
