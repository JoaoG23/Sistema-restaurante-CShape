import { useState, useEffect } from "react";
import { useForm } from "react-hook-form";
import { useNavigate } from "react-router-dom";
import { toast } from "react-toastify";
import { criarPedido } from "../../services/pedidosGarcomService";
import { listarUsuarios, type Usuario } from "../../services/usuarioService";

type FormData = {
  Mesa: string;
  NomeSolicitante: string;
  TipoPedido: 'Bebida' | 'Prato';
  Quantidade: number;
  IdUsuario: number;
};

export const CriarPedido = () => {
  const navigate = useNavigate();
  const [loading, setLoading] = useState<boolean>(false);
  const [profissionais, setProfissionais] = useState<Usuario[]>([]);
  const [carregandoProfissionais, setCarregandoProfissionais] =
    useState<boolean>(true);

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<FormData>();

  useEffect(() => {
    const carregarProfissionais = async () => {
      try {
        const response = await listarUsuarios();
        // Filtra apenas os profissionais (Cozinheiros e Garçons)
        const profissionaisFiltrados =
          response?.filter(
            (usuario) =>
              usuario.idTipoUsuario === 3 || usuario.idTipoUsuario === 2
          ) || [];
        setProfissionais(profissionaisFiltrados);
      } catch (error) {
        const message =
          error instanceof Error
            ? error.message || "Erro ao carregar lista de profissionais"
            : "Erro ao carregar lista de profissionais";
        toast.error(message);
      } finally {
        setCarregandoProfissionais(false);
      }
    };

    carregarProfissionais();
  }, []);

  const onSubmit = async (data: FormData) => {
    try {
      setLoading(true);
      await criarPedido(data);
      toast.success("Pedido criado com sucesso!");
      navigate("/logged/garcom");
    } catch (error) {
      const message =
        error instanceof Error
          ? error.message || "Falha ao criar pedido"
          : "Falha ao criar pedido";
      toast.error(message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container mt-5">
      <div className="row justify-content-center">
        <div className="col-md-8">
          <div className="card">
            <div className="card-body">
              <h2 className="card-title text-center mb-4">
                <i className="bi bi-plus-circle me-2"></i>
                Novo Pedido
              </h2>

              <form onSubmit={handleSubmit(onSubmit)} noValidate>
                {/* Campo Mesa */}
                <div className="mb-3">
                  <label htmlFor="mesa" className="form-label">
                    <i className="bi bi-table me-1"></i>
                    Mesa
                  </label>
                  <select
                    id="mesa"
                    className={`form-select ${errors.Mesa ? "is-invalid" : ""}`}
                    {...register("Mesa", {
                      required: "Mesa é obrigatória",
                    })}
                  >
                    <option value="">Selecione...</option>
                    <option value="A1">A1</option>
                    <option value="A2">A2</option>
                    <option value="A3">A3</option>
                    <option value="B1">B1</option>
                    <option value="B2">B2</option>
                    <option value="B3">B3</option>
                    <option value="C1">C1</option>
                    <option value="C2">C2</option>
                    <option value="C3">C3</option>
                  </select>
                  {errors.Mesa && (
                    <div className="invalid-feedback">
                      {errors.Mesa.message}
                    </div>
                  )}
                </div>

                {/* Campo Nome do Cliente */}
                <div className="mb-3">
                  <label htmlFor="NomeSolicitante" className="form-label">
                    <i className="bi bi-person me-1"></i>
                    Nome do Cliente
                  </label>
                  <input
                    type="text"
                    id="NomeSolicitante"
                    className={`form-control ${
                      errors.NomeSolicitante ? "is-invalid" : ""
                    }`}
                    {...register("NomeSolicitante", {
                      required: "Nome do cliente é obrigatório",
                    })}
                  />
                  {errors.NomeSolicitante && (
                    <div className="invalid-feedback">
                      {errors.NomeSolicitante.message}
                    </div>
                  )}
                </div>

                {/* Campo Tipo de Pedido */}
                <div className="mb-3">
                  <label htmlFor="TipoPedido" className="form-label">
                    <i className="bi bi-cup-straw me-1"></i>
                    Tipo de Pedido
                  </label>
                  <select
                    id="TipoPedido"
                    className={`form-select ${
                      errors.TipoPedido ? "is-invalid" : ""
                    }`}
                    {...register("TipoPedido", {
                      required: "Tipo de pedido é obrigatório",
                    })}
                  >
                    <option value="">Selecione...</option>
                    <option value="Bebida">Bebida</option>
                    <option value="Prato">Prato</option>
                  </select>
                  {errors.TipoPedido && (
                    <div className="invalid-feedback">
                      {errors.TipoPedido.message}
                    </div>
                  )}
                </div>

                {/* Campo Quantidade */}
                <div className="mb-3">
                  <label htmlFor="Quantidade" className="form-label">
                    <i className="bi bi-123 me-1"></i>
                    Quantidade
                  </label>
                  <input
                    type="number"
                    id="Quantidade"
                    min="1"
                    className={`form-control ${
                      errors.Quantidade ? "is-invalid" : ""
                    }`}
                    {...register("Quantidade", {
                      required: "Quantidade é obrigatória",
                      min: {
                        value: 1,
                        message: "A quantidade mínima é 1",
                      },
                      valueAsNumber: true,
                    })}
                  />
                  {errors.Quantidade && (
                    <div className="invalid-feedback">
                      {errors.Quantidade.message}
                    </div>
                  )}
                </div>

                {/* Campo Profissional Responsável */}
                <div className="mb-3">
                  <label htmlFor="IdUsuario" className="form-label">
                    <i className="bi bi-person-badge me-1"></i>
                    Profissional Responsável
                  </label>
                  <select
                    id="IdUsuario"
                    className={`form-select ${
                      errors.IdUsuario ? "is-invalid" : ""
                    }`}
                    {...register("IdUsuario", {
                      required: "Selecione um profissional responsável",
                      valueAsNumber: true,
                    })}
                    disabled={carregandoProfissionais}
                  >
                    <option value="">Selecione o profissional...</option>
                    {profissionais?.map((profissional) => (
                      <option key={profissional.id} value={profissional.id}>
                        {profissional.nomeCompleto} -{" "}
                        {profissional.tipoUsuario?.descricao || "Sem cargo"}
                      </option>
                    ))}
                  </select>
                  {errors.IdUsuario && (
                    <div className="invalid-feedback">
                      {errors.IdUsuario.message}
                    </div>
                  )}
                  {carregandoProfissionais && (
                    <div className="form-text">
                      <span
                        className="spinner-border spinner-border-sm me-1"
                        role="status"
                        aria-hidden="true"
                      ></span>
                      Carregando profissionais...
                    </div>
                  )}
                </div>

                <div className="d-grid gap-2 d-md-flex justify-content-md-end mt-4">
                  <button
                    type="button"
                    className="btn btn-outline-secondary me-md-2"
                    onClick={() => navigate("/logged/garcom")}
                    disabled={isSubmitting || loading}
                  >
                    <i className="bi bi-x-circle me-1"></i>
                    Cancelar
                  </button>
                  <button
                    type="submit"
                    className="btn btn-danger"
                    disabled={
                      isSubmitting || loading || carregandoProfissionais
                    }
                  >
                    {isSubmitting || loading ? (
                      <>
                        <span
                          className="spinner-border spinner-border-sm me-1"
                          role="status"
                          aria-hidden="true"
                        ></span>
                        Salvando...
                      </>
                    ) : (
                      <>
                        <i className="bi bi-save me-1"></i>
                        Salvar Pedido
                      </>
                    )}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
