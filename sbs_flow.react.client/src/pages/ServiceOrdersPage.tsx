
import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import {
    Pencil,
    Plus,
    ReceiptText,
    Trash2,
} from 'lucide-react';

import {
    ServiceOrderStatus,
} from '../core/api/generated/models';

import type {
    CreateServiceOrderCommand,
    ServiceOrderDTO,
    UpdateServiceOrderCommand,
} from '../core/api/generated/models';

import { getServiceOrders as createServiceOrdersApi } from '../core/api/generated/endpoints';

import { ServiceOrderFormModal } from '../components/service-orders/ServiceOrderFormModal';
import { ConfirmDialog } from '../components/common/ConfirmDialog';

import { Alert } from '../components/ui/Alert/Alert';
import { Button } from '../components/ui/Button/Button';
import { DataTable } from '../components/ui/DataTable/DataTable';
import type { DataTableColumn } from '../components/ui/DataTable/DataTable';
import { EmptyState } from '../components/ui/EmptyState/EmptyState';
import { IconButton } from '../components/ui/IconButton/IconButton';
import { Loading } from '../components/ui/Loading/Loading';
import { PageHeader } from '../components/ui/PageHeader/PageHeader';

import './ServiceOrdersPage.css';

const PAGE_SIZE = 10;
const serviceOrdersApi = createServiceOrdersApi();

const currencyFormatter = new Intl.NumberFormat('pt-BR', {
    style: 'currency',
    currency: 'BRL',
});

const formatAmount = (amount: number | string | null): string => {
    if (amount === null) return '—';

    const value = Number(amount);

    return Number.isFinite(value)
        ? currencyFormatter.format(value)
        : '—';
};

const formatDateTime = (date?: string | null): string => {
    if (!date) return '—';

    const parsedDate = new Date(date);

    if (!Number.isFinite(parsedDate.getTime())) return '—';

    return parsedDate.toLocaleString('pt-BR', {
        dateStyle: 'short',
        timeStyle: 'short',
    });
};

const getStatusLabel = (status: string): string => {
    switch (status) {
        case ServiceOrderStatus.Pending:
            return 'Pendente';

        case ServiceOrderStatus.InProgress:
            return 'Em andamento';

        case ServiceOrderStatus.Completed:
            return 'Concluída';

        case ServiceOrderStatus.Cancelled:
            return 'Cancelada';

        default:
            return status;
    }
};

const getStatusClassName = (status: string): string => {
    switch (status) {
        case ServiceOrderStatus.Pending:
            return 'service-orders-page__status--pending';

        case ServiceOrderStatus.InProgress:
            return 'service-orders-page__status--in-progress';

        case ServiceOrderStatus.Completed:
            return 'service-orders-page__status--completed';

        case ServiceOrderStatus.Cancelled:
            return 'service-orders-page__status--cancelled';

        default:
            return 'service-orders-page__status--unknown';
    }
};

