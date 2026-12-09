# Exam Prep Platform — Database Design

8 Dec 2026 (updated 9 Dec 2026) · Humayun Rashed

## Overview

This schema covers every feature found in the Chorcha.net audit (8 Dec
2026), in 10 modules and about 130 tables, including the staff,
permission and content-workflow tables added for the admin panel. It
targets PostgreSQL 16; every type has a direct SQL Server equivalent for
a .NET (EF Core) backend.

**Conventions**

- Table and column names are snake_case and plural (`users`,
  `exam_attempts`).

- Every table has `id bigint` (identity) as its primary key. Tables
  whose rows appear in URLs also have `public_id varchar(12)`, a random
  short id like `yBQXBmdC9r`, so internal ids never leak.

- Every table has `created_at` and `updated_at` (`timestamptz`). Content
  tables add `deleted_at` for soft delete, and `is_active` where an
  admin can hide a row.

- Display text is bilingual: `name_bn` and `name_en`, because the app
  switches between Bangla and English.

- Rich text (questions, explanations) is stored as Markdown with LaTeX
  in `text` columns; images live in object storage and the database
  keeps the URL.

- Money is `numeric(12,2)` in BDT. Points and credits are integers, and
  every change to them is a ledger row, never an in-place edit.

- Status fields use short `varchar` codes with a `CHECK` constraint
  (shown as `draft | published` in the tables below).

- Columns marked **FK** reference the `id` of the table named.

**Files:** uploaded files belong to the separate File Service, which has
its own database (`files`, `file_variants`, `upload_purposes`,
`file_events`). This database stores only a `file_id` (plus a cached
public URL for public files) wherever a table below mentions an image,
photo or attachment URL; the `file_uploads` table listed under Indexes
is not created here. See the System Architecture document.

## Module map

<figure data-embed="node/23e55730-122f">

<figcaption>module map · 10 modules in 4 layers</figcaption>
</figure>

Content tables hang off the catalogue tree; every student action is a
row in the activity layer, and the derived layer is updated from those
rows when an exam or practice is submitted.

## Users, accounts and settings

One `users` row per person, with sign-in methods, academic profile and
app settings in their own tables. Bots seeded on the leaderboard are
ordinary users with `is_bot = true`, so they can be filtered out of
reports.

| Table                       | Main columns                                                                                                                                                                                                                   | Notes                                                      |
|-----------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------|
| `users`                     | public_id, full_name, email (unique), phone (unique), password_hash, avatar_url, date_of_birth, gender (`male | female`), address, role (`student | affiliate`), is_bot, status (`active | blocked | deleted`), last_active_at | Email or phone may be null, but not both                   |
| `user_auth_providers`       | user_id FK, provider (`google | facebook | phone`), provider_user_id, linked_at                                                                                                                                                | "Link account" (Google, Facebook) in Settings              |
| `otp_codes`                 | phone, code_hash, purpose (`login | verify | reset`), expires_at, attempt_count, used_at                                                                                                                                       | Phone sign-in and password reset                           |
| `user_sessions`             | user_id FK, refresh_token_hash, device_name, platform (`web | android | ios`), ip, expires_at, revoked_at                                                                                                                      | Logout revokes the row                                     |
| `user_devices`              | user_id FK, platform, push_token, app_version, last_seen_at                                                                                                                                                                    | Push notifications                                         |
| `user_academic_profiles`    | user_id FK (unique), institution_id FK, institution_name, level_id FK, group_id FK, batch_id FK, ssc_roll, ssc_reg_no, ssc_board, ssc_passing_year, completed_at                                                               | Settings \> Academic info; batch decides all content shown |
| `user_optional_subjects`    | user_id FK, subject_id FK                                                                                                                                                                                                      | Optional (4th) subject choice                              |
| `user_avatars`              | user_id FK (unique), config jsonb (face, hair, outfit, colours), image_url                                                                                                                                                     | Avatar builder (/settings/avatar)                          |
| `user_settings`             | user_id FK (unique), language (`bn | en`), theme (`light | dark | system`), sound_enabled, correct_sound, wrong_sound, whatsapp_phone, whatsapp_opt_in                                                                         | App settings: sound effects, language, WhatsApp            |
| `account_deletion_requests` | user_id FK, reason, requested_at, processed_at                                                                                                                                                                                 | Settings \> Delete account                                 |

## Academic catalogue

The catalogue is a tree: level \> batch, and subject \> paper \> chapter
\> topic. Questions, classes, exams and progress all hang off chapter
and topic ids, so this tree is the backbone of the whole schema.

