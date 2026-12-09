# Exam Prep Platform — Admin Panel: Roles and UX

9 Dec 2026 · Humayun Rashed

## Overview

The admin panel is one Next.js web app at `admin.sikkhamontri.com`, used
by staff only. Every staff member gets exactly the screens and buttons
their roles allow. The server checks every action, so hiding a button is
only for convenience.

The main ideas:

- **Staff are separate from students.** Staff log in on their own page
  and get their own type of token. A student account can never call an
  admin endpoint. One person can have a student account and a staff
  account, but they are two separate logins.

- **Roles are bundles of permissions.** A permission is a short code
  such as `questions.publish`. A role, for example Content Editor, is a
  named list of codes. A staff member can hold more than one role.

- **Scopes limit where a role applies.** A Content Editor scoped to HSC
  Physics can only edit Physics questions. A Teacher scoped to the HSC
  2027 batch can only post lessons in that batch.

- **Risky actions need a second person.** Publishing questions, big
  refunds, manual credit grants and changing system settings follow a
  maker-checker rule. The person who makes the change cannot also
  approve it.

- **Everything is logged.** Every change records who did it, when, from
  which IP, and the before and after values. Nobody can edit or delete
  the log.

- **Mandatory 2FA.** Every staff account must use an authenticator app.
  Finance and Super Admin can also be limited to office IP addresses.

The panel works on desktop first, with a minimum width of 1280 px.
Tablets work with a narrower sidebar. Phones only get a light version:
the dashboard, approval queue, support tickets and the Teacher portal's
comments screen. The interface is in English with Bangla labels where
content is shown, since all content is written in Bangla.

## Roles

There are 13 built-in roles. Super Admin can also create custom roles
from any set of permissions. Roles are seeded on first start, and their
permission lists can be edited later without a deploy.

| Role                | Typical person                 | Can do                                                                                                                                                                          | Cannot do                                                                                                 | Scope                                   |
|---------------------|--------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------|-----------------------------------------|
| Super Admin         | Founder, CTO (1 to 2 people)   | Everything, including roles, system settings, payment keys and the audit log                                                                                                    | Approve their own maker-checker request                                                                   | None                                    |
| Admin (Operations)  | Operations manager             | Manage students and staff, invite staff, assign roles below Admin, ban and unban, view all reports                                                                              | Change roles' permissions, payment keys, system settings                                                  | None                                    |
| Academic Head       | Head of content                | Manage the syllabus tree, assign work to editors and teachers, publish questions and lessons, approve imports, see content quality reports                                      | Refunds, user bans, payment settings                                                                      | Optional by level (SSC, HSC, Admission) |
| Content Editor      | Question setter, writer        | Create and edit draft questions, options, explanations and images; submit for review; fix reported questions                                                                    | Publish, delete published content, change the syllabus tree                                               | Required: subjects or chapters          |
| Reviewer            | Subject expert, senior teacher | Approve, reject or send back questions; review imports; resolve question reports                                                                                                | Edit a question they wrote themselves into the approved state                                             | Required: subjects                      |
| Data Entry Operator | Typist                         | Bulk-import questions from Excel or Word into drafts, crop images, fix import errors                                                                                            | Submit for review on another person's behalf, publish                                                     | Required: subjects                      |
| Exam Manager        | Exam coordinator               | Build weekly, live and model exams; set schedules, negative marking, sections; publish results; handle rechecks                                                                 | Edit question text, refunds                                                                               | Optional: levels or batches             |
| Teacher             | Course teacher                 | Upload or link video lessons (YouTube or protected video) to a chapter and topic; record explanation videos; answer comments; host live classes; see their own lesson analytics | Publish without Academic Head approval (default), see student phone numbers, edit other teachers' lessons | Required: subjects and batches          |
| Scheduler           | Course coordinator             | Build routines and calendars, schedule classes, map lessons to routine days, manage batches and enrolment windows                                                               | Create lesson content                                                                                     | Optional: batches                       |
| Support Agent       | Customer support               | Read and answer tickets, see a masked student profile, reset streak or practice data on request, grant up to 7 days of premium or 20 AI credits                                 | Refunds, bans, see full phone numbers or payment data                                                     | None                                    |
| Finance             | Accountant                     | View orders and payments, issue refunds, reconcile with bKash and Nagad, manage plans and prices, export finance reports, mark teacher payouts                                  | Edit content, change user roles                                                                           | None                                    |
| Marketing           | Marketing executive            | Coupons, push and SMS campaigns, banners, blog, referral rules, segment builder                                                                                                 | See payment details, issue refunds                                                                        | None                                    |
| Analyst             | Data or management viewer      | Read-only access to dashboards, reports and exports (anonymised)                                                                                                                | Change anything                                                                                           | None                                    |

