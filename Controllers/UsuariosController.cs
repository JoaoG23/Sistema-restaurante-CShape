using Microsoft.AspNetCore.Mvc;
using Sistema_Restaurante.Data;
using Sistema_Restaurante.Models;

namespace Sistema_Restaurante.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosApiController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public UsuariosApiController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [HttpPost]
        public async Task<IActionResult> CriarUsuario(Usuario usuario)
        {
            _appDbContext.Usuarios.Add(usuario);
            await _appDbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(CriarUsuario), new { id = usuario.Id }, usuario);
        }
    }
}