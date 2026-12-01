
import type { ReactNode } from 'react';
import './FormField.css';

interface FormFieldProps {
    id: string;
    label: string;
    children: ReactNode;
    hint?: string;
    error?: string;
    required?: boolean;
}

export const FormField = ({
    id,
    label,
    children,
    hint,
    error,
    required = false,
}: FormFieldProps) => {
    return (
        <div className="form-field">
            <label
                htmlFor={id}
                className="form-label"
            >
                {label}

                {required && (
                    <span aria-hidden="true"> *</span>
                )}
            </label>

            {children}

            {error ? (
                <span
                    className="form-error"
                    id={`${id}-error`}
                    role="alert"
                >
                    {error}
                </span>
            ) : hint ? (
                <span
                    className="form-hint"
                    id={`${id}-hint`}
                >
                    {hint}
                </span>
            ) : null}
        </div>
    );
};
