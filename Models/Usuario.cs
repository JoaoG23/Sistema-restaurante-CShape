
namespace Sistema_Restaurante.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; }
        public string UsuarioLogin { get; set; }
        public string Senha { get; set; }
        public int IdPerfilUsuario { get; set; }
    }
}