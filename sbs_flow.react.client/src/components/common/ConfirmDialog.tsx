import { Button } from '../ui/Button/Button';

import './ConfirmDialog.css';

interface ConfirmDialogProps {
    title: string;
    message: string;
    confirmText?: string;
    cancelText?: string;
    isLoading?: boolean;
    onConfirm: () => void;
    onCancel: () => void;
}

export const ConfirmDialog = ({
    title,
    message,
    confirmText = 'Confirmar',
    cancelText = 'Cancelar',
    isLoading = false,
    onConfirm,
    onCancel,
}: ConfirmDialogProps) => {
    return (
        <div className="confirm-dialog__overlay">
            <section
                className="confirm-dialog"
                role="alertdialog"
                aria-modal="true"
                aria-labelledby="confirm-dialog-title"
                aria-describedby="confirm-dialog-message"
            >
                <header className="confirm-dialog__header">
                    <h2 id="confirm-dialog-title">{title}</h2>
                </header>

                <div className="confirm-dialog__content">
                    <p id="confirm-dialog-message">{message}</p>
                </div>

                <footer className="confirm-dialog__actions">
                    <Button
                        variant="secondary"
                        onClick={onCancel}
                        disabled={isLoading}
                    >
                        {cancelText}
                    </Button>

                    <Button
                        variant="danger"
                        onClick={onConfirm}
                        disabled={isLoading}
                    >
                        {isLoading ? 'Aguarde...' : confirmText}
                    </Button>
                </footer>
            </section>
        </div>
    );
};