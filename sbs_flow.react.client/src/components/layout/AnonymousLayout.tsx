import { Outlet } from 'react-router-dom';

import { useSecurity } from '../../security/useSecurity';
import { Alert } from '../ui/Alert/Alert';

import './AnonymousLayout.css';

export const AnonymousLayout = () => {
    const { status } = useSecurity();

    return (
        <main className="anonymous-layout">
            <div className="anonymous-layout__container">
                <div className="anonymous-layout__brand">
                    <span className="anonymous-layout__brand-name">
                        SBS Flow
                    </span>

                    <span className="anonymous-layout__brand-subtitle">
                        Sistema de gestão
                    </span>
                </div>

                {status === 'error' && (
                    <div className="anonymous-layout__availability-message">
                        <Alert
                            variant="warning"
                            title="Serviço temporariamente indisponível"
                        >
                            Algumas operações podem não funcionar.
                        </Alert>
                    </div>
                )}

                <div className="anonymous-layout__content">
                    <Outlet />
                </div>

                <footer className="anonymous-layout__footer">
                    Protótipo SBS Flow
                </footer>
            </div>
        </main>
    );
};