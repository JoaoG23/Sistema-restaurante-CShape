import { createContext } from "react";
import type { UsuarioAutenticado } from "../../services/authService";

export type AuthContextValue = {
  user: UsuarioAutenticado | null;
  token: string | null;
  isAuthenticated: boolean;
  login: (usuarioLogin: string, senha: string) => Promise<void>;
  logout: () => void;
};

export const AuthContext = createContext<AuthContextValue | undefined>(
  undefined
);
