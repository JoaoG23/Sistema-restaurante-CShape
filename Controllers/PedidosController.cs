using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Sistema_Restaurante.Dtos;
using Sistema_Restaurante.Models;
using Sistema_Restaurante.Services.Interfaces;

namespace Sistema_Restaurante.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<IActionResult> CriarPedido([FromBody] Pedido pedido)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _pedidoService.CriarPedidoAsync(pedido);
                return CreatedAtAction(nameof(ObterPedido), new { id = ((dynamic)response).Id }, response);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterPedidosFinalizados()
        {
            var pedidos = await _pedidoService.ObterPedidosFinalizadosAsync();
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPedido(int id)
        {
            var pedido = await _pedidoService.ObterPedidoPorIdAsync(id);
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
            var pedidos = await _pedidoService.ObterPedidosCozinhaAsync();
            return Ok(pedidos);
        }

        // COZINHEIRO: atualizar status apenas para pedidos do tipo "Prato"
        [HttpPut("cozinha/{id}/status")]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> AtualizarStatusPorCozinheiro(int id, [FromBody] UpdatePedidoStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = await _pedidoService.AtualizarStatusCozinhaAsync(id, dto);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        // BARMAN: ver apenas os próprios pedidos do tipo "Bebida"
        [HttpGet("copa")]
        [Authorize(Roles = "3")]
        public async Task<IActionResult> ObterPedidosParaBarman()
        {
            var pedidos = await _pedidoService.ObterPedidosCopaAsync();
            return Ok(pedidos);
        }

        // BARMAN: atualizar status apenas para pedidos do tipo "Bebida"
        [HttpPut("copa/{id}/status")]
        [Authorize(Roles = "3")]
        public async Task<IActionResult> AtualizarStatusPorBarman(int id, [FromBody] UpdatePedidoStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = await _pedidoService.AtualizarStatusCopaAsync(id, dto);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

    }
}
