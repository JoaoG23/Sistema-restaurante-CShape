using System.ComponentModel.DataAnnotations;

namespace Sistema_Restaurante.Dtos
{
    public class UpdatePedidoStatusDto
    {
        [Required(ErrorMessage = "O campo StatusPedido é obrigatório.")]
        [AllowedValues("Em preparo", "Pronto", "Entregue")]
        public string StatusPedido { get; set; }
    }
}
