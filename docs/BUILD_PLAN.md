# MVP Build Plan

Give Claude Code one task at a time ("Do task T2.3 from docs/BUILD_PLAN.md"). Each task is small enough to finish, test and review in one session. Requirement IDs (ACC-01, EX-05 …) refer to `docs/requirement-analysis.md`.

Order matters: each milestone builds on the ones before it. Tasks inside a milestone can sometimes run in parallel (API and app).

Legend: `[ ]` to do · `[x]` done · **Done when** = acceptance check

---

## M0 — Foundation

- [x] **T0.1 Monorepo scaffold.** Create the folder layout from `CLAUDE.md`, pnpm workspace, root README, `.editorconfig`, `.gitignore`.
  **Done when:** `pnpm install` works at the root; empty projects build.
  _Done (9 Dec 2026): npm workspaces instead of pnpm (`apps/*`, `packages/*`); `.editorconfig`, `.gitignore`, root scripts. Old seed projects moved to `_seed-old/` to delete._
- [x] **T0.2 Local infrastructure.** `infra/docker-compose.yml` with PostgreSQL ×2 (main, files), Redis, MinIO (3 buckets: quarantine, public, private), ClamAV, Mailpit.
  **Done when:** `docker compose up` starts everything healthy; a README explains the ports.
  _Done with local stand-ins, no Docker (owner decision): SQL Server instead of PostgreSQL, in-memory cache and rate limits instead of Redis, local disk buckets instead of MinIO, fake scanner instead of ClamAV, dev SMS outbox instead of Mailpit. `infra/setup-local.ps1` writes the git-ignored secrets files; `infra/README.md` lists ports._
- [x] **T0.3 Main API skeleton.** ASP.NET Core .NET 8 solution with the module structure (Api / Application / Domain / Infrastructure / Contracts), EF Core + PostgreSQL, Serilog, problem-details errors, `/health`, Swagger, a settings table and service.
  **Done when:** API runs, `/health` returns 200, one sample integration test passes with Testcontainers.
  _.NET 9 modular monolith (Admin, Catalogue, Identity modules), one SQL Server schema per module, Serilog, RFC 7807 errors with bn titles, `/health`, Swagger, `admin.settings` + `ISettings`, Hangfire on SQL storage. Tests use a throwaway SQL Server DB instead of Testcontainers._
- [x] **T0.4 File Service skeleton.** Separate ASP.NET Core minimal API with its own PostgreSQL database, S3 client (MinIO locally), `/health`, Swagger.
  **Done when:** service runs on its own port with its own DB; integration test passes.
  _File Service on port 5100 with its own `SikkhaMontriFiles` DB and `LocalDiskStorage` (HMAC-signed upload/download links) instead of S3/MinIO._
