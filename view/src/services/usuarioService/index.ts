import { httpClient } from "../httpClient";
import type { UsuarioAutenticado } from "../authService";

export type Usuario = {
  id: number;
  nomeCompleto: string;
  idTipoUsuario: number;
  tipoUsuario: {
    descricao: string;
  };
};

export const obterUsuarioPorId = async (
  id: number
): Promise<UsuarioAutenticado> => {
  const response = await httpClient.request<UsuarioAutenticado, undefined>({
    method: "GET",
    path: `/api/Usuarios/${id}`,
  });

  return response;
};

export const listarUsuarios = async (): Promise<Usuario[]> => {
  const response = await httpClient.request<Usuario[], undefined>({
    method: "GET",
    path: "/api/Usuarios",
  });

  return response;
};
