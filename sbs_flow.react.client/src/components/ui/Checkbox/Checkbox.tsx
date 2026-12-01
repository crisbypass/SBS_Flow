import type { InputHTMLAttributes, ReactNode } from 'react';
import './Checkbox.css';

interface CheckboxProps
    extends Omit<InputHTMLAttributes<HTMLInputElement>, 'type'> {
    children: ReactNode;
}

export const Checkbox = ({
    children,
    className = '',
    ...props
}: CheckboxProps) => {
    return (
        <label className={`form-choice ${className}`.trim()}>
            <input
                type="checkbox"
                {...props}
            />

            <span>{children}</span>
        </label>
    );
};