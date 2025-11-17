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
  statusPedido: string;
  quantidade: number;
  idUsuario: number;
  profissionalExecutor: ProfissionalExecutor;
};

export const listarPedidosBar = async (): Promise<PedidoBar[]> => {
  const response = await httpClient.request<PedidoBar[], undefined>({
    method: "GET",
    path: "/api/Pedidos/copa",
  });

  return response;
};
