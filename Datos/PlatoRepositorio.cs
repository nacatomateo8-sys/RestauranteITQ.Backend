using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;

namespace RestApi.Datos;

public class PlatoRepositorio(RestauranteContext db) : IPlatoRepositorio
{
    // Plato + nombre de su categoría (el JOIN)
    private async Task<List<Plato>> LeerAsync(IQueryable<Plato> platos)
    {
        var filas = await (
            from p in platos
            join c in db.Categorias.AsNoTracking() on p.CategoriaId equals c.Id
            orderby p.Nombre
            select new
            {
                p.Id,
                p.Nombre,
                p.Descripcion,
                p.Precio,
                p.CategoriaId,
                p.ImagenUrl,
                Categoria = c.Nombre
            }).ToListAsync();

        return filas.Select(f => new Plato
        {
            Id = f.Id,
            Nombre = f.Nombre,
            Descripcion = f.Descripcion ?? "",
            Precio = f.Precio,
            CategoriaId = f.CategoriaId,
            ImagenUrl = f.ImagenUrl,
            Categoria = f.Categoria,
            Disponible = true
        }).ToList();
    }

    public Task<List<Plato>> ObtenerTodosAsync() =>
        LeerAsync(db.Platos.AsNoTracking());

    public async Task<Plato?> ObtenerPorIdAsync(int id) =>
        (await LeerAsync(db.Platos.AsNoTracking().Where(p => p.Id == id)))
            .FirstOrDefault();

    public Task<List<Plato>> ObtenerPorCategoriaAsync(int categoriaId) =>
        LeerAsync(db.Platos.AsNoTracking().Where(p => p.CategoriaId == categoriaId));

    public async Task<int> AgregarAsync(Plato p)
    {
        var nuevo = new Plato
        {
            Nombre = p.Nombre,
            Descripcion = string.IsNullOrEmpty(p.Descripcion) ? null : p.Descripcion,
            Precio = p.Precio,
            CategoriaId = p.CategoriaId,
            ImagenUrl = p.ImagenUrl,
            Disponible = true
        };
        db.Platos.Add(nuevo);
        await db.SaveChangesAsync();
        return nuevo.Id;
    }

    public Task<int> ActualizarAsync(Plato p)
    {
        var descripcion = string.IsNullOrEmpty(p.Descripcion) ? null : p.Descripcion;
        return db.Platos.Where(x => x.Id == p.Id)   // el filtro global agrega Disponible = true
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Nombre, p.Nombre)
                .SetProperty(x => x.Descripcion, descripcion)
                .SetProperty(x => x.Precio, p.Precio)
                .SetProperty(x => x.CategoriaId, p.CategoriaId)
                .SetProperty(x => x.ImagenUrl, p.ImagenUrl));
    }

    // Borrado lógico
    public async Task<bool> EliminarAsync(int id) =>
        await db.Platos.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Disponible, false)) > 0;
}
