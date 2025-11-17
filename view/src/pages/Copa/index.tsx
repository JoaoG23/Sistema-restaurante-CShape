import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import {
  listarPedidosBar,
  type PedidoBar,
} from "../../services/pedidosBarService";

import { getStatusBadgeClass } from "../../helpers/getStatusBadgeClass";

export const Copa: React.FC = () => {
  const [pedidos, setPedidos] = useState<PedidoBar[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const carregarPedidos = async () => {
      setLoading(true);
      setError(null);

      try {
        const response = await listarPedidosBar();
        setPedidos(response);
      } catch (err: unknown) {
        const message =
          err instanceof Error
            ? err.message || "Falha ao carregar pedidos da copa"
            : "Falha ao carregar pedidos da copa";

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
      <h1 className="mb-4">Copa</h1>

      {loading && <p>Carregando pedidos...</p>}

      {!loading && !error && pedidos.length === 0 && (
        <p>Nenhum pedido encontrado.</p>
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
                <th>Barman</th>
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
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};
