import { useContext } from 'react';
import type { ReactNode } from 'react';

import { SecurityProvider } from '../../security/SecurityProvider';
import { SecurityContext } from '../../security/SecurityContext';
import { ActivityMonitor } from '../security/ActivityMonitor';

interface AppProvidersProps {
    children: ReactNode;
}

const ActivityMonitorContainer = () => {
    const security = useContext(SecurityContext);

    if (!security) {
        throw new Error(
            'ActivityMonitorContainer must be used within SecurityProvider.',
        );
    }

    return (
        <ActivityMonitor
            isAuthenticated={security.isAuthenticated}
            sessionRenewalAt={security.sessionRenewalAt}
            sessionExpiresAt={security.sessionExpiresAt}
            renewSession={security.renewSession}
            logout={security.logout}
        />
    );
};

export const AppProviders = ({
    children,
}: AppProvidersProps) => {
    return (
        <SecurityProvider>
            <ActivityMonitorContainer />
            {children}
        </SecurityProvider>
    );
};