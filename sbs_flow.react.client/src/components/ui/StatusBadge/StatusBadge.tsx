import type { ReactNode } from 'react';

import './StatusBadge.css';

type StatusBadgeVariant =
    | 'default'
    | 'success'
    | 'warning'
    | 'danger'
    | 'info';

interface StatusBadgeProps {
    children: ReactNode;
    variant?: StatusBadgeVariant;
}

export const StatusBadge = ({
    children,
    variant = 'default',
}: StatusBadgeProps) => {
    return (
        <span className={`status-badge status-badge--${variant}`}>
            {children}
        </span>
    );
};