using Microsoft.EntityFrameworkCore;
using Sistema_Restaurante.Data;
using Sistema_Restaurante.Models;
using Sistema_Restaurante.Services.Interfaces;
using Sistema_Restaurante.Utils;

namespace Sistema_Restaurante.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDbContext _context;
        private readonly Criptografador _criptografador;

        public UsuarioService(AppDbContext context, Criptografador criptografador)
        {
            _context = context;
            _criptografador = criptografador;
        }

        public async Task<Usuario> CriarUsuarioAsync(Usuario usuario)
        {
            if (await VerificarUsuarioExistenteAsync(usuario.UsuarioLogin))
            {
                throw new InvalidOperationException("Usuário já cadastrado.");
            }

            usuario.Senha = _criptografador.GerarHashSenha(usuario.Senha);
            
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            
            return usuario;
        }

        public async Task<IEnumerable<Usuario>> ObterUsuariosAsync()
        {
            return await _context.Usuarios
                .Include(u => u.TipoUsuario)
                .ToListAsync();
        }

        public async Task<Usuario> ObterUsuarioPorIdAsync(int id)
        {
            return await _context.Usuarios
                .Include(u => u.TipoUsuario)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario> AtualizarUsuarioAsync(int id, Usuario usuarioAtualizado)
        {
            var usuarioExistente = await _context.Usuarios.FindAsync(id);
            if (usuarioExistente == null)
            {
                throw new KeyNotFoundException("Usuário não encontrado.");
            }

            // Atualiza apenas os campos permitidos
            usuarioExistente.NomeCompleto = usuarioAtualizado.NomeCompleto;
            usuarioExistente.UsuarioLogin = usuarioAtualizado.UsuarioLogin;
            
            // Atualiza a senha apenas se fornecida
            if (!string.IsNullOrEmpty(usuarioAtualizado.Senha))
            {
                usuarioExistente.Senha = _criptografador.GerarHashSenha(usuarioAtualizado.Senha);
            }
            
            usuarioExistente.IdTipoUsuario = usuarioAtualizado.IdTipoUsuario;

            await _context.SaveChangesAsync();
            return usuarioExistente;
        }

        public async Task<bool> DeletarUsuarioAsync(int id)
        {
            var usuarioExistente = await _context.Usuarios.FindAsync(id);
            if (usuarioExistente == null)
            {
                return false;
            }

            _context.Usuarios.Remove(usuarioExistente);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VerificarUsuarioExistenteAsync(string usuarioLogin)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.UsuarioLogin == usuarioLogin);
        }
    }
}
