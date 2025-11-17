import { createContext } from "react";
import type { LoginResponse, UsuarioAutenticado } from "../../services/authService";

export type AuthContextValue = {
  user: UsuarioAutenticado | null;
  token: string | null;
  isAuthenticated: boolean;
  roleId: number | null;
  hasRoleId: (roleId: number) => boolean;
  hasAnyRoleId: (roleIds: number[]) => boolean;
  login: (usuarioLogin: string, senha: string) => Promise<LoginResponse>;
  logout: () => void;
};


export const AuthContext = createContext<AuthContextValue | undefined>(
  undefined
);
