
namespace Sistema_Restaurante.Models
{
    public class TipoUsuario
    {
        public int Id { get; set; }
        public string Descricao { get; set; }

        // FK para Usuario (um TipoUsuario pertence a um Usuario nesta modelagem 1:N)
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}