import { useState } from "react";
import { useForm } from "react-hook-form";
import { useAuth } from "../../contexts/useAuth";
import { useNavigate } from "react-router-dom";
import { toast } from "react-toastify";

type LoginFormData = {
  usuarioLogin: string;
  senha: string;
};

export const Login = () => {
  const { login } = useAuth();
  const [submitError, setSubmitError] = useState<string | null>(null);

  const navigate = useNavigate();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormData>();

  const onSubmit = async (data: LoginFormData) => {
    setSubmitError(null);

    try {
      const response = await login(data.usuarioLogin, data.senha);
      toast.success("Login realizado com sucesso");

      const { idTipoUsuario } = response.usuario;

      const redirectMap: Record<number, string> = {
        2: "/logged/cozinha",
        3: "/logged/copa",
        1: "/logged/garcom",
      };

      const redirectTo = redirectMap[idTipoUsuario] ?? "/";

      setTimeout(() => {
        navigate(redirectTo);
      }, 2000);
    } catch (error: unknown) {
      const message =
        error instanceof Error
          ? error.message || "Falha ao autenticar usuário"
          : "Falha ao autenticar usuário";

      setSubmitError(message);
      toast.error(message);
    }
  };

  return (
    <div className="container mt-5">
      <div className="row justify-content-center">
        <div className="col-md-6">
          <div className="card">
            <div className="card-body">
              <h3 className="text-center mb-4">
                <span className="me-2">
                  <i className="bi bi-shop" />
                </span>
                Sistema Restaurante
              </h3>
              <h2 className="card-title text-center mb-4">Login</h2>

              <form onSubmit={handleSubmit(onSubmit)} noValidate>
                <div className="mb-2">
                  <label htmlFor="usuarioLogin" className="form-label">
                    <span className="me-1">
                      <i className="bi bi-person" />
                    </span>
                    Usuário
                  </label>
                  <input
                    type="text"
                    id="usuarioLogin"
                    className={`form-control ${
                      errors.usuarioLogin ? "is-invalid" : ""
                    }`}
                    {...register("usuarioLogin", {
                      required: "Usuário é obrigatório",
                    })}
                  />
                  {errors.usuarioLogin && (
                    <div className="invalid-feedback">
                      {errors.usuarioLogin.message}
                    </div>
                  )}
                </div>

                <div className="mb-2">
                  <label htmlFor="senha" className="form-label">
                    <span className="me-1">
                      <i className="bi bi-lock" />
                    </span>
                    Senha
                  </label>
                  <input
                    type="password"
                    id="senha"
                    className={`form-control ${
                      errors.senha ? "is-invalid" : ""
                    }`}
                    {...register("senha", {
                      required: "Senha é obrigatória",
                    })}
                  />
                  {errors.senha && (
                    <div className="invalid-feedback">
                      {errors.senha.message}
                    </div>
                  )}
                </div>

                {submitError && (
                  <div className="alert alert-danger" role="alert">
                    {submitError}
                  </div>
                )}

                <button
                  type="submit"
                  className="btn btn-danger w-100 mb-3"
                  disabled={isSubmitting}
                >
                  <span className="me-2">
                    <i className="bi bi-box-arrow-in-right" />
                  </span>
                  {isSubmitting ? "Entrando..." : "Login"}
                </button>
                <div className="mt-4">
                  <div className="card border-primary">
                    <div className="card-header bg-primary text-white">
                      <i className="bi bi-people me-2"></i>
                      Usuários de Exemplo
                    </div>
                    <ul className="list-group list-group-flush">
                      <li className="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                          <strong>José Campos</strong>
                          <div className="text-muted small">Garçom</div>
                        </div>
                        <div className="text-end">
                          <div className="text-monospace">
                            usuário: <span className="text-primary">jose</span>
                          </div>
                          <div className="text-monospace">
                            senha: <span className="text-primary">admin</span>
                          </div>
                        </div>
                      </li>
                      <li className="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                          <strong>Maria Silva</strong>
                          <div className="text-muted small">Cozinheiro</div>
                        </div>
                        <div className="text-end">
                          <div className="text-monospace">
                            usuário: <span className="text-primary">maria</span>
                          </div>
                          <div className="text-monospace">
                            senha: <span className="text-primary">admin</span>
                          </div>
                        </div>
                      </li>
                      <li className="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                          <strong>Pedro Oliveira</strong>
                          <div className="text-muted small">Barman</div>
                        </div>
                        <div className="text-end">
                          <div className="text-monospace">
                            usuário: <span className="text-primary">pedro</span>
                          </div>
                          <div className="text-monospace">
                            senha: <span className="text-primary">admin</span>
                          </div>
                        </div>
                      </li>
                    </ul>
                    <div className="card-footer text-muted small">
                      <i className="bi bi-info-circle me-1"></i>
                      Utilize as credenciais acima para testar o sistema
                    </div>
                  </div>
                </div>
              </form>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
