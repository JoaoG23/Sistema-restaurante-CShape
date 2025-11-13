using System.ComponentModel.DataAnnotations;
namespace Sistema_Restaurante.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [MaxLength(4, ErrorMessage = "O campo Mesa deve ter no máximo 4 caracteres.")]
        [Required(ErrorMessage = "O campo Mesa é obrigatório.")]
        public string Mesa { get; set; }

        [MaxLength(50)]
        public string TipoPedido { get; set; }

        public int StatusPedido { get; set; } = 0;

        public int IdUsuario { get; set; }
    }
}