Two roles are planned for later and are not built in the first release:
**Affiliate Manager** (commission partners, P3) and **Institution
Admin** (a school or coaching centre that manages its own students, P3).

Rules that apply to every role:

- A staff member can hold several roles. Their permissions are the union
  of all role permissions, each limited by that role's scope.

- Nobody can grant a role higher than their own. Only Super Admin can
  create another Super Admin, and the system keeps at least one active
  Super Admin.

- Removing a role takes effect within 60 seconds, because permission
  caches expire after 60 seconds and are also cleared on change.

## Permission matrix

Each cell shows what a role can do in an area by default. The exact
permission codes are listed in the Admin Backend API doc.

Key: **F** = full control · **P** = publish or approve · **E** = create
and edit · **O** = own items only · **R** = read · **M** = read with
personal data masked · blank = no access.

Roles: SA Super Admin · AD Admin · AH Academic Head · CE Content Editor
· RV Reviewer · DE Data Entry · EM Exam Manager · TC Teacher · SC
Scheduler · SP Support · FN Finance · MK Marketing · AN Analyst.

| Area                                               | SA  | AD  | AH  | CE  | RV  | DE  | EM  | TC  | SC  | SP  | FN  | MK  | AN  |
|----------------------------------------------------|-----|-----|-----|-----|-----|-----|-----|-----|-----|-----|-----|-----|-----|
| Syllabus tree (levels, subjects, chapters, topics) | F   | R   | F   | R   | R   | R   | R   | R   | R   |     |     |     | R   |
| Institutions and past-paper sets                   | F   | R   | F   | E   | R   | E   | R   |     |     |     |     |     | R   |
| Questions (draft)                                  | F   |     | F   | E   | E   | E   | R   | O   |     |     |     |     | R   |
| Questions (review and publish)                     | F   |     | P   |     | P   |     |     |     |     |     |     |     |     |
| Bulk import                                        | F   |     | P   | E   | R   | E   |     |     |     |     |     |     |     |
| Question reports from students                     | F   |     | F   | E   | P   |     | R   |     |     | R   |     |     | R   |
| Exams (weekly, live, model)                        | F   |     | R   |     |     |     | F   | R   | R   |     |     |     | R   |
| Exam results and rechecks                          | F   |     | R   |     | E   |     | F   |     |     | R   |     |     | R   |
| Lessons and videos                                 | F   |     | P   |     |     |     |     | O   | R   |     |     |     | R   |
| Explanation videos                                 | F   |     | P   | R   | R   |     |     | O   |     |     |     |     | R   |
| Routines, batches, live classes                    | F   |     | R   |     |     |     | R   | O   | F   |     |     |     | R   |
| Lesson comments and Q&A                            | F   |     | R   |     |     |     |     | O   |     | R   |     |     |     |
| Students (profiles, bans)                          | F   | F   | R   |     |     |     |     |     |     | M   |     |     | M   |
| Manual grants (premium days, AI credits)           | F   | P   |     |     |     |     |     |     |     | E   | P   | E   |     |
| Support tickets                                    | F   | R   |     |     |     |     |     |     |     | F   |     |     |     |
| Orders, payments, refunds                          | F   | R   |     |     |     |     |     |     |     | M   | F   |     | M   |
| Plans, prices, coupons                             | F   |     |     |     |     |     |     |     |     |     | F   | E   | R   |
| Campaigns, banners, blog                           | F   |     |     |     |     |     |     |     |     |     |     | F   | R   |
| Leagues, streaks, points rules                     | F   | R   | R   |     |     |     | R   |     |     |     |     | R   | R   |
| Staff, roles and scopes                            | F   | E   |     |     |     |     |     |     |     |     |     |     |     |
| System settings and integrations                   | F   |     |     |     |     |     |     |     |     |     |     |     |     |
| Reports and exports                                | F   | R   | R   |     | R   |     | R   | O   | R   |     | F   | R   | R   |
| Audit log                                          | F   | R   |     |     |     |     |     |     |     |     | R   |     |     |

