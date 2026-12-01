import type { ButtonHTMLAttributes, ReactNode } from 'react';
import './Button.css';

type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'ghost';
type ButtonSize = 'default' | 'small' | 'large';

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
    variant?: ButtonVariant;
    size?: ButtonSize;
    block?: boolean;
    children: ReactNode;
}

export const Button = ({
    variant = 'primary',
    size = 'default',
    block = false,
    className = '',
    type = 'button',
    children,
    ...props
}: ButtonProps) => {
    const classes = [
        'btn',
        `btn--${variant}`,
        size !== 'default' ? `btn--${size}` : '',
        block ? 'btn--block' : '',
        className,
    ]
        .filter(Boolean)
        .join(' ');

    return (
        <button
            type={type}
            className={classes}
            {...props}
        >
            {children}
        </button>
    );
};