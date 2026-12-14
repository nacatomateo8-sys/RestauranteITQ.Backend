using Microsoft.EntityFrameworkCore;
using Restaurante.Entidades;

namespace RestApi.Datos;

public class CategoriaRepositorio(RestauranteContext db) : ICategoriaRepositorio
{
    public Task<List<Categoria>> ObtenerTodasAsync() =>
        db.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync();

    public Task<Categoria?> ObtenerPorIdAsync(int id) =>
        db.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> ExisteNombreAsync(string nombre, int idExcluir = 0)
    {
        var minuscula = nombre.ToLower();
        return db.Categorias.AnyAsync(c => c.Nombre.ToLower() == minuscula && c.Id != idExcluir);
    }

    public async Task<int> AgregarAsync(Categoria c)
    {
        var nueva = new Categoria { Nombre = c.Nombre };
        db.Categorias.Add(nueva);
        await db.SaveChangesAsync();
        return nueva.Id;
    }

    public Task<int> ActualizarAsync(Categoria c) =>
        db.Categorias.Where(x => x.Id == c.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Nombre, c.Nombre));

    public Task<int> EliminarAsync(int id) =>
        db.Categorias.Where(x => x.Id == id).ExecuteDeleteAsync();

    public Task<int> ContarPlatosAsync(int id) =>
        db.Platos.IgnoreQueryFilters().CountAsync(p => p.CategoriaId == id);
}