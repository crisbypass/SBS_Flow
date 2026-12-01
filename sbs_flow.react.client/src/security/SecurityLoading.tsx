import './SecurityLoading.css';

export const SecurityLoading = () => {
    return (
        <main
            className="security-loading"
            role="status"
            aria-live="polite"
        >
            <div className="security-loading__content">
                <span
                    className="security-loading__spinner"
                    aria-hidden="true"
                />

                <h1 className="security-loading__title">
                    SBS Flow
                </h1>

                <p className="security-loading__message">
                    Preparando sua sessão...
                </p>
            </div>
        </main>
    );
};