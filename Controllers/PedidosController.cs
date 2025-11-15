using Microsoft.AspNetCore.Mvc;
using Sistema_Restaurante.Data;
using Sistema_Restaurante.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Sistema_Restaurante.Enums;
using Sistema_Restaurante.Dtos;
using Sistema_Restaurante.Validation;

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

        // COZINHEIRO: ver apenas pedidos do tipo "Prato"
        [HttpGet("cozinheiro")]
        [Authorize(Roles = "Cozinheiro")]
        public async Task<IActionResult> ObterPedidosParaCozinheiro()
        {
            var pedidos = await _appDbContext.Pedidos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.TipoUsuario)
                .Where(p => p.TipoPedido.Equals("Prato", System.StringComparison.OrdinalIgnoreCase))
                .ToListAsync();

            return Ok(pedidos);
        }

        // COZINHEIRO: atualizar status apenas para pedidos do tipo "Prato"
        [HttpPut("cozinheiro/{id}/status")]
        [Authorize(Roles = "Cozinheiro")]
        public async Task<IActionResult> AtualizarStatusPorCozinheiro(int id, [FromBody] UpdatePedidoStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var pedido = await _appDbContext.Pedidos.FindAsync(id);
            if (pedido == null)
                return NotFound("Pedido não encontrado.");

            if (!pedido.TipoPedido.Equals("Prato", System.StringComparison.OrdinalIgnoreCase))
                return Forbid("Cozinheiro só pode atualizar pedidos do tipo 'Prato'.");

            pedido.StatusPedido = dto.StatusPedido;
            await _appDbContext.SaveChangesAsync();

            return Ok(new { pedido.Id, pedido.StatusPedido });
        }

        // BARMAN: ver apenas os próprios pedidos do tipo "Bebida"
        [HttpGet("barman")]
        [Authorize(Roles = "Barman")]
        public async Task<IActionResult> ObterPedidosParaBarman()
        {
            var username = User?.Identity?.Name;
            if (string.IsNullOrEmpty(username)) return Forbid();

            var usuario = await _appDbContext.Usuarios.FirstOrDefaultAsync(u => u.UsuarioLogin == username);
            if (usuario == null) return Forbid();

            var pedidos = await _appDbContext.Pedidos
                .Include(p => p.Usuario)
                .Where(p => p.TipoPedido.Equals("Bebida", System.StringComparison.OrdinalIgnoreCase)
                            && p.IdUsuario == usuario.Id)
                .ToListAsync();

            return Ok(pedidos);
        }

        // BARMAN: atualizar status apenas dos próprios pedidos do tipo "Bebida"
        [HttpPut("barman/{id}/status")]
        [Authorize(Roles = "Barman")]
        public async Task<IActionResult> AtualizarStatusPorBarman(int id, [FromBody] UpdatePedidoStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var username = User?.Identity?.Name;
            if (string.IsNullOrEmpty(username)) return Forbid();

            var usuario = await _appDbContext.Usuarios.FirstOrDefaultAsync(u => u.UsuarioLogin == username);
            if (usuario == null) return Forbid();

            var pedido = await _appDbContext.Pedidos.FindAsync(id);
            if (pedido == null)
                return NotFound("Pedido não encontrado.");

            if (!pedido.TipoPedido.Equals("Bebida", System.StringComparison.OrdinalIgnoreCase))
                return Forbid("Barman só pode atualizar pedidos do tipo 'Bebida'.");

            if (pedido.IdUsuario != usuario.Id)
                return Forbid("Barman só pode atualizar seus próprios pedidos.");

            pedido.StatusPedido = dto.StatusPedido;
            await _appDbContext.SaveChangesAsync();

            return Ok(new { pedido.Id, pedido.StatusPedido });
        }

    }
}
