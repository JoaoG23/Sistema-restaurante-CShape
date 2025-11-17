import { httpClient } from "../httpClient";

export type LoginRequest = {
  usuarioLogin: string;
  senha: string;
};

export type TipoUsuario = {
  id: number;
  descricao: string;
};

export type UsuarioAutenticado = {
  id: number;
  nomeCompleto: string;
  usuarioLogin: string;
  idTipoUsuario: number;
  tipoUsuario: TipoUsuario;
};

export type LoginResponse = {
  tokenJwt: string;
  mensagem: string;
  usuario: UsuarioAutenticado;
};

export const login = async (credentials: LoginRequest): Promise<LoginResponse> => {
  const response = await httpClient.request<LoginResponse, LoginRequest>({
    method: "POST",
    path: "/api/Autenticacao/login",
    body: credentials,
  });

  return response;
};
