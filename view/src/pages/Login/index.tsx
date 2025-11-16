import { useState } from "react";
import { Link } from "react-router-dom";
import { useForm } from "react-hook-form";
import { useAuth } from "../../contexts/useAuth";
import { useNavigate } from "react-router-dom";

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
      await login(data.usuarioLogin, data.senha);

      setTimeout(() => {
        navigate("/home");
      }, 2000);
    } catch (error: unknown) {
      const message =
        error instanceof Error
          ? error.message || "Falha ao autenticar usuário"
          : "Falha ao autenticar usuário";

      setSubmitError(message);
    }
  };

  return (
    <div className="container mt-5">
      <div className="row justify-content-center">
        <div className="col-md-6">
          <div className="card">
            <div className="card-body">
              <h2 className="card-title text-center mb-4">Login</h2>

              <form onSubmit={handleSubmit(onSubmit)} noValidate>
                <div className="mb-3">
                  <label htmlFor="usuarioLogin" className="form-label">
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

                <div className="mb-3">
                  <label htmlFor="senha" className="form-label">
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
                  className="btn btn-primary w-100 mb-3"
                  disabled={isSubmitting}
                >
                  {isSubmitting ? "Entrando..." : "Login"}
                </button>

                <div className="text-center">
                  <Link to="/forgot-password" className="text-decoration-none">
                    Forgot your password?
                  </Link>
                </div>
              </form>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