| Table                | Main columns                                                                                                                                                            | Notes                                                           |
|----------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------|
| `levels`             | code, name_bn, name_en, sort_order                                                                                                                                      | Class 5, 6, 7, 8, SSC, Dakhil, HSC/Admission, Alim              |
| `academic_groups`    | code, name_bn, name_en                                                                                                                                                  | Science, English Version, Humanities, Commerce                  |
| `batches`            | public_id, level_id FK, name_bn, name_en, exam_year, kind (`academic | admission | readmission`), starts_on, ends_on, is_active                                         | HSC 2027, HSC 2028, Admission 2026, Re-admission 2025           |
| `subjects`           | code (`phys`), name_bn, name_en, glyph (tile mark, e.g. প, ∑), colour (theme palette key), icon_file_id, is_admission_only, sort_order, is_active                                                                                                    | 14 subjects incl. GK, Mental Ability, Psychology, IBA           |
| `batch_subjects`     | batch_id FK, group_id FK, subject_id FK, is_optional, sort_order                                                                                                        | Which subjects a batch and group sees                           |
| `papers`             | subject_id FK, paper_no, code (`phys_1`), name_bn, name_en                                                                                                              | 1st and 2nd paper                                               |
| `chapters`           | paper_id FK, chapter_no, code (`chem_1_3`), name_bn, name_en, sort_order                                                                                                | Vectors, Newtonian Mechanics, ...                               |
| `topics`             | chapter_id FK, name_bn, name_en, sort_order                                                                                                                             | Sub-topics, e.g. 11 under Vectors                               |
| `question_standards` | code (`academic | main_book | engineering | medical | varsity`), name_bn                                                                                                | The five tracks and the mock builder's "question standard" step |
| `institutions`       | public_id, type (`school | college | madrasa | university | medical | board | exam_body`), name_bn, name_en, short_name (BUET), district, logo_file_id, is_admission_target, admission_category (`engineering | medical | university | business | job`, the mockup 05 filter) | Schools for profiles; universities and boards for past papers   |
| `admission_units`    | institution_id FK, name (Ka unit, A unit, FBS), group_id FK                                                                                                             | DU Ka, JU A, BUP FBS, ...                                       |
| `teachers`           | user_id FK (nullable), full_name, photo_url, university, department, years_teaching, bio                                                                                | Shown on lessons, explanation videos and the premium page       |
| `teacher_subjects`   | teacher_id FK, subject_id FK                                                                                                                                            | A teacher can teach several subjects                            |

## Question bank

Every question is stored once and reused everywhere: read archive, board
and admission papers, mock exams, quick practice and AI search. A
question links to the papers it appeared in, which gives the source tags
("BUET 25-26", "All Board 26").

| Table                    | Main columns                                                                                                                                                                                                                                                                                                 | Notes                                                                                                   |
|--------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------------------------------------------|
| `questions`              | public_id, type (`mcq | mcq_statement | cq | written | knowledge | comprehension`), body_md, stimulus_id FK, subject_id FK, paper_id FK, chapter_id FK, topic_id FK, difficulty (1–5), marks, status (`draft | review | published`), created_by FK, published_at                                             | `mcq_statement` = the i/ii/iii "which is correct?" format; `knowledge`/`comprehension` = Ka/Kha bhandar |
| `question_stimuli`       | body_md, image_urls jsonb                                                                                                                                                                                                                                                                                    | Shared passage or diagram for stimulus MCQ sets (7.1, 7.2) and for CQs                                  |
| `question_options`       | question_id FK, label (`ka | kha | ga | gha`), body_md, is_correct, sort_order                                                                                                                                                                                                                               | Four options in a 2×2 grid                                                                              |
| `question_statements`    | question_id FK, numeral (`i | ii | iii`), body_md                                                                                                                                                                                                                                                            | Statements for the multi-statement format                                                               |
| `cq_parts`               | question_id FK, part (`ka | kha | ga | gha`), kind (`knowledge | comprehension | application | higher`), marks, body_md, answer_md                                                                                                                                                                           | Parts of a creative question                                                                            |
| `question_standard_tags` | question_id FK, standard_id FK                                                                                                                                                                                                                                                                               | A question can be Academic and Engineering at once                                                      |
| `source_papers`          | public_id, kind (`board_mcq | board_cq | test_paper | admission_mcq | admission_written | bcs | ntrca`), institution_id FK, admission_unit_id FK, subject_id FK, paper_id FK, year, session_label (`25-26`), board, filter (`board | madrasa | college`), duration_min, total_marks, question_count, is_free | Past board papers, BUET 2001–02 to 2025–26, BCS prelims, NTRCA                                          |
| `source_paper_questions` | source_paper_id FK, question_id FK, question_no, marks                                                                                                                                                                                                                                                       | Gives each question its source tags and order                                                           |
| `question_source_labels` | question_id FK, label, teacher_id FK                                                                                                                                                                                                                                                                         | Extra tags not tied to a paper, e.g. a teacher's name                                                   |
| `explanations`           | question_id FK, cq_part (`ka`…`gha`, null = whole question; CQ parts live in the version JSON), body_md, author_type (`ai | teacher`), ai_model, status (`draft | approved`), reviewed_by FK, reviewed_at                                                                                                                                                                                                  | Step-by-step solution in Bangla with LaTeX                                                              |
| `explanation_videos`     | public_id, question_id FK, teacher_id FK, video_asset_id FK, like_count, view_count, comment_count                                                                                                                                                                                                           | Explanation videos page, filtered by chapter                                                            |
| `explanation_unlocks`    | user public id (no cross-module FK), question_id FK, cq_part (`""` = whole question), unlocked_on date (Dhaka day)                                                                                                                                                                                                                                                  | Counts toward the free 5-per-day limit; unique per user, question and day                               |

