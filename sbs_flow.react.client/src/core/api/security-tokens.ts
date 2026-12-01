
type TokenProvider = () => string | null;
type AsyncTokenProvider = () => Promise<string | null>;

let accessTokenProvider: TokenProvider | null = null;
let asyncAccessTokenProvider: AsyncTokenProvider | null = null;
let csrfTokenProvider: TokenProvider | null = null;

export const setAccessTokenProvider = (
    provider: TokenProvider | null,
): void => {
    accessTokenProvider = provider;
};

export const getAccessToken = (): string | null =>
    accessTokenProvider?.() ?? null;

export const setAsyncAccessTokenProvider = (
    provider: AsyncTokenProvider | null,
): void => {
    asyncAccessTokenProvider = provider;
};

export const getValidAccessToken = (): Promise<string | null> =>
    asyncAccessTokenProvider
        ? asyncAccessTokenProvider()
        : Promise.resolve(getAccessToken());

export const setCsrfTokenProvider = (
    provider: TokenProvider | null,
): void => {
    csrfTokenProvider = provider;
};

export const getCsrfToken = (): string | null =>
    csrfTokenProvider?.() ?? null;
