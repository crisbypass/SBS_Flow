
import { z } from 'zod';

export const loginSchema = z.object({
    email: z
        .string()
        .trim()
        .min(1, 'Informe seu e-mail.')
        .pipe(
            z.email('Informe um endereço de e-mail válido.'),
        ),

    password: z
        .string()
        .min(1, 'Informe sua senha.'),

    rememberMe: z.boolean(),
});

export type LoginFormValues = z.infer<typeof loginSchema>;