## Exams and practice

One `exams` table holds every kind of test: a custom mock, a past paper
opened as a timed exam, a weekly live exam, a quick-practice drill and
an AI-made exam. Each sitting is an `exam_attempts` row, and each answer
an `attempt_answers` row; scores, mistakes and progress are all computed
from those.

| Table                  | Main columns                                                                                                                                                                                                                                                                                                                                                                           | Notes                                                                              |
|------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------|
| `exams`                | public_id, kind (`mock | source_paper | live | weekly | quick_practice | ai_generated`), title, batch_id FK, course_id FK, source_paper_id FK, created_by FK, question_type (`mcq | cq | written`), syllabus (`full | short`), question_count, duration_min, total_marks, negative_marking, negative_mark_value, include_past_mistakes, starts_at, ends_at, practice_after_end, status | Live exams use starts_at/ends_at, then become Practice                             |
| `exam_scopes`          | exam_id FK, subject_id FK, paper_id FK, chapter_id FK, topic_id FK                                                                                                                                                                                                                                                                                                                     | Topics picked in builder step 1; null below a level = "All topics"                 |
| `exam_standards`       | exam_id FK, standard_id FK                                                                                                                                                                                                                                                                                                                                                             | Builder step 2 (Engineering, Varsity, Medical, ...)                                |
| `exam_presets`         | name (DU Ka, BUET, Medical + Dental), institution_id FK, admission_unit_id FK, config jsonb (subjects, counts, minutes)                                                                                                                                                                                                                                                                | The ~27 preset chips                                                               |
| `exam_questions`       | exam_id FK, question_id FK, position, marks                                                                                                                                                                                                                                                                                                                                            | Frozen question list, so a result never changes later                              |
| `exam_attempts`        | public_id, exam_id FK, user_id FK, mode (`exam | practice`), status (`in_progress | submitted | expired`), started_at, submitted_at, time_taken_sec, correct_count, wrong_count, skipped_count, score, accuracy_pct, points_awarded, rank                                                                                                                                              | Results page: marks, accuracy, time taken, correct/skipped/wrong                   |
| `attempt_answers`      | attempt_id FK, question_id FK, cq_part_id FK, selected_option_id FK, answer_text, answer_image_urls jsonb, is_correct, marks_awarded, ai_feedback_md, time_spent_sec, answered_at                                                                                                                                                                                                      | Written and CQ answer scripts can be checked by AI                                 |
| `exam_rankings`        | exam_id FK, user_id FK, score, time_taken_sec, rank, computed_at                                                                                                                                                                                                                                                                                                                       | Live leaderboard (/live_leaderboard/{id}) and "top mark", "N examinees"            |
| `user_question_stats`  | user_id FK, question_id FK, attempt_count, last_answer_correct, last_attempted_at, is_mistake                                                                                                                                                                                                                                                                                          | Drives "solved/total" counts, Previous mistakes and "include past mistakes"        |
| `user_topic_progress`  | user_id FK, topic_id FK, attempted, correct, progress_pct, last_practiced_at                                                                                                                                                                                                                                                                                                           | Quick-practice progress bars per sub-topic; chapter and paper bars roll up from it |
| `user_subject_stats`   | user_id FK, subject_id FK, correct, wrong, skipped, accuracy_pct, updated_at                                                                                                                                                                                                                                                                                                           | Subject-wise report on Progress and public profiles                                |
| `personalized_reports` | user_id FK, generated_at, exams_counted, strengths jsonb, weaknesses jsonb, recommendations jsonb                                                                                                                                                                                                                                                                                      | Unlocks after 3 submitted exams                                                    |

## Lessons and live classes

A class is one video, recorded or live, attached to a chapter and a
teacher. Courses group classes and exams into a weekly routine (Week 1
to Week 18+), and watch data feeds the Progress tab and "Finish
watching".