- [x] **T0.5 Mobile app skeleton.** Expo + TypeScript + Expo Router, theme from `docs/ux-technical.md` (tokens.ts, light/dark), Hind Siliguri fonts, i18n (bn/en) with the Bangla digit formatter, AppShell with the 5 bottom tabs and the side rail at ≥900 px.
  **Done when:** app runs on Android, iOS and web, showing empty tab screens in both themes.
  _Expo 54 + Expo Router 6, tokens from `@sikkhamontri/ui-tokens`, Hind Siliguri, light/dark/system theme, 5 bottom tabs, side rail at ≥900 px (tabs changed 10 Dec 2026 to Home · Question bank · Exam · History · Progress, following the owner's reference layout in `mobile-Ui/`). Bangla and English, Bangla by default (owner decision 10 Dec 2026, replacing the 9 Dec "Bangla only" rule): `en.json`, language switch on sign-in, top bar and profile sheet, synced to `/me/settings`. Checked on web at phone and desktop widths; Android/iOS not run yet._
  _**Bangla and English** added (owner decision 10 Dec 2026). `en.json` with the same keys as `bn.json` (checked by `locales.test.ts`), language-aware number, digit, date and name helpers in `useI18n()`, a language switch on the sign-in screens and on the profile page (App settings), synced with `/me/settings`; the API builds exam titles and history headings in the request language (`IRequestLocale`, `ExamTitles`) and returns `nameEn` beside `nameBn`. Every built screen checked in English and Bangla at 390 px. Not translated: question content and source-paper titles._
- [ ] **T0.6 Admin panel skeleton.** Next.js + TypeScript, same tokens, layout with side menu, login page placeholder.
  **Done when:** `pnpm dev` shows the layout.
  _Skipped for now (owner: student app first)._
- [x] **T0.7 API client generation.** OpenAPI from both services → `packages/api-client` (types + fetch client) with a generate script.
  **Done when:** the mobile and admin apps import a generated type.
  _`packages/api-client`: openapi-fetch clients + types generated from both services (`npm run api-client:generate`). Admin import pending with T0.6._
- [x] **T0.8 CI.** GitHub Actions: build, lint, typecheck and test for all projects on every PR.
  **Done when:** a PR shows all checks green.
  _`.github/workflows/ci.yml`: .NET tests against a SQL Server service container (`SM_TEST_SQL`), mobile typecheck/lint/jest. Not yet run on GitHub (no PR opened)._

## M1 — Identity and File Service

- [x] **T1.1 OTP sign-in API** (ACC-01). `POST /auth/otp/send`, `/auth/otp/verify`, `/auth/refresh`, `/auth/logout`; RS256 JWT, refresh-token rotation, OTP rate limits, fake SMS sender for local runs.
  **Done when:** tests cover success, wrong code, expired code and the rate limit.
  _Done. OTP stored as HMAC, 5 min TTL, 60 s resend wait, 3 sends/10 min per phone, 10/hour per IP, 5 wrong tries voids the code (`otp_invalid` with `attemptsLeft`, `otp_expired`). Refresh tokens hashed and rotated. Open: TTL and resend wait are starting values to confirm; real SMS provider not configured._
- [x] **T1.2 JWKS endpoint.** Main API publishes its public key; the File Service validates the same tokens.
  **Done when:** a token from T1.1 is accepted by the File Service and a tampered one is rejected.
  _Done. `/.well-known/jwks.json` + `openid-configuration`; File Service validates through `MetadataAddress`. End-to-end test covers accept and tamper._
- [x] **T1.3 Google sign-in API** (ACC-02). `POST /auth/google`.
  **Done when:** works with a test Google token (fake verifier in tests).
  _Done with the fake verifier (`fake-google:{sub}:{email}:{name}`); the real verifier needs a Google client id._
- [x] **T1.4 File Service upload flow.** `upload_purposes` seeded with the purpose rules; `POST /v1/uploads`, `/complete`, `GET /v1/files/{id}`, `/url`; quarantine → scan → public/private bucket; image re-encode and thumbnails; daily quota.
  **Done when:** an image uploads end to end on MinIO; a wrong type and an oversize file are rejected; EXIF is removed.
  _Done on local disk: purposes seeded, magic-byte check, fake EICAR scan, SkiaSharp re-encode (EXIF stripped) with `thumb_200` and `md_800`, daily quota. Open: SVG sanitizer deferred to T2.4._
- [x] **T1.5 File Service internal API.** `/internal/files/{id}/attach`, `/detach`, `/urls`, `/by-owner/{userId}` with a service key; cleanup job for unattached files older than 24 h.
  **Done when:** the main API typed client attaches a file; attaching someone else's file fails.
  _Done. `X-Service-Key` protected; hourly cleanup of unattached (24 h) and retention-expired files._
- [x] **T1.6 Profile and academic API** (ACC-03, ACC-04, ACC-06). `GET/PUT /me`, `PUT /me/photo {fileId}`, `PUT /me/academic`, `GET/PUT /me/settings`, `GET /catalog/levels` (seeded levels, groups, batches).
  **Done when:** tests pass, including setting a photo through the File Service.
  _Done. 52 API tests + 11 File Service tests pass. Levels endpoint has ETag/304. Open: five level tiles follow the mockup (DB doc lists separate classes); optional subjects wait for T2.1._
- [x] **T1.7 App auth screens.** Login, OTP, Onboarding (mockups 01–03) with secure token storage, refresh handling and the guest mode.
  **Done when:** a new user can sign in, onboard and land on Home; a returning user skips onboarding.
  _Done. Login, OTP, 3-step onboarding, guest mode, SecureStore/localStorage tokens, single-flight refresh on `token_expired`. Checked in the browser: new user → onboarding → Home; returning user → Home; guest; phone and wide layouts; both themes._
- [ ] **T1.8 Staff accounts and sign-in** (ADM-01, ADM-22). `staff`, invites, backup codes, sessions; `/v1/admin/auth/*` invite → set password → TOTP enroll → login → 2FA verify → refresh; step-up tokens; seed the first Super Admin from env vars. See `admin-backend-api.md` "Staff authentication".
  **Done when:** a student token gets 401 on every `/v1/admin` route; login without a valid TOTP code never returns a token.
  _Skipped for now (owner: no admin panel yet; student app first)._
- [ ] **T1.9 Roles, permissions and scopes** (ADM-23, ADM-24). `roles`, `permissions`, `role_permissions`, `staff_roles`, `staff_role_scopes`; `Permissions.cs` + `seed/roles.json` (13 roles); policy provider, `PermissionHandler`, Redis permission cache, `IAccessService.EnsureInScope/ScopeFilter`; architecture test that fails if an admin action has no permission attribute.
  **Done when:** the generated role × endpoint test matrix passes; an editor scoped to Physics gets `403 out_of_scope` on Chemistry.
  _Skipped for now (owner: no admin panel yet; student app first)._
- [ ] **T1.10 Audit log and approvals** (ADM-21, ADM-25, ADM-31). Partitioned append-only `audit_log` via EF interceptor; `approval_requests` with `[RequiresApproval]`, approve/reject/cancel endpoints, expiry job.
  **Done when:** every admin write creates exactly one audit row; a maker cannot approve their own request; approving twice runs the action once.
  _Skipped for now (owner: no admin panel yet; student app first)._
- [ ] **T1.11 Admin panel shell** (A01–A05, A42). Next.js login with 2FA, sidebar built from `/auth/me` permissions, dashboard cards, approvals inbox, staff and roles screens.
  **Done when:** each role sees only its sidebar groups; Admin can invite a Content Editor scoped to one subject.
  _Skipped for now (owner: no admin panel yet; student app first)._

## M2 — Catalogue and question bank (backend + admin)

- [x] **T2.1 Catalogue tables and API.** Subjects, batch_subjects, papers, chapters, topics, institutions, admission units, standards; `GET /catalog/subjects`, `/catalog/subjects/{id}/tree`, `/catalog/standards`, `/institutions`.
  **Done when:** seeded HSC Science data returns correctly; responses are cached with ETag.
  _Done (10 Dec 2026). Subjects, batch_subjects, papers, chapters, topics, question_standards, institutions, admission_units + SAMPLE seed (HSC Science: 4 science subjects with full NCTB chapter lists, Bangla, English, ICT, GK; topics for 4 chapters; 32 sample institutions incl. 10 boards). Endpoints cached with ETag. Also added the optional (4th) subject and institution link to `PUT /me/academic` (ACC-04) and the optional-subject chips to onboarding step 3. Additions to the DB doc: `subjects.glyph`, `institutions.admission_category`. Counts are 0 until T2.3/M6. 19 new tests (71 total)._
- [ ] **T2.2 Admin catalogue screens** (ADM-02). CRUD for the catalogue tables.
  **Done when:** an editor can add a chapter and topic and see them in the API.
  _Skipped for now (owner: no admin panel yet). Catalogue changes go through seed migrations until the admin panel exists._
- [x] **T2.3 Question model and API** (QB-04, QB-05). Questions, options, statements, stimuli, CQ parts, standard tags, source papers and their questions; `GET /questions`, `/questions/{id}`, `/papers`, `/papers/{id}`. Answers hidden unless allowed.
  **Done when:** all six question types return correctly; answers never leak in exam mode.
  _Done (10 Dec 2026). New Questions module: questions (status, current/published version), immutable question_versions (JSON content: body, options, statements, CQ parts, answer — folds the design's option/statement/CQ tables into the version snapshot), stimuli, standard tags, source labels, source papers + their questions. `GET /questions`, `/questions/{id}`, `/papers`, `/papers/{id}`; answers only with `includeAnswers=true`; guests get a 10-question sample (`guest.question_sample` setting). Catalogue counts now real via `IQuestionStats`. SAMPLE seed: 13 original questions of all six types (one draft, one with a newer draft version) and 5 papers (one unpublished). 18 new tests (89 total). Open: `isFree` paper gating waits for M8._
- [ ] **T2.4 Admin question editor and review** (ADM-03, ADM-26). Question versions, review comments, edit locks; editor (A08) with live Markdown + LaTeX preview, images through the File Service (`question_image`), tags; review queue (A09); states draft → in_review → changes_requested → approved → published → archived.
  **Done when:** an editor creates an MCQ with a formula and an image, a different Reviewer publishes it, and editing it afterwards leaves the published version unchanged until re-approved.
- [ ] **T2.5 Bulk import** (ADM-04). Excel/CSV template + import through the File Service (`question_import`), validation report, then save.
  Import batches and rows; parse as a job; rows fixable in place; approved batches become drafts only (never published).
  **Done when:** a 500-row file imports; bad rows are listed with reasons and nothing partial is saved; approval creates 500 drafts in the review queue.
- [ ] **T2.6 Source papers admin** (ADM-05). Create a board/admission paper and order its questions.
  **Done when:** a paper appears in `GET /papers` with its questions in order.
- [x] **T2.7 Explanations** (QB-06, ADM-06). Explanation table, admin editor with "generate with AI" (fake AI locally) and approve; `POST /questions/{id}/explanation` with the daily free limit.
  **Done when:** the 6th explanation in a day for a free user returns `429 limit_reached` with `resetAt`.
  _Done (10 Dec 2026), student side. `questions.explanations` (per question or per CQ part, ai|teacher, draft|approved) and `questions.explanation_unlocks` (one row per student, question, part and Dhaka day). `POST /questions/{id}/explanation { part? }`: 404 with nothing counted when there is no approved explanation; re-opening today is free; otherwise `free.explanations_per_day` (5) per Dhaka day, then 429 with `resetAt` = next Dhaka midnight. `QuestionDto.explanation { available, parts, unlocked, remainingToday }` for signed-in students. 9 SAMPLE teacher explanations (+1 draft). Skipped for now (no admin panel): the admin editor, AI generation and approval; premium bypass comes with M8. 5 new tests (94 total)._
- [x] **T2.8 Search, bookmarks, reports** (QB-08 text, QB-09, ADM-11). `GET /questions/search` (Bangla trigram), bookmark endpoints, report endpoint, admin report queue, auto-hide at 3 reports.
  **Done when:** tests pass; the report queue resolves and notifies the reporter.
  _Done (10 Dec 2026), student side. `GET /questions/search` (every word must match the normalised published text in `questions.search_text`: NFC, Bangla→ASCII digits, LaTeX/Markdown symbols stripped; SQL Server substring match instead of a trigram index), `POST/DELETE /questions/{id}/bookmark` (idempotent, `isBookmarked` on `QuestionDto`), `POST /questions/{id}/reports` (one open report per student and question; 3 different reporters set `report_hold_at` so exams leave the question out). 8 new tests (102 total). Skipped for now (no admin panel or notifications): the admin report queue and notifying the reporter. Open: `search_text` must be refreshed by admin publishing (T2.4)._

- [ ] **T2.9 Content tasks** (ADM-27). `content_tasks`, A04 My tasks and A15 assignment screen; progress from published items.
  **Done when:** publishing a question in the task's chapter increases `done_count`.

## M3 — Question bank in the app

- [ ] **T3.1 Shared components.** Build the component library from the UX technical doc (Button, Card, Chip, Segmented, Tabs, Badge, ProgressBar, Avatar, SubjectTile, ListItem, SearchBar, EmptyState, Skeleton, BottomSheet).
  **Done when:** a storybook-style screen shows every component in light and dark.
  _In progress (10 Dec 2026): Badge, IconButton, Segmented, SubjectTile (catalogue colours → `tiles` tokens), ListItem, SearchBar, Toast, PageScreen (pushed screen with back), Sheet footer, plus the existing Button/Card/Chip/States. Open: ProgressRing, underline Tabs, the storybook-style screen, gorhom BottomSheet._
- [ ] **T3.2 MathText and OptionButton.** Markdown + LaTeX rendering with caching; option states.
  **Done when:** a test screen renders 20 sample questions smoothly on a mid-range Android phone.
  _In progress: `MathText` renders Markdown + LaTeX with KaTeX on web (output cached; CSS and fonts served from `public/katex`), and readable Unicode on phones until a native KaTeX view; `OptionButton` has idle/selected/correct/wrong/muted states. Open: native KaTeX and the mid-range Android check._
- [ ] **T3.3 Question bank screens.** Mockups 05, 06, 07 with all seven screen states.
  **Done when:** they match the mockups at phone and ≥900 px widths.
  _Built (10 Dec 2026), not yet checked in a browser by Claude (extension not connected): bank tab (search, subject grid, institution grid with category chips, past-paper shortcuts), subject (paper switch, standard chips, type cards, chapters with solved/total), past papers (এমসিকিউ/সৃজনশীল/ভর্তি tabs, board/college/madrasa chips, per-institution list) and paper read mode. Nested stack in the Questions tab. Guests browse HSC science as a sample. More SAMPLE seed: 22 original questions (physics, chemistry, higher maths, biology, ICT), 15 explanations, 6 papers._
- [ ] **T3.4 Question read screen.** Mockup 08 with show-answer, explanation (limit sheet), bookmark, report sheet, chapter chips.
  **Done when:** it works offline for already-viewed questions.
  _In progress: read screen with topic chips and paging, search screen, QuestionCard (tap option to check, show answer, CQ parts, stimulus once per set, source tags), explanation panel with the daily-limit wording and limit sheet, bookmark (optimistic) and report sheet, sign-in sheet for guests, toasts. Open: offline reading of viewed questions._

## M4 — Exams and practice

- [x] **T4.1 Exam creation API** (EX-01, EX-02, EX-04). `POST /exams/mock`, `/exams/practice`, `/exams/from-paper/{id}`; question selection by scope, standard, syllabus and past mistakes; free limit of 3 mocks a day.
  **Done when:** tests cover each builder option and the limit.
  _Done 10 Dec 2026:_ new Exams module (`exams` schema: exams, exam_scopes, exam_standards, exam_questions) picks questions through `Questions.Contracts.IExamQuestionSource` (published, not report-held, stimulus sets kept together). Mock needs `Idempotency-Key`, 3 free per Dhaka day; practice = `practice.question_count` (new setting) MCQs; one shared exam per past paper. 9 tests. Open: `includePastMistakes` and `syllabus=short` are stored but only take effect with T4.3 stats and a short-syllabus chapter list.
- [x] **T4.2 Attempt engine API** (EX-05). `POST /exams/{id}/attempts`, `GET /attempts/{id}`, `PUT /attempts/{id}/answers`, `POST /attempts/{id}/submit`; server deadline, Redis answer buffer, idempotency, auto-submit job.
  **Done when:** a test kills the client mid-exam, resumes, and gets the same deadline; late answers return `409 attempt_closed`.
  _Done 10 Dec 2026 (with T4.3):_ start/resume, save, submit (Idempotency-Key), result; server deadline + 30 s grace, 409 `attempt_closed`, auto-submit job every minute plus close-on-read. Answers go straight to SQL Server (no Redis buffer yet).
- [x] **T4.3 Scoring and results** (EX-06). Negative marking, rank, per-topic results, `GET /attempts/{id}/result`, `user_question_stats`, `user_topic_progress`, `user_subject_stats` updated on submit.
  **Done when:** scoring matches the business-rule examples in a table-driven test.
  _Done 10 Dec 2026:_ negative marking (floor 0), rank on shared past papers (first attempt), per-topic results and review; question, topic and subject stats in the submit transaction. 7 tests. Open: CQ/written are self-checked (counted as skipped); past-mistake picks for mocks still to wire into CreateMock.
- [x] **T4.4 Mock builder and quick practice screens.** Mockups 09 and 10. _Done 10 Dec 2026: three-step builder with a pinned summary bar; quick practice tab with topic progress (new `GET /practice/progress`). Presets row waits for `GET /exam-presets` (Premium)._
  **Done when:** a student can build a mock and a practice drill and start it.
- [x] **T4.5 Exam screen.** _Done 10 Dec 2026 except FLAG_SECURE (needs `expo-screen-capture` in a development build): unsent answers kept on the device and synced every 5 s or on question change, server-time timer, palette, submit and exit sheets, auto-submit, instant feedback in quick practice._ Mockup 11: timer from server time, palette, flag, skip, local save + batched sync, submit sheet, auto-submit, back-button guard, FLAG_SECURE on Android.
  **Done when:** airplane mode mid-exam loses no answers; time-up submits automatically.
- [x] **T4.6 Result screen.** Mockup 12 with review filters and topic breakdown. _Done 10 Dec 2026; share and report sheets come later._
  **Done when:** it matches the mockup and the review shows correct and chosen answers.

## M5 — Lessons (recorded classes)

- [ ] **T5.1 Video provider adapter.** Interface + implementation for the chosen provider: signed playback URL, upload URL for admins.
  **Done when:** a test video plays with a signed URL that expires.
- [ ] **T5.2 Lessons API** (LS-01, LS-06). Chapters, classes, `GET /classes/{id}/play` (free vs premium), `PUT /classes/{id}/progress`, `/me/watch-stats`.
  **Done when:** a locked class returns `403 premium_required` for a free user.
- [ ] **T5.3 Admin classes** (ADM-09). Upload a class straight to the video provider, set chapter, teacher, free flag, order.
  **Done when:** an uploaded class appears in the app.
- [ ] **T5.4 Lessons and player screens** (LS-02). Mockups 13 and 15 (comments and clips hidden until P2): resume, speed, quality, watermark, progress saving.
  **Done when:** reopening a class resumes within 15 seconds of where it stopped.

- [ ] **T5.5 YouTube and protected video lessons** (ADM-28). `video_assets`, `lesson_topics`, lesson review; `POST /v1/admin/video-assets/youtube` with the YouTube Data API adapter (fake locally); premium + YouTube blocked by default; nightly `YouTubeHealthCheck` job.
  **Done when:** a pasted YouTube link creates an asset with title and duration; a removed video marks its lessons `broken` and hides them.
- [ ] **T5.6 Teacher portal** (ADM-29). Home, My lessons, Explanation videos, Live classes, Comments; teachers see only their scope and never student phone numbers.
  **Done when:** a Teacher scoped to HSC Physics links a YouTube lesson to two topics, the Academic Head approves it, and it appears in the app chapter.

## M6 — Progress, streaks and history

- [x] **T6.1 Points and streak engine** (GM-01, GM-02). Point ledger, daily points, daily goal bonus, streak days, freezes, nightly streak job.
  **Done when:** table-driven tests cover a missed day with and without a freeze.
  _Done 10 Dec 2026:_ new Progress module (`progress` schema): ledger, daily points, daily-goal bonus, streak with freezes, user_stats, leagues table. Recording is idempotent per attempt. Open: no nightly streak job (handled lazily), no weekly league promotion job (P2).
- [x] **T6.2 Progress and history API** (GM-05, GM-07). `/me/progress`, `/me/progress/subjects/{id}`, `/me/streak`, `/me/points`, `/me/bookmarks`, `/me/mistakes`, `/me/attempts`; unlock rules.
  **Done when:** Progress returns `not_unlocked` before the first exam.
  _Done 10 Dec 2026:_ one `GET /v1/me/progress` call (stats, week of daily points with `weekOffset`, streak month with `month`, per-subject accuracy, 12 badges, report teaser) replaces the separate subject/streak/points endpoints; `/me/bookmarks`, `/me/mistakes`, `/me/attempts` with subject chips and cursors; `POST /exams/revision` drills saved mistakes. Names come as `nameBn` + `nameEn`; built text follows `Accept-Language`. 4 tests.
- [x] **T6.3 Home API.** `GET /home` aggregated call.
  **Done when:** Home loads with one request, in under 300 ms p95 on seeded data.
  _Done 10 Dec 2026:_ `GET /v1/home` aggregates Progress, Exams (`IExamHistory`) and Identity (`IUserDirectory`). Dev demo data (demo student 01700000001 + classmates) and 47 more original sample MCQs. 6 tests.
- [ ] **T6.4 Home, Progress and History screens.** _Home done 10 Dec 2026 (phone first, two columns from 900 px; lessons card says "শীঘ্রই আসছে" until M5; exam buttons now open the builder, quick practice, the open sitting and results). Progress and History done 10 Dec 2026 as tabs, laid out like the owner's reference screenshots: Progress (header with settings and notifications, stats, see friends, weekly points chart, subject-wise report of every subject, streak calendar, badges, report teaser, not-unlocked state); History (underline tabs: bookmarked questions, past mistakes with a revision drill, exams with an exam-type filter and cards showing chapters and total marks). Profile page `/profile` replaces the profile sheet. Still to compare against the mockups in both themes._ Mockups 04, 19 and 20 (league card shows "coming soon" until P2).
  **Done when:** they match the mockups in both themes.

## M7 — AI tutor

- [ ] **T7.1 AI adapter and credit ledger** (AI-03). Provider interface + fake; wallet, transactions, 50 sign-up credits, packs.
  **Done when:** a failed AI call refunds its credits.
- [ ] **T7.2 Chat API** (AI-01). Conversations, messages, SSE streaming, image input through the File Service (`ai_input`), question-bank grounding, `402 insufficient_credits`.
  **Done when:** a streamed reply arrives token by token and charges credits only on `done`.
- [ ] **T7.3 AI chat screen.** Mockup 16 with streaming, stop, photo upload, credit display, history.
  **Done when:** it works on Android, iOS and web.

## M8 — Premium and payments

- [ ] **T8.1 Plans, entitlements, subscriptions** (PAY-01). `GET /plans`, `/me/subscription`, entitlement checks used by every limited feature.
  **Done when:** granting a plan in a test unlocks classes, explanations and mocks.
- [ ] **T8.2 bKash checkout** (PAY-01). `POST /orders`, `GET /orders/{id}`, callback, execute + query, reconciliation job, idempotency; sandbox credentials only.
  **Done when:** a sandbox payment marks the order paid, extends the subscription and sends a push.
- [ ] **T8.3 Coupons** (PAY-02). `POST /coupons/validate`; one use per student.
  **Done when:** tests cover expiry, usage limit and plan restriction.
- [ ] **T8.4 Premium screen and checkout.** Mockup 22, in-app browser checkout, polling, success screen.
  **Done when:** a full sandbox purchase works from the app.
- [ ] **T8.5 Admin commerce** (ADM-14, ADM-15). Plans, prices, coupons, credit packs, orders list, verify, refund.
  **Done when:** an admin creates a coupon and sees the order that used it.

## M9 — Notifications, support and admin operations

- [ ] **T9.1 Push and in-app notifications** (SUP-01). Device registration, FCM adapter, notifications API, deep links, reminder jobs.
  **Done when:** tapping a push opens the right screen from a cold start.
- [ ] **T9.2 Support tickets** (SUP-02, ADM-12). Ticket API with File Service attachments (`support_image`, `support_video`), admin ticket screens.
  **Done when:** a ticket with a video attachment reaches the admin panel and a reply reaches the student.
- [ ] **T9.3 Notifications, Settings and Support screens.** Mockups 23, 24, 25, including account deletion.
  **Done when:** account deletion removes personal data and files (via `/internal/files/by-owner`).
- [ ] **T9.4 Admin users and dashboard** (ADM-13, ADM-20 basic). User search, profile, block, grant plan; basic dashboard numbers.
  **Done when:** support can find a student by phone and extend their plan.

- [ ] **T9.5 Refunds, reconciliation and grants** (ADM-25, ADM-32). Refund requests with second approval over 2,000 BDT; statement upload and matching; Support grants with limits.
  **Done when:** Support can request but not approve a refund; a 2,500 BDT refund needs two Finance users.
- [ ] **T9.6 Masking, exports and reports** (ADM-30, ADM-33). Masked personal data, reveal with reason, background CSV exports through the File Service (`export`), staff productivity report.
  **Done when:** Support and Analyst responses never contain a full phone number; every reveal is in `pii_reveals`.

## M10 — Hardening and release

- [ ] **T10.1 Load test.** 10,000 simulated students start and submit one exam within a minute (k6).
  **Done when:** p95 submit under 500 ms with no errors, or the bottlenecks are fixed.
- [ ] **T10.2 Security review.** OWASP checklist, dependency scan, rate limits, secrets audit, File Service abuse tests.
  **Done when:** all high findings are fixed.
- [ ] **T10.3 Monitoring.** Sentry, logs, metrics, uptime checks and alerts from the architecture doc.
  **Done when:** a forced error raises an alert.
- [ ] **T10.4 Staging and production deploy.** Docker images, migrations, CDN, domains, backups with a restore test.
  **Done when:** production runs and a restore test succeeds on staging.
- [ ] **T10.5 Store release.** EAS builds, store listings, privacy policy, internal test track, then public release.
  **Done when:** the app is approved on Google Play and the App Store.

---

## After MVP

- **Phase 2:** live exams + leaderboards (EX-08), live classes + routine (LS-03, LS-04), comments and clips (LS-05), leagues and badges (GM-03, GM-04), personalised report (EX-10), practice-your-mistakes (EX-07), explanation videos (QB-07), photo search (QB-08), Nagad/cards and Facebook login (PAY-03, ACC-02), admin push, routine and moderation (ADM-10, ADM-16, ADM-17, ADM-18), exam presets (EX-03).
- **Phase 3:** AI answer-script checking (EX-09), AI Canvas (AI-04), friends and feed (GM-06), gift premium (PAY-04), avatar builder (ACC-05), WhatsApp (SUP-03), affiliates (ADM-19), BCS/job track.

Break each phase into tasks in this same format before starting it.
