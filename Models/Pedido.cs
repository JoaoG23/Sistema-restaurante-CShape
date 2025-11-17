using System.ComponentModel.DataAnnotations;
using Sistema_Restaurante;
namespace Sistema_Restaurante.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [MaxLength(200)]
        [Required(ErrorMessage = "O campo NomeSolicitante é obrigatório.")]
        public string  NomeSolicitante { get; set; }

        [MaxLength(4, ErrorMessage = "O campo Mesa deve ter no máximo 4 caracteres.")]
        [Required(ErrorMessage = "O campo Mesa é obrigatório.")]
        public string Mesa { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "O campo TipoPedido é obrigatório.")]
        [AllowedValues("Prato", "Bebida")]
        public string TipoPedido { get; set; }

        [MaxLength(30)]
        [Required(ErrorMessage = "O campo StatusPedido é obrigatório.")]
        public string StatusPedido { get; set; } = "Em preparo";

        [Required(ErrorMessage = "O campo quantidade é obrigatório.")]
        public int Quantidade { get; set; } = 1;
        // FK para Usuario
        public int IdUsuario { get; set; }

        public Usuario Usuario { get; set; }
    }
}