| Table                  | Main columns                                                                                                                                                                                             | Notes                                                                        |
|------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------|
| `courses`              | public_id, batch_id FK, group_id FK, title, kind (`full_prep | practice_only | revision`), description_md, starts_on, ends_on, total_weeks, class_count, exam_count, is_published                        | HSC 27 Full Academic Prep, HSC 27 Final Revision                             |
| `course_teachers`      | course_id FK, teacher_id FK, sort_order                                                                                                                                                                  | Teacher panel on the course page                                             |
| `course_weeks`         | course_id FK, week_no, starts_on, ends_on, title                                                                                                                                                         | Routine accordion; the current week shows "Running now"                      |
| `routine_items`        | course_week_id FK, kind (`class | exam`), class_id FK, exam_id FK, scheduled_at                                                                                                                          | Day tabs Sat–Fri inside each week; also "Today's class" and "Upcoming exams" |
| `video_assets`         | provider, playback_url (HLS), thumbnail_url, duration_sec, qualities jsonb, status (`processing | ready | failed`)                                                                                       | One store for class, explanation and AI videos                               |
| `classes`              | public_id, course_id FK, subject_id FK, paper_id FK, chapter_id FK, teacher_id FK, video_asset_id FK, title, kind (`recorded | live`), starts_at, is_free, sort_order, like_count, comment_count, status | "Watch free" badge = is_free; live classes use starts_at                     |
| `featured_classes`     | class_id FK, position, show_from, show_until                                                                                                                                                             | Hero carousel on the Lessons dashboard                                       |
| `class_watch_progress` | user_id FK, class_id FK, last_position_sec, watched_sec, completed_at                                                                                                                                    | Resume position; "0/21 videos watched" per chapter                           |
| `user_watch_daily`     | user_id FK, watch_date, subject_id FK, seconds                                                                                                                                                           | Focus-time chart and watch time per subject                                  |
| `class_likes`          | user_id FK, class_id FK                                                                                                                                                                                  | "Love this class"                                                            |
| `class_comments`       | public_id, class_id FK, user_id FK, parent_id FK, body, like_count, deleted_at                                                                                                                           | Comments tab, with replies                                                   |
| `video_clips`          | public_id, user_id FK, class_id FK, start_sec, end_sec, title                                                                                                                                            | Clip button and the Clips tab                                                |

"9+ watching" is live presence: keep it in Redis with a short expiry,
not in the database.

## AI features

All AI use is paid in credits (50 free on sign-up), so a wallet plus a
ledger sits in front of the chat tutor, Canvas videos and answer
checking. A chat message can create an exam or point to questions, which
ties AI back into the rest of the app.

| Table                    | Main columns                                                                                                                                                                                                                            | Notes                                                |
|--------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------|
| `ai_credit_wallets`      | user_id FK (unique), balance, updated_at                                                                                                                                                                                                | Cached balance; the ledger is the source of truth    |
| `ai_credit_transactions` | user_id FK, amount (+/−), reason (`signup_bonus | purchase | premium_grant | chat | canvas | answer_check | refund`), ref_type, ref_id, balance_after                                                                                   | Every credit change                                  |
| `ai_credit_packs`        | name, credits, price_bdt, is_active                                                                                                                                                                                                     | "Buy credits" link                                   |
| `ai_conversations`       | public_id, user_id FK, title, last_message_at, deleted_at                                                                                                                                                                               | Chat history panel with New chat and search          |
| `ai_messages`            | conversation_id FK, role (`user | assistant`), content_md, attachment_urls jsonb, intent (`make_exam | find_questions | advice | progress | photo`), created_exam_id FK, question_ids jsonb, model, tokens_in, tokens_out, credits_used | The five quick-action chips set `intent`             |
| `canvas_videos`          | public_id, user_id FK, prompt, subject_id FK, attachment_urls jsonb, status (`queued | rendering | ready | failed`), video_asset_id FK, visibility (`private | community`), view_count, like_count, credits_used                        | Chorcha Canvas, plus Gallery (Community / My videos) |
| `canvas_video_likes`     | user_id FK, canvas_video_id FK                                                                                                                                                                                                          | Likes in the gallery                                 |

## Gamification

Points are a ledger (1 point per correct answer was observed), and
everything else is derived from it: daily points chart, league position,
setup checklist and rank. `user_stats` caches the totals shown in the
top bar and on profiles so those pages need one read.

