# Exam Prep Platform — System Architecture

Dec 8, 2026 · @Humayun Rashed

> **Current build decisions (9 Dec 2026, owner).** Until hosting is chosen, the build uses what is on the development machine:
> SQL Server (databases `SikkhaMontri` and `SikkhaMontriFiles`, one schema per module) instead of PostgreSQL; .NET 9 instead of .NET 8;
> in-memory cache and rate limits instead of Redis; local disk buckets with HMAC-signed links instead of MinIO/S3; a fake virus scanner
> instead of ClamAV; Hangfire in-process on SQL storage; no Docker. Every one of these sits behind an interface
> (`IObjectStorage`, `IVirusScanner`, `IRateLimitStore`, `ISmsSender`, `IGoogleTokenVerifier`), so the production choices stay open.
> SignalR is not added yet. Ports: API 5000, File Service 5100, mobile web 8081.

## Overview and stack decisions

The system is a modular .NET monolith for all business logic, plus a separate File Service that owns every uploaded file. The two share nothing but a signing key and a network. Everything runs in Docker, so the same setup works on a laptop, on staging and in production.

| Component        | Technology                                                                    | Notes                                                                |
|------------------|-------------------------------------------------------------------------------|----------------------------------------------------------------------|
| Student app      | React Native (Expo), TypeScript                                               | Android, iOS and web from one codebase                               |
| Admin panel      | Next.js (App Router), TypeScript                                              | Web only, for staff                                                  |
| Main API         | ASP.NET Core (.NET 8) Web API, EF Core                                        | One deployable with modules per area (Auth, Catalogue, Exams …)      |
| File Service     | ASP.NET Core (.NET 8) minimal API, separate repo folder and deployment        | Owns uploads, file metadata and storage access                       |
| Background jobs  | Hangfire worker (separate process, same codebase as the main API)             | Auto-submit, streaks, leagues, payment reconciliation                |
| Real-time        | SignalR hub inside the main API, Redis backplane                              | Live viewers, live exam ranks, payment-paid events                   |
| Main database    | PostgreSQL 16                                                                 | Tables from the Database Design                                      |
| File database    | PostgreSQL 16, separate database and user                                     | File metadata only; the main API cannot read it                      |
| Cache and queues | Redis 7                                                                       | Sessions, rate limits, live counters, leaderboards, Hangfire storage |
| File storage     | S3-compatible object storage (Cloudflare R2 or AWS S3) + CDN                  | Private buckets; access only through signed links                    |
| Video            | Managed video service (HLS, signed playback, live)                            | Class videos never go through the File Service                       |
| Gateway          | Nginx (or a cloud load balancer) with TLS                                     | Routes api. to the main API and files. to the File Service           |
| Hosting          | Docker containers on a cloud region close to Bangladesh (Singapore or Mumbai) | Start with 2 app servers + managed PostgreSQL and Redis              |

## Architecture

<img src="media/image1.png" style="width:6in;height:3.75in" alt="system architecture · 3 clients, 3 services, 4 data stores" />

system architecture · 3 clients, 3 services, 4 data stores

All traffic enters through the gateway. The main API reaches the File Service only through its internal API (the short arrow), and never touches the file database or the buckets; apps send file bytes straight to object storage using links the File Service signs.

## File Service

Every uploaded file (profile photos, question images, AI photo questions, support screenshots and videos, import sheets, blog images) belongs to the File Service. The main API stores only a fileId and never receives file bytes. Class videos are the one exception: they go to the video provider.

**Why separate**

- **Isolation:** large or slow uploads cannot tie up the main API during a live exam.

- **Safety:** untrusted files are scanned and cleaned in a service that has no access to student data or payments.

- **Independent scaling and storage:** the File Service can be scaled, moved or replaced without touching the main system.

- **Reuse:** any future app can use the same service through the same API.

### Upload flow

