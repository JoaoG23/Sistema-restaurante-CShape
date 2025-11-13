using System.ComponentModel.DataAnnotations;
namespace Sistema_Restaurante.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [MaxLength(4)]
        public string Mesa { get; set; }

        [MaxLength(50)]
        public string TipoPedido { get; set; }

        public int StatusPedido { get; set; } = 0;

        public int IdUsuario { get; set; }
    }
}