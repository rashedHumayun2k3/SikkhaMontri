// Regenerates the OpenAPI files from the .NET code (build-time document generation), then the TypeScript types.
// Run after any endpoint change: npm run api-client:generate (from the repo root).
import { execSync } from 'node:child_process';
import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const root = resolve(here, '../../..');
const run = (cmd, cwd) => execSync(cmd, { cwd, stdio: 'inherit' });

run('dotnet build src/Api -p:GenerateOpenApi=true -v q', resolve(root, 'services/api'));
run('dotnet build src/Files -p:GenerateOpenApi=true -v q', resolve(root, 'services/files'));
run('npm run generate:types', resolve(here, '..'));
