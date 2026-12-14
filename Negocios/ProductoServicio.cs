//este archivo contiene la logica para poder listar los datos de la lista solo para su lectura mas no modificarlos

//importaos la carpeta de datos y entidades
using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocios;

public class ProductoServicio
{
    private readonly ProductoRepositorio _repo;

    //.NET entrega el repositorio por el constructor
    public ProductoServicio(ProductoRepositorio repo)
    {
        _repo = repo;
    }

    //Regla al cliente solo se le muestra productos con stock
    public List<Producto> ListarDisponibles() =>
        _repo.ObtenerTodos().Where(p => p.Stock > 0).ToList();

    // Regla: el id debe ser mayor que cero
    public Producto? Buscar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El id debe ser mayor que cero");
        return _repo.ObtenerPorId(id);
    }
}