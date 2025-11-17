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

export type PedidoCozinha = {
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

export type AtualizarStatusPedidoCozinhaRequest = {
  StatusPedido: StatusPedido;
};

export type AtualizarStatusPedidoCozinhaResponse = {
  id: number;
  statusPedido: StatusPedido;
};

export const listarPedidosCozinha = async (): Promise<PedidoCozinha[]> => {
  const response = await httpClient.request<PedidoCozinha[], undefined>({
    method: "GET",
    path: "/api/Pedidos/cozinha",
  });

  return response;
};

export const atualizarStatusPedidoCozinha = async (
  id: number,
  status: StatusPedido
): Promise<AtualizarStatusPedidoCozinhaResponse> => {
  const response = await httpClient.request<
    AtualizarStatusPedidoCozinhaResponse,
    AtualizarStatusPedidoCozinhaRequest
  >({
    method: "PUT",
    path: `/api/Pedidos/cozinha/${id}/status`,
    body: {
      StatusPedido: status,
    },
  });

  return response;
};
