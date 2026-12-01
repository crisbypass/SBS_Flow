
import { z } from 'zod';

export const resetPasswordSchema = z.object({
    email: z
        .string()
        .trim()
        .min(1, 'Informe seu e-mail.')
        .pipe(z.email('Informe um endereço de e-mail válido.')),
    newPassword: z
        .string()
        .min(1, 'Informe sua nova senha.'),
    confirmPassword: z
        .string()
        .min(1, 'Confirme sua nova senha.'),
}).refine(
    (values) => values.newPassword === values.confirmPassword,
    {
        message: 'As senhas não coincidem.',
        path: ['confirmPassword'],
    },
);

export type ResetPasswordFormValues = z.infer<
    typeof resetPasswordSchema
>;
