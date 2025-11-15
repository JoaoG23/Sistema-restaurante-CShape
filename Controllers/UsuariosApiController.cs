using Microsoft.AspNetCore.Mvc;
using Sistema_Restaurante.Data;
using Sistema_Restaurante.Models;
using Microsoft.EntityFrameworkCore;
using Sistema_Restaurante.Utils;
using Microsoft.AspNetCore.Authorization;

namespace Sistema_Restaurante.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class UsuariosApiController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly Criptografador _criptografador;

        public UsuariosApiController(AppDbContext appDbContext, Criptografador criptografador)
        {
            _appDbContext = appDbContext;
            _criptografador = criptografador;
        }
        [HttpPost]
        public async Task<IActionResult> CriarUsuario([FromBody] Usuario usuario)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // Verificar se o usuário ja existe no banco de dados
            var usuarioExistente = await _appDbContext.Usuarios
                .FirstOrDefaultAsync(u => u.UsuarioLogin == usuario.UsuarioLogin);
                
            var existeUsuarioNoBanco = usuarioExistente != null;
            if (existeUsuarioNoBanco)
            {
                return BadRequest("Usuário ja cadastrado.");
            }

            /// Criptografa a senha antes de salvar no banco de dados
            usuario.Senha = _criptografador.GerarHashSenha(usuario.Senha);

            _appDbContext.Usuarios.Add(usuario);
            await _appDbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(ObterUsuario), new { id = usuario.Id }, usuario);
        }


        [HttpGet]
        public async Task<IActionResult> ObterUsuarios()
        {
            var usuarios = await _appDbContext.Usuarios
                .Include(u => u.TipoUsuario)
                .ToListAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterUsuario(int id)
        {
            var usuario = await _appDbContext.Usuarios
                .Include(u => u.TipoUsuario)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null)
            {
                return NotFound("Usuario não encontrado.");
            }
            return Ok(usuario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarUsuario(int id, [FromBody] Usuario UsuarioAtualizado)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var usuarioExistente = await _appDbContext.Usuarios.FindAsync(id);
            var usuarioNaoEncontrado = usuarioExistente == null;
            if (usuarioNaoEncontrado)
            {
                return NotFound("Usuario não encontrado.");
            }


            _appDbContext.Entry(usuarioExistente).CurrentValues.SetValues(UsuarioAtualizado);
            await _appDbContext.SaveChangesAsync();

            return StatusCode(201, usuarioExistente);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarUsuario(int id)
        {
            var usuarioExistente = await _appDbContext.Usuarios.FindAsync(id);
            var usuarioNaoEncontrado = usuarioExistente == null;
            if (usuarioNaoEncontrado)
            {
                return NotFound("Usuario não encontrado.");
            }

            _appDbContext.Usuarios.Remove(usuarioExistente);
            await _appDbContext.SaveChangesAsync();

            return Ok("Usuario deletado com sucesso.");
        }
    }
}