# Exam Prep Platform — Admin Panel: Backend API

9 Dec 2026 · Humayun Rashed

## Conventions

The admin API is part of the same ASP.NET Core modular monolith as the student API. It is not a separate service. Each module adds an `Admin` folder with its own controllers, under `/v1/admin`. This keeps one database transaction per action and one deploy. The Admin Panel: Roles and UX doc defines screens A01 to A44, which are referenced below.

| Topic | Rule |
| --- | --- |
| Base URL | `https://api.sikkhamontri.com/v1/admin/...` |
| Network | Admin routes are only served on the `admin-api` hostname behind the WAF. The student hostname returns 404 for `/v1/admin`. |
| Token audience | Staff tokens have `aud = sm-admin` and `typ = staff`. Student tokens (`aud = sm-app`) are rejected with 401. |
| Signing | RS256, same JWKS endpoint as the student API, separate key ID for staff tokens. |
| Format | JSON, camelCase, UTF-8. Bangla text is stored and returned as-is, normalised to NFC. |
| IDs | Public IDs only (`q_8Kd2...`, `stf_...`), never database integers. Same rule as the student API. |
| Paging | Cursor paging: `?limit=50&cursor=...`. Response: `{ items, nextCursor, total? }`. `total` only when `?count=true`, because counting is slow on large tables. |
| Filters and sort | `?filter[status]=draft&filter[subjectId]=sub_x&sort=-updatedAt`. Unknown filters return 400. |
| Errors | RFC 7807 problem JSON with `code`, `title`, `detail`, `traceId`. Admin-specific codes: `permission_denied`, `out_of_scope`, `approval_required`, `step_up_required`, `locked_by_other`, `version_conflict`, `self_approval_not_allowed`. |
| Concurrency | Every editable item has `version` (int). Updates send `If-Match: <version>`. A mismatch returns 409 `version_conflict` with the current item. |
| Idempotency | All POSTs that change money, grants, publish or bulk actions require `Idempotency-Key`. Kept for 24 hours. |
| Approval-gated actions | Return 202 with `{ approvalId, status: "pending" }` instead of doing the action. The UI shows "Sent for approval". |
| Bulk actions | `POST .../bulk` with `{ ids: [...], action, params }`, up to 500 IDs. Over 50 IDs runs as a background job and returns 202 with `jobId`. |
| Audit | Every non-GET request writes an audit entry in the same transaction. Middleware captures actor, IP, user agent, route, item, and before and after values. |
| Rate limits | 600 requests per minute per staff member; exports 10 per hour; reveal personal data 30 per hour. |
| Time | Stored in UTC, returned as ISO 8601 with offset. Business dates (exam day, routine day) use Asia/Dhaka. |
| OpenAPI | Separate document at `/swagger/admin/v1/swagger.json`, used to generate the Next.js client. |

## Staff authentication

Staff sign in with email, password and an authenticator code. There is no OTP-by-SMS login for staff, and no sign-up endpoint.

| Method | Path | Body | Result |
| --- | --- | --- | --- |
| POST | /auth/invites | `{ email, name, roles: [{ roleCode, scopes, expiresAt }] }` | 201 invite (needs `staff.invite`) |
| GET | /auth/invites/{token} | — | Invite details (name, email, roles) if valid |
| POST | /auth/invites/{token}/accept | `{ password }` | `{ setupToken, totpSecret, otpauthUrl }` |
| POST | /auth/2fa/enroll | `{ setupToken, code }` | `{ backupCodes[10] }` and the account becomes active |
| POST | /auth/login | `{ email, password }` | `{ challengeId }` (password alone never gives a token) |
| POST | /auth/2fa/verify | `{ challengeId, code }` or `{ challengeId, backupCode }` | `{ accessToken, expiresIn }` and an httpOnly refresh cookie |
| POST | /auth/refresh | refresh cookie | New access token; rotates the refresh token |
| POST | /auth/step-up | `{ code }` | `{ stepUpToken }` valid 5 minutes |
| POST | /auth/logout | — | Revokes the session |
| GET | /auth/me | — | Profile, roles with scopes, flat permission list, session info |
| POST | /auth/password/forgot | `{ email }` | 202 always (no account hint) |
| POST | /auth/password/reset | `{ token, password, code }` | Needs a valid 2FA code too |

Token and session rules:

- **Access token:** 15 minutes. Claims: `sub` (staff ID), `sid` (session ID), `aud = sm-admin`, `amr = [pwd, otp]`, `perm_ver`. Permissions are **not** in the token, so a role change works without waiting for the token to expire.
- **Refresh token:** httpOnly, Secure, SameSite=Strict cookie on the admin domain. 12 hours absolute, and refresh fails after 15 minutes idle (5 minutes for Finance and Super Admin).
- **Step-up:** endpoints marked "step-up" below need header `X-Step-Up: <stepUpToken>`. Missing or expired returns 401 `step_up_required`.
- **Lockout:** 5 wrong passwords or codes in 15 minutes locks the account for 30 minutes and emails the staff member and Admin.
- **Password:** at least 12 characters, checked against a breached-password list. Stored with ASP.NET Identity's PBKDF2 hasher (or Argon2id).
- **IP allowlist:** if `staff.ipAllowlist` is set for the person or their role, requests from other IPs get 403 `ip_not_allowed`.
- **Session list:** `GET /auth/sessions` and `DELETE /auth/sessions/{sid}` let a staff member end their other sessions. Deactivating a staff member ends all of them.