1.  The app asks the File Service for an upload slot: POST /v1/uploads with purpose, fileName, contentType and sizeBytes, sending the user's normal access token.

2.  The File Service checks the purpose rules (type, size, role, daily quota), creates a files row with status pending, and returns a fileId plus a signed upload URL that expires in 10 minutes.

3.  The app uploads the bytes straight to object storage with that URL; no server sits in the middle.

4.  The app calls POST /v1/uploads/{fileId}/complete. The File Service checks that the object exists and its real type (magic bytes) matches, then queues processing: virus scan, image re-encode with EXIF removed, thumbnails. Status becomes ready (or rejected).

5.  The app sends the fileId to the main API, for example PUT /me/photo { fileId } or a ticket's attachmentIds.

6.  The main API calls the File Service internally: POST /internal/files/{fileId}/attach with owner, purpose and the record it belongs to. The File Service confirms the file is ready and owned by that user, marks it attached and returns its URL information. Only then does the main API save the fileId.

7.  A cleanup job deletes files still unattached after 24 hours.

### Download flow

| File kind                                               | How it is shown                                                                                                                                      |
|---------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------|
| Public (question images, avatars, blog images)          | Served from the CDN at a permanent, cache-forever path; the main API stores the URL returned at attach time and includes it in its responses         |
| Private (support attachments, AI photos, import sheets) | The app or admin panel asks GET /v1/files/{fileId}/url; the File Service checks the caller may see it and returns a signed link valid for 10 minutes |

### File Service API

| Method | Path                              | Caller           | Purpose                                                      |
|--------|-----------------------------------|------------------|--------------------------------------------------------------|
| POST   | /v1/uploads                       | App, admin panel | Request an upload slot; returns fileId, uploadUrl, expiresAt |
| POST   | /v1/uploads/{fileId}/complete     | App, admin panel | Confirm the upload and start processing                      |
| GET    | /v1/files/{fileId}                | Owner, staff     | Metadata and status                                          |
| GET    | /v1/files/{fileId}/url            | Owner, staff     | Signed download link (private files)                         |
| DELETE | /v1/files/{fileId}                | Owner            | Delete an unattached file                                    |
| POST   | /internal/files/{fileId}/attach   | Main API only    | Verify and attach to a record (refType, refId, ownerUserId)  |
| POST   | /internal/files/{fileId}/detach   | Main API only    | Release when the record changes or is deleted                |
| POST   | /internal/files/urls              | Main API only    | Signed links for many files at once (admin screens)          |
| DELETE | /internal/files/by-owner/{userId} | Main API only    | Remove a user's files on account deletion                    |

### Data model (File Service database)

| Table           | Main columns                                                                                                                                                                                                                                                                                                                                  |
|-----------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| files           | id, public_id (f\_ + 12 characters), owner_user_id, purpose, status (pending \| processing \| ready \| rejected \| deleted), visibility (public \| private), bucket, object_key, original_name, content_type, size_bytes, sha256, width, height, duration_sec, scan_result, ref_type, ref_id, attached_at, expires_at, created_at, deleted_at |
| file_variants   | file_id, variant (thumb_200 \| md_800), object_key, width, height, size_bytes                                                                                                                                                                                                                                                                 |
| upload_purposes | purpose, allowed_types, max_bytes, visibility, allowed_roles, retention_days, daily_quota_mb                                                                                                                                                                                                                                                  |
| file_events     | file_id, event (requested \| uploaded \| scanned \| attached \| downloaded \| deleted), actor, created_at                                                                                                                                                                                                                                     |

### Purpose rules (starting values)

