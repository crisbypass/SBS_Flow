
import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';

import { useSecurity } from '../../../security/useSecurity';

import {
    loginSchema,
    type LoginFormValues,
} from '../schemas/loginSchema';

import './LoginForm.css';

export const LoginForm = () => {
    const { login } = useSecurity();

    const [serverError, setServerError] = useState<string | null>(null);

    const {
        register,
        handleSubmit,
        formState: {
            errors,
            isSubmitting,
        },
    } = useForm<LoginFormValues>({
        resolver: zodResolver(loginSchema),
        defaultValues: {
            email: '',
            password: '',
            rememberMe: false,
        },
    });

    const onSubmit = async (values: LoginFormValues) => {
        setServerError(null);

        try {
            await login(
                values.email,
                values.password,
                values.rememberMe,
            );
        } catch {
            setServerError(
                'Não foi possível realizar o login. Verifique suas credenciais e tente novamente.',
            );
        }
    };

    return (
        <form
            className="login-form"
            onSubmit={handleSubmit(onSubmit)}
            noValidate
        >
            <div className="form-field">
                <label className="form-label" htmlFor="email">
                    E-mail
                </label>

                <input
                    className="form-control"
                    id="email"
                    type="email"
                    autoComplete="username"
                    placeholder="seu@email.com"
                    aria-invalid={!!errors.email}
                    aria-describedby={
                        errors.email ? 'email-error' : undefined
                    }
                    {...register('email')}
                />

                {errors.email && (
                    <span
                        className="form-error"
                        id="email-error"
                        role="alert"
                    >
                        {errors.email.message}
                    </span>
                )}
            </div>

            <div className="form-field">
                <label className="form-label" htmlFor="password">
                    Senha
                </label>

                <input
                    className="form-control"
                    id="password"
                    type="password"
                    autoComplete="current-password"
                    placeholder="Sua senha"
                    aria-invalid={!!errors.password}
                    aria-describedby={
                        errors.password ? 'password-error' : undefined
                    }
                    {...register('password')}
                />

                {errors.password && (
                    <span
                        className="form-error"
                        id="password-error"
                        role="alert"
                    >
                        {errors.password.message}
                    </span>
                )}
            </div>

            <label className="form-choice">
                <input
                    type="checkbox"
                    {...register('rememberMe')}
                />
                <span>Manter conectado</span>
            </label>

            <div className="login-form__forgot-password">
                <Link to="/forgot-password">
                    Esqueci minha senha
                </Link>
            </div>

            {serverError && (
                <div className="form-error" role="alert">
                    {serverError}
                </div>
            )}

            <button
                type="submit"
                className="btn btn--primary btn--block"
                disabled={isSubmitting}
            >
                {isSubmitting ? 'Entrando...' : 'Entrar'}
            </button>
        </form>
    );
};