## Authorization

Every admin request goes through the same checks, in this order. The first failing check stops the request.

```mermaid
flowchart TD
    A[Check staff token<br/>aud = sm-admin, 2FA done] -->|invalid| X1[401 unauthorized]
    A --> B[Load permissions and scopes<br/>Redis, cleared on role change]
    B --> C{Has the permission code?}
    C -->|no| X2[403 permission_denied]
    C --> D{Item inside the scope?}
    D -->|no| X3[403 out_of_scope]
    D --> E{Step-up code fresh?<br/>only marked actions}
    E -->|no| X4[401 step_up_required]
    E --> F{Needs a second approver?}
    F -->|yes| X5[202 approval request created]
    F --> G[Run action and write audit<br/>one transaction, then 200]
```

The checks are done by the server on every call. The UI uses `GET /auth/me` only to hide buttons the person cannot use.

### .NET implementation

1. **Attribute per endpoint.** Every admin action has `[RequirePermission(Permissions.Questions.Publish)]`. An architecture test fails the build if any admin controller action is missing it.
2. **Policy provider.** A custom `IAuthorizationPolicyProvider` turns `perm:questions.publish` into a policy with a `PermissionRequirement`. No policies are registered by hand.
3. **Permission handler.** `PermissionHandler` loads the staff member's grants from `IStaffPermissionCache` (Redis key `perm:{staffId}:{permVer}`, 60-second expiry). It succeeds if any active role grants the code, or the staff has Super Admin.
4. **Scope check in the service, not the controller.** Scope depends on the item, which is only known after loading it. Services call `_access.EnsureInScope(Permissions.Questions.Edit, question.SubjectId)`. For lists, `_access.ScopeFilter(code)` returns the allowed IDs, applied as a `WHERE` clause.
5. **Step-up.** `[RequireStepUp]` is an endpoint filter that checks the `X-Step-Up` token's signature, staff ID and 5-minute age.
6. **Approvals.** `[RequiresApproval("refund.large", When = typeof(LargeRefundRule))]` makes the action create an `approval_request` and return 202 when the rule says so. Approving replays the stored command through MediatR, so the same handler and validation run.
7. **Audit.** An EF Core `SaveChangesInterceptor` writes `audit_log` rows from tracked changes, in the same transaction. A request-scoped `IAuditContext` adds actor, IP and reason.

```csharp
[ApiController, Route("v1/admin/questions")]
public sealed class QuestionsAdminController(ISender mediator) : ControllerBase
{
    [HttpPost("{id}/publish")]
    [RequirePermission(Permissions.Questions.Publish)]
    [RequireIdempotencyKey]
    public Task<IActionResult> Publish(string id, PublishQuestionRequest body, CancellationToken ct)
        => mediator.Send(new PublishQuestion(id, body.PublishAt), ct).ToActionResult();
}

// inside PublishQuestionHandler
var q = await _db.Questions.FindByPublicIdAsync(cmd.Id, ct);
_access.EnsureInScope(Permissions.Questions.Publish, q.SubjectId);
if (q.AuthorId == _current.StaffId) throw new SelfApprovalNotAllowed();
q.Publish(cmd.PublishAt, _clock);   // domain method checks status == Approved
```

## Permission codes

Permission codes follow the pattern `area.action`. They live in one C# static class (`Permissions.cs`) and are seeded into the `permissions` table at startup. A code marked **scoped** is checked against the staff member's scope for that role. Codes marked **step-up** also need a fresh 2FA code.

