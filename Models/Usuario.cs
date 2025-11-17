using System.ComponentModel.DataAnnotations;

namespace Sistema_Restaurante.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        
        [MaxLength(100)] 
        [Required(ErrorMessage = "Nome de usuário é obrigatório.")]
        public string NomeCompleto { get; set; }

        [MaxLength(255)]
        [Required(ErrorMessage = "Usuário é obrigatório.")]
        public string UsuarioLogin { get; set; }

        [MaxLength(255)]
        [Required(ErrorMessage = "Senha é obrigatório.")]
        public string Senha { get; set; }

        // FK para TipoUsuario
        public int IdTipoUsuario { get; set; }
        public TipoUsuario TipoUsuario { get; set; }

        // Propriedade de navegação - Um usuário pode ter vários pedidos
        public ICollection<Pedido> Pedidos { get; set; }
    }
}