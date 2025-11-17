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
  statusPedido: string;
  quantidade: number;
  idUsuario: number;
  profissionalExecutor: ProfissionalExecutor;
};

export const listarPedidosCozinha = async (): Promise<PedidoCozinha[]> => {
  const response = await httpClient.request<PedidoCozinha[], undefined>({
    method: "GET",
    path: "/api/Pedidos/cozinha",
  });

  return response;
};