| Table                  | Main columns                                                                                                                              | Notes                                                                                            |
|------------------------|-------------------------------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------|
| `point_transactions`   | user_id FK, points, reason (`correct_answer | practice | streak_bonus | setup_task | admin`), ref_type, ref_id, earned_on date            | Source of truth for points                                                                       |
| `user_daily_points`    | user_id FK, point_date, points                                                                                                            | Daily points chart (Sat–Fri week)                                                                |
| `user_stats`           | user_id FK (unique), total_points, exams_taken, current_streak, longest_streak, freezes_left, last_active_date, league_id FK, global_rank | Top bar, Progress header, public profile stats                                                   |
| `streak_days`          | user_id FK, streak_date, status (`active | frozen`)                                                                                       | Week strip on the dashboard and the month calendar on Progress                                   |
| `leagues`              | code (`iron | bronze | silver | gold | diamond | infinity`), name_bn, name_en, rank_order, points_to_promote, icon_url                    | Six tiers                                                                                        |
| `league_seasons`       | starts_at, ends_at, status                                                                                                                | One leaderboard period                                                                           |
| `league_memberships`   | season_id FK, league_id FK, user_id FK, points, rank, result (`promoted | stayed | demoted`)                                              | The ranked list on /leaderboard                                                                  |
| `badges`               | code, name_bn, name_en, description, icon_url, criteria jsonb                                                                             | Badges section on profiles                                                                       |
| `user_badges`          | user_id FK, badge_id FK, earned_at                                                                                                        |                                                                                                  |
| `setup_tasks`          | code, title_bn, parent_id FK, target_count, link_url, sort_order                                                                          | Profile (gender, institution), avatar, 2 mock exams, 3 quick practices, 100 points, 3-day streak |
| `user_setup_progress`  | user_id FK, setup_task_id FK, progress_count, completed_at                                                                                | "17% complete" bar                                                                               |
| `feature_unlock_rules` | feature (`leaderboard | progress | personalized_report`), required_exams                                                                  | Leaderboard and Progress after 1 exam, report after 3                                            |

## Social and history

Friends are a request table plus an accepted-pair table; the activity
feed is written once when something happens and read by friends.
History's three tabs come from bookmarks, `user_question_stats`
(mistakes) and `exam_attempts`.

| Table                | Main columns                                                                                                                                         | Notes                                                                         |
|----------------------|------------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------|
| `friend_requests`    | from_user_id FK, to_user_id FK, status (`pending | accepted | declined | cancelled`), responded_at                                                   | Incoming and Sent requests tabs                                               |
| `friendships`        | user_id FK, friend_id FK, since                                                                                                                      | Stored both ways for fast lookups; "Active friends" uses users.last_active_at |
| `activities`         | user_id FK, type (`exam_submitted | class_watched | badge_earned | league_promoted | streak_milestone`), ref_type, ref_id, summary jsonb, created_at | Feed: Friends tab and My activity tab                                         |
| `question_bookmarks` | user_id FK, question_id FK, created_at                                                                                                               | Bookmark (দাগাও) button; History \> Bookmarked                                |

Previous mistakes = `user_question_stats` where `is_mistake = true`.
Exams tab = the user's submitted `exam_attempts`. "People you may know"
is a query on the same institution, batch and district, not a table.
"You vs {name}" compares two users' `user_daily_points`.

## Premium, payments, gifts and affiliate

A purchase is an `orders` row paid by one or more `payments`; a paid
order creates a `subscriptions` row for the buyer, or for a friend when
it is a gift. What a plan unlocks is data in `plan_entitlements`, so
free-tier limits (5 explanations a day, locked classes) are checked
against it rather than hard-coded.

| Table                   | Main columns                                                                                                                                                                                                                 | Notes                                                                 |
|-------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------|
| `plans`                 | public_id, course_id FK, kind (`full_prep | practice_only`), title, duration_months, price_bdt, compare_price_bdt, is_popular, highlights jsonb, is_active                                                                   | 3 months ৳1,999, 6 months ৳2,999, 10 months ৳3,499                    |
| `plan_entitlements`     | plan_id FK, entitlement (`classes | weekly_exams | unlimited_exams | unlimited_explanations | ai_credits | past_papers`), value                                                                                              | value = a number for limits, e.g. monthly AI credits                  |
| `subscriptions`         | user_id FK, plan_id FK, order_id FK, source (`purchase | gift | admin`), starts_at, ends_at, status (`active | expired | cancelled`)                                                                                         | Settings \> Subscription                                              |
| `orders`                | public_id, buyer_id FK, beneficiary_id FK, item_type (`plan | credit_pack`), plan_id FK, credit_pack_id FK, subtotal, discount, total, coupon_id FK, affiliate_id FK, status (`pending | paid | failed | refunded`), paid_at |                                                                       |
| `payments`              | order_id FK, gateway (`bkash | nagad | sslcommerz`), gateway_txn_id, amount, status, raw_response jsonb, paid_at                                                                                                             | Never store card or wallet numbers; keep only the gateway's reference |
| `coupons`               | code (unique), discount_type (`percent | fixed`), value, max_uses, used_count, valid_from, valid_until, plan_ids jsonb, affiliate_id FK                                                                                      | "Have a coupon?"                                                      |
| `coupon_redemptions`    | coupon_id FK, user_id FK, order_id FK                                                                                                                                                                                        | One row per use                                                       |
| `gifts`                 | order_id FK, sender_id FK, recipient_id FK, recipient_phone, message, status (`sent | claimed`), claimed_at                                                                                                                  | Gift Premium, found by phone number or contacts                       |
| `affiliates`            | user_id FK (unique), code (unique), commission_pct (up to 30), status (`pending | active | suspended`), payout_method, payout_account_masked                                                                                 | /affiliate programme                                                  |
| `affiliate_clicks`      | affiliate_id FK, landing_path, ip_hash, user_agent, created_at                                                                                                                                                               | Link tracking                                                         |
| `affiliate_commissions` | affiliate_id FK, order_id FK, amount, status (`pending | approved | paid | reversed`)                                                                                                                                        | Created when a coupon or link order is paid                           |
| `affiliate_payouts`     | affiliate_id FK, amount, period_start, period_end, status, paid_at, reference                                                                                                                                                |                                                                       |
| `affiliate_daily_kpis`  | affiliate_id FK, kpi_date, clicks, orders, revenue, commission                                                                                                                                                               | Daily KPI dashboard                                                   |
| `affiliate_trainings`   | title, starts_at, meeting_url, materials_url                                                                                                                                                                                 | Live training sessions and marketing content                          |

