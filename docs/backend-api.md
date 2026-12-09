# Backend API — what is built

This file records the endpoints as built. The full design is still `backend-api.pdf`; where this file differs, this file describes the code, and the difference is listed under "Differences from the PDF".

## Conventions

- Base path `/v1`. Success: `{ "data": …, "meta": { "nextCursor": null, "serverTime": "…" } }`.
- Errors: RFC 7807 problem JSON with a stable `code` and a Bangla `title` (the app always sends `Accept-Language: bn`). Validation errors add `errors: { field: [messages] }`.
- Auth: `Authorization: Bearer <access token>` (RS256, 15 min, audience `sm-app`). 401 `code` is `token_expired` (refresh and retry once) or `unauthenticated`.
- `X-App-Version` below setting `app.min_version` → 426 `update_required`.
- Rate limit: 300 requests/min per client overall, plus the OTP limits below → 429 `rate_limited` with `retryAfter`.

## Main API (port 5000)

| Method and path | Notes |
| --- | --- |
| `POST /v1/auth/otp/send` `{ phone }` | → `{ expiresIn, resendAfter, codeLength }`. 3 sends/10 min per phone, 10/hour per IP. |
| `POST /v1/auth/otp/verify` `{ phone, code, device? }` | → `AuthResponse { accessToken, refreshToken, expiresIn, isNew, user { id, name, batch } }`. Wrong code: 400 `otp_invalid` + `attemptsLeft`; void/expired: `otp_expired`; blocked: `account_blocked`. |
| `POST /v1/auth/google` `{ idToken, device? }` | Same response. |
| `POST /v1/auth/refresh` `{ refreshToken }` | → new pair; the old refresh token stops working. |
| `POST /v1/auth/logout` | 204. |
| `GET /v1/me`, `PUT /v1/me` | Profile (`name`, `gender`, `dateOfBirth`, `address`). |
| `PUT /v1/me/photo` `{ fileId }` | Attaches an `avatar` file through the File Service, detaches the previous one. |
| `PUT /v1/me/academic` | `{ levelCode, groupCode?, batchId, institutionName?, ssc*, optionalSubjectCodes?, institutionId? }`; first save ends onboarding. At most one optional (4th) subject, and it must be optional for that batch and group (`optionalSubjectCodes` error otherwise). `GET /me` returns `academic.optionalSubjects` and `academic.institution`. |
| `GET/PUT /v1/me/settings` | |
| `GET /v1/catalog/levels` | Levels with groups and batches, `{ code, nameBn, nameEn, batches: [{ id, nameBn, nameEn, examYear, kind }] }`; ETag, `max-age=86400`. |
| `GET /v1/catalog/subjects?batchId=&group=` | `{ batch, groupCode, subjects: [{ code, nameBn, nameEn, glyph, colour, isOptional, isAdmissionOnly, paperCount, chapterCount, questionCount, solvedCount }] }`. No `group` = every group's subjects. 404 unknown batch; 400 unknown group. ETag. |
| `GET /v1/catalog/subjects/{code}/tree` | `{ subject, papers: [{ code, paperNo, nameBn, nameEn, chapters: [{ code, chapterNo, nameBn, nameEn, questionCount, solvedCount, topics: [{ id, nameBn, nameEn, questionCount, solvedCount }] }] }] }`. ETag. |
| `GET /v1/catalog/standards` | `{ standards: [{ code, nameBn, nameEn }] }` — academic, main_book, engineering, medical, varsity. ETag. |
| `GET /v1/institutions?type=&category=&admissionTarget=&q=&limit=&cursor=` | Cursor-paged list (`limit` 1–100, default 50) of `{ id, type, nameBn, nameEn, shortName, district, isAdmissionTarget, admissionCategory, units: [{ id, nameBn, nameEn, groupCode }] }`. |
| `GET /v1/questions?subject=&chapter=&topic=&standard=&type=&difficulty=&includeAnswers=&limit=&cursor=` | Published questions (Guest). At least one of subject/chapter/topic. Without a token: at most `guest.question_sample` (10) and no paging (a cursor gives 401). `QuestionDto { id, type, version, body, stimulus?, stimulusOrder, options[{label, body, isCorrect?}], statements[{numeral, body}], cqParts[{part, kind, marks, body, answer?}], answer?, difficulty, marks, subject, chapter?, topic?, standards[], sources[{paperId, label}] }`. Answers only with `includeAnswers=true`. |
| `GET /v1/questions/{id}?includeAnswers=` | One published question; drafts are 404. Signed in: `explanation { available, parts[] ("" = whole question, or ka…gha), unlocked[] (today), remainingToday }`; guests get `null`. |
| `POST /v1/questions/{id}/explanation` `{ part? }` | Signed in. → `{ questionId, part, body (Markdown + LaTeX), authorType, correctOptions[], answer?, remainingToday, resetAt }`. Counts 1 toward `free.explanations_per_day` (5) per Dhaka day; re-opening today is free. No approved explanation: 404, nothing counted. Over the limit: 429 `limit_reached`, `limit: "explanations"`, `resetAt` (next Dhaka midnight). |
| `GET /v1/papers?subject=&paper=&institution=&kind=&year=&filter=&limit=&cursor=` | Published past papers, newest first: `{ id, kind, titleBn, year, sessionLabel, filter, institution?, subject?, durationMin, totalMarks, questionCount, isFree }`. |
| `GET /v1/papers/{id}?includeAnswers=` | `{ paper, questions: [{ no, marks, question }] }` in paper order. |
| `GET /.well-known/jwks.json`, `/.well-known/openid-configuration` | Public signing key. |
| `GET /dev/sms-outbox` | Development only: OTP messages the fake SMS sender "sent". |

