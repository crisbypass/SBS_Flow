
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';
import { X } from 'lucide-react';

import type {
    CreateCustomerCommand,
    CustomerDTO,
    UpdateCustomerCommand,
} from '../../core/api/generated/models';

import { Alert } from '../ui/Alert/Alert';
import { Button } from '../ui/Button/Button';
import { FormField } from '../ui/FormField/FormField';
import { IconButton } from '../ui/IconButton/IconButton';
import { Input } from '../ui/Input/Input';

import './CustomerFormModal.css';

const phoneRegex = /^\(\d{2}\) (?:\d{4}-\d{4}|9\d{4}-\d{4})$/;

const customerSchema = z.object({
    name: z
        .string()
        .trim()
        .min(1, 'Informe o nome do cliente.')
        .max(150, 'O nome deve ter no máximo 150 caracteres.'),

    phone: z
        .string()
        .trim()
        .min(1, 'Informe o telefone.')
        .regex(
            phoneRegex,
            'Informe um telefone válido com DDD.',
        ),

    email: z
        .email({
            error: 'Informe um e-mail válido.',
        })
        .trim()
        .min(1, 'Informe o e-mail.')
        .max(254, 'O e-mail deve ter no máximo 254 caracteres.'),
        
});

type CustomerFormInput = z.input<typeof customerSchema>;
type CustomerFormData = z.output<typeof customerSchema>;

interface CustomerFormModalProps {
    customer?: CustomerDTO;
    onClose: () => void;
    onCreate: (command: CreateCustomerCommand) => Promise<void>;
    onUpdate: (command: UpdateCustomerCommand) => Promise<void>;
}

const formatPhone = (value: string): string => {
    const digits = value.replace(/\D/g, '').slice(0, 11);

    if (digits.length === 0) return '';

    if (digits.length <= 2) {
        return `(${digits}`;
    }

    const ddd = digits.slice(0, 2);
    const number = digits.slice(2);

    if (number.length <= 4) {
        return `(${ddd}) ${number}`;
    }

    if (number.length <= 8) {
        return `(${ddd}) ${number.slice(0, 4)}-${number.slice(4)}`;
    }

    return `(${ddd}) ${number.slice(0, 5)}-${number.slice(5)}`;
};

export const CustomerFormModal = ({
    customer,
    onClose,
    onCreate,
    onUpdate,
}: CustomerFormModalProps) => {
    const [isSubmitting, setIsSubmitting] = useState(false);

    const {
        register,
        handleSubmit,
        setError,
        setValue,
        reset,
        formState: { errors },
    } = useForm<CustomerFormInput, unknown, CustomerFormData>({
        resolver: zodResolver(customerSchema),
        defaultValues: {
            name: customer?.name ?? '',
            phone: customer?.phone ?? '',
            email: customer?.email ?? '',
        },
    });

    useEffect(() => {
        reset({
            name: customer?.name ?? '',
            phone: customer?.phone ?? '',
            email: customer?.email ?? '',
        });
    }, [customer, reset]);

    const handleSave = async (data: CustomerFormData) => {
        setIsSubmitting(true);

        try {
            if (customer) {
                await onUpdate({
                    id: customer.id,
                    ...data,
                });
            } else {
                await onCreate(data);
            }

            onClose();
        } catch {
            setError('root', {
                message: `Não foi possível ${customer ? 'atualizar' : 'cadastrar'} o cliente. Tente novamente.`,
            });
        } finally {
            setIsSubmitting(false);
        }
    };

    const isEditing = Boolean(customer);

    return (
        <div
            className="customer-modal__backdrop"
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
                className="customer-modal"
                role="dialog"
                aria-modal="true"
                aria-labelledby="customer-modal-title"
            >
                <header className="customer-modal__header">
                    <div>
                        <h2 id="customer-modal-title">
                            {isEditing ? 'Editar cliente' : 'Novo cliente'}
                        </h2>

                        <p>
                            {isEditing
                                ? 'Altere os dados do cliente.'
                                : 'Preencha os dados para cadastrar um cliente.'}
                        </p>
                    </div>

                    <IconButton
                        icon={<X size={20} />}
                        label="Fechar"
                        onClick={onClose}
                        disabled={isSubmitting}
                    />
                </header>

                <form onSubmit={handleSubmit(handleSave)}>
                    <div className="customer-modal__field">
                        <FormField
                            id="customer-name"
                            label="Nome"
                            required
                            error={errors.name?.message}
                        >
                            <Input
                                id="customer-name"
                                {...register('name')}
                                maxLength={150}
                                autoFocus
                                invalid={!!errors.name}
                            />
                        </FormField>
                    </div>

                    <div className="customer-modal__field">
                        <FormField
                            id="customer-phone"
                            label="Telefone"
                            required
                            error={errors.phone?.message}
                        >
                            <Input
                                id="customer-phone"
                                {...register('phone')}
                                onChange={event => {
                                    setValue(
                                        'phone',
                                        formatPhone(event.target.value),
                                        {
                                            shouldDirty: true,
                                            shouldValidate: true,
                                        },
                                    );
                                }}
                                placeholder="(19) 99999-9999"
                                inputMode="tel"
                                maxLength={15}
                                invalid={!!errors.phone}
                            />
                        </FormField>
                    </div>

                    <div className="customer-modal__field">
                        <FormField
                            id="customer-email"
                            label="E-mail"
                            required
                            error={errors.email?.message}
                        >
                            <Input
                                id="customer-email"
                                type="email"
                                {...register('email')}
                                maxLength={254}
                                invalid={!!errors.email}
                            />
                        </FormField>
                    </div>

                    {errors.root && (
                        <div className="customer-modal__error">
                            <Alert variant="error">
                                {errors.root.message}
                            </Alert>
                        </div>
                    )}

                    <footer className="customer-modal__actions">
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
