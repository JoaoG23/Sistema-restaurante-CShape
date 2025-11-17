import { httpClient } from "../httpClient";

export type Profissao = {
  descricao: string;
};

export type ProfissionalExecutor = {
  nomeCompleto: string;
  profissao: Profissao;
};

export type PedidoGarcom = {
  id: number;
  mesa: string;
  cliente: string;
  tipoPedido: string;
  statusPedido: string;
  quantidade: number;
  profissionalExecutor: ProfissionalExecutor;
};

export const listarPedidosEntregues = async (): Promise<PedidoGarcom[]> => {
  const response = await httpClient.request<PedidoGarcom[], undefined>({
    method: "GET",
    path: "/api/Pedidos",
  });

  return response;
};
