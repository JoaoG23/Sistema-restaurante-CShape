using System.ComponentModel.DataAnnotations;
using Sistema_Restaurante.Validation;

namespace Sistema_Restaurante.Dtos
{
    public class UpdatePedidoStatusDto
    {
        [Required(ErrorMessage = "O campo StatusPedido é obrigatório.")]
        [AllowedValues("Em preparo", "Pronto", "Entregue")]
        public string StatusPedido { get; set; }
    }
}
