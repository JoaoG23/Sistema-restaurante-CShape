using System.ComponentModel.DataAnnotations;

namespace Sistema_Restaurante.Models

{
    public class Usuario
    {
        public int Id { get; set; }
        [MaxLength(100)] 
        public string NomeCompleto { get; set; }

        [MaxLength(255)]
        public string UsuarioLogin { get; set; }

        [MaxLength(255)] 
        public string Senha { get; set; }

        // FK para TipoUsuario: um usuário possui um único perfil
        public int IdTipoUsuario { get; set; }
        public TipoUsuario TipoUsuario { get; set; }
    }
}