A few rules the matrix cannot show:

- **Teacher "O" on questions** means a teacher can write explanation
  text and comments on questions in their subjects. Those still go
  through review.

- **Admin on staff** can invite staff and assign any role except Super
  Admin and Admin.

- **Support grants** are capped (7 premium days or 20 AI credits per
  student per 30 days). Anything bigger needs Admin or Finance approval.

- **Analyst exports** never include phone numbers, emails or payment
  references.

## Scopes, approvals and security

A role assignment has three parts: the role, an optional scope, and an
optional end date. For example, "Reviewer for HSC Physics and HSC
Chemistry until 31 March 2027". This lets a guest teacher review
questions for one exam season and lose access on its own.

### Scope types

| Scope type      | Example                               | Used by                                       |
|-----------------|---------------------------------------|-----------------------------------------------|
| Level           | HSC, SSC, Admission (Medical)         | Academic Head, Exam Manager                   |
| Subject         | HSC Physics 1st Paper                 | Content Editor, Reviewer, Data Entry, Teacher |
| Chapter         | Physics 1st Paper, Chapter 3 Dynamics | Content Editor (for a single assignment)      |
| Batch or course | HSC 2027 Full Course                  | Teacher, Scheduler, Exam Manager              |

A scope on a parent covers its children. A Physics scope covers all
Physics chapters and topics. An empty scope means everywhere, and only
roles marked "None" in the Roles table may have it.

### Maker-checker approvals

These actions create a request instead of happening at once. A second
person with the approve permission must accept it. The maker sees the
request as Pending and gets a notification when it is decided.

| Action                                                    | Who approves                                                            | Auto-expires              |
|-----------------------------------------------------------|-------------------------------------------------------------------------|---------------------------|
| Publish questions (any number)                            | Reviewer or Academic Head, not the author                               | Never; stays in the queue |
| Publish a lesson or explanation video                     | Academic Head (a trusted teacher can be set to self-publish)            | Never                     |
| Approve a bulk import into drafts                         | Academic Head, or Reviewer for that subject                             | 14 days                   |
| Refund above 2,000 BDT, or any refund older than 30 days  | Super Admin, or a second Finance user                                   | 7 days                    |
| Grant above Support limits                                | Admin or Finance                                                        | 3 days                    |
| Change prices, plans or point rules                       | Super Admin                                                             | 7 days                    |
| Change system settings or payment keys                    | A second Super Admin (if there is only one, a 24-hour delay plus email) | 7 days                    |
| Ban a student permanently                                 | Admin                                                                   | 7 days                    |
| Delete or archive a published question used in past exams | Academic Head                                                           | 7 days                    |

All limits above (2,000 BDT, 7 days, 20 credits) are settings, not code.

### Staff account security

- **Invite only.** There is no sign-up page. Admin sends an invite email
  with a link valid for 72 hours. The staff member sets a password and
  an authenticator app before they see any screen.

- **2FA is mandatory** for every staff account. Ten one-time backup
  codes are shown once. Lost device resets need an Admin.

- **Sessions:** 12-hour access with a 15-minute idle lock that asks for
  the 2FA code again. Finance and Super Admin lock after 5 minutes idle.

- **IP allowlist** (optional) for Finance and Super Admin.

- **Step-up check:** refunds, role changes, exports with personal data
  and setting changes ask for the 2FA code again, even inside a session.

- **Masking:** phone numbers show as 01•••••89 for everyone except Admin
  and Super Admin. Revealing a full number is a logged action with a
  required reason.

- **Offboarding:** deactivating a staff member ends all their sessions
  at once. Their content stays, credited to them.

## Content lifecycle

Questions, lessons and explanation videos all follow the same six
states. Nothing reaches students without a second person checking it.

```mermaid
stateDiagram-v2
    [*] --> Draft: Editor writes
    Draft --> InReview: submit
    InReview --> ChangesRequested: send back
    ChangesRequested --> Draft: fix, resubmit
    InReview --> Approved: approve (not the author)
    Approved --> Published: publish (now or on a date)
    Published --> Draft: edit makes a new draft version; live version stays
    Published --> Archived: archive (results kept)
```