| Purpose         | Who                     | Types                           | Max size | Visibility | Kept           |
|-----------------|-------------------------|---------------------------------|----------|------------|----------------|
| avatar          | Student                 | JPG, PNG, WebP                  | 2 MB     | Public     | Until replaced |
| ai_input        | Student                 | JPG, PNG, WebP                  | 5 MB     | Private    | 90 days        |
| support_image   | Student                 | JPG, PNG, WebP                  | 10 MB    | Private    | 1 year         |
| support_video   | Student                 | MP4, MOV                        | 100 MB   | Private    | 1 year         |
| question_image  | Content editor, teacher | JPG, PNG, WebP, SVG (sanitised) | 5 MB     | Public     | Forever        |
| question_import | Content editor          | XLSX, CSV, DOCX                 | 20 MB    | Private    | 30 days        |
| blog_image      | Admin                   | JPG, PNG, WebP                  | 5 MB     | Public     | Forever        |

### Storage layout

Three buckets: quarantine (new uploads, never served), public (behind the CDN) and private (signed links only). Object keys follow {purpose}/{yyyy}/{mm}/{fileId}/{variant}.{ext}, so a file can be found or deleted from its id alone. After a clean scan, the file is copied from quarantine to its final bucket.

### Security

- The File Service accepts the same access tokens as the main API: it checks the signature with the main API's public key (JWKS), so it needs no user database.

- /internal/\* routes are reachable only on the private network and also require a service key.

- Real file type is detected from content, not from the name; SVGs are sanitised; images are re-encoded to remove hidden data.

- Each student may upload at most 200 MB a day; requests over the limit get 429.

- Every download link is short-lived and tied to one file; buckets cannot be listed.

### Changes to the other documents

- **Database Design:** file_uploads moves out of the main database. Columns that held URLs (users.avatar_url, ticket_attachments.file_url, questions image URLs) hold a file_id, plus a cached public URL where the file is public.

- **Backend API:** POST /me/photo, POST /ai/uploads and POST /support/uploads are replaced by the File Service upload flow; those main API calls now take a fileId.

## Main API structure

The main API is a modular monolith: one deployable, but each module owns its tables and talks to other modules only through their public interfaces. A module can later move out into its own service, as the File Service already has.

**Modules** (each matches a Database Design section and a Backend API section)

| Module       | Owns                                                                          | Talks to                                        |
|--------------|-------------------------------------------------------------------------------|-------------------------------------------------|
| Identity     | Users, sessions, OTP, auth providers, settings                                | SMS gateway, Google/Facebook                    |
| Catalogue    | Levels, batches, subjects, papers, chapters, topics, institutions             | —                                               |
| QuestionBank | Questions, options, CQ parts, source papers, explanations, bookmarks, reports | File Service (images), AI module (explanations) |
| Exams        | Exams, attempts, answers, rankings, practice progress                         | QuestionBank, Gamification                      |
| Lessons      | Courses, routine, classes, watch progress, comments, clips                    | Video provider                                  |
| AI           | Conversations, messages, credits, Canvas                                      | AI provider, QuestionBank, Exams, File Service  |
| Gamification | Points, streaks, leagues, badges, setup, stats                                | — (listens to events)                           |
| Social       | Friends, requests, activity feed                                              | Gamification                                    |
| Commerce     | Plans, orders, payments, coupons, subscriptions, gifts, affiliates            | bKash, SSLCommerz                               |
| Engagement   | Notifications, push, WhatsApp, support tickets, blog, pages                   | FCM, WhatsApp, File Service                     |
| Admin        | Staff accounts, roles, audit log, settings, dashboard                         | All modules                                     |

**Layers inside each module**

Modules/Exams/  
Api/ \# endpoints (minimal API or controllers), request/response DTOs, validation  
Application/ \# use cases: StartAttempt, SaveAnswers, SubmitAttempt (one class each)  
Domain/ \# entities and rules: Attempt, ScoringPolicy, NegativeMarking  
Infrastructure/ \# EF Core configurations, repositories, outside clients  
Contracts/ \# what other modules may call or listen to (IExamsApi, AttemptSubmitted event)

**How modules and services talk**

- Inside the monolith: direct calls to another module's Contracts interface, and in-process domain events (e.g. AttemptSubmitted → Gamification adds points and extends the streak).

