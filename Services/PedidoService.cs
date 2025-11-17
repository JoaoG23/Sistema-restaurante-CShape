using Microsoft.EntityFrameworkCore;
using Sistema_Restaurante.Data;
using Sistema_Restaurante.Dtos;
using Sistema_Restaurante.Models;
using Sistema_Restaurante.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema_Restaurante.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly AppDbContext _context;
        private const string TIPO_PRATO = "prato";
        private const string TIPO_BEBIDA = "bebida";

        public PedidoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> CriarPedidoAsync(Pedido pedido)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.TipoUsuario)
                .FirstOrDefaultAsync(u => u.Id == pedido.IdUsuario);

            if (usuario == null)
            {
                throw new KeyNotFoundException("Usuário associado não encontrado.");
            }

            ValidarTipoPedido(pedido, usuario);

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return new
            {
                pedido.Id,
                pedido.Mesa,
                pedido.TipoPedido,
                pedido.Quantidade,
                pedido.StatusPedido,
                pedido.IdUsuario
            };
        }

        private void ValidarTipoPedido(Pedido pedido, Usuario usuario)
        {
            var tipoPedido = pedido.TipoPedido.ToLower();
            
            if (tipoPedido == TIPO_BEBIDA && usuario.IdTipoUsuario != 3)
            {
                throw new UnauthorizedAccessException("Apenas Barman pode realizar pedidos do tipo 'Bebida'.");
            }

            if (tipoPedido == TIPO_PRATO && usuario.IdTipoUsuario != 2)
            {
                throw new UnauthorizedAccessException("Apenas Cozinheiro pode realizar pedidos do tipo 'Prato'.");
            }
        }

        public async Task<IEnumerable<object>> ObterPedidosFinalizadosAsync()
        {
            return await _context.Pedidos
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
        }

        public async Task<Pedido> ObterPedidoPorIdAsync(int id)
        {
            return await _context.Pedidos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.TipoUsuario)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<object>> ObterPedidosCozinhaAsync()
        {
            return await ObterPedidosPorTipoAsync(TIPO_PRATO);
        }

        public async Task<object> AtualizarStatusCozinhaAsync(int id, UpdatePedidoStatusDto dto)
        {
            return await AtualizarStatusPedidoAsync(id, dto, TIPO_PRATO);
        }

        public async Task<IEnumerable<object>> ObterPedidosCopaAsync()
        {
            return await ObterPedidosPorTipoAsync(TIPO_BEBIDA);
        }

        public async Task<object> AtualizarStatusCopaAsync(int id, UpdatePedidoStatusDto dto)
        {
            return await AtualizarStatusPedidoAsync(id, dto, TIPO_BEBIDA);
        }

        private async Task<IEnumerable<object>> ObterPedidosPorTipoAsync(string tipo)
        {
            return await _context.Pedidos
                .Where(p => p.TipoPedido.ToLower() == tipo)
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
        }

        private async Task<object> AtualizarStatusPedidoAsync(int id, UpdatePedidoStatusDto dto, string tipoEsperado)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null)
            {
                throw new KeyNotFoundException("Pedido não encontrado.");
            }

            if (!pedido.TipoPedido.Equals(tipoEsperado, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException($"Apenas pedidos do tipo '{tipoEsperado}' podem ser atualizados.");
            }

            pedido.StatusPedido = dto.StatusPedido;
            await _context.SaveChangesAsync();

            return new { pedido.Id, pedido.StatusPedido };
        }
    }
}