## Support, reports, notifications and content

These are small, self-contained tables: user feedback on questions,
support tickets with uploads, in-app and WhatsApp messages, and the blog
and policy pages.

| Table                | Main columns                                                                                                                                                                                                                                                     | Notes                                               |
|----------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------|
| `question_reports`   | user_id FK, question_id FK, reason (`wrong_answer | wrong_question | typo | explanation | other`), note, status (`open | fixed | rejected`), resolved_by FK, resolved_at                                                                                         | Flag button; "Reported questions" count in Settings |
| `support_tickets`    | public_id, user_id FK, category (`payment | app_crash | loading | otp_password | wrong_question | ai_issue | notification | feedback | feature_request | other`), description (CHECK length ≥ 20), status (`open | pending | resolved | closed`), assigned_to FK | /support                                            |
| `ticket_attachments` | ticket_id FK, file_url, kind (`image | video`), size_bytes                                                                                                                                                                                                       | CHECK: image ≤ 10 MB, video ≤ 100 MB                |
| `ticket_messages`    | ticket_id FK, sender_id FK, body, created_at                                                                                                                                                                                                                     | Replies between student and support                 |
| `notifications`      | user_id FK, type, title, body, link_url, read_at, created_at                                                                                                                                                                                                     | Bell count = unread rows                            |
| `whatsapp_messages`  | user_id FK, phone, template, payload jsonb, status (`queued | sent | delivered | failed`), sent_at                                                                                                                                                               | Study and exam messages on WhatsApp                 |
| `blog_categories`    | slug, name_bn, name_en                                                                                                                                                                                                                                           | Academic, Admission, Career                         |
| `blog_posts`         | slug, title, cover_url, excerpt, body_md, category_id FK, author_id FK, published_at, seo_title, seo_description                                                                                                                                                 | /blog                                               |
| `cms_pages`          | slug (`about-us | terms-and-conditions | privacy`), title, body_md, updated_by FK                                                                                                                                                                                | About, terms and privacy pages                      |

## Staff, permissions and content workflow

Staff (teachers, editors, support, finance and the rest) are stored in
`staff`, not in `users`, so a student token can never act as staff. The
tables below support 13 roles, scoped permissions, maker-checker
approvals, question versions and YouTube lessons. Full column lists are
in the Admin Panel: Backend API doc, section "Data model additions".

| Table                                                          | Main columns                                                                                                                                                                  | Notes                                               |
|----------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------|
| `staff`                                                        | public_id, email (unique), name, password_hash, totp_secret (encrypted), status (`invited | active | suspended | deactivated`), ip_allowlist, self_publish, linked_user_id FK | Separate login; 2FA required                        |
| `staff_invites`, `staff_backup_codes`, `staff_sessions`        | token or code hashes, expiry, IP, user agent                                                                                                                                  | Invite valid 72 hours; 10 backup codes              |
| `roles`, `permissions`, `role_permissions`                     | role code and name; permission code, area, requires_step_up, requires_approval                                                                                                | 13 seeded roles; codes seeded from `Permissions.cs` |
| `staff_roles`, `staff_role_scopes`                             | staff_id, role_id, starts_at, expires_at; scope_type (`level | subject | chapter | batch`), scope_id                                                                          | No scope rows = everywhere                          |
| `approval_requests`                                            | action_code, subject, payload jsonb, maker_id, checker_id, status (`pending | approved | rejected | expired | cancelled`), expires_at                                         | Generic maker-checker                               |
| `audit_log`                                                    | at, actor_type, actor_id, action, subject, ip, before_json, after_json, reason, trace_id                                                                                      | Append-only, monthly partitions                     |
| `pii_reveals`, `export_jobs`, `edit_locks`, `settings_history` | who saw or exported what; 5-minute edit locks; every settings change                                                                                                          |                                                     |
| `question_versions`                                            | question_id, version_no, body_json, created_by                                                                                                                                | Immutable; attempts keep their version              |
| `question_reviews`, `review_comments`                          | decision; comment anchored to stem, an option or the explanation                                                                                                              |                                                     |
| `content_tasks`                                                | assignee_id, scope, kind, target_count, done_count, due_date                                                                                                                  | Chapter quotas                                      |
| `import_batches`, `import_rows`                                | file_id, status, counts; raw, parsed and error json per row                                                                                                                   | Imports create drafts only                          |
| `video_assets` (existing, extended) | add provider value `youtube`, external_id (YouTube video ID or provider asset ID), embeddable, last_checked_at; status gains `broken` | Same table as in Lessons; a YouTube asset has no playback_url |
| `lesson_topics`                                                | lesson_id, topic_id, start_sec, sort                                                                                                                                          | Lessons linked to several topics                    |
| `lesson_reviews`                                               | lesson_id, reviewer_id, decision, note                                                                                                                                        |                                                     |
| `refund_requests`                                              | order_id, amount, reason, requested_by, approval_id, gateway_refund_id                                                                                                        |                                                     |

