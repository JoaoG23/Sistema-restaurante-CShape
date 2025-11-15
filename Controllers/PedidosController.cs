using Microsoft.AspNetCore.Mvc;
using Sistema_Restaurante.Data;
using Sistema_Restaurante.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Sistema_Restaurante.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public PedidosController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> CriarPedido([FromBody] Pedido pedido)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuario = await _appDbContext.Usuarios.FindAsync(pedido.IdUsuario);
            if (usuario == null)
            {
                return BadRequest("Usuário associado não encontrado.");
            }

            _appDbContext.Pedidos.Add(pedido);
            await _appDbContext.SaveChangesAsync();

            var response = new
            {
                pedido.Id,
                pedido.Mesa,
                pedido.TipoPedido,
                pedido.StatusPedido,
                pedido.IdUsuario
            };

            return CreatedAtAction(nameof(ObterPedido), new { id = pedido.Id }, response);
        }

        [HttpGet]
        public async Task<IActionResult> ObterPedidos()
        {
            var pedidos = await _appDbContext.Pedidos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.TipoUsuario)
                .ToListAsync();
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPedido(int id)
        {
            var pedido = await _appDbContext.Pedidos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.TipoUsuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
            {
                return NotFound("Pedido não encontrado.");
            }

            return Ok(pedido);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarPedido(int id, [FromBody] Pedido pedidoAtualizado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var pedidoExistente = await _appDbContext.Pedidos.FindAsync(id);
            if (pedidoExistente == null)
            {
                return NotFound("Pedido não encontrado.");
            }

            _appDbContext.Entry(pedidoExistente).CurrentValues.SetValues(pedidoAtualizado);
            await _appDbContext.SaveChangesAsync();

            return StatusCode(201, pedidoExistente);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarPedido(int id)
        {
            var pedidoExistente = await _appDbContext.Pedidos.FindAsync(id);
            if (pedidoExistente == null)
            {
                return NotFound("Pedido não encontrado.");
            }

            _appDbContext.Pedidos.Remove(pedidoExistente);
            await _appDbContext.SaveChangesAsync();

            return Ok("Pedido deletado com sucesso.");
        }
    }
}
