import React, { useState } from "react";
import {
  AUTH_TOKEN_STORAGE_KEY,
  AUTH_USER_STORAGE_KEY,
} from "../../config/authConfig";

import { login as loginRequest } from "../../services/authService";
import type {
  LoginResponse,
  UsuarioAutenticado,
} from "../../services/authService";
import { AuthContext, type AuthContextValue } from "./context";

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({
  children,
}) => {
  const [token, setToken] = useState<string | null>(() => {
    return window.localStorage.getItem(AUTH_TOKEN_STORAGE_KEY);
  });

  const [user, setUser] = useState<UsuarioAutenticado | null>(() => {
    const storedUser = window.localStorage.getItem(AUTH_USER_STORAGE_KEY);

    if (!storedUser) {
      return null;
    }

    try {
      const parsedUser: UsuarioAutenticado = JSON.parse(storedUser);
      return parsedUser;
    } catch {
      window.localStorage.removeItem(AUTH_USER_STORAGE_KEY);
      return null;
    }
  });

  const handleLogin = async (
    usuarioLogin: string,
    senha: string
  ): Promise<LoginResponse> => {
    const response: LoginResponse = await loginRequest({ usuarioLogin, senha });

    setToken(response.tokenJwt);
    setUser(response.usuario);

    window.localStorage.setItem(AUTH_TOKEN_STORAGE_KEY, response.tokenJwt);
    window.localStorage.setItem(
      AUTH_USER_STORAGE_KEY,
      JSON.stringify(response.usuario)
    );

    return response;
  };

  const handleLogout = () => {
    setToken(null);
    setUser(null);
    window.localStorage.removeItem(AUTH_TOKEN_STORAGE_KEY);
    window.localStorage.removeItem(AUTH_USER_STORAGE_KEY);
  };

  const value: AuthContextValue = {
    user,
    token,
    isAuthenticated: Boolean(token),
    roleId: user ? user.idTipoUsuario : null,
    hasRoleId: (roleId) => (user ? user.idTipoUsuario === roleId : false),
    hasAnyRoleId: (roleIds) =>
      user ? roleIds.includes(user.idTipoUsuario) : false,
    login: handleLogin,
    logout: handleLogout,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};