Changes to existing tables: `users.role` keeps only
`student | affiliate`; `questions` gets status, current and published
version, author and reviewer (staff), publish_at; `attempt_answers` gets
`question_version`; `lessons` and `explanation_videos` get status,
author (staff) and `video_asset_id`; `question_reports` gets
resolution_note and group_key; `blog_posts.author_id`,
`ticket_messages.sender_id` and `cms_pages.updated_by` point to staff
where the writer is staff.

## Feature coverage checklist

Every feature in the audit maps to at least one table; none is left out.

| Area          | Feature seen on Chorcha                                                                        | Tables                                                                                                                        |
|---------------|------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------|
| Account       | Sign-in with phone OTP, Google, Facebook; link accounts                                        | `users`, `user_auth_providers`, `otp_codes`, `user_sessions`                                                                  |
| Account       | Personal info (name, birth date, gender, address, photo)                                       | `users`                                                                                                                       |
| Account       | Academic info (institution, level, group, batch, SSC roll, reg, board, year, optional subject) | `user_academic_profiles`, `user_optional_subjects`, `institutions`                                                            |
| Account       | Avatar builder                                                                                 | `user_avatars`                                                                                                                |
| Account       | Sound effects, language, theme, WhatsApp                                                       | `user_settings`, `whatsapp_messages`                                                                                          |
| Account       | Delete account, logout                                                                         | `account_deletion_requests`, `user_sessions`                                                                                  |
| Catalogue     | Levels, groups, batches, 14 subjects, papers, chapters, sub-topics                             | `levels`, `academic_groups`, `batches`, `subjects`, `batch_subjects`, `papers`, `chapters`, `topics`                          |
| Question bank | Subject-based and institution-based tiles, search                                              | `subjects`, `institutions`, `source_papers`                                                                                   |
| Question bank | Tracks: Academic, Main book, Engineering, Medical, Varsity                                     | `question_standards`, `question_standard_tags`                                                                                |
| Question bank | MCQ, multi-statement, stimulus sets, CQ, Ka/Kha bhandar, written                               | `questions`, `question_options`, `question_statements`, `question_stimuli`, `cq_parts`                                        |
| Question bank | Board papers by board and year, filters, admission archive back to 2001                        | `source_papers`, `source_paper_questions`                                                                                     |
| Question bank | Source tags on each question                                                                   | `source_paper_questions`, `question_source_labels`                                                                            |
| Question bank | AI explanations, 5 per day free                                                                | `explanations`, `explanation_unlocks`, `plan_entitlements`                                                                    |
| Question bank | Explanation videos with likes, views, comments                                                 | `explanation_videos`, `video_assets`                                                                                          |
| Exams         | 3-step mock builder, presets, negative marking, past mistakes                                  | `exams`, `exam_scopes`, `exam_standards`, `exam_presets`, `exam_questions`, `user_question_stats`                             |
| Exams         | Past paper as timed exam; View questions (read mode)                                           | `exams` (kind `source_paper`), `source_papers`                                                                                |
| Exams         | Weekly live exams, live leaderboard, then Practice                                             | `exams`, `exam_rankings`, `routine_items`                                                                                     |
| Exams         | Quick practice with topic progress bars                                                        | `exams` (kind `quick_practice`), `user_topic_progress`                                                                        |
| Exams         | Submit, marks, accuracy, time, correct/skipped/wrong, review                                   | `exam_attempts`, `attempt_answers`                                                                                            |
| Exams         | Personalized report after 3 exams                                                              | `personalized_reports`, `feature_unlock_rules`                                                                                |
| Lessons       | Recorded and live classes, free badge, chapter accordion                                       | `classes`, `video_assets`, `chapters`                                                                                         |
| Lessons       | Routine by week and day, Today's class                                                         | `courses`, `course_weeks`, `routine_items`                                                                                    |
| Lessons       | Finish watching, focus time, watch time per subject                                            | `class_watch_progress`, `user_watch_daily`                                                                                    |
| Lessons       | Likes, comments, clips, hero carousel, "N watching"                                            | `class_likes`, `class_comments`, `video_clips`, `featured_classes`, Redis                                                     |
| AI            | Chat tutor with quick actions, image upload, history                                           | `ai_conversations`, `ai_messages`                                                                                             |
| AI            | Canvas text-to-video, Videos Gallery                                                           | `canvas_videos`, `canvas_video_likes`                                                                                         |
| AI            | 50 free credits, buy credits                                                                   | `ai_credit_wallets`, `ai_credit_transactions`, `ai_credit_packs`                                                              |
| Gamification  | Points, daily points chart                                                                     | `point_transactions`, `user_daily_points`, `user_stats`                                                                       |
| Gamification  | Streak, freezes, week strip, month calendar                                                    | `streak_days`, `user_stats`                                                                                                   |
| Gamification  | Six leagues and leaderboard; bot players                                                       | `leagues`, `league_seasons`, `league_memberships`, `users.is_bot`                                                             |
| Gamification  | Badges, setup checklist                                                                        | `badges`, `user_badges`, `setup_tasks`, `user_setup_progress`                                                                 |
| Progress      | Header stats, subject-wise report, detailed subject report                                     | `user_stats`, `user_subject_stats`, `user_topic_progress`                                                                     |
| Social        | Friends, requests, active friends, public profile, You vs friend                               | `friend_requests`, `friendships`, `users`, `user_daily_points`                                                                |
| Social        | Activity feed                                                                                  | `activities`                                                                                                                  |
| History       | Bookmarked, Previous mistakes, Exams                                                           | `question_bookmarks`, `user_question_stats`, `exam_attempts`                                                                  |
| Premium       | Plans, courses, teachers, bKash, coupons                                                       | `plans`, `plan_entitlements`, `courses`, `course_teachers`, `orders`, `payments`, `coupons`                                   |
| Premium       | Subscription, Gift Premium                                                                     | `subscriptions`, `gifts`                                                                                                      |
| Affiliate     | Coupon/link sales, commission, KPI dashboard, trainings                                        | `affiliates`, `affiliate_clicks`, `affiliate_commissions`, `affiliate_payouts`, `affiliate_daily_kpis`, `affiliate_trainings` |
| Support       | Report a question, support tickets with uploads                                                | `question_reports`, `support_tickets`, `ticket_attachments`, `ticket_messages`                                                |
| Content       | Notifications, blog, about, terms, privacy                                                     | `notifications`, `blog_posts`, `blog_categories`, `cms_pages`                                                                 |

