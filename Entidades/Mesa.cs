using System.Text.Json.Serialization;

namespace Restaurante.Entidades
{
    public class Mesa
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public string CodigoQR { get; set; } = "";
        public string Estado { get; set; } = "Libre";

        [JsonIgnore]
        public List<Pedido> Pedidos { get; set; } = [];
    }
}
