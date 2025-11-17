import { httpClient } from "../httpClient";

export type Profissao = {
  descricao: string;
};

export type ProfissionalExecutor = {
  id: number;
  nomeCompleto: string;
  idTipoUsuario: number;
  profissao: Profissao;
};

export type PedidoBar = {
  id: number;
  mesa: string;
  cliente: string;
  tipoPedido: string;
  statusPedido: StatusPedido;
  quantidade: number;
  idUsuario: number;
  profissionalExecutor: ProfissionalExecutor;
};

export type StatusPedido = "Em preparo" | "Pronto" | "Entregue";

export type AtualizarStatusPedidoBarRequest = {
  StatusPedido: StatusPedido;
};

export type AtualizarStatusPedidoBarResponse = {
  id: number;
  statusPedido: StatusPedido;
};

export const listarPedidosBar = async (): Promise<PedidoBar[]> => {
  const response = await httpClient.request<PedidoBar[], undefined>({
    method: "GET",
    path: "/api/Pedidos/copa",
  });

  return response;
};

export const atualizarStatusPedidoBar = async (
  id: number,
  status: StatusPedido
): Promise<AtualizarStatusPedidoBarResponse> => {
  const response = await httpClient.request<
    AtualizarStatusPedidoBarResponse,
    AtualizarStatusPedidoBarRequest
  >({
    method: "PUT",
    path: `/api/Pedidos/copa/${id}/status`,
    body: {
      StatusPedido: status,
    },
  });

  return response;
};
