import React from "react";
import { Navigate } from "react-router-dom";
import { useAuth } from "../../contexts/useAuth";

interface PrivateRouteProps {
  children: React.ReactNode;
  redirectTo?: string;
  allowedRoleIds?: number[];
}

export const PrivateRoute: React.FC<PrivateRouteProps> = ({
  children,
  redirectTo = "/",
  allowedRoleIds,
}) => {
  const { isAuthenticated, hasAnyRoleId } = useAuth();

  let isAllowed = isAuthenticated;

  if (isAllowed && allowedRoleIds && allowedRoleIds.length > 0) {
    isAllowed = hasAnyRoleId(allowedRoleIds);
  }

  return isAllowed ? <>{children}</> : <Navigate to={redirectTo} />;
};
