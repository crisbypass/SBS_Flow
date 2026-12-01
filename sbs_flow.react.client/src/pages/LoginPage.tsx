import { LoginForm } from '../features/authentication/components/LoginForm';

import './LoginPage.css';

export const LoginPage = () => {
    return (
        <section className="login-panel">
            <header className="login-header">
                <h1>Bem-vindo</h1>
                <p>Entre para continuar sua jornada.</p>
            </header>

            <LoginForm />
        </section>
    );
};