export const ServiceOrdersPage = () => {
    const { customerId, serviceOrderId } = useParams<{
        customerId?: string;
        serviceOrderId?: string;
    }>();

    const navigate = useNavigate();

    const isSingleServiceOrder = Boolean(serviceOrderId);
    const isCustomerContext = Boolean(customerId);

    const [serviceOrders, setServiceOrders] = useState<ServiceOrderDTO[]>([]);
    const [currentPage, setCurrentPage] = useState(1);
    const [totalCount, setTotalCount] = useState(0);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [reloadKey, setReloadKey] = useState(0);

    const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
    const [selectedServiceOrder, setSelectedServiceOrder] =
        useState<ServiceOrderDTO | undefined>();

    const [serviceOrderToDelete, setServiceOrderToDelete] =
        useState<ServiceOrderDTO | null>(null);
    const [isDeleting, setIsDeleting] = useState(false);
    const [deleteError, setDeleteError] = useState<string | null>(null);

    useEffect(() => {
        let ignore = false;

        const loadServiceOrders = async () => {
            setIsLoading(true);
            setError(null);

            try {
                if (serviceOrderId) {
                    const result =
                        await serviceOrdersApi.getServiceOrdersId(serviceOrderId);

                    if (ignore) return;

                    setServiceOrders(result.data ? [result.data] : []);
                    setTotalCount(result.data ? 1 : 0);
                } else {
                    const result = await serviceOrdersApi.getServiceOrders({
                        Id: customerId,
                        Page: currentPage,
                        PageSize: PAGE_SIZE,
                    });

                    if (ignore) return;

                    setServiceOrders(result.data.items ?? []);
                    setTotalCount(Number(result.data.totalCount ?? 0));
                }
            } catch {
                if (ignore) return;

                setError(
                    serviceOrderId
                        ? 'Não foi possível carregar a ordem de serviço.'
                        : 'Não foi possível carregar as ordens de serviço.',
                );
            } finally {
                if (!ignore) {
                    setIsLoading(false);
                }
            }
        };

        void loadServiceOrders();

        return () => {
            ignore = true;
        };
    }, [customerId, serviceOrderId, currentPage, reloadKey]);

    const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

    const backCustomerId = serviceOrderId
        ? !isLoading && !error
            ? serviceOrders[0]?.customerId
            : undefined
        : customerId;

    const handlePageChange = (page: number) => {
        if (page < 1 || page > totalPages) return;

        setCurrentPage(page);
    };

    const handleRetry = () => {
        setReloadKey(value => value + 1);
    };

    const handleBack = () => {
        if (backCustomerId) {
            navigate(`/customers/${backCustomerId}`);
        }
    };

    const handleCreate = async (command: CreateServiceOrderCommand) => {
        await serviceOrdersApi.postServiceOrders(command);

        closeFormModal();

        if (currentPage === 1) {
            setReloadKey(value => value + 1);
        } else {
            setIsLoading(true);
            setError(null);
            setCurrentPage(1);
        }
    };

    const handleUpdate = async (command: UpdateServiceOrderCommand) => {
        await serviceOrdersApi.putServiceOrdersId(command.id, command);
        closeFormModal();
        setReloadKey(value => value + 1);
    };

    const handleDelete = async () => {
        if (!serviceOrderToDelete || isDeleting) return;

        setIsDeleting(true);
        setDeleteError(null);

        try {
            await serviceOrdersApi.deleteServiceOrdersId(
                serviceOrderToDelete.id,
            );

            setServiceOrderToDelete(null);

            if (isSingleServiceOrder) {
                navigate(`/service-orders/${serviceOrderToDelete.customerId}`);
                return;
            }

            if (serviceOrders.length === 1 && currentPage > 1) {
                setIsLoading(true);
                setError(null);
                setCurrentPage(page => page - 1);
            } else {
                setReloadKey(value => value + 1);
            }
        } catch {
            setDeleteError(
                'Não foi possível excluir a ordem de serviço. Tente novamente.',
            );
        } finally {
            setIsDeleting(false);
        }
    };

    const openCreateModal = () => {
        setSelectedServiceOrder(undefined);
        setIsCreateModalOpen(true);
    };

    const openEditModal = (serviceOrder: ServiceOrderDTO) => {
        setSelectedServiceOrder(serviceOrder);
        setIsCreateModalOpen(true);
    };

    const closeFormModal = () => {
        setIsCreateModalOpen(false);
        setSelectedServiceOrder(undefined);
    };

    const openDeleteDialog = (serviceOrder: ServiceOrderDTO) => {
        setDeleteError(null);
        setServiceOrderToDelete(serviceOrder);
    };

    const closeDeleteDialog = () => {
        if (isDeleting) return;

        setServiceOrderToDelete(null);
        setDeleteError(null);
    };

    const handleOpenExpenses = (serviceOrder: ServiceOrderDTO) => {
        navigate(`/service-expenses/${serviceOrder.id}`);
    };

    const columns: DataTableColumn<ServiceOrderDTO>[] = [
        {
            key: 'number',
            label: 'Número',
            header: 'Número',
            render: serviceOrder => (
                <span className="service-orders-page__number">
                    {serviceOrder.number}
                </span>
            ),
        },
        {
            key: 'description',
            label: 'Descrição',
            header: 'Descrição',
            render: serviceOrder => (
                <div className="service-orders-page__description">
                    <strong>{serviceOrder.description}</strong>

                    {serviceOrder.location && (
                        <span>{serviceOrder.location}</span>
                    )}
                </div>
            ),
        },
        {
            key: 'scheduledAt',
            label: 'Agendamento',
            header: 'Agendamento',
            render: serviceOrder =>
                formatDateTime(serviceOrder.scheduledAt),
        },
        {
            key: 'status',
            label: 'Status',
            header: 'Status',
            render: serviceOrder => (
                <span
                    className={[
                        'service-orders-page__status',
                        getStatusClassName(serviceOrder.status),
                    ].join(' ')}
                >
                    {getStatusLabel(serviceOrder.status)}
                </span>
            ),
        },
        {
            key: 'estimatedAmount',
            label: 'Valor estimado',
            header: 'Valores',
            headerColSpan: 1,
            render: serviceOrder =>
                formatAmount(serviceOrder.estimatedAmount),
        },
        {
            key: 'finalAmount',
            label: 'Valor final',
            header: '',
            render: serviceOrder =>
                formatAmount(serviceOrder.finalAmount),
        },
        {
            key: 'actions',
            label: 'Ações',
            header: 'Ações',
            align: 'right',
            render: serviceOrder => (
                <div className="service-orders-page__actions">
                    <IconButton
                        icon={<ReceiptText size={18} />}
                        label={`Despesas da ordem de serviço ${serviceOrder.number}`}
                        onClick={() => handleOpenExpenses(serviceOrder)}
                    />

                    <IconButton
                        icon={<Pencil size={18} />}
                        label={`Editar ordem de serviço ${serviceOrder.number}`}
                        onClick={() => openEditModal(serviceOrder)}
                    />

                    <IconButton
                        icon={<Trash2 size={18} />}
                        label={`Excluir ordem de serviço ${serviceOrder.number}`}
                        variant="danger"
                        onClick={() => openDeleteDialog(serviceOrder)}
                    />
                </div>
            ),
        },
    ];

    return (
        <main className="service-orders-page">
            <PageHeader
                title="Ordens de serviço"
                description={
                    isSingleServiceOrder
                        ? 'Visualize e gerencie a ordem de serviço selecionada.'
                        : isCustomerContext
                            ? 'Gerencie as ordens de serviço deste cliente.'
                            : 'Gerencie todas as ordens de serviço.'
                }
                onBack={backCustomerId ? handleBack : undefined}
                backLabel="Voltar para cliente"
                actions={
                    <Button
                        onClick={openCreateModal}
                        disabled={!customerId || isSingleServiceOrder}
                    >
                        <Plus size={18} />
                        Nova ordem de serviço
                    </Button>
                }
            />

            <section className="service-orders-page__content">
                {deleteError && (
                    <div className="service-orders-page__delete-error">
                        <Alert
                            variant="error"
                            title={deleteError}
                        >
                            Verifique a operação e tente novamente.
                        </Alert>
                    </div>
                )}

                {isLoading ? (
                    <div className="service-orders-page__feedback">
                        <Loading label="Carregando ordens de serviço..." />
                    </div>
                ) : error ? (
                    <div className="service-orders-page__feedback">
                        <Alert variant="error" title={error}>
                            <Button
                                variant="secondary"
                                size="small"
                                onClick={handleRetry}
                            >
                                Tentar novamente
                            </Button>
                        </Alert>
                    </div>
                ) : serviceOrders.length === 0 ? (
                    <EmptyState
                        icon={<ReceiptText size={28} />}
                        title="Nenhuma ordem de serviço encontrada"
                        description={
                            isSingleServiceOrder
                                ? 'A ordem de serviço solicitada não foi encontrada.'
                                : isCustomerContext
                                    ? 'Ainda não existem ordens de serviço cadastradas para este cliente.'
                                    : 'Ainda não existem ordens de serviço cadastradas.'
                        }
                    />
                ) : (
                    <>
                        <div className="service-orders-page__summary">
                            <span>
                                {totalCount === 1
                                    ? '1 ordem de serviço cadastrada'
                                    : `${totalCount} ordens de serviço cadastradas`}
                            </span>

                            {!isSingleServiceOrder && (
                                <span>
                                    Página {currentPage} de {totalPages}
                                </span>
                            )}
                        </div>

                        <DataTable
                            data={serviceOrders}
                            columns={columns}
                            getRowKey={serviceOrder => serviceOrder.id}
                            ariaLabel="Lista de ordens de serviço"
                            className="service-orders-page__data-table"
                        />

                        {!isSingleServiceOrder && totalPages > 1 && (
                            <nav
                                className="service-orders-page__pagination"
                                aria-label="Paginação das ordens de serviço"
                            >
                                <Button
                                    variant="secondary"
                                    size="small"
                                    onClick={() =>
                                        handlePageChange(currentPage - 1)
                                    }
                                    disabled={currentPage === 1}
                                >
                                    Anterior
                                </Button>

                                <span>
                                    Página {currentPage} de {totalPages}
                                </span>

                                <Button
                                    variant="secondary"
                                    size="small"
                                    onClick={() =>
                                        handlePageChange(currentPage + 1)
                                    }
                                    disabled={currentPage === totalPages}
                                >
                                    Próxima
                                </Button>
                            </nav>
                        )}
                    </>
                )}
            </section>

            {isCreateModalOpen && customerId && (
                <ServiceOrderFormModal
                    customerId={customerId}
                    serviceOrder={selectedServiceOrder}
                    onClose={closeFormModal}
                    onCreate={handleCreate}
                    onUpdate={handleUpdate}
                />
            )}

            {serviceOrderToDelete && (
                <ConfirmDialog
                    title="Excluir ordem de serviço"
                    message={`Tem certeza de que deseja excluir a ordem de serviço ${serviceOrderToDelete.number}?`}
                    confirmText="Excluir"
                    isLoading={isDeleting}
                    onConfirm={handleDelete}
                    onCancel={closeDeleteDialog}
                />
            )}
        </main>
    );
};