For questions, the Editor or Data Entry operator submits, and a Reviewer
or Academic Head approves and publishes. For lessons, the Teacher
submits and the Academic Head approves. The author can never approve
their own item.

| Step                     | Who can do it                                        | Permission                           |
|--------------------------|------------------------------------------------------|--------------------------------------|
| Create draft             | Content Editor, Data Entry, Teacher (lessons)        | `questions.create`, `lessons.create` |
| Submit for review        | Author of the draft                                  | `questions.submit`                   |
| Approve or send back     | Reviewer, Academic Head (not the author)             | `questions.review`                   |
| Publish now or on a date | Reviewer, Academic Head                              | `questions.publish`                  |
| Archive                  | Academic Head (needs approval if used in past exams) | `questions.archive`                  |

## Navigation and layout

Every screen uses the same frame: a left sidebar, a top bar, and the
work area. The sidebar shows only the groups a person has at least one
permission for, so a Teacher sees 5 items and a Super Admin sees all 11
groups.

**Top bar (left to right):** global search (students by phone or ID,
questions by ID or text, orders by ID) · "My tasks" counter · approvals
counter · notifications · environment badge (shows STAGING in orange
outside production) · profile menu (my roles and scopes, 2FA, sign out).

### Sidebar groups

| Group      | Items                                                                                          | Shown to                            |
|------------|------------------------------------------------------------------------------------------------|-------------------------------------|
| Dashboard  | My dashboard                                                                                   | Everyone                            |
| My work    | My tasks, Approvals, Drafts I wrote                                                            | Anyone with tasks or approve rights |
| Content    | Syllabus, Questions, Review queue, Imports, Reports from students, Institutions, Media library | AH, CE, RV, DE                      |
| Exams      | Exams, Exam templates, Results, Rechecks                                                       | EM, AH (read)                       |
| Lessons    | Courses and batches, Lessons, Explanation videos, Live classes, Routines, Comments             | AH, TC, SC                          |
| Students   | Students, Segments, Bans and restrictions                                                      | AD, SP, AN                          |
| Support    | Tickets, Macros (saved replies)                                                                | SP, AD                              |
| Commerce   | Orders, Refunds, Plans and prices, Coupons, Reconciliation, Teacher payouts                    | FN, MK (coupons)                    |
| Engagement | Campaigns, Banners, Blog, Leagues and points, AI credits rules                                 | MK, SA                              |
| Reports    | Content, Exams, Learning, Revenue, Staff productivity, Exports                                 | AN and everyone with read rights    |
| Admin      | Staff, Roles, Settings, Integrations, Audit log, Jobs                                          | SA, AD (staff only)                 |

Teachers get a separate, simpler sidebar called the **Teacher portal**
(described below), not the full menu.

### Dashboard per role

The Dashboard is one screen made of cards. Each card has a permission,
so each role sees a different set.

| Role                       | Cards shown                                                                                                                                                           |
|----------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Super Admin, Admin         | Active students today, new sign-ups, paid conversions, revenue today, open tickets, pending approvals, failed jobs, system health                                     |
| Academic Head              | Questions published this week, review queue size and oldest item, editor output vs target, most-reported questions, coverage gaps (chapters with under 100 questions) |
| Content Editor, Data Entry | My tasks with due dates, my drafts sent back for changes, my output this week                                                                                         |
| Reviewer                   | Items waiting for me, average review time, reports to resolve                                                                                                         |
| Exam Manager               | Upcoming exams in the next 7 days, live exam now, results waiting to publish, rechecks                                                                                |
| Teacher                    | My upcoming classes, unanswered comments, my lesson views this week, lessons sent back                                                                                |
| Scheduler                  | Routine gaps this week, classes without a lesson, batch enrolment numbers                                                                                             |
| Support                    | Tickets by status, my open tickets, oldest waiting, satisfaction score                                                                                                |
| Finance                    | Revenue today and this month, failed payments, refunds pending, unmatched payments                                                                                    |
| Marketing                  | Campaigns running, coupon use, referral sign-ups                                                                                                                      |
| Analyst                    | Read-only copy of the Admin and Academic Head cards                                                                                                                   |

## Screen inventory

