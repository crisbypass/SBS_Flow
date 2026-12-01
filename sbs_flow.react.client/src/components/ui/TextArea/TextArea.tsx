import type { TextareaHTMLAttributes } from 'react';

import './TextArea.css';

interface TextAreaProps extends TextareaHTMLAttributes<HTMLTextAreaElement> {
    invalid?: boolean;
}

export const TextArea = ({
    invalid = false,
    className = '',
    ...props
}: TextAreaProps) => {
    return (
        <textarea
            className={`form-control form-control--textarea ${className}`.trim()}
            aria-invalid={invalid || undefined}
            {...props}
        />
    );
};