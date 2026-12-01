import type { InputHTMLAttributes } from 'react';

import './Input.css';

interface InputProps extends InputHTMLAttributes<HTMLInputElement> {
    invalid?: boolean;
}

export const Input = ({
    invalid = false,
    className = '',
    ...props
}: InputProps) => {
    return (
        <input
            className={`form-control ${className}`.trim()}
            aria-invalid={invalid || undefined}
            {...props}
        />
    );
};