
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';
import { X } from 'lucide-react';

import type {
    CreateServiceOrderCommand,
    ServiceOrderDTO,
    UpdateServiceOrderCommand,
} from '../../core/api/generated/models';

import { Alert } from '../ui/Alert/Alert';
import { Button } from '../ui/Button/Button';
import { FormField } from '../ui/FormField/FormField';
import { IconButton } from '../ui/IconButton/IconButton';
import { Input } from '../ui/Input/Input';

import './ServiceOrderFormModal.css';

const serviceOrderSchema = z.object({
    description: z
        .string()
        .trim()
        .min(1, 'Informe a descrição.'),

    location: z
        .string()
        .trim(),

    scheduledAt: z
        .string()
        .refine(
            value => !value || Number.isFinite(new Date(value).getTime()),
            'Informe uma data válida.',
        ),

    estimatedAmount: z
        .string()
        .trim()
        .min(1, 'Informe o valor estimado.')
        .refine(
            value => Number.isFinite(Number(value.replace(',', '.'))),
            'Informe um valor válido.',
        ),
});

type ServiceOrderFormInput = z.input<typeof serviceOrderSchema>;
type ServiceOrderFormData = z.output<typeof serviceOrderSchema>;

interface ServiceOrderFormModalProps {
    customerId: string;
    serviceOrder?: ServiceOrderDTO;
    onClose: () => void;
    onCreate: (command: CreateServiceOrderCommand) => Promise<void>;
    onUpdate: (command: UpdateServiceOrderCommand) => Promise<void>;
}

const getDateTimeLocalValue = (date?: string | null): string => {
    if (!date) return '';

    const parsedDate = new Date(date);

    if (!Number.isFinite(parsedDate.getTime())) return '';

    const year = parsedDate.getFullYear();
    const month = String(parsedDate.getMonth() + 1).padStart(2, '0');
    const day = String(parsedDate.getDate()).padStart(2, '0');
    const hours = String(parsedDate.getHours()).padStart(2, '0');
    const minutes = String(parsedDate.getMinutes()).padStart(2, '0');

    return `${year}-${month}-${day}T${hours}:${minutes}`;
};

const toIsoDateTime = (date: string): string | null => {
    if (!date) return null;

    return new Date(date).toISOString();
};

export const ServiceOrderFormModal = ({
    customerId,
    serviceOrder,
    onClose,
    onCreate,
    onUpdate,
}: ServiceOrderFormModalProps) => {
    const [isSubmitting, setIsSubmitting] = useState(false);

    const {
        register,
        handleSubmit,
        setError,
        setValue,
        reset,
        formState: { errors },
    } = useForm<ServiceOrderFormInput, unknown, ServiceOrderFormData>({
        resolver: zodResolver(serviceOrderSchema),
        defaultValues: {
            description: serviceOrder?.description ?? '',
            location: serviceOrder?.location ?? '',
            scheduledAt: getDateTimeLocalValue(serviceOrder?.scheduledAt),
            estimatedAmount: serviceOrder?.estimatedAmount?.toString() ?? '',
        },
    });

    useEffect(() => {
        reset({
            description: serviceOrder?.description ?? '',
            location: serviceOrder?.location ?? '',
            scheduledAt: getDateTimeLocalValue(serviceOrder?.scheduledAt),
            estimatedAmount: serviceOrder?.estimatedAmount?.toString() ?? '',
        });
    }, [serviceOrder, reset]);

    const handleSave = async (data: ServiceOrderFormData) => {
        setIsSubmitting(true);

        try {
            const estimatedAmount = Number(
                data.estimatedAmount.replace(',', '.'),
            );

            const location = data.location || null;
            const scheduledAt = toIsoDateTime(data.scheduledAt);

            if (serviceOrder) {
                await onUpdate({
                    id: serviceOrder.id,
                    description: data.description,
                    location,
                    scheduledAt,
                    estimatedAmount,
                });
            } else {
                await onCreate({
                    customerId,
                    description: data.description,
                    location,
                    scheduledAt,
                    estimatedAmount,
                });
            }

            onClose();
        } catch {
            setError('root', {
                message: `Não foi possível ${serviceOrder ? 'atualizar' : 'cadastrar'} a ordem de serviço. Tente novamente.`,
            });
        } finally {
            setIsSubmitting(false);
        }
    };

    const isEditing = Boolean(serviceOrder);

    return (
        <div
            className="service-order-modal__backdrop"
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
                className="service-order-modal"
                role="dialog"
                aria-modal="true"
                aria-labelledby="service-order-modal-title"
            >
                <header className="service-order-modal__header">
                    <div>
                        <h2 id="service-order-modal-title">
                            {isEditing
                                ? 'Editar ordem de serviço'
                                : 'Nova ordem de serviço'}
                        </h2>

                        <p>
                            {isEditing
                                ? 'Altere os dados da ordem de serviço.'
                                : 'Preencha os dados para cadastrar uma nova ordem de serviço.'}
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
                    <div className="service-order-modal__field">
                        <FormField
                            id="service-order-description"
                            label="Descrição"
                            required
                            error={errors.description?.message}
                        >
                            <textarea
                                id="service-order-description"
                                className="form-control service-order-modal__textarea"
                                rows={3}
                                {...register('description')}
                                autoFocus
                                aria-invalid={!!errors.description}
                            />
                        </FormField>
                    </div>

                    <div className="service-order-modal__field">
                        <FormField
                            id="service-order-location"
                            label="Localização"
                            error={errors.location?.message}
                        >
                            <Input
                                id="service-order-location"
                                {...register('location')}
                                invalid={!!errors.location}
                            />
                        </FormField>
                    </div>

                    <div className="service-order-modal__row">
                        <div className="service-order-modal__field">
                            <FormField
                                id="service-order-scheduled-at"
                                label="Data agendada"
                                error={errors.scheduledAt?.message}
                            >
                                <Input
                                    id="service-order-scheduled-at"
                                    type="datetime-local"
                                    {...register('scheduledAt')}
                                    invalid={!!errors.scheduledAt}
                                />
                            </FormField>
                        </div>

                        <div className="service-order-modal__field">
                            <FormField
                                id="service-order-estimated-amount"
                                label="Valor estimado"
                                required
                                error={errors.estimatedAmount?.message}
                            >
                                <Input
                                    id="service-order-estimated-amount"
                                    type="text"
                                    inputMode="decimal"
                                    placeholder="0,00"
                                    {...register('estimatedAmount')}
                                    onChange={event => {
                                        const value = event.target.value
                                            .replace(/[^\d.,-]/g, '')
                                            .replace(',', '.');

                                        setValue('estimatedAmount', value, {
                                            shouldDirty: true,
                                            shouldValidate: true,
                                        });
                                    }}
                                    invalid={!!errors.estimatedAmount}
                                />
                            </FormField>
                        </div>
                    </div>

                    {errors.root && (
                        <div className="service-order-modal__root-error">
                            <Alert
                                variant="error"
                                title="Não foi possível salvar"
                            >
                                {errors.root.message}
                            </Alert>
                        </div>
                    )}

                    <footer className="service-order-modal__actions">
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
