
import { defineConfig } from 'orval';

export default defineConfig({
    'sbs-flow': {
        input: {
            target: './openapi.json',
        },
        output: {
            mode: 'tags-split',
            target: './src/core/api/generated/endpoints',
            schemas: './src/core/api/generated/models',
            client: 'axios',
            clean: true,
            override: {
                mutator: {
                    path: './src/core/api/http.ts',
                    name: 'customInstance',
                },
            },
        },
    },

    'sbs-flow-zod': {
        input: {
            target: './openapi.json',
        },
        output: {
            client: 'zod',
            target: './src/core/api/generated/schemas',
            fileExtension: '.zod.ts',
            clean: true
        },
    },
});
