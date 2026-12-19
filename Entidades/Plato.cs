using Restaurante.Entidades;
using System.Text.Json.Serialization;

namespace RestApi.Entidades

{
    public class Plato
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public int CategoriaId { get; set; }
        public string? Descripcion { get; set; } = "";

        public bool Disponible { get; set; }
        public string Categoria { get; set; } = "";

        public string? ImagenUrl { get; set; }   // enlace http(s) o imagen subida (data:image/...)



        [JsonIgnore]
        public List<DetallePedido> Detalles { get; set; } = [];
    }
}
