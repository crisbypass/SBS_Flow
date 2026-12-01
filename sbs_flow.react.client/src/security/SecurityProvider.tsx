
import {
    useCallback,
    useEffect,
    useMemo,
    useRef,
    useState,
} from 'react';

import type { ReactNode } from 'react';
import axios from 'axios';
import { decodeJwt } from 'jose';

import type { HttpResponseHeaders } from '../core/api/http';
import type { SessionInfoDTO } from '../core/api/generated/models';

import { getAuth } from '../core/api/generated/endpoints';

import {
    setAccessTokenProvider,
    setAsyncAccessTokenProvider,
    setCsrfTokenProvider,
} from '../core/api/security-tokens';

import { tokenRenewalRetryPolicy } from '../core/resilience/retry-policy';

import {
    SecurityContext,
    type SecurityStatus,
} from './SecurityContext';

interface AccessTokenPayload {
    name?: string;
    permission?: string[];
    exp?: number;
    iat?: number;
}

interface SecurityProviderProps {
    children: ReactNode;
}

const ACCESS_TOKEN_RENEWAL_THRESHOLD = 0.1;
const SESSION_RENEWAL_THRESHOLD = 0.1;

const csrfHeaderName = import.meta.env.VITE_CSRF_HEADER_NAME;

const sessionIssuedHeaderName =
    import.meta.env.VITE_SESSION_COOKIE_ISSUED_AT_HEADER_NAME;

const sessionExpiryHeaderName =
    import.meta.env.VITE_SESSION_COOKIE_EXPIRES_AT_HEADER_NAME;

const parseDate = (value: unknown): Date | null => {
    if (typeof value !== 'string' && typeof value !== 'number') {
        return null;
    }

    const date = new Date(value);

    return Number.isNaN(date.getTime()) ? null : date;
};

const decodeAccessToken = (
    accessToken: string,
): AccessTokenPayload | null => {
    try {
        const payload = decodeJwt(accessToken);

        const name = payload[
            'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'
        ];

        return {
            name: typeof name === 'string' ? name : undefined,
            permission: Array.isArray(payload.permission)
                ? payload.permission.filter(
                    (permission): permission is string =>
                        typeof permission === 'string',
                )
                : [],
            exp: typeof payload.exp === 'number'
                ? payload.exp
                : undefined,
            iat: typeof payload.iat === 'number'
                ? payload.iat
                : undefined,
        };
    } catch {
        return null;
    }
};

const hasHttpStatus = (
    error: unknown,
    ...statuses: number[]
): boolean => {
    return (
        axios.isAxiosError(error) &&
        error.response !== undefined &&
        statuses.includes(error.response.status)
    );
};

const getHeader = (
    headers: HttpResponseHeaders,
    name: string,
): unknown => {
    return headers[name.toLowerCase()] ?? headers[name];
};

