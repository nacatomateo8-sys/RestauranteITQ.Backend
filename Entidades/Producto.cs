//Esta es la clase de productos de la tienda

//namespace es el nombre del archivo y su carpeta en donde esta ubicado
namespace RestApi.Entidades
{
    public class Producto
    {
        //establecemos de cierta forma los constructores para obtener y enviar datos en los distintos campos que establecemos
        public int Id { get; set; }// id del producto
        public string Nombre { get; set; } = ""; //nombre del producto
        public decimal Precio { get; set; }//precio del producto
        public int Stock { get; set; }//stock del producto
    }
}