| Area | Codes |
| --- | --- |
| Syllabus | `syllabus.read`, `syllabus.manage` |
| Institutions | `institutions.read`, `institutions.manage` |
| Questions | `questions.read` (scoped), `questions.create` (scoped), `questions.edit` (scoped), `questions.submit`, `questions.review` (scoped), `questions.publish` (scoped), `questions.archive` (scoped, approval), `questions.assign` |
| Imports | `imports.create` (scoped), `imports.approve` (scoped) |
| Question reports | `qreports.read`, `qreports.resolve` (scoped) |
| Content tasks | `tasks.read`, `tasks.manage` |
| Exams | `exams.read`, `exams.manage` (scoped), `exams.publish` (scoped), `exams.results.publish`, `exams.recheck` |
| Lessons | `lessons.read`, `lessons.create` (scoped), `lessons.edit.own`, `lessons.edit.any`, `lessons.publish` (scoped), `lessons.selfPublish` |
| Explanation videos | `explanations.create` (scoped), `explanations.publish` |
| Live classes | `live.host` (scoped), `live.manage` |
| Routines and batches | `routines.manage` (scoped), `batches.manage`, `enrolments.manage` |
| Comments | `comments.reply` (scoped), `comments.moderate` |
| Students | `students.read`, `students.pii.reveal` (step-up), `students.edit`, `students.ban` (approval for permanent), `students.reset` |
| Grants | `grants.small` (within limits), `grants.large` (approval), `grants.approve` |
| Support | `tickets.read`, `tickets.reply`, `tickets.assign`, `macros.manage` |
| Orders and payments | `orders.read`, `orders.pii` |
| Refunds | `refunds.request`, `refunds.approve` (step-up), `refunds.approve.large` (step-up) |
| Plans and coupons | `plans.manage` (approval), `coupons.manage` |
| Reconciliation and payouts | `reconcile.manage`, `payouts.manage` (step-up) |
| Engagement | `campaigns.manage`, `campaigns.send` (step-up when the audience is over 10,000), `banners.manage`, `blog.manage`, `segments.manage` |
| Gamification settings | `gamification.read`, `gamification.manage` (approval) |
| Reports | `reports.content`, `reports.exams`, `reports.learning`, `reports.revenue`, `reports.staff`, `exports.create`, `exports.pii` (step-up) |
| Staff and roles | `staff.read`, `staff.invite`, `staff.manage`, `staff.2fa.reset` (step-up), `roles.manage` (step-up, Super Admin only) |
| Settings | `settings.read`, `settings.manage` (step-up, approval), `integrations.manage` (step-up, approval) |
| Audit and jobs | `audit.read`, `audit.read.finance`, `jobs.read`, `jobs.retry` |
| Approvals | `approvals.read` (sees requests they can decide) — deciding uses the underlying approve code |

The default role-to-code mapping is the seed file `seed/roles.json`, built from the permission matrix in the Roles and UX doc. Super Admin has a wildcard `*`, which is checked in code, not stored as every code.

## Data model additions

The admin side adds 24 tables (the 23 below that are new, plus settings_history), extends video_assets and changes 6 existing ones. New tables are owned by the module named in the first column, following the "modules own their tables" rule. The Database Design doc should be updated with these (see the change log doc).

### New tables

