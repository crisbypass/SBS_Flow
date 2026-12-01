
import type { ReactNode } from 'react';

import { ArrowLeft } from 'lucide-react';

import { Button } from '../Button/Button';

import './PageHeader.css';

interface PageHeaderProps {
    title: string;
    description?: string;
    onBack?: () => void;
    backLabel?: string;
    actions?: ReactNode;
}

export const PageHeader = ({
    title,
    description,
    onBack,
    backLabel = 'Voltar',
    actions,
}: PageHeaderProps) => {
    return (
        <header className="page-header">
            <div className="page-header__main">
                {onBack && (
                    <Button
                        variant="secondary"
                        size="small"
                        className="page-header__back"
                        onClick={onBack}
                    >
                        <ArrowLeft size={16} aria-hidden="true" />
                        {backLabel}
                    </Button>
                )}

                <div className="page-header__heading">
                    <h1 className="page-header__title">
                        {title}
                    </h1>

                    {description && (
                        <p className="page-header__description">
                            {description}
                        </p>
                    )}
                </div>
            </div>

            {actions && (
                <div className="page-header__actions">
                    {actions}
                </div>
            )}
        </header>
    );
};