The panel has 44 screens. IDs A01 to A44 are used in tickets and in the
Admin Backend API doc. All API paths start with `/v1/admin`.

| ID  | Screen                    | Route                  | Roles                     | Main actions                                                                                                                                            | API                              |
|-----|---------------------------|------------------------|---------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------|----------------------------------|
| A01 | Sign in                   | /login                 | All staff                 | Email and password, then 2FA code                                                                                                                       | /auth/login, /auth/2fa           |
| A02 | Accept invite             | /invite/:token         | New staff                 | Set password, scan 2FA QR, save backup codes                                                                                                            | /auth/invites/:token             |
| A03 | Dashboard                 | /                      | All                       | Cards by permission                                                                                                                                     | /dashboard                       |
| A04 | My tasks                  | /tasks                 | CE, DE, RV, TC            | See assigned work, progress bars, due dates                                                                                                             | /tasks/mine                      |
| A05 | Approvals                 | /approvals             | Approvers                 | Approve or reject with a note, see the diff                                                                                                             | /approvals                       |
| A06 | Syllabus tree             | /content/syllabus      | AH (edit), others read    | Add, rename, reorder, merge levels, subjects, chapters, topics; set Bangla and English names                                                            | /syllabus                        |
| A07 | Question list             | /content/questions     | AH, CE, RV, DE            | Filter by subject, chapter, topic, status, difficulty, source, author; bulk tag, bulk move, assign                                                      | /questions                       |
| A08 | Question editor           | /content/questions/:id | CE, RV, AH                | Rich Bangla text with math (LaTeX), images, 4 options, answer, explanation, tags, difficulty, sources; live preview in the app's style; version history | /questions/:id                   |
| A09 | Review queue              | /content/review        | RV, AH                    | One question at a time; approve, send back with comments, edit small typos; keyboard shortcuts                                                          | /reviews                         |
| A10 | Bulk import               | /content/imports       | DE, CE, AH                | Upload Excel or Word, map columns, preview, fix row errors, send batch to review                                                                        | /imports                         |
| A11 | Import detail             | /content/imports/:id   | DE, AH, RV                | Row-by-row status, duplicates found, approve batch into drafts                                                                                          | /imports/:id                     |
| A12 | Student reports           | /content/reports       | RV, CE, AH                | Reports grouped by question; fix, reject, reply to the student                                                                                          | /question-reports                |
| A13 | Institutions and papers   | /content/institutions  | AH, CE                    | Add board or university, year, paper set; link questions to a past paper                                                                                | /institutions, /paper-sets       |
| A14 | Media library             | /content/media         | CE, TC, MK                | Browse uploaded images, see where each is used                                                                                                          | File Service /files (admin view) |
| A15 | Content tasks             | /content/tasks         | AH                        | Assign chapter quotas (for example 200 MCQs, due 20 Jan) to editors or teachers, track progress                                                         | /tasks                           |
| A16 | Exam list                 | /exams                 | EM                        | Weekly, live, model and practice presets; status and dates                                                                                              | /exams                           |
| A17 | Exam builder              | /exams/:id             | EM                        | Sections, rules (time, negative marks, shuffle), pick questions by hand or by rule, preview, schedule, publish                                          | /exams/:id                       |
| A18 | Exam templates            | /exams/templates       | EM                        | Save reusable blueprints (for example, Medical admission 100 MCQ)                                                                                       | /exam-templates                  |
| A19 | Results                   | /exams/:id/results     | EM, AH                    | Score spread, top list, question analysis (difficulty, discrimination), publish or hold results                                                         | /exams/:id/results               |
| A20 | Rechecks                  | /exams/rechecks        | EM, RV                    | Student disputes on an answer key; accept to regrade all                                                                                                | /rechecks                        |
| A21 | Courses and batches       | /lessons/courses       | SC, AH                    | Create course, batch, enrolment window, teachers per subject                                                                                            | /courses, /batches               |
| A22 | Lesson list               | /lessons               | TC (own), AH              | Filter by course, subject, chapter, status                                                                                                              | /lessons                         |
| A23 | Lesson editor             | /lessons/:id           | TC, AH                    | Title, chapter, topics, source (YouTube link or upload), notes PDF, attached practice, access (free or premium), submit                                 | /lessons/:id                     |
| A24 | Explanation videos        | /lessons/explanations  | TC, AH                    | Link a short video to a question or chapter                                                                                                             | /explanation-videos              |
| A25 | Live classes              | /lessons/live          | TC, SC                    | Schedule, start link, attendance, convert recording into a lesson                                                                                       | /live-classes                    |
| A26 | Routine builder           | /lessons/routines      | SC                        | Calendar grid by batch and day; drag lessons and exams onto days                                                                                        | /routines                        |
| A27 | Comments and Q&A          | /lessons/comments      | TC, SP                    | Unanswered first; reply, pin, hide                                                                                                                      | /comments                        |
| A28 | Student list              | /students              | AD, SP, AN                | Search by phone, name, ID; filter by plan, level, last active                                                                                           | /students                        |
| A29 | Student detail            | /students/:id          | AD, SP                    | Profile (masked), plan, orders, credits, streak, exams, tickets, notes; actions: grant, reset, ban                                                      | /students/:id                    |
| A30 | Segments                  | /students/segments     | MK, AN                    | Build a filter (for example, HSC, inactive 7 days) for campaigns and exports                                                                            | /segments                        |
| A31 | Tickets                   | /support               | SP                        | Inbox by status; reply, macros, assign, merge, close                                                                                                    | /tickets                         |
| A32 | Orders                    | /commerce/orders       | FN, SP (masked)           | Search, filter by status and method, see payment events                                                                                                 | /orders                          |
| A33 | Refunds                   | /commerce/refunds      | FN                        | Create refund request, approve, see gateway status                                                                                                      | /refunds                         |
| A34 | Plans and prices          | /commerce/plans        | FN, SA                    | Plans, durations, prices, which features each plan unlocks                                                                                              | /plans                           |
| A35 | Coupons                   | /commerce/coupons      | MK, FN                    | Code, discount, limits, dates, plan filter, usage                                                                                                       | /coupons                         |
| A36 | Reconciliation            | /commerce/reconcile    | FN                        | Upload bKash or Nagad statement, match to orders, resolve gaps                                                                                          | /reconciliations                 |
| A37 | Teacher payouts           | /commerce/payouts      | FN                        | Monthly statement per teacher from views or a fixed fee; mark paid                                                                                      | /payouts                         |
| A38 | Campaigns                 | /engagement/campaigns  | MK                        | Push, SMS or in-app message to a segment; schedule; results                                                                                             | /campaigns                       |
| A39 | Banners and blog          | /engagement/content    | MK                        | Home banners with dates; blog posts                                                                                                                     | /banners, /blog-posts            |
| A40 | Gamification rules        | /engagement/rules      | SA (edit), MK read        | Points, streak freezes, leagues, free limits, AI credit costs                                                                                           | /settings/gamification           |
| A41 | Reports                   | /reports               | All with read             | Content, exams, learning, revenue, staff output; export CSV                                                                                             | /reports/\*                      |
| A42 | Staff and roles           | /admin/staff           | SA, AD                    | Invite, assign roles and scopes with end dates, deactivate, reset 2FA; edit role permissions (SA only)                                                  | /staff, /roles                   |
| A43 | Settings and integrations | /admin/settings        | SA                        | Grouped settings with history; SMS, payment, AI, YouTube API keys (write-only)                                                                          | /settings                        |
| A44 | Audit log and jobs        | /admin/audit           | SA, AD, FN (finance only) | Search by staff, action, item; before and after view; background job status and retry                                                                   | /audit, /jobs                    |

