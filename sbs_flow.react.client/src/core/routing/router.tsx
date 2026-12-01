
import { createBrowserRouter } from 'react-router-dom';

import { SecurityRouter } from '../../security/SecurityRouter';

import { AppLayout } from '../../components/layout/AppLayout';
import { AnonymousLayout } from '../../components/layout/AnonymousLayout';

import { RequireAuthentication } from '../../security/RequireAuthentication';
import { RequireGuest } from '../../security/RequireGuest';
import { RequirePermission } from '../../security/RequirePermission';

import { LoginPage } from '../../pages/LoginPage';
import { HomePage } from '../../pages/HomePage';
import { CustomersPage } from '../../pages/CustomersPage';
import { ServiceOrdersPage } from '../../pages/ServiceOrdersPage';
import { ServiceExpensesPage } from '../../pages/ServiceExpensesPage';

import { ForbiddenPage } from '../../pages/ForbiddenPage';
import { ErrorPage } from '../../pages/ErrorPage';

import { ForgotPasswordPage } from '../../pages/ForgotPasswordPage';
import { ResetPasswordPage } from '../../pages/ResetPasswordPage';

export const router = createBrowserRouter([
    {
        element: <SecurityRouter />,
        errorElement: <ErrorPage />,
        children: [
            {
                element: <AnonymousLayout />,
                children: [
                    {
                        element: <RequireGuest />,
                        children: [
                            {
                                path: '/login',
                                element: <LoginPage />,
                            },
                            {
                                path: '/forgot-password',
                                element: <ForgotPasswordPage />,
                            },
                            {
                                path: '/reset-password',
                                element: <ResetPasswordPage />,
                            },
                        ],
                    },
                ],
            },
            {
                element: <RequireAuthentication />,
                children: [
                    {
                        element: <AppLayout />,
                        children: [
                            {
                                index: true,
                                element: <HomePage />,
                            },
                            {
                                element: (
                                    <RequirePermission permission="customers.read" />
                                ),
                                children: [
                                    {
                                        path: '/customers',
                                        element: <CustomersPage />,
                                    },
                                    {
                                        path: '/customers/:customerId',
                                        element: <CustomersPage />,
                                    },
                                ],
                            },
                            {
                                element: (
                                    <RequirePermission permission="service-orders.read" />
                                ),
                                children: [
                                    {
                                        path: '/service-orders',
                                        element: <ServiceOrdersPage />,
                                    },
                                    {
                                        path: '/service-orders/:customerId',
                                        element: <ServiceOrdersPage />,
                                    },
                                    {
                                        path: '/service-orders/by-id/:serviceOrderId',
                                        element: <ServiceOrdersPage />,
                                    },
                                ],
                            },
                            {
                                element: (
                                    <RequirePermission permission="service-expenses.read" />
                                ),
                                children: [
                                    {
                                        path: '/service-expenses',
                                        element: <ServiceExpensesPage />,
                                    },
                                    {
                                        path: '/service-expenses/:serviceOrderId',
                                        element: <ServiceExpensesPage />,
                                    },
                                    {
                                        path: '/service-expenses/by-id/:serviceExpenseId',
                                        element: <ServiceExpensesPage />,
                                    },
                                ],
                            },
                            {
                                path: '/forbidden',
                                element: <ForbiddenPage />,
                            },
                        ],
                    },
                ],
            },
        ],
    },
]);
