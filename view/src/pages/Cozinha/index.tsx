import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import {
  listarPedidosCozinha,
  type PedidoCozinha,
  atualizarStatusPedidoCozinha,
  type StatusPedido,
} from "../../services/pedidosCozinhaService";

import { getStatusBadgeClass } from "../../helpers/getStatusBadgeClass";

export const Cozinha: React.FC = () => {
  const [pedidos, setPedidos] = useState<PedidoCozinha[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [updatingId, setUpdatingId] = useState<number | null>(null);

  const handleChangeStatus = async (
    pedidoId: number,
    novoStatus: StatusPedido
  ): Promise<void> => {
    try {
      setUpdatingId(pedidoId);

      const response = await atualizarStatusPedidoCozinha(
        pedidoId,
        novoStatus
      );

      setPedidos((prev) =>
        prev.map((pedido) =>
          pedido.id === response.id
            ? { ...pedido, statusPedido: response.statusPedido }
            : pedido
        )
      );

      toast.success("Status do pedido atualizado com sucesso");
    } catch (err: unknown) {
      const message =
        err instanceof Error
          ? err.message || "Falha ao atualizar status do pedido"
          : "Falha ao atualizar status do pedido";

      toast.error(message);
    } finally {
      setUpdatingId(null);
    }
  };

  useEffect(() => {
    const carregarPedidos = async () => {
      setLoading(true);
      setError(null);

      try {
        const response = await listarPedidosCozinha();
        setPedidos(response);
      } catch (err: unknown) {
        const message =
          err instanceof Error
            ? err.message || "Falha ao carregar pedidos da cozinha"
            : "Falha ao carregar pedidos da cozinha";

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
      <h1 className="mb-4">Cozinha</h1>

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
                <th>Cozinheiro</th>
                <th>Ações</th>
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
                  <td>
                    <select
                      className="form-select form-select-sm"
                      value={pedido.statusPedido}
                      disabled={updatingId === pedido.id}
                      onChange={(event) =>
                        handleChangeStatus(
                          pedido.id,
                          event.target.value as StatusPedido
                        )
                      }
                    >
                      <option value="Em preparo">Em preparo</option>
                      <option value="Pronto">Pronto</option>
                      <option value="Entregue">Entregue</option>
                    </select>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};
