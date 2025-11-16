import React from "react";
import { Navigate } from "react-router-dom";
import { useAuth } from "../../contexts/useAuth";

interface PrivateRouteProps {
  children: React.ReactNode;
  redirectTo?: string;
}

export const PrivateRoute: React.FC<PrivateRouteProps> = ({
  children,
  redirectTo = "/",
}) => {
  const { isAuthenticated } = useAuth();

  const isAllowed = isAuthenticated;

  return isAllowed ? <>{children}</> : <Navigate to={redirectTo} />;
};
