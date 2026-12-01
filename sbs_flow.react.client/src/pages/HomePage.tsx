import { Link } from 'react-router-dom';
import {
    ArrowRight,
    ClipboardList,
    Clock3,
    Receipt,
    Users,
} from 'lucide-react';

import { useSecurity } from '../security/useSecurity';

import './HomePage.css';

export const HomePage = () => {
    const { userName, can } = useSecurity();

    const displayName = userName ?? 'Usuário';

    return (
        <main className="home-page">
            <header className="home-page__welcome">
                <div>
                    <span className="home-page__eyebrow">
                        SBS FLOW · VISÃO GERAL
                    </span>

                    <h1>Olá, {displayName}!</h1>

                    <p>
                        Bem-vindo ao SBS Flow. Aqui você acompanha
                        e gerencia suas operações.
                    </p>
                </div>
            </header>

            <section className="home-page__section">
                <div className="home-page__section-heading">
                    <h2>Acesso rápido</h2>
                    <p>
                        Acesse as principais funcionalidades do sistema.
                    </p>
                </div>

                <div className="home-page__quick-access">
                    <Link
                        to="/customers"
                        className="home-page__access-card"
                    >
                        <span className="home-page__access-icon">
                            <Users size={25} aria-hidden="true" />
                        </span>

                        <span className="home-page__access-content">
                            <strong>Clientes</strong>
                            <span>
                                Consulte e gerencie os clientes cadastrados.
                            </span>
                        </span>

                        <span
                            className="home-page__access-arrow"
                            aria-hidden="true"
                        >
                            <ArrowRight size={20} />
                        </span>
                    </Link>

                    {can('service-orders.read') && (
                        <Link
                            to="/service-orders"
                            className="home-page__access-card"
                        >
                            <span className="home-page__access-icon">
                                <ClipboardList size={25} aria-hidden="true" />
                            </span>

                            <span className="home-page__access-content">
                                <strong>Ordens de serviço</strong>
                                <span>
                                    Consulte e gerencie todas as ordens de serviço.
                                </span>
                            </span>

                            <span
                                className="home-page__access-arrow"
                                aria-hidden="true"
                            >
                                <ArrowRight size={20} />
                            </span>
                        </Link>
                    )}

                    {can('service-expenses.read') && (
                        <Link
                            to="/service-expenses"
                            className="home-page__access-card"
                        >
                            <span className="home-page__access-icon">
                                <Receipt size={25} aria-hidden="true" />
                            </span>

                            <span className="home-page__access-content">
                                <strong>Despesas de serviço</strong>
                                <span>
                                    Consulte e gerencie as despesas
                                    das ordens de serviço.
                                </span>
                            </span>

                            <span
                                className="home-page__access-arrow"
                                aria-hidden="true"
                            >
                                <ArrowRight size={20} />
                            </span>
                        </Link>
                    )}
                </div>
            </section>

            <section className="home-page__section">
                <div className="home-page__section-heading">
                    <h2>Visão operacional</h2>
                    <p>
                        Os indicadores da sua operação estarão disponíveis
                        aqui.
                    </p>
                </div>

                <div className="home-page__placeholder">
                    <span
                        className="home-page__placeholder-icon"
                        aria-hidden="true"
                    >
                        <Clock3 size={27} />
                    </span>

                    <strong>Seu resumo operacional aparecerá aqui</strong>

                    <p>
                        Em breve, você poderá acompanhar clientes,
                        ordens de serviço e despesas em um só lugar.
                    </p>
                </div>
            </section>
        </main>
    );
};
