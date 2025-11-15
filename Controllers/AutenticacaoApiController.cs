
using Microsoft.AspNetCore.Mvc;
using Sistema_Restaurante.Data;
using Microsoft.EntityFrameworkCore;
using Sistema_Restaurante.Utils;
using Sistema_Restaurante.Dtos;

namespace Sistema_Restaurante.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutenticacaoApiController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly Criptografador _criptografador;
        private readonly ITokenService _tokenService;

        public AutenticacaoApiController(AppDbContext appDbContext, Criptografador criptografador, ITokenService tokenService)
        {
            _appDbContext = appDbContext;
            _criptografador = criptografador;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar se o usuário existe no sistema
            var usuario = await _appDbContext.Usuarios
                .Include(u => u.TipoUsuario)
                .FirstOrDefaultAsync(u => u.UsuarioLogin == loginRequest.UsuarioLogin);


            if (usuario == null)
            {
                return Unauthorized(new { mensagem = "Usuário ou senha inválidos." });
            }

            // Validar se a senha está correta
            if (!_criptografador.VerificarSenha(loginRequest.Senha, usuario.Senha))
            {
                return Unauthorized(new { mensagem = "Usuário ou senha inválidos." });
            }

            var tokenJwt = _tokenService.GenerateToken(usuario.UsuarioLogin, usuario.TipoUsuario.Id.ToString());

            // Retornar dados do usuário autenticado (sem a senha)
            var response = new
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

            return Ok(response);
        }

    }
}