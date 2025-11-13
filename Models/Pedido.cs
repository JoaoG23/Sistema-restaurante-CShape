
namespace Sistema_Restaurante.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Mesa { get; set; }
        public string TipoPedido { get; set; }

        public int StatusPedido { get; set; } = 0;

        public int IdUsuario { get; set; }
    }
}