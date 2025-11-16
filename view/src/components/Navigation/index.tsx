import { Link, useLocation } from "react-router-dom";
import { useAuth } from "../../contexts/useAuth";

export const Navigation = () => {
  const location = useLocation();

  const { logout } = useAuth();

  return (
    <nav className="navbar navbar-expand-lg navbar-dark bg-danger">
      <div className="container">
        <Link className="navbar-brand" to="/">
          Sistema Restaurante
        </Link>

        <button
          className="navbar-toggler"
          type="button"
          data-bs-toggle="collapse"
          data-bs-target="#navbarNav"
        >
          <span className="navbar-toggler-icon"></span>
        </button>

        <div className="collapse navbar-collapse" id="navbarNav">
          <ul className="navbar-nav ms-auto">
            <li className="nav-item">
              <Link
                className={`nav-link ${
                  location.pathname === "/logged/home" ? "active" : ""
                }`}
                to="/logged/home"
              >
                Pedidos
              </Link>
            </li>
            <li className="nav-item">
              <Link
                className={`nav-link ${
                  location.pathname === "/logged/home" ? "active" : ""
                }`}
                to="/logged/usuario"
              >
                Usuário
              </Link>
            </li>
            <li className="nav-item" role="button" onClick={() => logout()}>
              <Link className="nav-link" to="/">
                Logout
              </Link>
            </li>
          </ul>
        </div>
      </div>
    </nav>
  );
};
