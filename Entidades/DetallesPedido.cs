using System;
using System.Collections.Generic;
using RestApi.Entidades;
namespace Restaurante.Entidades;

public class DetallePedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int PlatoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public Pedido? Pedido { get; set; }
    public Plato? Plato { get; set; }
}