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

export type CriarPedidoDto = {
  Mesa: string;
  NomeSolicitante: string;
  TipoPedido: 'Bebida' | 'Prato';
  Quantidade: number;
  IdUsuario: number;
  StatusPedido?: 'Em preparo' | 'Pronto' | 'Entregue';
};

export const listarPedidosEntregues = async (): Promise<PedidoGarcom[]> => {
  const response = await httpClient.request<PedidoGarcom[], undefined>({
    method: "GET",
    path: "/api/Pedidos",
  });

  return response;
};

export const criarPedido = async (dados: CriarPedidoDto): Promise<PedidoGarcom> => {
  const response = await httpClient.request<PedidoGarcom, CriarPedidoDto>({
    method: "POST",
    path: "/api/Pedidos",
    body: {
      ...dados,
      statusPedido: "Em preparo"
    } as CriarPedidoDto,
  });

  return response;
};
