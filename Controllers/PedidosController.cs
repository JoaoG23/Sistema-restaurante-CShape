using Microsoft.AspNetCore.Mvc;
using Sistema_Restaurante.Data;
using Sistema_Restaurante.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Sistema_Restaurante.Dtos;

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

            var usuario = await _appDbContext.Usuarios
                .Include(u => u.TipoUsuario)
                .FirstOrDefaultAsync(u => u.Id == pedido.IdUsuario);

            if (usuario == null)
            {
                return BadRequest("Usuário associado não encontrado.");
            }

            // Validação: Apenas Barman pode criar pedidos do tipo "Bebida"
            bool isPedidoBebida = pedido.TipoPedido.ToLower() == "bebida";
            if (isPedidoBebida)
            {
                bool isNotBarman = usuario.IdTipoUsuario != 3;
                if (isNotBarman) // 3 = Barman
                {
                    return BadRequest("Apenas Barman pode realizar pedidos do tipo 'Bebida'.");
                }
            }

            bool isPedidoPrato = pedido.TipoPedido.ToLower() == "prato";
            if (isPedidoPrato)
            {
                bool isNotCozinheiro = usuario.IdTipoUsuario != 2;
                if (isNotCozinheiro) // 2 = Cozinheiro
                {
                    return BadRequest("Apenas Cozinheiro pode realizar pedidos do tipo 'Prato'.");
                }
            }

            _appDbContext.Pedidos.Add(pedido);
            await _appDbContext.SaveChangesAsync();

            var response = new
            {
                pedido.Id,
                pedido.Mesa,
                pedido.TipoPedido,
                pedido.Quantidade,
                pedido.StatusPedido,
                pedido.IdUsuario
            };

            return CreatedAtAction(nameof(ObterPedido), new { id = pedido.Id }, response);
        }

        [HttpGet]
        public async Task<IActionResult> ObterPedidosFinalizados()
        {
            var pedidos = await _appDbContext.Pedidos
                .Where(p => p.StatusPedido == "Entregue")
                .Select(p => new
                {
                    p.Id,
                    p.Mesa,
                    cliente = p.NomeSolicitante,
                    p.TipoPedido,
                    p.StatusPedido,
                    p.Quantidade,
                    profissionalExecutor = new
                    {
                        p.Usuario.NomeCompleto,
                        profissao = new
                        {
                            p.Usuario.TipoUsuario.Descricao
                        }
                    }
                })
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

        // COZINHEIRO: ver apenas pedidos do tipo "Prato"
        [HttpGet("cozinha")]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> ObterPedidosParaCozinheiro()
        {
            var pedidos = await _appDbContext.Pedidos
                .Where(p => p.TipoPedido.ToLower() == "prato")
                .Select(p => new
                {
                    p.Id,
                    p.Mesa,
                    cliente = p.NomeSolicitante,
                    p.TipoPedido,
                    p.StatusPedido,
                    p.Quantidade,
                    p.IdUsuario,
                    profissionalExecutor = new
                    {
                        p.Usuario.Id,
                        p.Usuario.NomeCompleto,
                        p.Usuario.IdTipoUsuario,
                        profissao = new
                        {
                            p.Usuario.TipoUsuario.Descricao
                        }
                    }
                })
                .ToListAsync();

            return Ok(pedidos);
        }

        // COZINHEIRO: atualizar status apenas para pedidos do tipo "Prato"
        [HttpPut("cozinha/{id}/status")]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> AtualizarStatusPorCozinheiro(int id, [FromBody] UpdatePedidoStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var pedido = await _appDbContext.Pedidos.FindAsync(id);
            if (pedido == null)
                return NotFound("Pedido não encontrado.");

            if (!pedido.TipoPedido.Equals("Prato"))
                return Forbid("Cozinheiro só pode atualizar pedidos do tipo 'Prato'.");

            pedido.StatusPedido = dto.StatusPedido;
            await _appDbContext.SaveChangesAsync();

            return Ok(new { pedido.Id, pedido.StatusPedido });
        }

        // BARMAN: ver apenas os próprios pedidos do tipo "Bebida"
        [HttpGet("copa")]
        [Authorize(Roles = "3")]
        public async Task<IActionResult> ObterPedidosParaBarman()
        {

            var pedidos = await _appDbContext.Pedidos
                .Where(p => p.TipoPedido.ToLower() == "bebida")
                .Select(p => new
                {
                    p.Id,
                    p.Mesa,
                    cliente = p.NomeSolicitante,
                    p.TipoPedido,
                    p.StatusPedido,
                    p.Quantidade,
                    p.IdUsuario,
                    profissionalExecutor = new
                    {
                        p.Usuario.Id,
                        p.Usuario.NomeCompleto,
                        p.Usuario.IdTipoUsuario,
                        profissao = new
                        {
                            p.Usuario.TipoUsuario.Descricao
                        }
                    }
                })
                .ToListAsync();

            return Ok(pedidos);
        }

        // BARMAN: atualizar status apenas dos próprios pedidos do tipo "Bebida"
        [HttpPut("copa/{id}/status")]
        [Authorize(Roles = "3")]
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

            if (!pedido.TipoPedido.Equals("Bebida"))
                return Forbid("Barman só pode atualizar pedidos do tipo 'Bebida'.");

            if (pedido.IdUsuario != usuario.Id)
                return Forbid("Barman só pode atualizar seus próprios pedidos.");

            pedido.StatusPedido = dto.StatusPedido;
            await _appDbContext.SaveChangesAsync();

            return Ok(new { pedido.Id, pedido.StatusPedido });
        }

    }
}