## Indexes, performance and open questions

**Key indexes and constraints**

- Unique: `users(email)`, `users(phone)`,
  `user_auth_providers(provider, provider_user_id)`, `coupons(code)`,
  `affiliates(code)`, every `public_id`.

- Unique pairs: `class_likes(user_id, class_id)`,
  `question_bookmarks(user_id, question_id)`,
  `friendships(user_id, friend_id)`,
  `explanation_unlocks(user_id, question_id, unlocked_on)`,
  `user_question_stats(user_id, question_id)`,
  `exam_questions(exam_id, position)`.

- Lookups: `questions(chapter_id, topic_id, status)`,
  `source_paper_questions(question_id)`,
  `exam_attempts(user_id, submitted_at DESC)`,
  `attempt_answers(attempt_id)`,
  `point_transactions(user_id, earned_on)`,
  `league_memberships(season_id, league_id, points DESC)`,
  `notifications(user_id) WHERE read_at IS NULL`.

- Search: a PostgreSQL full-text or trigram index on `questions.body_md`
  for question search; Bangla needs trigram, as the built-in stemmers do
  not cover it.

**Performance notes**

- `questions`, `attempt_answers` and `point_transactions` are the big
  tables. Partition `attempt_answers` and `point_transactions` by month
  once they pass about 50 million rows.

- Update `user_stats`, `user_daily_points`, `user_topic_progress` and
  `user_subject_stats` in the same transaction as the attempt submit, so
  dashboards never recompute from raw answers.

- Keep live presence ("N watching"), live exam timers and the live
  leaderboard in Redis, and write final ranks to `exam_rankings` when
  the exam closes.

- Add two support tables for operations: `audit_logs` (actor_id, action,
  entity, entity_id, before jsonb, after jsonb) for admin edits, and
  `file_uploads` (owner_id, url, mime, size_bytes) for every uploaded
  file.

**Open questions**

- Do leagues reset weekly with promotion and demotion (Duolingo style),
  or is it one all-time ranking per league? The schema supports both
  through `league_seasons`.

- Should bot players exist at all in our product? If not, drop
  `users.is_bot`.

- Is a streak kept by any activity (watching a class) or only by
  answering questions? This decides what writes to `streak_days`.

- Which payment gateways first: bKash only, or bKash plus Nagad and
  cards through SSLCommerz?

- Is the Chorcha Jobs side (BCS, job exams) in scope? Today it is
  covered only by `levels`, `batches` and `source_papers` kinds.
