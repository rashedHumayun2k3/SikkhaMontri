# Backend API — what is built

This file records the endpoints as built. The full design is still `backend-api.pdf`; where this file differs, this file describes the code, and the difference is listed under "Differences from the PDF".

## Conventions

- Base path `/v1`. Success: `{ "data": …, "meta": { "nextCursor": null, "serverTime": "…" } }`.
- Errors: RFC 7807 problem JSON with a stable `code` and a `title` in the request language (`Accept-Language: bn` by default, or `en`). Validation errors add `errors: { field: [messages] }`.
- Language: the app sends `Accept-Language: bn` (default) or `en`. Names come as `nameBn` + `nameEn` pairs (the app picks one). Text the API builds is returned in the request language: exam titles for mock, quick practice and the mistakes revision (built from the exam's scopes on every read, so an exam made in Bangla reads in English later), history and Home headings and details, and problem titles. Source-paper titles and question content are stored text and are not translated.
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
| `GET /v1/questions/search?q=&subject=&limit=&cursor=` | Text search across published questions (Guest). `q` 2–100 characters; every word must appear in the question (stimulus, body, statements, options, CQ parts). Bangla digits match ASCII digits; LaTeX and Markdown symbols are ignored. Same `QuestionDto` list (never answers), ordered by id, cursor-paged. Guests: first page only, capped by `guest.question_sample`. |
| `POST /v1/questions/{id}/bookmark`, `DELETE /v1/questions/{id}/bookmark` | Signed in. 204, idempotent. Adding needs a published question (404 otherwise). `QuestionDto.isBookmarked` is `true`/`false` for signed-in students, `null` for guests. |
| `POST /v1/questions/{id}/reports` `{ reason, note? }` | Signed in. `reason`: `wrong_answer`, `wrong_question`, `typo`, `explanation`, `other` (`other` needs a `note`); `note` ≤ 500. → 201 `{ id (rp_…), questionId, reason, note, status: "open", createdAt }`. While the student has an open report on that question, reporting again returns it with 200. When `reports.auto_hide_threshold` (3) different students have open reports, the question gets `report_hold_at`: it stays readable, but exams (M4) leave it out until staff resolve the reports. |
| `GET /v1/papers?subject=&paper=&institution=&kind=&year=&filter=&limit=&cursor=` | Published past papers, newest first: `{ id, kind, titleBn, year, sessionLabel, filter, institution?, subject?, durationMin, totalMarks, questionCount, isFree }`. |
| `GET /v1/papers/{id}?includeAnswers=` | `{ paper, questions: [{ no, marks, question }] }` in paper order. |
| `POST /v1/exams/mock` `{ scopes: [{ chapter, topics? }], standards?, syllabus?, questionType?, questionCount?, durationMin?, negativeMarking?, includePastMistakes? }` | Signed in; `Idempotency-Key` header required (≤ 64). → 201 `ExamCreatedDto { examId (ex_…), kind, title, questionCount, durationMin, totalMarks, negativeMarking, negativeMarkValue, mocksLeftToday }`; same key and body → 200 with the same exam; same key, other body → 409 `duplicate_request`. `questionType` `mcq` (5–100, default 25), `cq` (1–10) or `written` (1–30); `durationMin` 1–300 (default = count); `syllabus` `full`/`short`. Only published questions without a report hold, picked at random; stimulus sets stay together. Fewer matches than asked → the exam uses what there is; none → 400 on `scopes`. Negative marking (`exam.negative_mark`, 0.25) only for MCQ. Over `free.mocks_per_day` (3, Dhaka day) → 429 `limit_reached`, `limit: "mocks"`. |
| `POST /v1/exams/practice` `{ topic? , chapter? }` | Signed in. Quick drill of `practice.question_count` (10) MCQs from a topic (`t_…`) or chapter code; untimed, no negative marking, no daily limit. 201 `ExamCreatedDto`. Unknown topic/chapter 404. |
| `POST /v1/exams/from-paper/{paperId}` | Signed in. Opens a published past paper as a timed exam in paper order with the paper's marks and time; one shared exam per paper (everyone gets the same `examId`). Negative marking for `admission_mcq`. Draft or unknown paper 404. → 200 `ExamCreatedDto`. |
| `POST /v1/exams/{examId}/attempts` | Signed in. Start (201) or resume the open sitting (200, same deadline). Own mocks/practice only; past-paper exams are shared. → `AttemptDto { id (at_…), exam, status, startedAt, deadlineAt?, serverNow, items[{ position, marks, question }], answers[{ questionId, option }] }`; options carry `isCorrect: null` until submit. A sitting whose time ran out is closed first. |
| `GET /v1/attempts/{id}` | Own attempt; closes it (auto-submit) if the deadline + 30 s grace has passed. |
| `PUT /v1/attempts/{id}/answers` `{ answers: [{ questionId, option }] }` | Upsert, `option: null` clears; MCQ only, ≤ 200 per call. → `{ answered, serverNow, deadlineAt, feedback? }`. After the deadline + grace: 409 `attempt_closed`. Quick practice only: `feedback[{ questionId, selected, isCorrect, correctOptions[] }]` for every answered question (instant feedback), an answered question cannot be changed, and on resume `AttemptDto` shows `isCorrect` for the answered questions. |
| `POST /v1/attempts/{id}/submit` `{ answers? }` | `Idempotency-Key` required. Scores, updates `user_question_stats`, `user_topic_progress`, `user_subject_stats` and records points; submitting a closed attempt returns its result. → `AttemptResultDto { score, totalMarks, correct, wrong, skipped, accuracyPct, timeTakenSec, pointsAwarded, rank?, participants?, topics[], review[] }`. Negative marking per wrong answer, never below 0; CQ/written count as skipped (self-checked). Rank (past papers, first attempt only): score, then less time, then earlier submit. |
| `GET /v1/attempts/{id}/result` | Same result; 409 while still open. |
| `GET /v1/practice/progress?subject=` or `?chapter=` | Signed in; exactly one of the two. The student's topic progress for the quick-practice list: `{ masteredPct (80), drillSize (10), topics: [{ topic (t_…), chapter, attempted, correct, progressPct, lastPracticedAt }] }`, most recent first. `progressPct = correct ÷ max(attempted, drillSize)`, so one lucky answer is not mastery. Untouched topics are left out. Unknown subject/chapter 404. |
| `GET /v1/me/progress?weekOffset=&month=` | Signed in. Progress screen (GM-05): `stats { totalPoints, rank, students, examsTaken, currentStreak, longestStreak, freezesLeft }`, `week { offset, start, total, days[7] { date, points } }` (Saturday–Friday, `weekOffset` −52…0), `month { year, month, activeDays, days { date, status: active\|frozen } }` (`month=yyyy-MM`, not in the future), `subjects [{ code, nameBn, nameEn, correct, wrong, skipped, accuracyPct }]`, `badges [{ code, earned }]` (12 codes), `report`. 403 `not_unlocked` until the first submitted exam. |
| `GET /v1/me/bookmarks?subject=&cursor=&limit=` | Signed in. Newest first: `{ total, subjects [{ code, nameBn, nameEn, count }], items [{ savedAt, question }] }`, cursor paging (limit 1–50, default 20). |
| `GET /v1/me/mistakes?subject=&cursor=&limit=` | Signed in. Questions whose last answer was wrong (skips do not count): `{ total, subjects, items [{ question (with answers), selected, wrongCount, lastAttemptedAt, topic { id, nameBn, nameEn }, subjectCode }] }`. |
| `GET /v1/me/attempts?subject=&kind=&cursor=&limit=` | Signed in. Submitted sittings, newest first; `kind` is `mock`, `quick_practice` or `source_paper` (400 otherwise). `{ total, subjects, items [{ attempt: RecentAttempt, subjects [{ code, nameBn, nameEn, count }], chapters [{ code, nameBn, nameEn, count }] }] }`: each sitting's subjects and chapters with their question counts (the History card chips). Heading, detail and title in the request language. |
| `POST /v1/exams/revision` `{ subject? }` | Signed in. Quick practice of up to `practice.question_count` saved mistakes (201, `ExamCreatedDto`); 400 when there are none. |
| `GET /v1/home` | Signed in. One call for Home: `stats { totalPoints, currentStreak, longestStreak, freezesLeft, examsTaken, activeToday }`, `dailyGoal { target, answered, pointsToday, bonus, met }`, `week[7]` (Sat–Fri: active, frozen, missed, today, upcoming), `resume?`, `recentExams[3]`, `league`, `setup { percent, tasks[profile, mocks, practice, streak] }`, `report { unlocked, examsNeeded, weakTopics[] }`, `lessons { available: false }`. |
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
- Search runs on SQL Server, so there is no PostgreSQL trigram index: `questions.search_text` holds the normalised published wording (binary collation) and every query word is a substring match. Fine for the MVP question count; revisit (n-gram table or full-text) before the bank passes about 100k questions. Admin publishing (T2.4) must refresh `search_text` with `QuestionSearchText.Of`.
- `questions.report_hold_at` is our addition for the "hidden from exams at 3 reports" rule.
- Not built yet: the admin report queue and notifying the reporter (ADM-11; waits for the admin panel and notifications, M9), `GET /me/reports` (Settings, T9.3) and `GET /me/bookmarks` (History, T6.2).
- Exams store the question version they used (`exams.exam_questions.question_version`) and a copy of the chapter/topic, so later edits never change a built exam. Past mistakes (`includePastMistakes`) are stored but only take effect when `user_question_stats` exists (T4.3); until then picks are random.
- `POST /exams/from-paper` is idempotent by design (one exam per paper), so it needs no `Idempotency-Key`.
- Answers are saved straight to SQL Server (no Redis buffer yet); the auto-submit job (`exams-auto-submit`, every minute) and every read close expired sittings.
- Points: `progress.point_transactions` (unique per user, reason, ref) is the ledger; `user_daily_points` and `user_stats` are updated in the same transaction with the stats row locked. Reason `daily_goal` (our addition) pays `points.daily_goal_bonus` once per Dhaka day. Repeats answered correctly within `points.repeat_window_days` earn nothing. If recording fails, the attempt keeps `points_awarded = null` and Home or the result retries.
- Streak: no nightly job; a missed day is covered by a freeze when the next activity arrives, and the displayed streak drops to 0 once the gap exceeds the freezes held.
- League (P2 in the plan, built early for Home): students in the same league (`user_stats.league_code`, iron by default) ranked by points since Saturday, top `league.group_size`; no weekly promotion job or groups of 50 yet.
- Development only: `DemoData:Enabled` seeds a demo student (sign in with 01700000001, OTP at `/dev/sms-outbox`) with two weeks of real attempts and 14 classmates. Names and numbers are made up.
- `GET /practice/progress` also accepts `?subject=` (one call for the whole quick-practice list) and returns only touched topics; the app joins it with the subject tree. The mastery threshold (80%) is a constant for now, not a setting.
- `GET /exam-presets` (admission presets, Premium) is not built yet; the mock builder has no preset row until Premium (M8).
- Development only: questions 83–112 (migration `EvenMoreSampleMcqs`) are more original sample MCQs so every vector topic, kinematics and inverse matrices have a drill. Like all seed questions, they are sample content to replace before launch.
- Level list follows the onboarding mockup (five tiles: ৫–৮, এসএসসি, দাখিল, এইচএসসি/অ্যাডমিশন, আলিম).
