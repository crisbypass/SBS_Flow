
import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';

import {
    Pencil,
    Plus,
    ReceiptText,
    Trash2,
} from 'lucide-react';

import { getServiceExpenses as createServiceExpensesApi } from '../core/api/generated/endpoints';

import type {
    CreateServiceExpenseCommand,
    ServiceExpenseDTO,
    UpdateServiceExpenseCommand,
} from '../core/api/generated/models';

import { ServiceExpenseFormModal } from '../components/service-expenses/ServiceExpenseFormModal';
import { ConfirmDialog } from '../components/common/ConfirmDialog';

import { Alert } from '../components/ui/Alert/Alert';
import { Button } from '../components/ui/Button/Button';
import { DataTable } from '../components/ui/DataTable/DataTable';
import { EmptyState } from '../components/ui/EmptyState/EmptyState';
import { IconButton } from '../components/ui/IconButton/IconButton';
import { Loading } from '../components/ui/Loading/Loading';
import { PageHeader } from '../components/ui/PageHeader/PageHeader';

import './ServiceExpensesPage.css';

const PAGE_SIZE = 10;

const serviceExpensesApi = createServiceExpensesApi();

const currencyFormatter = new Intl.NumberFormat('pt-BR', {
    style: 'currency',
    currency: 'BRL',
});

const formatAmount = (amount: number | string) =>
    currencyFormatter.format(Number(amount));

const formatDate = (date: string) => {
    const [year, month, day] = date.slice(0, 10).split('-');

    return `${day}/${month}/${year}`;
};

