using Sistema_Restaurante.Models;

namespace Sistema_Restaurante.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<Usuario> CriarUsuarioAsync(Usuario usuario);
        Task<IEnumerable<Usuario>> ObterUsuariosAsync();
        Task<Usuario> ObterUsuarioPorIdAsync(int id);
        Task<Usuario> AtualizarUsuarioAsync(int id, Usuario usuarioAtualizado);
        Task<bool> DeletarUsuarioAsync(int id);
        Task<bool> VerificarUsuarioExistenteAsync(string usuarioLogin);
    }
}
