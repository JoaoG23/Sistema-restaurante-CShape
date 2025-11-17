import { Link, useLocation } from "react-router-dom";
import { useAuth } from "../../contexts/useAuth";

export const Navigation = () => {
  const location = useLocation();

  const { logout, user } = useAuth();

  return (
    <nav className="navbar navbar-expand-lg navbar-dark bg-danger">
      <div className="container">
        <Link className="navbar-brand" to="/">
          <span className="me-2">
            <i className="bi bi-shop" />
          </span>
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
                  location.pathname === "/logged/usuario" ? "active" : ""
                }`}
                to="/logged/usuario"
              >
                <span className="me-2">
                  <i className="bi bi-person-circle" />
                </span>
                {user?.nomeCompleto}
              </Link>
            </li>
            <li className="nav-item" role="button" onClick={() => logout()}>
              <Link className="nav-link" to="/">
                <span className="me-2">
                  <i className="bi bi-box-arrow-right" />
                </span>
                Sair
              </Link>
            </li>
          </ul>
        </div>
      </div>
    </nav>
  );
};
