//este archivo es el repositorio para el envio de datos hacia el programa principal o controlador

//importamos la carpeta de entidades para poder obtener la clase de producto
using RestApi.Entidades;

namespace RestApi.Datos;

public class ProductoRepositorio
{
    //esta funcion permite guardar los datos quemados en una lista que solo sera de lectura
    private static readonly List<Producto> _datos = new()
        {
            //aqui guardamos los productos o datos quemados en la lista
            new Producto{Id = 1, Nombre = "Mouse", Precio = 12.50m, Stock = 20},
            new Producto{Id = 2, Nombre = "Teclado", Precio = 25.00m, Stock = 0},
            new Producto{Id = 3, Nombre = "Pantalla", Precio = 180.00m, Stock = 5}
        };

    //Creamos un constructor que nos permita obtener la lista completa
    public List<Producto> ObtenerTodos() => _datos;


    // Dentro de ProductoRepositorio, debajo de ObtenerTodos
    //busca desde el primero hasta el ultimo por su id si no existe devuelve un null para ello usamos el simbolo '?'
    public Producto? ObtenerPorId(int id) =>
        _datos.FirstOrDefault(p => p.Id == id);
}

