import { httpClient } from "../httpClient";
import type { UsuarioAutenticado } from "../authService";

export const obterUsuarioPorId = async (
  id: number
): Promise<UsuarioAutenticado> => {
  const response = await httpClient.request<UsuarioAutenticado, undefined>({
    method: "GET",
    path: `/api/Usuarios/${id}`,
  });

  return response;
};