export const SecurityProvider = ({
    children,
}: SecurityProviderProps) => {
    const [status, setStatus] =
        useState<SecurityStatus>('initializing');

    const [userName, setUserName] = useState<string | null>(null);

    const [accessToken, setAccessToken] =
        useState<string | null>(null);

    const [accessTokenExpiresAt, setAccessTokenExpiresAt] =
        useState<Date | null>(null);

    const [csrfToken, setCsrfToken] =
        useState<string | null>(null);

    const [sessionIssuedAt, setSessionIssuedAt] =
        useState<Date | null>(null);

    const [sessionExpiresAt, setSessionExpiresAt] =
        useState<Date | null>(null);

    const [permissions, setPermissions] =
        useState<string[]>([]);

    const accessTokenRef = useRef<string | null>(null);
    const csrfTokenRef = useRef<string | null>(null);

    const accessTokenExpiresAtRef = useRef<Date | null>(null);
    const accessTokenLifetimeRef = useRef<number | null>(null);

    const sessionIssuedAtRef = useRef<Date | null>(null);
    const sessionExpiresAtRef = useRef<Date | null>(null);

    const renewalPromiseRef = useRef<Promise<string> | null>(null);
    const renewalAbortControllerRef = useRef<AbortController | null>(null);

    const sessionRenewalPromiseRef = useRef<Promise<boolean> | null>(null);
    const sessionRenewalAbortControllerRef =
        useRef<AbortController | null>(null);

    const initializationRef = useRef<Promise<void> | null>(null);

    // Identifies the most recent security operation.
    const securityOperationRef = useRef(0);

    const updateAccessToken = useCallback(
        (token: string | null) => {
            accessTokenRef.current = token;

            setAccessToken(token);

            if (!token) {
                accessTokenExpiresAtRef.current = null;
                accessTokenLifetimeRef.current = null;

                setAccessTokenExpiresAt(null);
                setUserName(null);
                setPermissions([]);

                return;
            }

            const payload = decodeAccessToken(token);

            setUserName(payload?.name ?? null);

            const expiresAt = payload?.exp !== undefined
                ? new Date(payload.exp * 1000)
                : null;

            accessTokenExpiresAtRef.current = expiresAt;

            accessTokenLifetimeRef.current =
                payload?.exp !== undefined &&
                    payload.iat !== undefined
                    ? (payload.exp - payload.iat) * 1000
                    : null;

            setAccessTokenExpiresAt(expiresAt);
            setPermissions(payload?.permission ?? []);
        },
        [],
    );

    const updateCsrfToken = useCallback(
        (token: string | null) => {
            csrfTokenRef.current = token;

            setCsrfToken(token);
        },
        [],
    );

    const clearSecurityState = useCallback(() => {
        updateAccessToken(null);
        updateCsrfToken(null);

        sessionIssuedAtRef.current = null;
        sessionExpiresAtRef.current = null;

        setSessionIssuedAt(null);
        setSessionExpiresAt(null);
    }, [updateAccessToken, updateCsrfToken]);

    const applySessionInfo = useCallback(
        (session: SessionInfoDTO) => {
            const issuedAt = parseDate(
                session.sessionCookieIssuedAt,
            );

            const expiresAt = parseDate(
                session.sessionCookieExpiresAt,
            );

            if (!session.antiForgeryCsrfToken) {
                throw new Error('CSRF token is missing.');
            }

            if (!session.jwtBearerToken) {
                throw new Error('Bearer token is missing.');
            }

            if (!issuedAt || !expiresAt || expiresAt <= issuedAt) {
                throw new Error('Session dates are invalid.');
            }

            const payload = decodeAccessToken(session.jwtBearerToken);

            if (
                !payload?.exp ||
                !payload.iat ||
                payload.exp <= payload.iat
            ) {
                throw new Error('Bearer token is invalid.');
            }

            updateCsrfToken(session.antiForgeryCsrfToken);
            updateAccessToken(session.jwtBearerToken);

            sessionIssuedAtRef.current = issuedAt;
            sessionExpiresAtRef.current = expiresAt;

            setSessionIssuedAt(issuedAt);
            setSessionExpiresAt(expiresAt);
        },
        [updateCsrfToken, updateAccessToken],
    );

    const applySessionHeaders = useCallback(
        (headers: HttpResponseHeaders) => {
            if (
                !csrfHeaderName ||
                !sessionIssuedHeaderName ||
                !sessionExpiryHeaderName
            ) {
                throw new Error(
                    'Security response header names are not configured.',
                );
            }

            const csrfHeader = getHeader(
                headers,
                csrfHeaderName,
            );

            const issuedHeader = getHeader(
                headers,
                sessionIssuedHeaderName,
            );

            const expiryHeader = getHeader(
                headers,
                sessionExpiryHeaderName,
            );

            if (
                typeof csrfHeader !== 'string' ||
                !csrfHeader
            ) {
                throw new Error(
                    'CSRF token header is missing from the response.',
                );
            }

            const issuedAt = parseDate(issuedHeader);
            const expiresAt = parseDate(expiryHeader);

            if (!issuedAt || !expiresAt || expiresAt <= issuedAt) {
                throw new Error(
                    'Session date headers are missing or invalid.',
                );
            }

            // Apply only after all response headers have been validated.
            updateCsrfToken(csrfHeader);

            sessionIssuedAtRef.current = issuedAt;
            sessionExpiresAtRef.current = expiresAt;

            setSessionIssuedAt(issuedAt);
            setSessionExpiresAt(expiresAt);
        },
        [updateCsrfToken],
    );

    const renewSession = useCallback(
        async (): Promise<boolean> => {
            if (sessionRenewalPromiseRef.current) {
                return sessionRenewalPromiseRef.current;
            }

            const operation = securityOperationRef.current;

            const abortController = new AbortController();

            sessionRenewalAbortControllerRef.current =
                abortController;

            const renewal = (async () => {
                const { getAuthSession } = getAuth();

                const response = await getAuthSession({
                    signal: abortController.signal,
                });

                if (abortController.signal.aborted) {
                    throw new axios.CanceledError(
                        'Session renewal canceled.',
                    );
                }

                if (operation !== securityOperationRef.current) {
                    throw new axios.CanceledError(
                        'Session renewal superseded by another security operation.',
                    );
                }

                applySessionInfo(response.data);

                setStatus('authenticated');

                return true;
            })();

            sessionRenewalPromiseRef.current = renewal;

            try {
                return await renewal;
            } catch (error) {
                if (
                    operation === securityOperationRef.current &&
                    hasHttpStatus(error, 401)
                ) {
                    clearSecurityState();
                    setStatus('unauthenticated');
                }

                throw error;
            } finally {
                if (
                    sessionRenewalPromiseRef.current === renewal
                ) {
                    sessionRenewalPromiseRef.current = null;
                }

                if (
                    sessionRenewalAbortControllerRef.current ===
                    abortController
                ) {
                    sessionRenewalAbortControllerRef.current = null;
                }
            }
        },
        [applySessionInfo, clearSecurityState],
    );

    const ensureSession = useCallback(
        async (): Promise<boolean> => {
            const issuedAt = sessionIssuedAtRef.current;
            const expiresAt = sessionExpiresAtRef.current;

            const now = Date.now();

            const sessionLifetime =
                issuedAt && expiresAt
                    ? expiresAt.getTime() - issuedAt.getTime()
                    : null;

            const sessionNeedsRenewal =
                !issuedAt ||
                !expiresAt ||
                !sessionLifetime ||
                sessionLifetime <= 0 ||
                expiresAt.getTime() - now <=
                sessionLifetime * SESSION_RENEWAL_THRESHOLD;

            if (sessionNeedsRenewal) {
                return renewSession();
            }

            return false;
        },
        [renewSession],
    );

    const renewAccessToken = useCallback(
        async (): Promise<string> => {
            if (renewalPromiseRef.current) {
                return renewalPromiseRef.current;
            }

            const operation = securityOperationRef.current;

            const abortController = new AbortController();

            renewalAbortControllerRef.current = abortController;

            const renewal = tokenRenewalRetryPolicy.execute(async () => {
                const { postAuthToken } = getAuth();

                const response = await postAuthToken({
                    signal: abortController.signal,
                });

                if (abortController.signal.aborted) {
                    throw new axios.CanceledError(
                        'Token renewal canceled.',
                    );
                }

                if (operation !== securityOperationRef.current) {
                    throw new axios.CanceledError(
                        'Token renewal superseded by another security operation.',
                    );
                }

                const token = response.data?.accessToken;

                if (typeof token !== 'string' || !token) {
                    throw new Error(
                        'Bearer token is missing from the response.',
                    );
                }

                const payload = decodeAccessToken(token);

                if (
                    !payload?.exp ||
                    !payload.iat ||
                    payload.exp <= payload.iat
                ) {
                    throw new Error(
                        'Bearer token received from the response is invalid.',
                    );
                }

                // Validate and update CSRF/session headers first.
                // If these are invalid, the renewal is not considered successful.
                applySessionHeaders(response.headers);

                updateAccessToken(token);

                return token;
            });

            renewalPromiseRef.current = renewal;

            try {
                return await renewal;
            } catch (error) {
                if (
                    operation === securityOperationRef.current &&
                    hasHttpStatus(error, 401)
                ) {
                    clearSecurityState();
                    setStatus('unauthenticated');
                }

                throw error;
            } finally {
                if (renewalPromiseRef.current === renewal) {
                    renewalPromiseRef.current = null;
                }

                if (
                    renewalAbortControllerRef.current ===
                    abortController
                ) {
                    renewalAbortControllerRef.current = null;
                }
            }
        },
        [
            applySessionHeaders,
            updateAccessToken,
            clearSecurityState,
        ],
    );

    const ensureAccessToken = useCallback(
        async (): Promise<string | null> => {
            const token = accessTokenRef.current;

            if (!token) {
                return null;
            }

            // If Identity session needs renewal, its endpoint also returns
            // a fresh JWT. Avoid calling POST /auth/token afterward.
            const sessionRenewed = await ensureSession();

            if (sessionRenewed) {
                return accessTokenRef.current;
            }

            const now = Date.now();

            console.trace('ensureAccessToken invoked');

            const expiresAt = accessTokenExpiresAtRef.current;
            const lifetime = accessTokenLifetimeRef.current;

            const accessTokenNeedsRenewal =
                !expiresAt ||
                !lifetime ||
                lifetime <= 0 ||
                expiresAt.getTime() - now <=
                lifetime * ACCESS_TOKEN_RENEWAL_THRESHOLD;

            if (accessTokenNeedsRenewal) {
                return renewAccessToken();
            }

            return accessTokenRef.current;
        },
        [ensureSession, renewAccessToken],
    );

    const sessionRenewalAt = useMemo(() => {
        if (!sessionIssuedAt || !sessionExpiresAt) {
            return null;
        }

        const sessionLifetime =
            sessionExpiresAt.getTime() -
            sessionIssuedAt.getTime();

        if (sessionLifetime <= 0) {
            return null;
        }

        return new Date(
            sessionExpiresAt.getTime() -
            sessionLifetime * SESSION_RENEWAL_THRESHOLD,
        );
    }, [sessionIssuedAt, sessionExpiresAt]);

    const initialize = useCallback(
        (): Promise<void> => {
            if (initializationRef.current) {
                return initializationRef.current;
            }

            const operation = ++securityOperationRef.current;

            setStatus('initializing');

            const initialization = (async () => {
                try {
                    const { getAuthSession } = getAuth();

                    const response = await getAuthSession();

                    if (operation !== securityOperationRef.current) {
                        return;
                    }

                    applySessionInfo(response.data);

                    setStatus('authenticated');
                } catch (error) {
                    if (operation !== securityOperationRef.current) {
                        return;
                    }

                    clearSecurityState();

                    if (hasHttpStatus(error, 401)) {
                        setStatus('unauthenticated');
                        return;
                    }

                    setStatus('error');
                }
            })();

            const trackedInitialization = initialization.finally(() => {
                if (
                    initializationRef.current === trackedInitialization
                ) {
                    initializationRef.current = null;
                }
            });

            initializationRef.current = trackedInitialization;

            return trackedInitialization;
        },
        [applySessionInfo, clearSecurityState],
    );

    const login = useCallback(
        async (
            email: string,
            password: string,
            rememberMe = false,
        ): Promise<void> => {
            const operation = ++securityOperationRef.current;

            renewalAbortControllerRef.current?.abort();
            sessionRenewalAbortControllerRef.current?.abort();

            try {
                const { postAuthLogin } = getAuth();

                const response = await postAuthLogin({
                    email,
                    password,
                    rememberMe,
                });

                if (operation !== securityOperationRef.current) {
                    return;
                }

                applySessionInfo(response.data);

                setStatus('authenticated');
            } catch (error) {
                if (operation === securityOperationRef.current) {
                    clearSecurityState();

                    if (hasHttpStatus(error, 400, 401)) {
                        setStatus('unauthenticated');
                    } else {
                        setStatus('error');
                    }
                }

                throw error;
            }
        },
        [applySessionInfo, clearSecurityState],
    );

    const logout = useCallback(
        async (): Promise<void> => {
            const operation = ++securityOperationRef.current;

            renewalAbortControllerRef.current?.abort();
            sessionRenewalAbortControllerRef.current?.abort();

            try {
                const { postAuthLogout } = getAuth();

                await postAuthLogout();
            } finally {
                if (operation === securityOperationRef.current) {
                    clearSecurityState();
                    setStatus('unauthenticated');
                }
            }
        },
        [clearSecurityState],
    );

    const can = useCallback(
        (permission: string): boolean => {
            return permissions.includes(permission);
        },
        [permissions],
    );

    useEffect(() => {
        setAccessTokenProvider(() => accessTokenRef.current);
        setAsyncAccessTokenProvider(ensureAccessToken);
        setCsrfTokenProvider(() => csrfTokenRef.current);

        return () => {
            setAccessTokenProvider(null);
            setAsyncAccessTokenProvider(null);
            setCsrfTokenProvider(null);
        };
    }, [ensureAccessToken]);

    useEffect(() => {
        void initialize();
    }, [initialize]);

    const contextValue = useMemo(
        () => ({
            status,
            isInitialized: status !== 'initializing',
            isAuthenticated: status === 'authenticated',
            userName,
            accessToken,
            accessTokenExpiresAt,
            csrfToken,
            sessionExpiresAt,
            sessionRenewalAt,
            permissions,
            initialize,
            login,
            logout,
            can,
            renewSession,
        }),
        [
            status,
            userName,
            accessToken,
            accessTokenExpiresAt,
            csrfToken,
            sessionExpiresAt,
            sessionRenewalAt,
            permissions,
            initialize,
            login,
            logout,
            can,
            renewSession,
        ],
    );

    return (
        <SecurityContext.Provider value={contextValue}>
            {children}
        </SecurityContext.Provider>
    );
};
