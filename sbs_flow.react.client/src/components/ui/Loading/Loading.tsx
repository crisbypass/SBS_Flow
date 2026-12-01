import './Loading.css';

interface LoadingProps {
    label?: string;
    size?: 'small' | 'medium' | 'large';
}

export const Loading = ({
    label = 'Carregando...',
    size = 'medium',
}: LoadingProps) => {
    return (
        <div
            className={`loading loading--${size}`}
            role="status"
            aria-label={label}
        >
            <span className="loading__spinner" aria-hidden="true" />

            {label && (
                <span className="loading__label">
                    {label}
                </span>
            )}
        </div>
    );
};