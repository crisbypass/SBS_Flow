import type { ReactNode } from 'react';

import {
    AlertCircle,
    CheckCircle,
    Info,
    AlertTriangle,
} from 'lucide-react';

import './Alert.css';

type AlertVariant = 'success' | 'error' | 'warning' | 'info';

interface AlertProps {
    variant?: AlertVariant;
    title?: string;
    children: ReactNode;
}

const icons = {
    success: CheckCircle,
    error: AlertCircle,
    warning: AlertTriangle,
    info: Info,
};

export const Alert = ({
    variant = 'info',
    title,
    children,
}: AlertProps) => {
    const Icon = icons[variant];

    return (
        <div
            className={`alert alert--${variant}`}
            role={variant === 'error' ? 'alert' : 'status'}
        >
            <Icon
                className="alert__icon"
                size={20}
                aria-hidden="true"
            />

            <div className="alert__content">
                {title && (
                    <strong className="alert__title">
                        {title}
                    </strong>
                )}

                <div className="alert__message">
                    {children}
                </div>
            </div>
        </div>
    );
};