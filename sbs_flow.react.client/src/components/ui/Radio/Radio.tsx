import type { InputHTMLAttributes, ReactNode } from 'react';

import './Radio.css';

interface RadioProps
    extends Omit<InputHTMLAttributes<HTMLInputElement>, 'type'> {
    children: ReactNode;
}

export const Radio = ({
    children,
    className = '',
    ...props
}: RadioProps) => {
    return (
        <label className={`form-choice ${className}`.trim()}>
            <input
                type="radio"
                {...props}
            />

            <span>{children}</span>
        </label>
    );
};