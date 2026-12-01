import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';

import { getAuth } from '../../../core/api/generated/endpoints';

import {
    forgotPasswordSchema,
    type ForgotPasswordFormValues,
} from '../schemas/forgotPasswordSchema';

import './ForgotPasswordForm.css';

export const ForgotPasswordForm = () => {
    const [serverError, setServerError] = useState<string | null>(null);
    const [isSubmitted, setIsSubmitted] = useState(false);

    const {
        register,
        handleSubmit,
        formState: {
            errors,
            isSubmitting,
        },
    } = useForm<ForgotPasswordFormValues>({
        resolver: zodResolver(forgotPasswordSchema),
        defaultValues: {
            email: '',
        },
    });

    const onSubmit = async (values: ForgotPasswordFormValues) => {
        setServerError(null);

        try {
            const { postAuthForgotPassword } = getAuth();

            await postAuthForgotPassword({
                email: values.email,
            });

            setIsSubmitted(true);
        } catch {
            setServerError(
                'Não foi possível processar sua solicitação. Tente novamente.',
            );
        }
    };

    if (isSubmitted) {
        return (
            <div className="forgot-password-result" role="status">
                <h2>Verifique seu e-mail</h2>

                <p>
                    Se o endereço informado estiver cadastrado,
                    você receberá as instruções para redefinir sua senha.
                </p>

                <Link to="/login">
                    Voltar para o login
                </Link>
            </div>
        );
    }

    return (
        <form
            className="forgot-password-form"
            onSubmit={handleSubmit(onSubmit)}
            noValidate
        >
            <div className="form-field">
                <label
                    className="form-label"
                    htmlFor="forgot-password-email"
                >
                    E-mail
                </label>

                <input
                    className="form-control"
                    id="forgot-password-email"
                    type="email"
                    autoComplete="email"
                    placeholder="seu@email.com"
                    aria-invalid={!!errors.email}
                    aria-describedby={
                        errors.email
                            ? 'forgot-password-email-error'
                            : undefined
                    }
                    {...register('email')}
                />

                {errors.email && (
                    <span
                        className="form-error"
                        id="forgot-password-email-error"
                        role="alert"
                    >
                        {errors.email.message}
                    </span>
                )}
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
                {isSubmitting
                    ? 'Enviando...'
                    : 'Enviar instruções'}
            </button>

            <div className="forgot-password-form__back">
                <Link to="/login">
                    Voltar para o login
                </Link>
            </div>
        </form>
    );
};