- Slow side effects (push notifications, report rebuilds) go to Hangfire jobs, never inside the request.

- To the File Service: a typed HTTP client with retries, a 3-second timeout and a service key; the main API never touches object storage.

- To outside services (bKash, AI, SMS): one adapter class each behind an interface, so a provider can be swapped and tests can use fakes.

## Admin side

The admin API runs inside the same main API process, not as a separate service. Each module gets an `Admin` folder with its own controllers under `/v1/admin`. Full details are in `admin-roles-ux.md` and `admin-backend-api.md`.

- **Separate hostname.** The Next.js admin panel calls `admin-api.<domain>`. The load balancer only routes `/v1/admin` on that hostname; the student hostname returns 404 for it. The WAF can add an IP allowlist for Finance and Super Admin.
- **Separate identity.** Staff live in a `staff` table with their own login, mandatory authenticator 2FA and tokens with `aud = sm-admin`. Student tokens are rejected on admin routes.
- **Permissions, not role checks.** Every admin action carries a permission code. A custom policy provider reads the staff member's roles and scopes from a Redis cache (60-second expiry, cleared on change). Scope is checked in the service once the item is loaded.
- **Maker-checker.** A generic `approval_requests` table holds risky actions until a second person approves; approving replays the stored command through the same MediatR handler.
- **Audit.** An EF Core interceptor writes `audit_log` rows in the same transaction. The application's database user has INSERT only on that table.
- **New background jobs** in the existing Hangfire worker: import parsing, scheduled publishing, regrading after an answer-key change, nightly YouTube link check, video-provider ready webhooks, refunds, reconciliation, payouts and exports.
- **YouTube Data API** is a new outside service (an adapter, faked in staging), used to read video details when a teacher pastes a link and for the nightly check.
- **File Service purposes added:** `lesson_notes` (private PDF) and `export` (private CSV, 24-hour expiry). `question_import` is used for bulk import files.

## Data, caching and real-time

PostgreSQL holds everything permanent; Redis holds everything fast and temporary, and can be wiped without losing data.

| Store              | Holds                                                                                                                                                                                               | Notes                                                                                                                     |
|--------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------|
| PostgreSQL (main)  | All tables in the Database Design except file metadata                                                                                                                                              | One schema per module (identity, exams …); EF Core migrations per module; read replica added when reads pass ~70% of load |
| PostgreSQL (files) | files, file_variants, upload_purposes, file_events                                                                                                                                                  | Separate database and login; only the File Service connects                                                               |
| Redis              | Exam deadlines and live answer buffers, live exam rankings (sorted sets), league leaderboards, rate-limit counters, OTP attempts, viewer counts, cached catalogue, SignalR backplane, Hangfire jobs | Persistence on (AOF) so a restart does not drop running exams                                                             |
| Object storage     | File bytes (three buckets)                                                                                                                                                                          | Lifecycle rule deletes quarantine objects after 2 days                                                                    |

**Real-time:** a SignalR hub in the main API with the Redis backplane, so any server can push to any client. Channels and events are listed in the Backend API document.

**Backups:** PostgreSQL point-in-time recovery with 30 days of daily snapshots for both databases; object storage versioning on the public and private buckets; a restore test once a month on staging.

## Repository, environments and deployment

One monorepo holds every app, service and document, so Claude Code always sees the whole system and an API change and its app change land in the same pull request.

/  
CLAUDE.md \# rules Claude Code reads first  
docs/ \# all design documents (exported as Markdown) + BUILD_PLAN.md  
apps/  
mobile/ \# Expo React Native app (student)  
admin/ \# Next.js admin panel  
services/  
api/ \# ASP.NET Core main API (modular monolith) + Hangfire worker  
files/ \# ASP.NET Core File Service  
packages/  
api-client/ \# TypeScript client + types generated from the OpenAPI specs  
ui-tokens/ \# design tokens shared by mobile and admin  
infra/  
docker-compose.yml \# local: postgres x2, redis, minio (S3), clamav, mailpit  
nginx/ \# gateway config  
.github/workflows/ \# CI/CD

