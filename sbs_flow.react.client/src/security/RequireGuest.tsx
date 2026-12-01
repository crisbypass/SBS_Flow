import { Navigate, Outlet, useLocation } from 'react-router-dom';

import { useSecurity } from './useSecurity';

export const RequireGuest = () => {
    const { status } = useSecurity();
    const location = useLocation();

    if (status === 'authenticated') {
        const from = location.state?.from;

        return (
            <Navigate
                to={from?.pathname ?? '/'}
                replace
            />
        );
    }

    return <Outlet />;
};