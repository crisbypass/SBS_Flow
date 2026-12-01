
import axios from 'axios';
import {
    ExponentialBackoff,
    handleWhen,
    retry,
} from 'cockatiel';

const isTransientError = (error: unknown): boolean => {
    if (!axios.isAxiosError(error)) {
        return false;
    }

    if (error.code === 'ERR_CANCELED') {
        return false;
    }

    if (!error.response) {
        return Boolean(error.request);
    }

    return [
        408,
        429,
        500,
        502,
        503,
        504,
    ].includes(error.response.status);
};

export const tokenRenewalRetryPolicy = retry(
    handleWhen(isTransientError),
    {
        maxAttempts: 3,
        backoff: new ExponentialBackoff({
            initialDelay: 500,
            maxDelay: 2_000,
        }),
    },
);