## Key workflows

Each workflow lists who acts and which screen they use.

### 1. Writing and publishing questions

1.  **Academic Head** creates a content task on A15: "HSC Physics 1st
    Paper, Chapter 3, 150 MCQs, due 20 Jan", assigned to an editor.

2.  **Content Editor** opens the task from A04 and writes questions on
    A08. The editor saves often (auto-save every 10 seconds). The
    duplicate checker warns when a new question is over 85% similar to
    an existing one.

3.  The editor clicks **Submit for review**, alone or as a batch of up
    to 50.

4.  **Reviewer** works through A09. For each question they approve, make
    a small typo fix (logged as a new version), or send it back with a
    comment pinned to the stem, an option or the explanation.

5.  Sent-back questions return to the editor's "Changes requested" list.
    After fixing, the editor submits again.

6.  Approved questions are published by the Reviewer or Academic Head,
    at once or on a set date. Published questions appear in the app
    within 5 minutes, when the cache refreshes.

7.  Editing a published question creates a new draft version. Students
    keep seeing the old version until the new one is approved. Past exam
    results keep pointing to the version they used.

### 2. Bulk import

1.  **Data Entry** downloads the import template (Excel), fills it, and
    uploads it on A10. Word files with a fixed layout are also accepted.

2.  The system checks every row: required fields, exactly one correct
    answer, valid chapter and topic, image file names that exist in the
    upload, and duplicates.

