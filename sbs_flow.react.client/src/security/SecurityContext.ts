
import { createContext } from 'react';

export type SecurityStatus =
    | 'initializing'
    | 'authenticated'
    | 'unauthenticated'
    | 'error';

export interface SecurityContextValue {
    status: SecurityStatus;

    isInitialized: boolean;
    isAuthenticated: boolean;

    userName: string | null;

    accessToken: string | null;
    accessTokenExpiresAt: Date | null;

    csrfToken: string | null;
    sessionExpiresAt: Date | null;

    permissions: string[];

    initialize: () => Promise<void>;

    login: (email: string, password: string, rememberMe?: boolean) => Promise<void>;
    logout: () => Promise<void>;

    can: (permission: string) => boolean;

    sessionRenewalAt: Date | null;

    renewSession: () => Promise<boolean>;
}

export const SecurityContext =
    createContext<SecurityContextValue | null>(null);