
import { useEffect, useRef, useState } from 'react';
import { NavLink, Outlet, useNavigate } from 'react-router-dom';

import {
    ChevronDown,
    Home,
    LogOut,
    Users,
    UserRound,
    ClipboardList,
    Receipt,
} from 'lucide-react';

import { useSecurity } from '../../security/useSecurity';

import './AppLayout.css';
import { Button } from '../ui/Button/Button';

export const AppLayout = () => {
    const { status, userName, logout, can } = useSecurity();

    const navigate = useNavigate();

    const userMenuRef = useRef<HTMLDivElement>(null);

    const [isUserMenuOpen, setIsUserMenuOpen] = useState(false);
    const [isLoggingOut, setIsLoggingOut] = useState(false);

    useEffect(() => {
        if (!isUserMenuOpen) return;

        const handleClickOutside = (event: MouseEvent) => {
            if (
                userMenuRef.current &&
                !userMenuRef.current.contains(event.target as Node)
            ) {
                setIsUserMenuOpen(false);
            }
        };

        const handleEscape = (event: KeyboardEvent) => {
            if (event.key === 'Escape') {
                setIsUserMenuOpen(false);
            }
        };

        document.addEventListener('mousedown', handleClickOutside);
        document.addEventListener('keydown', handleEscape);

        return () => {
            document.removeEventListener('mousedown', handleClickOutside);
            document.removeEventListener('keydown', handleEscape);
        };
    }, [isUserMenuOpen]);

    if (status !== 'authenticated') {
        return null;
    }

    const displayName = userName ?? 'Usuário';

    const handleLogout = async () => {
        if (isLoggingOut) {
            return;
        }

        setIsLoggingOut(true);
        setIsUserMenuOpen(false);

        try {
            await logout();
        } catch {
            // A saída local será concluída mesmo se a API falhar.
        } finally {
            navigate('/login', { replace: true });
        }
    };

    const handleToggleUserMenu = () => {
        if (isLoggingOut) return;

        setIsUserMenuOpen(open => !open);
    };

    return (
        <div className="app-layout">
            <aside className="app-sidebar">
                <div className="app-sidebar__brand">
                    <span className="app-sidebar__brand-mark">S</span>
                    <span>SBS Flow</span>
                </div>

                <nav
                    className="app-sidebar__navigation"
                    aria-label="Navegação principal"
                >
                    <span className="app-sidebar__section">PRINCIPAL</span>

                    <NavLink
                        to="/"
                        end
                        className={({ isActive }) =>
                            `app-sidebar__link${isActive ? ' app-sidebar__link--active' : ''}`
                        }
                    >
                        <Home
                            className="app-sidebar__icon"
                            size={20}
                            strokeWidth={1.8}
                            aria-hidden="true"
                        />
                        <span>Início</span>
                    </NavLink>

                    {can('customers.read') && (
                        <NavLink
                            to="/customers"
                            className={({ isActive }) =>
                                `app-sidebar__link${isActive ? ' app-sidebar__link--active' : ''}`
                            }
                        >
                            <Users
                                className="app-sidebar__icon"
                                size={20}
                                strokeWidth={1.8}
                                aria-hidden="true"
                            />
                            <span>Clientes</span>
                        </NavLink>
                    )}

                    {can('service-orders.read') && (
                        <NavLink
                            to="/service-orders"
                            className={({ isActive }) =>
                                `app-sidebar__link${isActive ? ' app-sidebar__link--active' : ''}`
                            }
                        >
                            <ClipboardList
                                className="app-sidebar__icon"
                                size={20}
                                strokeWidth={1.8}
                                aria-hidden="true"
                            />
                            <span>Ordens de Serviço</span>
                        </NavLink>
                    )}

                    {can('service-expenses.read') && (
                        <NavLink
                            to="/service-expenses"
                            className={({ isActive }) =>
                                `app-sidebar__link${isActive ? ' app-sidebar__link--active' : ''}`
                            }
                        >
                            <Receipt
                                className="app-sidebar__icon"
                                size={20}
                                strokeWidth={1.8}
                                aria-hidden="true"
                            />
                            <span>Despesas</span>
                        </NavLink>
                    )}
                </nav>

                <div className="app-sidebar__footer">
                    <Button
                        variant="ghost"
                        onClick={handleLogout}
                        disabled={isLoggingOut}
                    >
                        <LogOut size={18} strokeWidth={1.8} />
                        <span>{isLoggingOut ? 'Saindo...' : 'Sair'}</span>
                    </Button>
                    <span>SBS Flow</span>
                    <span className="app-sidebar__version">Protótipo</span>
                </div>
            </aside>

            <div className="app-layout__main">
                <header className="app-header">
                    <span className="app-header__context">
                        Sistema de gestão
                    </span>

                    <div
                        className="app-header__user"
                        ref={userMenuRef}
                    >
                        <button
                            type="button"
                            className="app-header__user-button"
                            onClick={handleToggleUserMenu}
                            disabled={isLoggingOut}
                            aria-expanded={isUserMenuOpen}
                            aria-haspopup="menu"
                            aria-label={`Menu do usuário ${displayName}`}
                        >
                            <span className="app-header__avatar">
                                <UserRound
                                    size={20}
                                    strokeWidth={1.8}
                                    aria-hidden="true"
                                />
                            </span>

                            <span className="app-header__user-name">
                                {displayName}
                            </span>

                            <ChevronDown
                                className="app-header__user-chevron"
                                size={16}
                                aria-hidden="true"
                            />
                        </button>

                        {isUserMenuOpen && (
                            <div
                                className="app-header__user-menu"
                                role="menu"
                                aria-label="Menu do usuário"
                            >
                                <div className="app-header__user-menu-info">
                                    <span className="app-header__user-menu-name">
                                        {displayName}
                                    </span>
                                </div>

                                <button
                                    type="button"
                                    className="app-header__logout-button"
                                    role="menuitem"
                                    onClick={handleLogout}
                                    disabled={isLoggingOut}
                                >
                                    <LogOut
                                        size={18}
                                        strokeWidth={1.8}
                                        aria-hidden="true"
                                    />
                                    <span>
                                        {isLoggingOut ? 'Saindo...' : 'Sair'}
                                    </span>
                                </button>
                            </div>
                        )}
                    </div>
                </header>

                <div className="app-layout__content">
                    <Outlet />
                </div>
            </div>
        </div>
    );
};
