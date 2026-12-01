import { Link } from 'react-router-dom';

import './ForbiddenPage.css';

export const ForbiddenPage = () => {
    return (
        <main className="forbidden-page">
            <div className="forbidden-page__content">
                <span className="forbidden-page__code">
                    403
                </span>

                <h1>Acesso não permitido</h1>

                <p>
                    Você não possui permissão para acessar
                    este recurso.
                    Entre em contato com o administrador
                    caso precise de acesso.
                </p>

                <Link
                    to="/"
                    className="btn btn--primary forbidden-page__action"
                >
                    Voltar ao início
                </Link>
            </div>
        </main>
    );
};