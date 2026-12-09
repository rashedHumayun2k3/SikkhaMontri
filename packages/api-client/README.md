# @sikkhamontri/api-client

Generated from the OpenAPI specs of `services/api` and `services/files`. **Never edit `src/generated/` or `openapi/` by hand.**

```bash
npm run api-client:generate   # from the repo root, after any endpoint change
```

The script builds both .NET services with `-p:GenerateOpenApi=true` (writes `openapi/api.json` and `openapi/files.json`),
then runs `openapi-typescript` to write `src/generated/*.ts`. Apps use `createApiClient` / `createFilesClient` (openapi-fetch).
