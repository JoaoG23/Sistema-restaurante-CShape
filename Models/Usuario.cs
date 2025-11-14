using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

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
        [JsonIgnore]
        public string Senha { get; set; }

        // FK para TipoUsuario: um usuário possui um único perfil
        public int IdTipoUsuario { get; set; }
        public TipoUsuario TipoUsuario { get; set; }
    }
}