export const ServiceExpensesPage = () => {
    const { serviceOrderId, serviceExpenseId } = useParams<{
        serviceOrderId?: string;
        serviceExpenseId?: string;
    }>();

    const navigate = useNavigate();

    const isSingleServiceExpense = Boolean(serviceExpenseId);
    const isServiceOrderContext = Boolean(serviceOrderId);

    const [expenses, setExpenses] = useState<ServiceExpenseDTO[]>([]);
    const [currentPage, setCurrentPage] = useState(1);
    const [totalCount, setTotalCount] = useState(0);

    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [reloadKey, setReloadKey] = useState(0);

    const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
    const [selectedExpense, setSelectedExpense] =
        useState<ServiceExpenseDTO | null>(null);

    const [expenseToDelete, setExpenseToDelete] =
        useState<ServiceExpenseDTO | null>(null);
    const [isDeleting, setIsDeleting] = useState(false);
    const [deleteError, setDeleteError] = useState<string | null>(null);

    const totalPages = Math.max(
        1,
        Math.ceil(totalCount / PAGE_SIZE),
    );

    useEffect(() => {
        let ignore = false;

        const loadExpenses = async () => {
            setIsLoading(true);
            setError(null);

            try {
                if (serviceExpenseId) {
                    const result =
                        await serviceExpensesApi.getServiceExpensesId(
                            serviceExpenseId,
                        );

                    if (ignore) return;

                    setExpenses(result.data ? [result.data] : []);
                    setTotalCount(result.data ? 1 : 0);
                } else {
                    const result = await serviceExpensesApi.getServiceExpenses({
                        Id: serviceOrderId,
                        Page: currentPage,
                        PageSize: PAGE_SIZE,
                    });

                    if (ignore) return;

                    setExpenses(result.data.items ?? []);
                    setTotalCount(Number(result.data.totalCount ?? 0));
                }
            } catch {
                if (ignore) return;

                setError(
                    serviceExpenseId
                        ? 'Não foi possível carregar a despesa.'
                        : 'Não foi possível carregar as despesas.',
                );
            } finally {
                if (!ignore) {
                    setIsLoading(false);
                }
            }
        };

        void loadExpenses();

        return () => {
            ignore = true;
        };
    }, [serviceOrderId, serviceExpenseId, currentPage, reloadKey]);

    const backServiceOrderId = serviceExpenseId
        ? !isLoading && !error
            ? expenses[0]?.serviceOrderId
            : undefined
        : serviceOrderId;

    const handleBack = () => {
        if (backServiceOrderId) {
            navigate(`/service-orders/by-id/${backServiceOrderId}`);
        }
    };

    const handlePageChange = (page: number) => {
        if (page < 1 || page > totalPages) return;

        setIsLoading(true);
        setError(null);
        setCurrentPage(page);
    };

    const handleRetry = () => {
        setIsLoading(true);
        setError(null);
        setReloadKey(key => key + 1);
    };

    const handleCreateExpense = async (
        command: CreateServiceExpenseCommand,
    ) => {
        await serviceExpensesApi.postServiceExpenses(command);

        handleCloseModal();

        if (currentPage === 1) {
            setReloadKey(key => key + 1);
        } else {
            setIsLoading(true);
            setError(null);
            setCurrentPage(1);
        }
    };

    const handleUpdateExpense = async (
        command: UpdateServiceExpenseCommand,
    ) => {
        await serviceExpensesApi.putServiceExpensesId(
            command.id,
            command,
        );

        handleCloseModal();
        setReloadKey(key => key + 1);
    };

    const handleDeleteExpense = async () => {
        if (!expenseToDelete || isDeleting) return;

        setIsDeleting(true);
        setDeleteError(null);

        try {
            await serviceExpensesApi.deleteServiceExpensesId(
                expenseToDelete.id,
            );

            const deletedExpense = expenseToDelete;

            setExpenseToDelete(null);

            if (isSingleServiceExpense) {
                navigate(
                    `/service-expenses/${deletedExpense.serviceOrderId}`,
                );
                return;
            }

            if (expenses.length === 1 && currentPage > 1) {
                setIsLoading(true);
                setError(null);
                setCurrentPage(page => page - 1);
            } else {
                setReloadKey(key => key + 1);
            }
        } catch {
            setDeleteError('Não foi possível excluir a despesa.');
        } finally {
            setIsDeleting(false);
        }
    };

    const handleOpenCreateModal = () => {
        setSelectedExpense(null);
        setIsCreateModalOpen(true);
    };

    const handleOpenEditModal = (expense: ServiceExpenseDTO) => {
        setIsCreateModalOpen(false);
        setSelectedExpense(expense);
    };

    const handleCloseModal = () => {
        setIsCreateModalOpen(false);
        setSelectedExpense(null);
    };

    const handleOpenDeleteDialog = (expense: ServiceExpenseDTO) => {
        setDeleteError(null);
        setExpenseToDelete(expense);
    };

    const handleCloseDeleteDialog = () => {
        if (isDeleting) return;

        setExpenseToDelete(null);
        setDeleteError(null);
    };

    const isModalOpen =
        isCreateModalOpen || selectedExpense !== null;

    const modalServiceOrderId =
        selectedExpense?.serviceOrderId ?? serviceOrderId;

    const columns = [
        {
            key: 'description',
            label: 'Descrição',
            header: 'Descrição',
            width: '32%',
            render: (expense: ServiceExpenseDTO) => (
                <span className="service-expenses-page__expense-description">
                    {expense.description}
                </span>
            ),
        },
        {
            key: 'category',
            label: 'Categoria',
            header: 'Categoria',
            width: '22%',
            render: (expense: ServiceExpenseDTO) => expense.category,
        },
        {
            key: 'amount',
            label: 'Valor',
            header: 'Valor',
            align: 'right' as const,
            width: '16%',
            render: (expense: ServiceExpenseDTO) =>
                formatAmount(expense.amount),
        },
        {
            key: 'incurredAt',
            label: 'Data',
            header: 'Data',
            width: '16%',
            render: (expense: ServiceExpenseDTO) =>
                formatDate(expense.incurredAt),
        },
        {
            key: 'actions',
            label: 'Ações',
            header: 'Ações',
            align: 'right' as const,
            width: '14%',
            render: (expense: ServiceExpenseDTO) => (
                <div className="service-expenses-page__actions">
                    <IconButton
                        icon={<Pencil size={18} />}
                        label={`Editar despesa: ${expense.description}`}
                        onClick={() => handleOpenEditModal(expense)}
                    />

                    <IconButton
                        icon={<Trash2 size={18} />}
                        label={`Excluir despesa: ${expense.description}`}
                        variant="danger"
                        onClick={() => handleOpenDeleteDialog(expense)}
                    />
                </div>
            ),
        },
    ];

    return (
        <div className="service-expenses-page">
            <PageHeader
                title="Despesas da ordem de serviço"
                description={
                    isSingleServiceExpense
                        ? 'Visualize e gerencie a despesa selecionada.'
                        : isServiceOrderContext
                            ? 'Consulte e gerencie as despesas vinculadas a esta ordem de serviço.'
                            : 'Consulte e gerencie todas as despesas.'
                }
                onBack={backServiceOrderId ? handleBack : undefined}
                backLabel="Voltar para ordens de serviço"
                actions={
                    <Button
                        onClick={handleOpenCreateModal}
                        disabled={!serviceOrderId || isSingleServiceExpense}
                    >
                        <Plus size={18} aria-hidden="true" />
                        Nova despesa
                    </Button>
                }
            />

            <section className="service-expenses-page__content">
                {deleteError && (
                    <div className="service-expenses-page__delete-error">
                        <Alert
                            variant="error"
                            title="Não foi possível excluir a despesa"
                        >
                            {deleteError}
                        </Alert>
                    </div>
                )}

                {isLoading ? (
                    <div className="service-expenses-page__feedback">
                        <Loading label="Carregando despesas..." />
                    </div>
                ) : error ? (
                    <div className="service-expenses-page__feedback">
                        <Alert
                            variant="error"
                            title="Não foi possível carregar as despesas"
                        >
                            {error}
                        </Alert>

                        <Button
                            variant="secondary"
                            onClick={handleRetry}
                        >
                            Tentar novamente
                        </Button>
                    </div>
                ) : expenses.length === 0 ? (
                    <div className="service-expenses-page__feedback">
                        <EmptyState
                            icon={
                                <ReceiptText
                                    size={28}
                                    strokeWidth={1.5}
                                />
                            }
                            title="Nenhuma despesa cadastrada"
                            description={
                                isSingleServiceExpense
                                    ? 'A despesa solicitada não foi encontrada.'
                                    : isServiceOrderContext
                                        ? 'Quando houver despesas vinculadas a esta ordem de serviço, elas aparecerão nesta lista.'
                                        : 'Ainda não existem despesas cadastradas.'
                            }
                        />
                    </div>
                ) : (
                    <>
                        <div className="service-expenses-page__summary">
                            <span>
                                {totalCount === 1
                                    ? '1 despesa encontrada'
                                    : `${totalCount} despesas encontradas`}
                            </span>

                            {!isSingleServiceExpense && (
                                <span>
                                    Página {currentPage} de {totalPages}
                                </span>
                            )}
                        </div>

                        <DataTable
                            className="service-expenses-page__data-table"
                            data={expenses}
                            columns={columns}
                            getRowKey={expense => expense.id}
                            ariaLabel="Despesas da ordem de serviço"
                        />

                        {!isSingleServiceExpense && totalPages > 1 && (
                            <footer className="service-expenses-page__pagination">
                                <span className="service-expenses-page__page-info">
                                    Página {currentPage} de {totalPages}
                                </span>

                                <div className="service-expenses-page__pagination-actions">
                                    <Button
                                        variant="secondary"
                                        size="small"
                                        onClick={() =>
                                            handlePageChange(currentPage - 1)
                                        }
                                        disabled={currentPage <= 1}
                                    >
                                        Anterior
                                    </Button>

                                    <Button
                                        variant="secondary"
                                        size="small"
                                        onClick={() =>
                                            handlePageChange(currentPage + 1)
                                        }
                                        disabled={currentPage >= totalPages}
                                    >
                                        Próxima
                                    </Button>
                                </div>
                            </footer>
                        )}
                    </>
                )}
            </section>

            {isModalOpen && modalServiceOrderId && (
                <ServiceExpenseFormModal
                    serviceOrderId={modalServiceOrderId}
                    expense={selectedExpense ?? undefined}
                    onClose={handleCloseModal}
                    onCreate={handleCreateExpense}
                    onUpdate={handleUpdateExpense}
                />
            )}

            {expenseToDelete && (
                <ConfirmDialog
                    title="Excluir despesa"
                    message={`Deseja realmente excluir a despesa "${expenseToDelete.description}"?`}
                    confirmText="Excluir"
                    isLoading={isDeleting}
                    onConfirm={handleDeleteExpense}
                    onCancel={handleCloseDeleteDialog}
                />
            )}
        </div>
    );
};
