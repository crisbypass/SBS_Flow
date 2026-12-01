import {
    isRouteErrorResponse,
    Link,
    useRouteError,
} from 'react-router-dom';

import { Button } from '../components/ui/Button/Button';

import './ErrorPage.css';

interface ErrorContent {
    code: number;
    title: string;
    message: string;
}

const getErrorContent = (error: unknown): ErrorContent => {
    if (isRouteErrorResponse(error)) {
        switch (error.status) {
            case 403:
                return {
                    code: 403,
                    title: 'Acesso não permitido.',
                    message:
                        'Você não possui permissão para acessar este recurso.',
                };

            case 404:
                return {
                    code: 404,
                    title: 'Página não encontrada.',
                    message:
                        'O endereço informado não corresponde a uma página disponível.',
                };
        }
    }

    return {
        code: 500,
        title: 'Ops! Algo deu errado.',
        message:
            'Não foi possível concluir sua solicitação. Tente novamente em alguns instantes.',
    };
};

export const ErrorPage = () => {
    const error = useRouteError();
    const { code, title, message } = getErrorContent(error);

    return (
        <main className="error-page">
            <div className="error-page__content">
                <span className="error-page__code">
                    {code}
                </span>

                <h1>{title}</h1>

                <p>{message}</p>

                <Button
                    variant="primary"
                    className="error-page__action"                    
                >
                    <Link to="/">Voltar ao início</Link>
                </Button>
            </div>
        </main>
    );
};