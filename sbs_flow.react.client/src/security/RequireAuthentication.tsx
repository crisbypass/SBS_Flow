
import { Navigate, Outlet, useLocation } from 'react-router-dom';

import { useSecurity } from './useSecurity';

export const RequireAuthentication = () => {
    const { status } = useSecurity();
    const location = useLocation();

    if (status === 'initializing' || status === 'error') {
        return null;
    }

    if (status === 'unauthenticated') {
        return (
            <Navigate
                to="/login"
                state={{ from: location }}
                replace
            />
        );
    }

    return <Outlet />;
};
