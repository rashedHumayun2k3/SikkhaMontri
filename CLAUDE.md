# CLAUDE.md — Exam Prep Platform (working name: SikkhaMontri)

Exam-prep platform for Bangladeshi students (HSC, SSC, admission). It has a student app (React Native, Expo), an admin panel (Next.js, not started yet), a main API (ASP.NET Core, .NET 9) and a separate File Service (ASP.NET Core, .NET 9).

## Product rules from the owner (9 Dec 2026)

- **The student app is Bangla and English, Bangla by default** (owner decision 10 Dec 2026, replacing "Bangla only" from 9 Dec). Every string is in both `bn.json` and `en.json` with the same keys (`locales.test.ts` checks keys and placeholders). In Bangla, digits are Bangla (১২৩) and loanwords are in Bangla script (কোড, গুগল, এআই); in English, digits are 0–9. The student switches language on the sign-in screens and on the profile page (App settings); the choice is kept on the device and in `/me/settings`. The app sends `Accept-Language: bn|en`, and the API answers built text (exam titles, history headings, problem titles) in that language. Catalogue names come through `name(x)` (`nameBn` or `nameEn`). Question content and paper titles are not translated.
- **Phone first.** About 90% of students use phones and 10% use desktop. Design and check every screen at phone width (about 360–412 px) first, then make sure it also works on wide screens (side rail at 900 px and up).
- **Build the whole app step by step**, one `docs/BUILD_PLAN.md` task at a time, in order, finishing each (tests, lint, browser check) before starting the next.

Read this file first, then the doc for the area you are working on. Build only what `docs/BUILD_PLAN.md` asks for in the current task.

## Documents (source of truth)

| Need to know | Read |
| --- | --- |
| What to build, priorities (MVP / P2 / P3), business rules | `docs/requirement-analysis.md` |
| Components, services, File Service design, environments | `docs/system-architecture.md` |
| Tables, columns, indexes | `docs/database-design.md` |
| Endpoints, request/response shapes, error codes, jobs | `docs/backend-api.pdf` (design) and `docs/backend-api.md` (what is built) |
| Screens, routes, theme, components, screen states | `docs/ux-technical.md` |
| How screens look | `docs/ux-screens/*.html` (student app) and `docs/admin-ux-screens/*.html` (admin panel, start at `index.html`) — open in a browser |
| Admin roles, permission matrix, admin screens (A01–A44), workflows, Teacher portal | `docs/admin-roles-ux.md` |
| Admin endpoints (`/v1/admin`), staff auth, permission codes, admin tables and jobs | `docs/admin-backend-api.md` |
| Competitor reference only | `docs/chorcha-feature-audit.md` |
| Task order and status | `docs/BUILD_PLAN.md` |
| What changed for the admin side (9 Dec 2026) | `docs/CHANGELOG-admin.md` |

If code and docs disagree, stop and ask. Do not silently change a contract. If a change is agreed, update the doc in the same pull request.

## Repository layout

```
apps/mobile/          Expo React Native app (TypeScript, Expo Router)
apps/admin/           Next.js admin panel (TypeScript, App Router)
services/api/         ASP.NET Core main API (modular monolith) + Hangfire worker
services/files/       ASP.NET Core File Service (uploads, storage, signed links)
packages/api-client/  TypeScript client generated from both OpenAPI specs (never edit by hand)
packages/ui-tokens/   Design tokens shared by mobile and admin
infra/                setup-local.ps1 (creates local secrets files), README
docs/                 All design documents
```

## Commands

```bash
# one-time local setup: writes the git-ignored *.secrets.json files and checks SQL Server
pwsh infra/setup-local.ps1
# Local stand-ins (no Docker): SQL Server (localhost, databases SikkhaMontri and SikkhaMontriFiles),
# in-memory cache and rate limits, local disk storage, fake virus scanner, fake SMS and Google.

# main API
cd services/api && dotnet build && dotnet test
dotnet run --project src/Api          # http://localhost:5000, Swagger at /swagger; dev OTP codes at /dev/sms-outbox

# File Service
cd services/files && dotnet build && dotnet test
dotnet run --project src/Files        # http://localhost:5100

# database migrations (main API, one DbContext per module)
dotnet ef migrations add <Name> --project src/Modules/<Module> --startup-project src/Api

# regenerate the TypeScript API client after any endpoint change
npm run api-client:generate          # from the repo root (npm workspaces)

# mobile app (web on http://localhost:8081, against API 5000 and Files 5100)
npm install                           # once, from the repo root
cd apps/mobile && node scripts/start-local.cjs
npx tsc --noEmit && npx eslint . && npx jest
```

## Architecture rules (do not break)

