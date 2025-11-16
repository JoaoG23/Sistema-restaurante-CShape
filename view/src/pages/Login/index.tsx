import { Link } from 'react-router-dom'
import { useForm } from 'react-hook-form'

type LoginFormData = {
    email: string
    password: string
}

export const Login = () => {
    const {
        register,
        handleSubmit,
        formState: { errors, isSubmitting },
    } = useForm<LoginFormData>()

    const onSubmit = (data: LoginFormData) => {
        // Aqui você pode adicionar a lógica de autenticação
        console.log('Login data:', data)
    }

    return (
        <div className="container mt-5">
            <div className="row justify-content-center">
                <div className="col-md-6">
                    <div className="card">
                        <div className="card-body">
                            <h2 className="card-title text-center mb-4">Login</h2>

                            <form onSubmit={handleSubmit(onSubmit)} noValidate>
                                <div className="mb-3">
                                    <label htmlFor="email" className="form-label">Email</label>
                                    <input
                                        type="email"
                                        id="email"
                                        className={`form-control ${errors.email ? 'is-invalid' : ''}`}
                                        { ...register('email', {
                                            required: 'Email é obrigatório',
                                            pattern: {
                                                value: /^[^\s@]+@[^\s@]+\.[^\s@]+$/,
                                                message: 'Email inválido',
                                            },
                                        }) }
                                    />
                                    {errors.email && (
                                        <div className="invalid-feedback">
                                            {errors.email.message}
                                        </div>
                                    )}
                                </div>

                                <div className="mb-3">
                                    <label htmlFor="password" className="form-label">Password</label>
                                    <input
                                        type="password"
                                        id="password"
                                        className={`form-control ${errors.password ? 'is-invalid' : ''}`}
                                        { ...register('password', {
                                            required: 'Senha é obrigatória',
                                            minLength: {
                                                value: 6,
                                                message: 'Senha deve ter pelo menos 6 caracteres',
                                            },
                                        }) }
                                    />
                                    {errors.password && (
                                        <div className="invalid-feedback">
                                            {errors.password.message}
                                        </div>
                                    )}
                                </div>

                                <button
                                    type="submit"
                                    className="btn btn-primary w-100 mb-3"
                                    disabled={isSubmitting}
                                >
                                    {isSubmitting ? 'Entrando...' : 'Login'}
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
    )
}