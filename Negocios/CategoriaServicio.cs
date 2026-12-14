namespace RestApi.Negocio;

using RestApi.Datos;
using Restaurante.Entidades;

public class CategoriaServicio(ICategoriaRepositorio repo)
{
    public Task<List<Categoria>> ObtenerTodasAsync() => repo.ObtenerTodasAsync();

    public async Task<Categoria> ObtenerPorIdAsync(int id)
    {
        var categoria = await repo.ObtenerPorIdAsync(id);
        if (categoria is null)
            throw new KeyNotFoundException($"No existe la categoría {id}.");   // 404
        return categoria;
    }

    public async Task<int> AgregarAsync(Categoria c)
    {
        await ValidarAsync(c);
        return await repo.AgregarAsync(c);
    }

    public async Task ActualizarAsync(Categoria c)
    {
        await ValidarAsync(c);
        var filas = await repo.ActualizarAsync(c);
        if (filas == 0)
            throw new KeyNotFoundException($"No existe la categoría {c.Id}.");   // 404
    }

    public async Task EliminarAsync(int id)
    {
        // Regla de negocio: no se borra una categoría que tiene platos
        var platos = await repo.ContarPlatosAsync(id);
        if (platos > 0)
            throw new InvalidOperationException(
                $"La categoría {id} tiene {platos} platos. Muévelos o elimínalos primero.");   // 409

        var filas = await repo.EliminarAsync(id);
        if (filas == 0)
            throw new KeyNotFoundException($"No existe la categoría {id}.");   // 404
    }

    private async Task ValidarAsync(Categoria c)
    {
        c.Nombre = (c.Nombre ?? "").Trim();
        if (string.IsNullOrWhiteSpace(c.Nombre))
            throw new ArgumentException("El nombre de la categoría es obligatorio.");   // 400
        if (c.Nombre.Length > 100)
            throw new ArgumentException("El nombre no puede superar los 100 caracteres.");
        if (await repo.ExisteNombreAsync(c.Nombre, c.Id))
            throw new InvalidOperationException($"Ya existe la categoría '{c.Nombre}'.");   // 409
    }
}
