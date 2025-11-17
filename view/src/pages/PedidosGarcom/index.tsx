import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import {
  listarPedidosEntregues,
  type PedidoGarcom,
} from "../../services/pedidosGarcomService";
import { getStatusBadgeClass } from "../../helpers/getStatusBadgeClass";

export const PedidosGarcom: React.FC = () => {
  const [pedidos, setPedidos] = useState<PedidoGarcom[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const carregarPedidos = async () => {
      setLoading(true);
      setError(null);

      try {
        const response = await listarPedidosEntregues();
        setPedidos(response);
      } catch (err: unknown) {
        const message =
          err instanceof Error
            ? err.message || "Falha ao carregar pedidos entregues"
            : "Falha ao carregar pedidos entregues";

        setError(message);
        toast.error(message);
      } finally {
        setLoading(false);
      }
    };

    void carregarPedidos();
  }, []);

  return (
    <div className="container mt-4">
      <h1 className="mb-4">Garçom - Pedidos Finalizados</h1>

      {loading && <p>Carregando pedidos...</p>}

      {!loading && !error && pedidos.length === 0 && (
        <p>Nenhum pedido entregue encontrado.</p>
      )}

      {!loading && !error && pedidos.length > 0 && (
        <div className="table-responsive">
          <table className="table table-striped table-borderless table-hover">
            <thead>
              <tr>
                <th>Mesa</th>
                <th>Cliente</th>
                <th>Tipo</th>
                <th>Status</th>
                <th>Quantidade</th>
                <th>Profissional</th>
                <th>Profissão</th>
              </tr>
            </thead>
            <tbody>
              {pedidos?.map((pedido) => (
                <tr key={pedido.id}>
                  <td>{pedido.mesa}</td>
                  <td>{pedido.cliente}</td>
                  <td>{pedido.tipoPedido}</td>
                  <td>
                    <span className={getStatusBadgeClass(pedido.statusPedido)}>
                      {pedido.statusPedido}
                    </span>
                  </td>
                  <td>{pedido.quantidade}</td>
                  <td>{pedido.profissionalExecutor.nomeCompleto}</td>
                  <td>{pedido.profissionalExecutor.profissao.descricao}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};