| Module | Table | Key columns | Notes |
| --- | --- | --- | --- |
| Identity | staff | id, public\_id, email (unique, citext), name, password\_hash, totp\_secret (encrypted), status (invited, active, suspended, deactivated), last\_login\_at, ip\_allowlist (inet\[\]), self\_publish (bool) | Separate from `users` (students); users.role keeps only student and affiliate. Optional `linked_user_id` for staff who also study. |
| Identity | staff\_invites | id, email, token\_hash, invited\_by, roles\_json, expires\_at, accepted\_at | Token valid 72 hours |
| Identity | staff\_backup\_codes | staff\_id, code\_hash, used\_at | 10 per staff |
| Identity | staff\_sessions | id, staff\_id, refresh\_hash, ip, user\_agent, created\_at, last\_seen\_at, revoked\_at |  |
| Identity | roles | id, code (unique), name, description, is\_system, created\_by | 13 seeded system roles |
| Identity | permissions | code (PK), area, description, requires\_step\_up, requires\_approval | Seeded from code |
| Identity | role\_permissions | role\_id, permission\_code |  |
| Identity | staff\_roles | id, staff\_id, role\_id, granted\_by, starts\_at, expires\_at | One row per assignment |
| Identity | staff\_role\_scopes | staff\_role\_id, scope\_type (level, subject, chapter, batch), scope\_id | No rows means unscoped |
| Platform | approval\_requests | id, public\_id, action\_code, subject\_type, subject\_id, payload\_json, maker\_id, status (pending, approved, rejected, expired, cancelled), checker\_id, decided\_at, note, expires\_at | Generic maker-checker |
| Platform | audit\_log | id (bigint), at, actor\_type (staff, system, user), actor\_id, action, subject\_type, subject\_id, ip, user\_agent, before\_json, after\_json, reason, trace\_id | Append-only; monthly partitions; app DB user has INSERT only |
| Platform | pii\_reveals | id, staff\_id, user\_id, field, reason, at | Also written to audit\_log |
| Platform | export\_jobs | id, staff\_id, kind, params\_json, status, file\_id, row\_count, expires\_at | File stored in File Service, private bucket |
| Platform | edit\_locks | subject\_type, subject\_id, staff\_id, expires\_at | 5-minute soft locks |
| Content | question\_versions | id, question\_id, version\_no, body\_json (stem, options, answer, explanation, media file IDs), created\_by, created\_at | Immutable. Attempts point to a version. |
| Content | question\_reviews | id, question\_id, version\_no, reviewer\_id, decision (approved, changes\_requested), created\_at |  |
| Content | review\_comments | id, question\_id, version\_no, author\_id, anchor (stem, option\_a..d, explanation), body, resolved\_at |  |
| Content | content\_tasks | id, title, assignee\_id, scope\_type, scope\_id, kind (mcq, cq, lesson, explanation\_video), target\_count, done\_count, due\_date, status, created\_by |  |
| Content | import\_batches | id, public\_id, uploaded\_by, file\_id, subject\_id, status (parsing, has\_errors, ready, pending\_approval, approved, rejected), row\_count, error\_count, approval\_id |  |
| Content | import\_rows | id, batch\_id, row\_no, raw\_json, parsed\_json, errors\_json, duplicate\_of\_question\_id, question\_id |  |
| Learning | video\_assets | id, public\_id, provider (youtube, hls, live\_recording), external\_id (YouTube video ID or the provider's asset ID), duration\_sec, thumbnail\_url, embeddable, status (ok, processing, broken), last\_checked\_at | Already exists in the Database Design (Lessons); this adds the youtube provider, external\_id, embeddable, last\_checked\_at and the broken status |
| Learning | lesson\_topics | lesson\_id, topic\_id, start\_sec, sort | Many-to-many with optional jump time |
| Learning | lesson\_reviews | id, lesson\_id, reviewer\_id, decision, note, created\_at |  |
| Commerce | refund\_requests | id, public\_id, order\_id, amount, reason, requested\_by, ticket\_id, status, approval\_id, gateway\_refund\_id, processed\_at |  |

### Changed tables

| Table | Change |
| --- | --- |
| questions | Add `status` (draft, in\_review, changes\_requested, approved, published, archived), `current_version`, `published_version`, `author_id` (staff), `reviewer_id`, `publish_at`, `version` (concurrency). Content columns move to `question_versions`. |
| attempt\_answers | Add `question_version` so past results keep their wording. |
| lessons | Add `status`, `author_id` (staff), `video_asset_id`, `access` (free, premium), `notes_file_id`, `version`. Drop direct video URL columns. |
| explanation\_videos | Add `video_asset_id`, `status`, `author_id`. |
| question\_reports | Already has `status` and `resolved_by`; add `resolution_note` and `group_key` (reports on the same question are grouped). |
| system\_settings | Add `updated_by`, `approval_id`; keep every change in a `settings_history` table. |

## Endpoints: staff, roles, approvals and tasks

All paths below are under `/v1/admin`. The Screen column refers to the Roles and UX doc.

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| GET | /dashboard | any staff | A03 | Returns only the cards the caller may see: `{ cards: [{ key, data }] }` |
| GET | /staff | `staff.read` | A42 | Filter by role, status, scope |
| GET | /staff/{id} | `staff.read` | A42 | Roles, scopes, sessions, last 20 audit entries |
| PATCH | /staff/{id} | `staff.manage` | A42 | Name, status, self\_publish, IP allowlist |
| POST | /staff/{id}/roles | `staff.manage` | A42 | `{ roleCode, scopes: [{ type, id }], startsAt, expiresAt }`. Cannot grant a role above the caller's own. |
| DELETE | /staff/{id}/roles/{staffRoleId} | `staff.manage` | A42 | Takes effect within 60 seconds |
| POST | /staff/{id}/deactivate | `staff.manage` | A42 | Revokes all sessions; keeps authored content |
| POST | /staff/{id}/2fa/reset | `staff.2fa.reset` + step-up | A42 | Staff must enroll again at next login |
| GET | /roles | `staff.read` | A42 | Roles with permission codes |
| POST | /roles | `roles.manage` + step-up | A42 | Custom role |
| PUT | /roles/{code}/permissions | `roles.manage` + step-up | A42 | Replaces the list. System roles can be edited but not deleted. |
| GET | /permissions | `staff.read` | A42 | All codes with area and flags |
| GET | /approvals | `approvals.read` | A05 | `?status=pending&mine=maker\|checker`. Only returns requests the caller can decide or made. |
| GET | /approvals/{id} | `approvals.read` | A05 | Includes a diff of what will change |
| POST | /approvals/{id}/approve | the action's approve code | A05 | `{ note }`. Rejects with `self_approval_not_allowed` if caller is the maker. Runs the action in the same transaction. |
| POST | /approvals/{id}/reject | the action's approve code | A05 | `{ note }` required |
| POST | /approvals/{id}/cancel | maker only | A05 |  |
| GET | /tasks/mine | any staff | A04 | Tasks assigned to the caller, with progress |
| GET | /tasks | `tasks.read` | A15 | Filter by assignee, subject, status, due date |
| POST | /tasks | `tasks.manage` | A15 | `{ title, assigneeId, scope, kind, targetCount, dueDate }` |
| PATCH | /tasks/{id} | `tasks.manage` | A15 | `done_count` is computed from published items, not edited |
| GET | /search | any staff | Top bar | `?q=` searches students, questions, orders, lessons the caller can read. Max 5 per type. |
| GET | /notifications | any staff | Top bar | Staff notifications; `POST /notifications/read` marks read |

## Endpoints: content

Scoped permissions are checked against the question's subject or chapter. A list call silently filters to the caller's scope. A call on a single item outside the scope returns 403 `out_of_scope`.

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| GET | /syllabus | `syllabus.read` | A06 | Full tree: levels, subjects, papers, chapters, topics, with question counts by status |
| POST | /syllabus/{nodeType} | `syllabus.manage` | A06 | `nodeType` = levels, subjects, chapters, topics. `{ parentId, nameBn, nameEn, sort }` |
| PATCH | /syllabus/{nodeType}/{id} | `syllabus.manage` | A06 | Rename, reorder, move |
| POST | /syllabus/{nodeType}/{id}/merge | `syllabus.manage` | A06 | `{ intoId }` moves all questions and lessons; job if large |
| GET | /institutions, /paper-sets | `institutions.read` | A13 |  |
| POST/PATCH | /institutions, /paper-sets | `institutions.manage` | A13 |  |
| GET | /questions | `questions.read` | A07 | Filters: subject, chapter, topic, status, difficulty, type, source, authorId, paperSetId, reported, text search (Bangla full-text) |
| POST | /questions | `questions.create` | A08 | Creates a draft with version 1. Media are File Service IDs (purpose `question_image`). Returns `similar[]` if over 85% similar to existing questions. |
| GET | /questions/{id} | `questions.read` | A08 | Current draft, published version, status, lock holder |
| PUT | /questions/{id} | `questions.edit` | A08 | `If-Match` required. Editing a published question creates a new draft version; the published one stays live. |
| GET | /questions/{id}/versions | `questions.read` | A08 | Version list; `/versions/{n}` for one, `/versions/{a}/diff/{b}` for a diff |
| POST | /questions/{id}/lock | `questions.edit` | A08 | Takes or renews the 5-minute lock; 409 `locked_by_other` with holder name |
| POST | /questions/{id}/submit | `questions.submit` | A08 | Draft or changes\_requested → in\_review |
| POST | /questions/bulk | depends on action | A07 | Actions: submit, tag, move, set difficulty, assign, archive (approval) |
| GET | /reviews/queue | `questions.review` | A09 | Next items in scope, oldest first, excluding the caller's own |
| POST | /questions/{id}/review | `questions.review` | A09 | `{ decision: approve \| changes_requested, comments: [{ anchor, body }] }`. Author cannot review. |
| POST | /questions/{id}/publish | `questions.publish` | A09 | `{ publishAt? }`. Status must be approved. Clears the practice cache for that chapter. |
| POST | /questions/{id}/archive | `questions.archive` | A07 | 202 approval if the question was used in any exam |
| GET/POST | /questions/{id}/comments | `questions.read` / `questions.edit` | A08 | Review comments; `POST .../comments/{cid}/resolve` |
| POST | /imports | `imports.create` | A10 | `{ fileId, subjectId, format: xlsx \| docx }`. File uploaded first through File Service with purpose `question_import`. Parsing runs as a job. |
| GET | /imports/{id} | `imports.create` | A11 | Status and counts |
| GET | /imports/{id}/rows | `imports.create` | A11 | `?filter[hasErrors]=true` |
| PATCH | /imports/{id}/rows/{rowNo} | `imports.create` | A11 | Fix a row in place; re-validated at once |
| POST | /imports/{id}/submit | `imports.create` | A11 | Needs zero errors. Creates an approval request. |
| GET | /imports/template | `imports.create` | A10 | Downloads the Excel template with dropdowns for chapters and topics |
| GET | /question-reports | `qreports.read` | A12 | Grouped by question, sorted by open count |
| POST | /question-reports/{groupKey}/resolve | `qreports.resolve` | A12 | `{ outcome: fixed \| rejected, note, replyToStudents }`. If the answer key changed, starts a regrade job. |
| GET | /media | `questions.read` or `lessons.read` | A14 | Proxies File Service admin listing with "used by" counts |

## Endpoints: exams and results

An exam can only contain published questions. When an exam is published, the question versions it uses are frozen into `exam_questions.question_version`.

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| GET | /exams | `exams.read` | A16 | Filter by type (weekly, live, model, practice\_preset), status, level, batch, date range |
| POST | /exams | `exams.manage` | A17 | `{ type, title, levelId, batchIds, templateId? }` creates a draft |
| GET | /exams/{id} | `exams.read` | A17 | Sections, rules, questions, schedule |
| PUT | /exams/{id} | `exams.manage` | A17 | `If-Match`. Rules: durationMin, negativeMark, shuffleQuestions, shuffleOptions, showResultAt, access (free, premium, batch), attemptsAllowed |
| PUT | /exams/{id}/sections | `exams.manage` | A17 | `[{ title, subjectId, questionIds[] \| rule }]` |
| POST | /exams/{id}/pick | `exams.manage` | A17 | `{ rule: { chapterIds, count, difficultyMix, excludeUsedWithinDays: 28 } }` returns suggested IDs; does not save |
| GET | /exams/{id}/preview | `exams.read` | A17 | The exact payload the app will get |
| POST | /exams/{id}/publish | `exams.publish` | A17 | Validates (enough questions, times in future, no draft questions), freezes versions, schedules reminder notifications |
| POST | /exams/{id}/unpublish | `exams.publish` | A17 | Only before start time |
| POST | /exams/{id}/clone | `exams.manage` | A16 |  |
| GET/POST/PUT | /exam-templates | `exams.manage` | A18 | Reusable blueprints |
| GET | /exams/{id}/results | `exams.read` | A19 | Score histogram, percentiles, top 100, per-question stats (correct %, skip %, discrimination index, option spread) |
| POST | /exams/{id}/results/publish | `exams.results.publish` | A19 | Makes results and merit list visible; sends notifications |
| POST | /exams/{id}/results/hold | `exams.results.publish` | A19 | `{ reason }` |
| GET | /exams/{id}/attempts | `exams.read` | A19 | Paged list; personal data masked |
| GET | /rechecks | `exams.recheck` | A20 | Student disputes, grouped by question |
| POST | /rechecks/{id}/decide | `exams.recheck` | A20 | `{ outcome: key_changed \| rejected, newCorrectOption?, note }`. Key change starts a regrade job for every attempt and updates points and leagues. |
| GET | /exams/live/{id}/monitor | `exams.read` | A19 | Live counts: joined, submitted, average progress. Also pushed over SignalR group `admin-exam-{id}`. |

## Endpoints: lessons, videos, live classes and routines

Teachers call the same endpoints as the full panel. Their scope (subjects and batches) and `lessons.edit.own` limit what they see and change.

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| GET/POST/PATCH | /courses, /batches | `batches.manage` | A21 | Course, batch, enrolment window, teacher per subject |
| GET | /lessons | `lessons.read` | A22 | Teachers get their own and co-taught lessons |
| POST | /lessons | `lessons.create` | A23 | `{ courseId, subjectId, chapterId, titleBn, access, topics: [{ topicId, startSec }] }` |
| PUT | /lessons/{id} | `lessons.edit.own` or `.any` | A23 | `If-Match` |
| POST | /video-assets/youtube | `lessons.create` | A23 | `{ url }`. Server extracts the 11-character video ID, calls YouTube Data API `videos.list` for title, duration, thumbnail, `status.embeddable` and privacy. Rejects non-embeddable or private videos. Returns an existing asset if the ID was already added. |
| POST | /video-assets/upload | `lessons.create` | A23 | No body. Returns a direct upload URL from the video provider adapter (class videos never go through the File Service). Status is `processing` until the provider's ready webhook arrives. |
| GET | /video-assets/{id} | `lessons.read` | A23 | Status, duration, where used |
| PUT | /lessons/{id}/video | `lessons.edit.own` | A23 | `{ videoAssetId }`. If the asset is YouTube and access is premium, returns 422 `youtube_premium_blocked` unless the setting allows it. |
| PUT | /lessons/{id}/topics | `lessons.edit.own` | A23 | Replaces topic links with optional start times |
| POST | /lessons/{id}/submit | `lessons.edit.own` | A23 | Publishes at once if the teacher has `lessons.selfPublish`, otherwise goes to review |
| POST | /lessons/{id}/review | `lessons.publish` | A23 | `{ decision, note }` |
| POST | /lessons/{id}/publish | `lessons.publish` | A23 |  |
| GET | /lessons/{id}/analytics | `lessons.read` | A22 | Views, unique viewers, average watch %, drop-off by minute (HLS only), comments count |
| GET/POST/PUT | /explanation-videos | `explanations.create` | A24 | Link a video asset to a question or a chapter. Same review flow. |
| GET/POST/PUT | /live-classes | `live.manage` (schedule), `live.host` (own) | A25 | `{ batchId, subjectId, startsAt, durationMin, hostId, provider }` |
| POST | /live-classes/{id}/start | `live.host` | A25 | Returns host link; notifies the batch |
| POST | /live-classes/{id}/end | `live.host` | A25 | Saves attendance. If a recording file arrives, a job creates a draft lesson from it. |
| GET | /routines | `routines.manage` | A26 | `?batchId&from&to` |
| PUT | /routines/{batchId}/days/{date} | `routines.manage` | A26 | `[{ kind: lesson \| exam \| live, refId, sort }]` |
| POST | /routines/{batchId}/copy-week | `routines.manage` | A26 | `{ fromWeekStart, toWeekStart }` (week starts Saturday) |
| GET | /comments | `comments.reply` | A27 | `?status=unanswered` within scope |
| POST | /comments/{id}/reply | `comments.reply` | A27 | Marked as a teacher reply in the app |
| POST | /comments/{id}/pin, /hide | `comments.moderate` or own lesson | A27 | Hide requires a reason |

## Endpoints: students, support, commerce, engagement, settings, reports and audit

Personal data (phone, email, payment reference) is masked in every response unless the caller has the matching reveal permission and has made a reveal call.

### Students and support

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| GET | /students | `students.read` | A28 | Search by phone (exact match on the full number, result masked), name, public ID |
| GET | /students/{id} | `students.read` | A29 | Profile, plan, credits, streak, recent exams, tickets, staff notes |
| POST | /students/{id}/reveal | `students.pii.reveal` + step-up | A29 | `{ field: phone \| email, reason }`. Returns the value once; logged in `pii_reveals`. |
| POST | /students/{id}/notes | `students.read` | A29 | Internal staff note |
| POST | /students/{id}/grants | `grants.small` or `grants.large` | A29 | `{ kind: premium_days \| ai_credits \| streak_freeze, amount, reason, ticketId? }`. Over the Support limit returns 202 approval. Written to the credit and entitlement ledgers. |
| POST | /students/{id}/reset | `students.reset` | A29 | `{ what: streak \| practice_history \| device_bindings, reason }` |
| POST | /students/{id}/ban | `students.ban` | A29 | `{ until?, reason }`. Permanent bans return 202 approval. Revokes student sessions. |
| POST | /students/{id}/unban | `students.ban` | A29 |  |
| GET/POST/PUT | /segments | `segments.manage` | A30 | Saved filters; `GET /segments/{id}/count` |
| GET | /tickets | `tickets.read` | A31 | Filter by status, assignee, category |
| GET | /tickets/{id} | `tickets.read` | A31 | Thread, attachments (File Service signed URLs), linked order |
| POST | /tickets/{id}/messages | `tickets.reply` | A31 | `{ body, macroId?, internal: bool }` |
| PATCH | /tickets/{id} | `tickets.reply` / `tickets.assign` | A31 | Status, assignee, category, priority |
| GET/POST/PUT | /macros | `macros.manage` | A31 | Saved replies in Bangla and English |

### Commerce

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| GET | /orders | `orders.read` | A32 | Filter by status, method, plan, date, coupon |
| GET | /orders/{id} | `orders.read` | A32 | Payment events from the gateway, entitlement history |
| POST | /refunds | `refunds.request` | A33 | `{ orderId, amount, reason, ticketId? }` creates a request |
| POST | /refunds/{id}/approve | `refunds.approve` + step-up | A33 | Over 2,000 BDT or order older than 30 days needs `refunds.approve.large` from a second person. Calls the gateway refund API as a job. |
| POST | /refunds/{id}/reject | `refunds.approve` | A33 |  |
| GET/POST/PUT | /plans | `plans.manage` | A34 | Price changes return 202 approval and apply from a set date |
| GET/POST/PUT | /coupons | `coupons.manage` | A35 | Code, percent or fixed, max uses, per-user limit, plan filter, dates |
| POST | /reconciliations | `reconcile.manage` | A36 | `{ provider: bkash \| nagad, fileId }` statement upload; matching runs as a job |
| GET | /reconciliations/{id} | `reconcile.manage` | A36 | Matched, unmatched in statement, unmatched in orders |
| POST | /reconciliations/{id}/resolve | `reconcile.manage` | A36 | Link a payment to an order, or mark as investigated |
| GET | /payouts | `payouts.manage` | A37 | Monthly statements per teacher |
| POST | /payouts/{id}/mark-paid | `payouts.manage` + step-up | A37 | `{ paidAt, reference }` |

### Engagement and settings

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| GET/POST/PUT | /campaigns | `campaigns.manage` | A38 | `{ channel: push \| sms \| inapp, segmentId, contentBn, scheduleAt }` |
| POST | /campaigns/{id}/send | `campaigns.send` | A38 | Step-up when the audience is over 10,000. Quiet hours 10 PM to 8 AM Dhaka time are enforced. |
| GET/POST/PUT | /banners, /blog-posts | `banners.manage`, `blog.manage` | A39 | Images through File Service (`blog_image`) |
| GET | /settings | `settings.read` | A43 | Grouped: gamification, limits, exams, lessons, support, commerce |
| PUT | /settings/{group} | `settings.manage` or `gamification.manage` + step-up | A40, A43 | Returns 202 approval. History kept in `settings_history`. |
| PUT | /integrations/{provider} | `integrations.manage` + step-up | A43 | Keys are write-only; responses show only the last 4 characters |

### Reports, exports, audit and jobs

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| GET | /reports/content | `reports.content` | A41 | Published per week by subject and author, queue age, coverage gaps, report rates |
| GET | /reports/exams | `reports.exams` | A41 | Participation, score trends, hardest questions |
| GET | /reports/learning | `reports.learning` | A41 | DAU, practice volume, streaks, retention cohorts |
| GET | /reports/revenue | `reports.revenue` | A41 | Revenue by day, plan, method; refunds; coupon cost |
| GET | /reports/staff | `reports.staff` | A41 | Output per staff: questions written, reviewed, sent back rate, tickets closed, response time |
| POST | /exports | `exports.create` (+ `exports.pii` + step-up for personal data) | A41 | `{ kind, params }`. Runs as a job; result in File Service private bucket; link valid 24 hours. |
| GET | /exports/{id} | owner | A41 | Status and signed download URL |
| GET | /audit | `audit.read` or `audit.read.finance` | A44 | Filter by actor, action, subject, date. Finance-only readers see commerce entries only. |
| GET | /audit/subject/{type}/{id} | read permission on that subject | History drawer | Item history |
| GET | /jobs | `jobs.read` | A44 | Hangfire job summary, failed jobs |
| POST | /jobs/{id}/retry | `jobs.retry` | A44 |  |

### Other admin endpoints

These endpoints come from the original Backend API doc and keep their behaviour, now with permission codes.

| Method | Path | Permission | Screen | Notes |
| --- | --- | --- | --- | --- |
| POST | /questions/{id}/explanations/generate | `questions.edit` | A08 | AI draft of the explanation, saved into the draft only; uses the platform AI budget, not student credits |
| GET/POST/PUT | /syllabus/admission-units | `syllabus.manage` | A06 | University admission units (for example, Dhaka University Ka unit) |
| PUT | /paper-sets/{id}/questions | `institutions.manage` | A13 | Ordered question list of a past paper ("source paper" in the Database Design doc) |
| GET/PUT | /plans/{id}/entitlements | `plans.manage` | A34 | Which features and limits a plan unlocks; changes need approval |
| GET/POST/PUT | /credit-packs | `plans.manage` | A34 | AI credit packs and prices |
| POST | /orders/{id}/verify | `orders.read` + `refunds.approve` | A32 | Manually confirm a payment the gateway did not report (with the gateway transaction ID); step-up |
| GET/PUT | /pages/{slug} | `blog.manage` | A39 | About, terms and privacy pages |
| GET/POST/PUT | /affiliates, /affiliate-commissions, /affiliate-payouts | `affiliates.manage` (P3) | — | Affiliate Manager role, phase 3 |

## Background jobs, events and notifications

All jobs run in the existing Hangfire worker. Each job is idempotent and writes an audit entry with `actor_type = system`.

| Job | When | What it does |
| --- | --- | --- |
| `ParseImportBatch` | On import upload | Reads xlsx or docx, validates rows, finds duplicates (trigram similarity over 0.85 on normalised stem) |
| `CommitImportBatch` | On import approval | Creates draft questions and versions, links images |
| `PublishScheduled` | Every minute | Publishes questions and lessons whose `publish_at` has passed |
| `RegradeAttempts` | On answer-key change | Recalculates scores, points ledger, league standings; notifies affected students |
| `ExpireApprovals` | Hourly | Marks expired requests and notifies the maker |
| `ExpireRoleAssignments` | Hourly | Removes staff roles past `expires_at`; clears permission cache |
| `YouTubeHealthCheck` | Nightly 3 AM Dhaka | Calls YouTube Data API in batches of 50 IDs. Marks assets `broken` if removed, private or not embeddable; hides linked lessons; notifies teacher and Academic Head. Uses about 1 quota unit per 50 videos. |
| `VideoReadyWebhook` | On provider webhook | Handles the video provider's ready webhook: stores duration and thumbnail, sets the asset to ok |
| `LessonFromRecording` | On live class end | Creates a draft lesson with the recording |
| `ProcessRefund` | On refund approval | Calls bKash or Nagad refund API, retries 3 times, updates entitlement |
| `MatchReconciliation` | On statement upload | Matches by transaction ID, then amount and time window |
| `BuildPayouts` | 1st of month, 2 AM | Teacher statements from watch time or fixed fee |
| `RunExport` | On export request | Streams CSV to File Service, sets 24-hour expiry |
| `SendCampaign` | At schedule time | Sends in batches of 1,000 through FCM or the SMS adapter |
| `ContentTaskProgress` | On publish events | Updates `done_count` on matching tasks |
| `AuditPartitionMaintenance` | Monthly | Creates next month's partition; archives partitions older than 24 months to cold storage |

### Domain events used across modules

`QuestionPublished`, `QuestionVersionChanged`, `AnswerKeyChanged`, `LessonPublished`, `VideoAssetBroken`, `RefundApproved`, `StaffRoleChanged`, `SettingsChanged`, `ApprovalDecided`. They are written to the existing outbox table and handled after commit.

### Staff notifications

In-app (bell icon) and email. Real-time updates use SignalR group `staff-{staffId}`.

| Event | Who is notified |
| --- | --- |
| Task assigned or due in 24 hours | Assignee |
| Item sent back with comments | Author |
| Approval request created | Everyone who can decide it (in scope) |
| Approval decided | Maker |
| Video broken | Lesson author, Academic Head |
| Ticket assigned | Support agent |
| Job failed 3 times | Super Admin |
| New staff login from a new device or country | That staff member |

## Testing and rollout checklist

The admin API is ready when every item below passes in CI or on staging.

- [ ] A permission test matrix generated from `seed/roles.json`: for every endpoint, every role gets the expected 200, 202 or 403. A new endpoint without a permission attribute fails the build (an architecture test scans all admin controllers).
- [ ] Scope tests: an editor scoped to Physics gets 403 `out_of_scope` on a Chemistry question, and list calls return only Physics items.
- [ ] Maker-checker tests: the maker cannot approve their own request; approving runs the action exactly once even if called twice.
- [ ] Student tokens get 401 on every `/v1/admin` route; staff tokens get 401 on student-only routes that need a student ID.
- [ ] Step-up endpoints fail without `X-Step-Up` and with an expired token.
- [ ] Audit test: every non-GET admin request creates exactly one audit row with before and after values; the app database user cannot UPDATE or DELETE `audit_log`.
- [ ] Version test: editing a published question leaves the published version unchanged for students until it is approved; past attempts still show the old wording.
- [ ] Regrade test: changing an answer key updates scores, points and league positions for all affected attempts.
- [ ] YouTube test: a fake YouTube API returns removed, private and non-embeddable videos; the matching lessons become `broken` and are hidden.
- [ ] Masking test: Support and Analyst responses never contain a full phone number or email.
- [ ] Load test: review queue and question list respond under 300 ms at 500,000 questions.
- [ ] Seed script creates the first Super Admin from environment variables and forces 2FA enrollment on first login.
- [ ] Staging uses fake bKash, Nagad, SMS and YouTube adapters only (per CLAUDE.md "never do" rules).
