import type { SelectHTMLAttributes } from 'react';

import './Select.css';

interface SelectProps extends SelectHTMLAttributes<HTMLSelectElement> {
    invalid?: boolean;
}

export const Select = ({
    invalid = false,
    className = '',
    children,
    ...props
}: SelectProps) => {
    return (
        <select
            className={`form-control form-control--select ${className}`.trim()}
            aria-invalid={invalid || undefined}
            {...props}
        >
            {children}
        </select>
    );
};