3.  Rows with errors are shown in red with the reason. The operator
    fixes them in the grid or re-uploads.

4.  The operator sends the batch for approval. The **Academic Head** or
    a **Reviewer** for that subject checks a sample and approves.

5.  Approved rows become drafts and enter the normal review queue in
    step 4 above. Imports never publish directly.

### 3. Weekly or live exam

1.  **Exam Manager** starts from a template on A17 (for example, HSC
    weekly: 30 MCQ, 30 minutes, 0.25 negative).

2.  Questions come from published questions only, picked by hand or by a
    rule such as "10 from Chapter 3, 30% hard". Questions used in the
    last 4 weeks' exams are skipped unless chosen by hand.

3.  The manager sets the start and end window, who can join (free,
    premium, a batch) and when results show.

4.  A preview shows exactly what a student will see. Publishing
    schedules the exam and its reminder notifications.

5.  After the end time, results are calculated automatically. For live
    exams, the manager reviews the question analysis on A19, then
    publishes results and the merit list.

6.  Students can raise a recheck within 48 hours. If an answer key
    changes on A20, every attempt is regraded and students are notified.

### 4. Teacher links a YouTube lesson to a topic

1.  **Teacher** opens the Teacher portal, clicks **New lesson**, and
    picks course, subject, chapter and one or more topics.

2.  They paste a YouTube link. The system reads the video ID, title,
    duration and thumbnail and shows the video for a check.

3.  They add a title in Bangla, short notes, an optional PDF, and
    optional practice questions for the end of the lesson.

4.  They choose access (free or premium) and submit. The **Academic
    Head** approves, or it publishes at once if the teacher has
    self-publish on.

5.  The **Scheduler** places the lesson on a routine day in A26, or it
    stays available in the chapter list.

### 5. Refund

1.  **Support** gets a ticket asking for a refund and links the order.
    Support cannot refund, so they press **Request refund**, which
    creates a refund request with the reason.

2.  **Finance** sees it on A33, checks the order and gateway status, and
    approves full or partial.

3.  Refunds over 2,000 BDT, or older than 30 days, need a second
    approver (Super Admin or another Finance user).

4.  The system calls the gateway refund API. Premium access ends at
    once, or at the end of the period for partial refunds, as Finance
    chooses.

5.  The ticket is updated and the student gets an SMS.

### 6. A student reports a wrong question

1.  A report from the app lands on A12, grouped with other reports on
    the same question.

2.  Questions with 3 or more open reports are hidden from new practice
    sets until checked.

3.  A **Reviewer** fixes the question (new version), or rejects the
    report with a reason.

4.  If the answer key changed, attempts are regraded and the reporting
    students get points back and a thank-you notification.

### 7. Support ticket

1.  Tickets arrive from the app with the student's ID, app version and
    device attached.

2.  **Support** replies from A31 using macros. They can open the student
    on A29 with masked data.

3.  Allowed fixes without approval: resend OTP, reset a streak (once in
    30 days), grant up to 7 premium days or 20 AI credits.

4.  Anything else becomes a request to the right role: refund to
    Finance, content error to Reviewer, ban to Admin.

## Teacher portal and lesson sources

Teachers use a simpler version of the panel with five items: **Home, My
lessons, Explanation videos, Live classes, Comments**. It also works on
a phone, so a teacher can answer comments or check a class from
anywhere.

**Home** shows the next 3 classes, unanswered comments, lessons sent
back, and views for the last 7 days. **My lessons** shows only lessons
in the teacher's subjects and batches, with status (Draft, In review,
Published, Sent back).

### Lesson sources

A lesson can use one of three video sources. The teacher picks one in
the lesson editor.

