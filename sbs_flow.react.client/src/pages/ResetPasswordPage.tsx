import { ResetPasswordForm } from '../features/authentication/components/ResetPasswordForm';

import './ResetPasswordPage.css';

export const ResetPasswordPage = () => (
    <section className="reset-password-panel">
        <header className="reset-password-header">
            <h1>Redefinir senha</h1>
            <p>
                Escolha uma nova senha para sua conta SBS Flow.
            </p>
        </header>

        <ResetPasswordForm />
    </section>
);