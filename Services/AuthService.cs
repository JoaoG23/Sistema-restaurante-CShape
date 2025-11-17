using Microsoft.EntityFrameworkCore;
using Sistema_Restaurante.Data;
using Sistema_Restaurante.Dtos;
using Sistema_Restaurante.Models;
using Sistema_Restaurante.Services.Interfaces;
using Sistema_Restaurante.Utils;

namespace Sistema_Restaurante.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly Criptografador _criptografador;
        private readonly ITokenService _tokenService;

        public AuthService(
            AppDbContext context, 
            Criptografador criptografador, 
            ITokenService tokenService)
        {
            _context = context;
            _criptografador = criptografador;
            _tokenService = tokenService;
        }

        public async Task<object> AutenticarUsuarioAsync(LoginRequestDto loginRequest)
        {
            var usuario = await ObterUsuarioPorLoginAsync(loginRequest.UsuarioLogin);
            
            if (usuario == null || !ValidarSenha(loginRequest.Senha, usuario.Senha))
            {
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");
            }

            var tokenJwt = _tokenService.GenerateToken(usuario.UsuarioLogin, usuario.TipoUsuario.Id.ToString());

            return new
            {
                tokenJwt,
                mensagem = "Login realizado com sucesso!",
                usuario = new
                {
                    usuario.Id,
                    usuario.NomeCompleto,
                    usuario.UsuarioLogin,
                    usuario.IdTipoUsuario,
                    tipoUsuario = new
                    {
                        usuario.TipoUsuario.Id,
                        usuario.TipoUsuario.Descricao
                    }
                }
            };
        }

        private async Task<Usuario> ObterUsuarioPorLoginAsync(string usuarioLogin)
        {
            return await _context.Usuarios
                .Include(u => u.TipoUsuario)
                .FirstOrDefaultAsync(u => u.UsuarioLogin == usuarioLogin);
        }

        private bool ValidarSenha(string senhaDigitada, string senhaCriptografada)
        {
            return _criptografador.VerificarSenha(senhaDigitada, senhaCriptografada);
        }
    }
}
