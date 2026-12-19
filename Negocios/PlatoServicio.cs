namespace RestApi.Negocio;

using RestApi.Datos;
using RestApi.Entidades;

// Ahora usa dos repositorios: los servicios pueden colaborar
public class PlatoServicio(IPlatoRepositorio repo, ICategoriaRepositorio categorias)
{
    public Task<List<Plato>> ObtenerTodosAsync() => repo.ObtenerTodosAsync();

    public async Task<Plato> ObtenerPorIdAsync(int id)
    {
        var plato = await repo.ObtenerPorIdAsync(id);
        if (plato is null)
            throw new KeyNotFoundException($"No existe el plato {id}.");                  // 404
        return plato;
    }

    public async Task<List<Plato>> ObtenerPorCategoriaAsync(int categoriaId)
    {
        if (await categorias.ObtenerPorIdAsync(categoriaId) is null)
            throw new KeyNotFoundException($"No existe la categoría {categoriaId}.");     // 404
        return await repo.ObtenerPorCategoriaAsync(categoriaId);
    }

    public async Task<int> AgregarAsync(Plato p)
    {
        var categoria = await ValidarAsync(p);
        p.Disponible = true;
        p.Categoria = categoria.Nombre;
        return await repo.AgregarAsync(p);
    }

    public async Task ActualizarAsync(Plato p)
    {
        var categoria = await ValidarAsync(p);
        p.Disponible = true;
        p.Categoria = categoria.Nombre;
        var filas = await repo.ActualizarAsync(p);
        if (filas == 0)
            throw new KeyNotFoundException($"No existe el plato {p.Id}.");                // 404
    }

    public async Task EliminarAsync(int id)
    {
        var eliminado = await repo.EliminarAsync(id);
        if (!eliminado)
            throw new KeyNotFoundException($"No existe el plato {id}.");
    }

    private async Task<Restaurante.Entidades.Categoria> ValidarAsync(Plato p)
    {
        p.Nombre = (p.Nombre ?? "").Trim();
        p.Descripcion = (p.Descripcion ?? "").Trim();
        p.ImagenUrl = string.IsNullOrWhiteSpace(p.ImagenUrl) ? null : p.ImagenUrl.Trim();
        if (p.ImagenUrl is not null)
        {
            var valida = p.ImagenUrl.StartsWith("https://") || p.ImagenUrl.StartsWith("http://")
                      || p.ImagenUrl.StartsWith("data:image/");
            if (!valida)
                throw new ArgumentException("La imagen debe ser un enlace http(s) o una imagen subida.");    // 400
            if (p.ImagenUrl.Length > 500_000)
                throw new ArgumentException("La imagen es demasiado grande.");                              // 400
        }

        if (string.IsNullOrWhiteSpace(p.Nombre))
            throw new ArgumentException("El nombre del plato es obligatorio.");          // 400
        if (p.Nombre.Length > 100)
            throw new ArgumentException("El nombre no puede superar los 100 caracteres.");
        if (p.Descripcion.Length > 300)
            throw new ArgumentException("La descripción no puede superar los 300 caracteres.");
        if (p.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor a 0.");

        var categoria = await categorias.ObtenerPorIdAsync(p.CategoriaId);
        if (categoria is null)
            throw new ArgumentException($"La categoría {p.CategoriaId} no existe.");      // 400

        return categoria;
    }
}
