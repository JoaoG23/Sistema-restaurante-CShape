import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import { useAuth } from "../../contexts/useAuth";
import type { UsuarioAutenticado } from "../../services/authService";
import { obterUsuarioPorId } from "../../services/usuarioService";

export const Usuario: React.FC = () => {
  const { user } = useAuth();
  const [usuario, setUsuario] = useState<UsuarioAutenticado | null>(null);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const carregarUsuario = async () => {
      if (!user) {
        return;
      }

      setLoading(true);
      setError(null);

      try {
        const response = await obterUsuarioPorId(user.id);
        setUsuario(response);
      } catch (err: unknown) {
        const message =
          err instanceof Error
            ? err.message || "Falha ao carregar dados do usuário"
            : "Falha ao carregar dados do usuário";

        setError(message);
        toast.error(message);
      } finally {
        setLoading(false);
      }
    };

    void carregarUsuario();
  }, [user]);

  if (!user) {
    return (
      <div className="container mt-4">
        <p>Usuário não autenticado.</p>
      </div>
    );
  }

  return (
    <div className="container mt-4">
      <h1 className="mb-4">Dados do Usuário</h1>

      {loading && <p>Carregando dados do usuário...</p>}

      {error && (
        <div className="alert alert-danger" role="alert">
          {error}
        </div>
      )}

      {!loading && !error && usuario && (
        <div className="card">
          <div className="card-body">
            <h5 className="card-title mb-3">{usuario.nomeCompleto}</h5>
            <p className="card-text mb-1">
              <strong>Login:</strong> {usuario.usuarioLogin}
            </p>
            <p className="card-text mb-1">
              <strong>ID:</strong> {usuario.id}
            </p>
            <p className="card-text mb-1">
              <strong>Tipo de usuário:</strong> {usuario.tipoUsuario.descricao}
            </p>
            <p className="card-text mb-0">
              <strong>ID Tipo Usuário:</strong> {usuario.idTipoUsuario}
            </p>
          </div>
        </div>
      )}
    </div>
  );
};
