import { useContext } from "react";
import { AuthContext } from "../AuthContext/context";
import type { AuthContextValue } from "../AuthContext/context";

export const useAuth = (): AuthContextValue => {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error("useAuth deve ser usado dentro de AuthProvider");
  }

  return context;
};
