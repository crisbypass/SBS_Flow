
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';
import { X } from 'lucide-react';

import type {
    CreateServiceExpenseCommand,
    ServiceExpenseDTO,
    UpdateServiceExpenseCommand,
} from '../../core/api/generated/models';

import { Alert } from '../ui/Alert/Alert';
import { Button } from '../ui/Button/Button';
import { FormField } from '../ui/FormField/FormField';
import { IconButton } from '../ui/IconButton/IconButton';
import { Input } from '../ui/Input/Input';

import './ServiceExpenseFormModal.css';

const serviceExpenseSchema = z.object({
    description: z
        .string()
        .trim()
        .min(1, 'Informe a descrição.')
        .max(250, 'A descrição deve ter no máximo 250 caracteres.'),

    category: z
        .string()
        .trim()
        .min(1, 'Informe a categoria.')
        .max(100, 'A categoria deve ter no máximo 100 caracteres.'),

    amount: z
        .string()
        .trim()
        .min(1, 'Informe o valor.')
        .refine(
            value => Number.isFinite(Number(value.replace(',', '.'))),
            'Informe um valor válido.',
        ),

    incurredAt: z
        .string()
        .min(1, 'Informe a data da despesa.'),
});

type ServiceExpenseFormInput = z.input<typeof serviceExpenseSchema>;
type ServiceExpenseFormData = z.output<typeof serviceExpenseSchema>;

interface ServiceExpenseFormModalProps {
    serviceOrderId: string;
    expense?: ServiceExpenseDTO;
    onClose: () => void;
    onCreate: (command: CreateServiceExpenseCommand) => Promise<void>;
    onUpdate: (command: UpdateServiceExpenseCommand) => Promise<void>;
}

const getDateInputValue = (date?: string): string => {
    if (!date) return '';

    // Mantém a parte da data do ISO recebido, sem conversão de timezone.
    return date.slice(0, 10);
};

export const ServiceExpenseFormModal = ({
    serviceOrderId,
    expense,
    onClose,
    onCreate,
    onUpdate,
}: ServiceExpenseFormModalProps) => {
    const [isSubmitting, setIsSubmitting] = useState(false);

    const {
        register,
        handleSubmit,
        setError,
        setValue,
        reset,
        formState: { errors },
    } = useForm<ServiceExpenseFormInput, unknown, ServiceExpenseFormData>({
        resolver: zodResolver(serviceExpenseSchema),
        defaultValues: {
            description: expense?.description ?? '',
            category: expense?.category ?? '',
            amount: expense?.amount?.toString() ?? '',
            incurredAt: getDateInputValue(expense?.incurredAt),
        },
    });

    useEffect(() => {
        reset({
            description: expense?.description ?? '',
            category: expense?.category ?? '',
            amount: expense?.amount?.toString() ?? '',
            incurredAt: getDateInputValue(expense?.incurredAt),
        });
    }, [expense, reset]);

    const handleSave = async (data: ServiceExpenseFormData) => {
        setIsSubmitting(true);

        try {
            const amount = Number(data.amount.replace(',', '.'));

            if (expense) {
                await onUpdate({
                    id: expense.id,
                    description: data.description,
                    category: data.category,
                    amount,
                    incurredAt: data.incurredAt,
                });
            } else {
                await onCreate({
                    serviceOrderId,
                    description: data.description,
                    category: data.category,
                    amount,
                    incurredAt: data.incurredAt,
                });
            }

            onClose();
        } catch {
            setError('root', {
                message: `Não foi possível ${expense ? 'atualizar' : 'cadastrar'} a despesa. Tente novamente.`,
            });
        } finally {
            setIsSubmitting(false);
        }
    };

    const isEditing = Boolean(expense);

    return (
        <div
            className="service-expense-modal__backdrop"
            onMouseDown={event => {
                if (
                    event.target === event.currentTarget &&
                    !isSubmitting
                ) {
                    onClose();
                }
            }}
        >
            <section
                className="service-expense-modal"
                role="dialog"
                aria-modal="true"
                aria-labelledby="service-expense-modal-title"
            >
                <header className="service-expense-modal__header">
                    <div>
                        <h2 id="service-expense-modal-title">
                            {isEditing
                                ? 'Editar despesa'
                                : 'Nova despesa'}
                        </h2>

                        <p>
                            {isEditing
                                ? 'Altere os dados da despesa.'
                                : 'Preencha os dados da despesa da ordem de serviço.'}
                        </p>
                    </div>

                    <IconButton
                        icon={<X size={18} />}
                        label="Fechar"
                        onClick={onClose}
                        disabled={isSubmitting}
                    />
                </header>

                <form onSubmit={handleSubmit(handleSave)}>
                    <div className="service-expense-modal__field">
                        <FormField
                            id="service-expense-description"
                            label="Descrição"
                            required
                            error={errors.description?.message}
                        >
                            <Input
                                id="service-expense-description"
                                {...register('description')}
                                maxLength={250}
                                autoFocus
                                invalid={!!errors.description}
                            />
                        </FormField>
                    </div>

                    <div className="service-expense-modal__field">
                        <FormField
                            id="service-expense-category"
                            label="Categoria"
                            required
                            error={errors.category?.message}
                        >
                            <Input
                                id="service-expense-category"
                                {...register('category')}
                                maxLength={100}
                                invalid={!!errors.category}
                            />
                        </FormField>
                    </div>

                    <div className="service-expense-modal__row">
                        <div className="service-expense-modal__field">
                            <FormField
                                id="service-expense-amount"
                                label="Valor"
                                required
                                error={errors.amount?.message}
                            >
                                <Input
                                    id="service-expense-amount"
                                    type="text"
                                    inputMode="decimal"
                                    placeholder="0,00"
                                    {...register('amount')}
                                    onChange={event => {
                                        const value = event.target.value
                                            .replace(/[^\d.,-]/g, '')
                                            .replace(',', '.');

                                        setValue('amount', value, {
                                            shouldDirty: true,
                                            shouldValidate: true,
                                        });
                                    }}
                                    invalid={!!errors.amount}
                                />
                            </FormField>
                        </div>

                        <div className="service-expense-modal__field">
                            <FormField
                                id="service-expense-date"
                                label="Data"
                                required
                                error={errors.incurredAt?.message}
                            >
                                <Input
                                    id="service-expense-date"
                                    type="date"
                                    {...register('incurredAt')}
                                    invalid={!!errors.incurredAt}
                                />
                            </FormField>
                        </div>
                    </div>

                    {errors.root && (
                        <div className="service-expense-modal__root-error">
                            <Alert
                                variant="error"
                                title="Não foi possível salvar"
                            >
                                {errors.root.message}
                            </Alert>
                        </div>
                    )}

                    <footer className="service-expense-modal__actions">
                        <Button
                            type="button"
                            variant="secondary"
                            onClick={onClose}
                            disabled={isSubmitting}
                        >
                            Cancelar
                        </Button>

                        <Button
                            type="submit"
                            variant="primary"
                            disabled={isSubmitting}
                        >
                            {isSubmitting
                                ? 'Salvando...'
                                : isEditing
                                    ? 'Salvar alterações'
                                    : 'Cadastrar'}
                        </Button>
                    </footer>
                </form>
            </section>
        </div>
    );
};
