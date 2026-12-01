import axios, {    
    type AxiosError,
    type AxiosRequestConfig,
    type AxiosResponse        
} from 'axios';

import {
    getValidAccessToken,
    getCsrfToken,
} from './security-tokens';

export const http = axios.create({
    baseURL: import.meta.env.VITE_API_BASE_URL ?? '/',
    timeout: 15000,
    withCredentials: true,
    headers: {
        Accept: 'application/json',
    },
});

http.interceptors.request.use(async (config) => {
    const url = config.url ?? '';
    const method = config.method?.toLowerCase();

    const isAuthenticationRequest = url.startsWith('/auth/');

    // JWT: somente nas APIs de negócio.
    // Aguarda a renovação quando o token estiver próximo da expiração.
    if (!isAuthenticationRequest) {
        const accessToken = await getValidAccessToken();

        if (accessToken) {
            config.headers.set(
                'Authorization',
                `Bearer ${accessToken}`,
            );
        }
    }

    // CSRF: obtenção do JWT e encerramento da sessão.
    const requiresCsrf =
        method === 'post' &&
        (
            url === '/auth/token' ||
            url === '/auth/logout'
        );

    if (requiresCsrf) {
        const csrfToken = getCsrfToken();
        const csrfHeaderName = import.meta.env.VITE_CSRF_HEADER_NAME;

        if (!csrfToken) {
            throw new Error(
                'CSRF token is unavailable for this request.',
            );
        }

        if (!csrfHeaderName) {
            throw new Error(
                'CSRF header name is not configured.',
            );
        }

        config.headers.set(csrfHeaderName, csrfToken);
    }

    return config;
});

export const customInstance = <T>(
    config: AxiosRequestConfig,
    options?: AxiosRequestConfig,
): Promise<AxiosResponse<T>> => {
    return http({
        ...config,
        ...options,
        headers: {
            ...config.headers,
            ...options?.headers,
        },
    });
};

export type HttpResponseHeaders = AxiosResponse['headers'];
export type HttpResponse<T> = AxiosResponse<T>;

export type ErrorType<Error> = AxiosError<Error>;
export type BodyType<Body> = Body;