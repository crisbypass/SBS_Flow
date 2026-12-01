
import type { ReactNode } from 'react';

import './EmptyState.css';

interface EmptyStateProps {
    icon?: ReactNode;
    title: string;
    description?: string;
}

export const EmptyState = ({
    icon,
    title,
    description,
}: EmptyStateProps) => {
    return (
        <div className="empty-state">
            {icon && (
                <div className="empty-state__icon">
                    {icon}
                </div>
            )}

            <h2 className="empty-state__title">
                {title}
            </h2>

            {description && (
                <p className="empty-state__description">
                    {description}
                </p>
            )}
        </div>
    );
};
