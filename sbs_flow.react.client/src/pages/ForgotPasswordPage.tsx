import { ForgotPasswordForm } from '../features/authentication/components/ForgotPasswordForm';

import './ForgotPasswordPage.css';

export const ForgotPasswordPage = () => {
    return (
        <section className="forgot-password-panel">
            <header className="forgot-password-header">
                <h1>Recuperar senha</h1>
                <p>
                    Informe seu e-mail para receber as instruções
                    de recuperação de senha.
                </p>
            </header>

            <ForgotPasswordForm />
        </section>
    );
};