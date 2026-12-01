
import {
    matchPath,
    Outlet,
    useLocation,
} from 'react-router-dom';

import { useSecurity } from './useSecurity';
import { SecurityLoading } from './SecurityLoading';
import { UnavailablePage } from '../pages/UnavailablePage';

const anonymousPaths = [
    '/login',
    '/forgot-password',
    '/reset-password',
];

export const SecurityRouter = () => {
    const { status } = useSecurity();
    const location = useLocation();

    if (status === 'initializing') {
        return <SecurityLoading />;
    }

    const isAnonymousPath = anonymousPaths.some((path) =>
        matchPath({ path, end: false }, location.pathname),
    );

    if (status === 'error' && !isAnonymousPath) {
        return <UnavailablePage />;
    }

    return <Outlet />;
};
