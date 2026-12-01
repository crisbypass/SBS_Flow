
import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { ClipboardList, Pencil, Plus, Trash2, Users } from 'lucide-react';

import { getCustomers as createCustomersApi } from '../core/api/generated/endpoints';
import type {
    CreateCustomerCommand,
    CustomerDTO,
    UpdateCustomerCommand,
} from '../core/api/generated/models';

import { CustomerFormModal } from '../components/customers/CustomerFormModal';
import { ConfirmDialog } from '../components/common/ConfirmDialog';

import { Alert } from '../components/ui/Alert/Alert';
import { Button } from '../components/ui/Button/Button';
import { DataTable } from '../components/ui/DataTable/DataTable';
import type { DataTableColumn } from '../components/ui/DataTable/DataTable';
import { EmptyState } from '../components/ui/EmptyState/EmptyState';
import { IconButton } from '../components/ui/IconButton/IconButton';
import { Loading } from '../components/ui/Loading/Loading';
import { PageHeader } from '../components/ui/PageHeader/PageHeader';

import './CustomersPage.css';

const PAGE_SIZE = 10;
const customersApi = createCustomersApi();

export const CustomersPage = () => {
    const navigate = useNavigate();
    const { customerId } = useParams<{ customerId?: string }>();

    const isSingleCustomer = Boolean(customerId);

    const [customers, setCustomers] = useState<CustomerDTO[]>([]);
    const [currentPage, setCurrentPage] = useState(1);
    const [totalCount, setTotalCount] = useState(0);

    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [reloadKey, setReloadKey] = useState(0);

    const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
    const [selectedCustomer, setSelectedCustomer] = useState<CustomerDTO | null>(null);

    const [customerToDelete, setCustomerToDelete] = useState<CustomerDTO | null>(null);
    const [isDeleting, setIsDeleting] = useState(false);
    const [deleteError, setDeleteError] = useState<string | null>(null);

    useEffect(() => {
        let ignore = false;

        const loadCustomers = async () => {
            setIsLoading(true);
            setError(null);

            try {
                if (customerId) {
                    const response = await customersApi.getCustomersId(customerId);

                    if (ignore) return;

                    setCustomers(response.data ? [response.data] : []);
                    setTotalCount(response.data ? 1 : 0);
                } else {
                    const response = await customersApi.getCustomers({
                        Page: currentPage,
                        PageSize: PAGE_SIZE,
                    });

                    if (ignore) return;

                    setCustomers(response.data.items ?? []);
                    setTotalCount(Number(response.data.totalCount ?? 0));
                }
            } catch {
                if (ignore) return;

                setError(
                    customerId
                        ? 'Não foi possível carregar o cliente.'
                        : 'Não foi possível carregar os clientes.',
                );
            } finally {
                if (!ignore) {
                    setIsLoading(false);
                }
            }
        };

        void loadCustomers();

        return () => {
            ignore = true;
        };
    }, [customerId, currentPage, reloadKey]);

    const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

    const handlePageChange = (page: number) => {
        if (page < 1 || page > totalPages) return;

        setIsLoading(true);
        setError(null);
        setCurrentPage(page);
    };

    const handleRetry = () => {
        setReloadKey(current => current + 1);
    };

    const handleCreate = async (data: CreateCustomerCommand) => {
        await customersApi.postCustomers(data);

        setIsCreateModalOpen(false);

        if (isSingleCustomer) {
            navigate('/customers');
            setCurrentPage(1);
            return;
        }

        if (currentPage !== 1) {
            setIsLoading(true);
            setError(null);
            setCurrentPage(1);
        } else {
            setReloadKey(current => current + 1);
        }
    };

    const handleUpdate = async (data: UpdateCustomerCommand) => {
        await customersApi.putCustomersId(data.id, data);

        setSelectedCustomer(null);
        setReloadKey(current => current + 1);
    };

    const handleDelete = async () => {
        if (!customerToDelete || isDeleting) return;

        setIsDeleting(true);
        setDeleteError(null);

        try {
            await customersApi.deleteCustomersId(customerToDelete.id);

            setCustomerToDelete(null);

            if (isSingleCustomer) {
                navigate('/customers');
                setCurrentPage(1);
                return;
            }

            if (customers.length === 1 && currentPage > 1) {
                setIsLoading(true);
                setError(null);
                setCurrentPage(page => page - 1);
            } else {
                setReloadKey(current => current + 1);
            }
        } catch {
            setDeleteError('Não foi possível excluir o cliente.');
        } finally {
            setIsDeleting(false);
        }
    };

    const handleOpenCreate = () => {
        setIsCreateModalOpen(true);
    };

    const handleCloseCreate = () => {
        setIsCreateModalOpen(false);
    };

    const handleEdit = (customer: CustomerDTO) => {
        setSelectedCustomer(customer);
    };

    const handleCloseEdit = () => {
        setSelectedCustomer(null);
    };

    const handleOpenDelete = (customer: CustomerDTO) => {
        setDeleteError(null);
        setCustomerToDelete(customer);
    };

    const handleCloseDelete = () => {
        if (isDeleting) return;

        setCustomerToDelete(null);
        setDeleteError(null);
    };

    const handleOpenServiceOrders = (customer: CustomerDTO) => {
        navigate(`/service-orders/${customer.id}`);
    };

    const columns: DataTableColumn<CustomerDTO>[] = [
        {
            key: 'name',
            label: 'Nome',
            header: 'Nome',
            render: customer => customer.name,
        },
        {
            key: 'phone',
            label: 'Telefone',
            header: 'Telefone',
            render: customer => customer.phone,
        },
        {
            key: 'email',
            label: 'E-mail',
            header: 'E-mail',
            render: customer => customer.email,
        },
        {
            key: 'createdAt',
            label: 'Cadastro',
            header: 'Cadastro',
            render: customer =>
                new Date(customer.createdAt).toLocaleDateString('pt-BR'),
        },
        {
            key: 'actions',
            label: 'Ações',
            header: 'Ações',
            align: 'right',
            width: '160px',
            render: customer => (
                <div className="customers-page__actions">
                    <IconButton
                        icon={<ClipboardList size={18} />}
                        label="Ordens de serviço"
                        onClick={() => handleOpenServiceOrders(customer)}
                    />

                    <IconButton
                        icon={<Pencil size={18} />}
                        label="Editar cliente"
                        onClick={() => handleEdit(customer)}
                    />

                    <IconButton
                        icon={<Trash2 size={18} />}
                        label="Excluir cliente"
                        variant="danger"
                        onClick={() => handleOpenDelete(customer)}
                    />
                </div>
            ),
        },
    ];

    const isModalOpen =
        isCreateModalOpen || selectedCustomer !== null;

    return (
        <main className="customers-page">
            <PageHeader
                title="Clientes"
                description={
                    isSingleCustomer
                        ? 'Visualize e gerencie o cliente selecionado.'
                        : 'Gerencie os clientes cadastrados.'
                }
                actions={
                    <Button onClick={handleOpenCreate}>
                        <Plus size={18} />
                        Novo cliente
                    </Button>
                }
            />

            <section className="customers-page__content">
                {isLoading ? (
                    <div className="customers-page__feedback">
                        <Loading
                            label={
                                isSingleCustomer
                                    ? 'Carregando cliente...'
                                    : 'Carregando clientes...'
                            }
                        />
                    </div>
                ) : error ? (
                    <div className="customers-page__feedback">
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
                ) : (
                    <>
                        {!isSingleCustomer && (
                            <div className="customers-page__summary">
                                {totalCount}{' '}
                                {totalCount === 1
                                    ? 'cliente cadastrado'
                                    : 'clientes cadastrados'}
                            </div>
                        )}

                        {deleteError && (
                            <Alert
                                variant="error"
                                title={deleteError}
                            >
                                Não foi possível concluir a operação.
                            </Alert>
                        )}

                        <DataTable
                            data={customers}
                            columns={columns}
                            getRowKey={customer => customer.id}
                            ariaLabel="Lista de clientes"
                            emptyState={
                                <EmptyState
                                    icon={<Users size={28} />}
                                    title="Nenhum cliente encontrado"
                                    description={
                                        isSingleCustomer
                                            ? 'O cliente solicitado não foi encontrado.'
                                            : 'Cadastre um novo cliente para começar.'
                                    }
                                />
                            }
                        />

                        {!isSingleCustomer && totalPages > 1 && (
                            <div className="customers-page__pagination">
                                <Button
                                    variant="secondary"
                                    size="small"
                                    disabled={currentPage <= 1}
                                    onClick={() => handlePageChange(currentPage - 1)}
                                >
                                    Anterior
                                </Button>

                                <span className="customers-page__page-info">
                                    Página {currentPage} de {totalPages}
                                </span>

                                <Button
                                    variant="secondary"
                                    size="small"
                                    disabled={currentPage >= totalPages}
                                    onClick={() => handlePageChange(currentPage + 1)}
                                >
                                    Próxima
                                </Button>
                            </div>
                        )}
                    </>
                )}
            </section>

            {isModalOpen && (
                <CustomerFormModal
                    customer={selectedCustomer ?? undefined}
                    onClose={
                        selectedCustomer
                            ? handleCloseEdit
                            : handleCloseCreate
                    }
                    onCreate={handleCreate}
                    onUpdate={handleUpdate}
                />
            )}

            {customerToDelete && (
                <ConfirmDialog
                    title="Excluir cliente"
                    message={`Tem certeza de que deseja excluir o cliente ${customerToDelete.name}?`}
                    confirmText="Excluir"
                    isLoading={isDeleting}
                    onConfirm={handleDelete}
                    onCancel={handleCloseDelete}
                />
            )}
        </main>
    );
};