| Source               | How it works                                                                                                              | Good for                                   | Limits                                                                                                                                              |
|----------------------|---------------------------------------------------------------------------------------------------------------------------|--------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------|
| YouTube link         | Teacher pastes a public or unlisted link. The app plays it with the YouTube player.                                       | Free classes, quick start, no storage cost | Anyone with the link can watch and share it, so it cannot protect premium content. The video can be deleted or made private on YouTube at any time. |
| Protected upload     | Teacher uploads straight to the managed video provider using an upload link from the API. The provider converts it to HLS (multiple qualities) and plays it with signed URLs that expire. Class videos never go through the File Service. | Premium classes                            | Storage and CDN cost; processing takes 5 to 30 minutes                                                                                              |
| Live class recording | After a live class ends, the recording is converted and saved as a protected lesson.                                      | Courses with live teaching                 | Same as protected upload                                                                                                                            |

Rules for YouTube lessons:

- Only `youtube.com` and `youtu.be` links are accepted. The system
  stores the video ID, not the full URL.

- A lesson marked **Premium** with a YouTube source shows a warning:
  "YouTube videos cannot be protected. Anyone with the link can watch
  it." The Academic Head can block YouTube for premium lessons in
  settings (blocked by default).

- A nightly job checks every linked video with the YouTube Data API. If
  a video was removed, made private or blocked from embedding, the
  lesson is marked **Broken**, hidden from students, and the teacher and
  Academic Head are notified.

- The app uses the official YouTube player. Ads and the YouTube logo
  cannot be removed, which is another reason to use protected uploads
  for paid courses.

### Linking a lesson to topics

- One lesson can cover several topics, and one topic can have several
  lessons (for example, a Bangla and an English-medium version).

- Optional start times per topic let a long class jump to the right part
  (for example, Topic 3.2 starts at 14:20).

- Linked lessons appear in the app under the chapter's "Lessons" tab,
  next to the related practice and in the "Watch the lesson" button
  after a wrong answer.

### What teachers cannot do

- See students' phone numbers or emails. They see a display name and an
  avatar only.

- Edit lessons by other teachers, unless the Academic Head adds them as
  co-teacher.

- Change prices, access rules for a whole course, or the routine. They
  can suggest a date, and the Scheduler decides.

## UI conventions

The admin panel uses the same colour tokens and Bangla font (Hind
Siliguri) as the student app, in a denser layout. Components come from
shadcn/ui with TanStack Table and TanStack Query.

- **Tables:** server-side paging (50 rows), sorting and filters. Filters
  live in the URL so a filtered view can be shared as a link. Saved
  views per person. Bulk actions appear when rows are selected. Columns
  can be shown or hidden.

- **Forms:** validation on the client and the same rules on the server.
  Errors show next to the field. Unsaved changes warn before leaving the
  page.

- **Question editor:** a split screen. On the left is the editor (Bangla
  text, LaTeX math with a live render, image paste or upload through the
  File Service). On the right is a phone-sized preview in the app's real
  style. Version history and review comments open in a side drawer.

- **Status chips:** one colour per status everywhere. Draft is grey, In
  review is blue, Changes requested is orange, Approved is teal,
  Published is green, Archived is dark grey, Broken is red.

- **Locks:** when someone else has a question or lesson open, a banner
  shows "Rahim is editing this" and the editor becomes read-only. Locks
  expire after 5 minutes without activity.

- **History drawer:** every item page has a "History" button that shows
  the audit entries for that item, with before and after values.

- **Confirmation:** destructive actions ask for confirmation and say
  what will happen (for example, "Archive 12 questions? They will be
  removed from practice. Past exam results are kept."). Approval-gated
  actions say "This will be sent to an approver".

- **Empty, loading and error states:** every list has all three. Errors
  show a reference ID that matches the server log.

- **Keyboard shortcuts in the review queue:** A approve, R send back, E
  edit, J and K next and previous, / search.

- **Times:** shown in Asia/Dhaka time with the date in full (for
  example, 9 Dec 2026, 4:30 PM). Hovering shows the exact time.

- **Personal data:** masked by default. A "Reveal" button (only for
  allowed roles) asks for a reason and logs it.

- **Exports:** large exports run in the background. The person gets a
  notification with a download link that expires in 24 hours.

- **Accessibility:** full keyboard use, visible focus, contrast at WCAG
  AA level.
