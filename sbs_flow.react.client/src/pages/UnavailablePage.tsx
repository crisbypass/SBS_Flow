import { Link } from 'react-router-dom';

import { Button } from '../components/ui/Button/Button';
import { useSecurity } from '../security/useSecurity';

import './UnavailablePage.css';

export const UnavailablePage = () => {
    const { initialize } = useSecurity();

    return (
        <main className="unavailable-page">
            <div className="unavailable-page__content">
                <span className="unavailable-page__brand">
                    SBS Flow
                </span>

                <h1>Ops! Algo deu errado.</h1>

                <p>
                    Ocorreu um problema. Tente novamente mais tarde.
                    Se o problema persistir, entre em contato com o
                    administrador do sistema.
                </p>

                <Button
                    variant="primary"
                    className="unavailable-page__retry"
                    onClick={() => void initialize()}
                >
                    Tentar novamente
                </Button>

                <Link
                    to="/login"
                    className="unavailable-page__login"
                >
                    Ir para o login
                </Link>
            </div>
        </main>
    );
};