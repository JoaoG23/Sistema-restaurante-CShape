using Sistema_Restaurante.Dtos;
using Sistema_Restaurante.Models;

namespace Sistema_Restaurante.Services.Interfaces
{
    public interface IPedidoService
    {
        Task<object> CriarPedidoAsync(Pedido pedido);
        Task<IEnumerable<object>> ObterPedidosFinalizadosAsync();
        Task<Pedido> ObterPedidoPorIdAsync(int id);
        Task<IEnumerable<object>> ObterPedidosCozinhaAsync();
        Task<object> AtualizarStatusCozinhaAsync(int id, UpdatePedidoStatusDto dto);
        Task<IEnumerable<object>> ObterPedidosCopaAsync();
        Task<object> AtualizarStatusCopaAsync(int id, UpdatePedidoStatusDto dto);
    }
}