## File Service (port 5100)

| Method and path | Notes |
| --- | --- |
| `POST /v1/uploads` `{ purpose, fileName, contentType, sizeBytes }` | → `{ fileId, uploadUrl, uploadMethod, expiresAt }`; checks purpose type/size and the daily quota (429 `limit_reached`). |
| `PUT {uploadUrl}` | Raw bytes to local storage (signed link). |
| `POST /v1/uploads/{fileId}/complete` | Starts scan + processing; poll `GET /v1/files/{fileId}` until `ready` or `rejected`. |
| `GET /v1/files/{fileId}`, `/url` | Owner only; private files get a short signed link. |
| `/internal/files/{id}/attach`, `/detach`, `/urls`, `/by-owner/{userId}` | Main API only, `X-Service-Key` header. |

File error codes: `file_type_not_allowed`, `file_too_large`, `file_rejected`, `file_not_ready`, `upload_expired`. Attaching another user's file is 403 `forbidden`; a file already attached elsewhere is 409 `conflict`.

## Differences from the PDF

- OTP valid 5 minutes, resend after 60 s (starting values; to confirm).
- `otp_invalid` / `otp_expired` split, with `attemptsLeft`.
- Subjects and chapters are addressed by their `code` (`phys`, `phys_1_2`), topics by a public id (`t_…`), institutions by `in_…`.
- `questionCount` / `solvedCount` are 0 until questions (T2.3) and student stats (M6) exist.
- `/catalog/subjects` takes `batchId` (and `group`) as query parameters instead of reading the signed-in user's profile, so one cached answer serves guests and students alike.
- Question wording lives in `question_versions.body_json` (body, options, statements, CQ parts, answer) as an immutable snapshot, as the admin doc asks; the database design's `question_options`, `question_statements` and `cq_parts` tables are folded into that JSON. Students only see `published_version`.
- `isFree` on papers is returned but not enforced until Premium (M8).
- Explanation unlock is `POST` (it uses up quota) and returns the explanation in the same call; the question DTO carries `explanation.parts`/`unlocked` so the app knows which buttons to show.
- Level list follows the onboarding mockup (five tiles: ৫–৮, এসএসসি, দাখিল, এইচএসসি/অ্যাডমিশন, আলিম).
