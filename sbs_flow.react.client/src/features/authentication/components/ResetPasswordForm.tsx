
import { useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';

import { getAuth } from '../../../core/api/generated/endpoints';

import {
    resetPasswordSchema,
    type ResetPasswordFormValues,
} from '../schemas/resetPasswordSchema';

import './ResetPasswordForm.css';

export const ResetPasswordForm = () => {
    const [searchParams] = useSearchParams();
    const [serverError, setServerError] = useState<string | null>(null);
    const [isSubmitted, setIsSubmitted] = useState(false);

    const token = searchParams.get('token') ?? '';

    const {
        register,
        handleSubmit,
        formState: { errors, isSubmitting },
    } = useForm<ResetPasswordFormValues>({
        resolver: zodResolver(resetPasswordSchema),
        defaultValues: {
            email: '',
            newPassword: '',
            confirmPassword: '',
        },
    });

    const onSubmit = async (values: ResetPasswordFormValues) => {
        setServerError(null);

        try {
            const { postAuthResetPassword } = getAuth();

            await postAuthResetPassword({
                email: values.email,
                token,
                newPassword: values.newPassword,
            });

            setIsSubmitted(true);
        } catch {
            setServerError(
                'Não foi possível redefinir sua senha. Verifique seu e-mail e o link de recuperação ou solicite uma nova recuperação.',
            );
        }
    };

    if (!token) {
        return (
            <div className="reset-password-result" role="alert">
                <p>O link de recuperação é inválido ou está incompleto.</p>

                <Link to="/forgot-password">
                    Solicitar nova recuperação
                </Link>
            </div>
        );
    }

    if (isSubmitted) {
        return (
            <div className="reset-password-result" role="status">
                <h2>Senha redefinida!</h2>

                <p>
                    Sua senha foi alterada com sucesso. Você já pode
                    acessar sua conta com a nova senha.
                </p>

                <Link to="/login">Ir para o login</Link>
            </div>
        );
    }

    return (
        <form
            className="reset-password-form"
            onSubmit={handleSubmit(onSubmit)}
            noValidate
        >
            <div className="form-field">
                <label
                    className="form-label"
                    htmlFor="reset-password-email"
                >
                    E-mail
                </label>

                <input
                    className="form-control"
                    id="reset-password-email"
                    type="email"
                    autoComplete="email"
                    placeholder="seu@email.com"
                    aria-invalid={!!errors.email}
                    aria-describedby={
                        errors.email
                            ? 'reset-password-email-error'
                            : undefined
                    }
                    {...register('email')}
                />

                {errors.email && (
                    <span
                        className="form-error"
                        id="reset-password-email-error"
                        role="alert"
                    >
                        {errors.email.message}
                    </span>
                )}
            </div>

            <div className="form-field">
                <label
                    className="form-label"
                    htmlFor="reset-password-new"
                >
                    Nova senha
                </label>

                <input
                    className="form-control"
                    id="reset-password-new"
                    type="password"
                    autoComplete="new-password"
                    aria-invalid={!!errors.newPassword}
                    aria-describedby={
                        errors.newPassword
                            ? 'reset-password-new-error'
                            : undefined
                    }
                    {...register('newPassword')}
                />

                {errors.newPassword && (
                    <span
                        className="form-error"
                        id="reset-password-new-error"
                        role="alert"
                    >
                        {errors.newPassword.message}
                    </span>
                )}
            </div>

            <div className="form-field">
                <label
                    className="form-label"
                    htmlFor="reset-password-confirm"
                >
                    Confirmar nova senha
                </label>

                <input
                    className="form-control"
                    id="reset-password-confirm"
                    type="password"
                    autoComplete="new-password"
                    aria-invalid={!!errors.confirmPassword}
                    aria-describedby={
                        errors.confirmPassword
                            ? 'reset-password-confirm-error'
                            : undefined
                    }
                    {...register('confirmPassword')}
                />

                {errors.confirmPassword && (
                    <span
                        className="form-error"
                        id="reset-password-confirm-error"
                        role="alert"
                    >
                        {errors.confirmPassword.message}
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
                {isSubmitting ? 'Redefinindo...' : 'Redefinir senha'}
            </button>

            <div className="reset-password-form__back">
                <Link to="/login">Voltar para o login</Link>
            </div>
        </form>
    );
};
