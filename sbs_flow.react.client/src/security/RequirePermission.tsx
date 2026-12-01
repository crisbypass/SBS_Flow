
import { Navigate, Outlet } from 'react-router-dom';

import { useSecurity } from './useSecurity';

interface RequirePermissionProps {
    permission: string;
}

export const RequirePermission = ({
    permission,
}: RequirePermissionProps) => {
    const { can } = useSecurity();

    if (!can(permission)) {
        return <Navigate to="/forbidden" replace />;
    }

    return <Outlet />;
};