| Environment | Purpose                              | Setup                                                                                                                         |
|-------------|--------------------------------------|-------------------------------------------------------------------------------------------------------------------------------|
| Local       | Development                          | docker compose up starts both databases, Redis, MinIO (S3 stand-in) and ClamAV; payment, SMS and AI use sandbox keys or fakes |
| Staging     | Testing before release, client demos | Same containers as production on a smaller server; bKash sandbox; seeded with a copy of real content (no student data)        |
| Production  | Live                                 | 2+ app servers behind the gateway, managed PostgreSQL and Redis, R2 or S3 + CDN                                               |

**CI/CD (GitHub Actions)**

1.  On every pull request: build, lint, unit tests, API integration tests (Testcontainers), and OpenAPI diff check for both services.

2.  On merge to main: build Docker images, run database migrations on staging, deploy to staging, run smoke tests.

3.  On a release tag: same images promoted to production with a manual approval; database migrations run first and must be backward compatible.

4.  Mobile app: EAS Build for store releases; EAS Update for JavaScript-only fixes.

## Security and monitoring

**Security**

- TLS everywhere; HSTS on all domains; databases and Redis reachable only from the private network.

- Access tokens signed with an asymmetric key (RS256); the main API publishes the public key (JWKS) for the File Service; keys rotated every 90 days.

- Secrets (database passwords, bKash, AI and SMS keys) live in the cloud secret manager or GitHub encrypted secrets, never in the repo.

- Admin panel behind 2-step sign-in, IP allow-list optional, every change in the audit log.

- Rate limits at the gateway and per endpoint (see Backend API); OTP abuse protection.

- Dependency and container image scanning in CI; OWASP top-10 review before launch.

- Personal data minimised; phone numbers masked in logs; account deletion removes files through the File Service.

**Monitoring**

| What                            | Tool                                                                   | Alert when                                                  |
|---------------------------------|------------------------------------------------------------------------|-------------------------------------------------------------|
| Errors (API, File Service, app) | Sentry                                                                 | New error type, or error rate above 1% for 5 minutes        |
| Logs                            | Structured logs (Serilog) to a log service such as Grafana Loki or Seq | —                                                           |
| Metrics                         | OpenTelemetry → Prometheus + Grafana                                   | API p95 above 500 ms, CPU above 80%, Redis memory above 75% |
| Uptime                          | External checker on /health of each service                            | 2 failed checks in a row                                    |
| Jobs                            | Hangfire dashboard (admin only)                                        | Failed job retried 3 times                                  |
| Payments                        | Daily reconciliation report                                            | Any order paid at bKash but not in the database             |

## Accounts and keys to set up

These need a person, a company document or a payment, so they cannot be done by Claude Code; the slow ones should start in week one.

- [ ] Domain name and DNS (api., files., cdn., admin. subdomains)

- [ ] Cloud account and region (Singapore or Mumbai); managed PostgreSQL and Redis

- [ ] Object storage account (Cloudflare R2 or AWS S3) with 3 buckets and a CDN domain

- [ ] bKash merchant account and Checkout API credentials (sandbox first) — can take weeks, start first

- [ ] SMS gateway account with an approved masking sender name

- [ ] Firebase project (push notifications, analytics) with Android and iOS apps registered

- [ ] Google Cloud OAuth client for Google sign-in (Android, iOS, web)

- [ ] Facebook app for Facebook login (phase 2)

- [ ] Video service account (recorded and live classes)

- [ ] AI provider account and API key, with a monthly spending limit

- [ ] Apple Developer account (iOS) and Google Play Console (already created)

- [ ] Sentry project; GitHub organisation and repository

- [ ] Privacy policy and terms text reviewed by a lawyer

- [ ] First batch of content: questions, explanations and class videos for the launch subjects
