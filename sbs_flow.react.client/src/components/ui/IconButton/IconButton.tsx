
import type { ReactNode, ButtonHTMLAttributes } from 'react';

import './IconButton.css';

type IconButtonVariant = 'default' | 'danger';

interface IconButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
    icon: ReactNode;
    label: string;
    variant?: IconButtonVariant;
}

export const IconButton = ({
    icon,
    label,
    variant = 'default',
    className = '',
    type = 'button',
    ...props
}: IconButtonProps) => {
    const variantClass =
        variant === 'danger'
            ? 'icon-button--danger'
            : '';

    return (
        <button
            type={type}
            className={`icon-button ${variantClass} ${className}`.trim()}
            title={label}
            aria-label={label}
            {...props}
        >
            {icon}
        </button>
    );
};