1. **Files never touch the main API.** All uploads use the File Service flow: request a slot → upload straight to storage → complete → main API calls `/internal/files/{id}/attach`. The main API stores only `file_id` (plus a cached public URL for public files). It never reads the file database or the buckets.
2. **Modules own their tables.** A module may call another module only through that module's `Contracts` (interfaces and events), never through its DbContext or entities.
3. **Public ids only.** API responses use `publicId` strings (e.g. `q_7Hk2LmN9`), never database integer ids.
4. **Ledgers, not counters.** Points and AI credits change only by inserting a transaction row; cached totals are updated in the same transaction.
5. **The server decides.** Scores, ranks, deadlines, prices, limits and payment status are computed on the server. Never trust values sent by the app.
6. **Settings, not constants.** Business-rule numbers (free limits, points, league sizes, credit costs) come from the settings table, with the defaults in the requirements doc.
7. **Time.** Store UTC (`datetime2`, read back as UTC). "Day" and "week" boundaries use Asia/Dhaka; the week runs Saturday to Friday.
8. **Idempotency.** Order, payment and submit endpoints require an `Idempotency-Key` header.
9. **Outside services sit behind interfaces** (bKash, SMS, AI, video, push, YouTube Data API), so each has a fake for tests and local runs.
10. **Every admin endpoint has a permission code.** Use `[RequirePermission(Permissions.X.Y)]`; check scope in the service after loading the item. Never check role names in code. Staff and students are separate accounts and token audiences (`sm-admin` vs `sm-app`).
11. **Risky admin actions go through maker-checker.** The maker can never approve their own request; approval replays the stored command through the same handler.
12. **Content is versioned.** Editing a published question creates a new draft version; attempts and exams point to the version they used. Imports only ever create drafts.
13. **Audit is append-only.** Every non-GET admin request writes one `audit_log` row in the same transaction; never update or delete audit rows.

## Coding conventions

### .NET (services/api, services/files)

- .NET 9, nullable enabled, warnings as errors. SQL Server, one schema per module.
- One use case = one class in `Application/` (e.g. `SubmitAttempt`). Validate input with FluentValidation.
- EF Core with snake_case naming; migrations per module schema (`identity`, `exams`, …).
- Errors are RFC 7807 problem JSON with a stable `code` (see the API doc's error table).
- Tests: xUnit, FluentAssertions 7.x, WebApplicationFactory against a throwaway SQL Server database (`SM_TEST_SQL` overrides the server). Every endpoint needs at least one happy-path test and one auth/validation test.
- Logging: Serilog structured logs. Never log tokens, OTP codes or full phone numbers.

### TypeScript (apps/mobile, apps/admin, packages)

- Strict TypeScript, ESLint and Prettier. No `any` without a comment explaining why.
- Server data goes through TanStack Query hooks in `src/api/`; app state uses Zustand stores.
- Colours, spacing and fonts come only from the theme tokens, never hex values in components.
- All UI text comes from `i18n/bn.json` and `i18n/en.json` (same keys; Bangla is the default). Show numbers, digits, dates and catalogue names only through `useI18n()` (`n`, `d`, `date`, `name`, `pick`, `glyph`), never `nameBn` or Bangla digits directly. English strings must read right for a count of 1 (use `_one`/`_other` with `count`, or a count-neutral wording).
- Every data screen handles the loading, empty, error, offline, locked, limit-reached and not-unlocked states (see the UX technical doc).
- Tests: Jest + React Native Testing Library for components and hooks; Playwright for critical admin flows.

### Naming

- Database: snake_case tables (plural) and columns.
- API JSON: camelCase.
- .NET: PascalCase types and methods.
- TypeScript: camelCase variables, PascalCase components; files kebab-case except components.

## How to work on a task

1. Open `docs/BUILD_PLAN.md` and take the first unchecked task in the current milestone, or the task you were given.
2. Read the doc sections that task references. Check the mockup if it has a screen.
3. Make a short plan, then implement the smallest complete slice: database → API → tests → client → screen.
4. Run build, lint, type check and tests for every project you touched. All must pass.
5. If you changed an endpoint, update the OpenAPI annotations, regenerate `packages/api-client`, and update `docs/backend-api.md`.
6. Tick the task in `docs/BUILD_PLAN.md` and write a 2–3 line summary of what changed and anything left open.

## Definition of done

- Matches the requirement IDs and the mockup named in the task.
- Tests added and passing; no new warnings.
- No secrets, keys or real student data in the code or the commit.
- Migrations are backward compatible (no dropping or renaming a column in the same release that stops using it).
- Docs updated if a contract or rule changed.

## Never do

- Commit `.env` files, keys or credentials. Use `appsettings.Development.json` with placeholders and environment variables.
- Call bKash, SMS or AI production endpoints from local or test code.
- Copy questions or content from other platforms.
- Disable a failing test to make CI pass.
