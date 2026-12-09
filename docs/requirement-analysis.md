# Exam Prep Platform — Requirement Analysis

Dec 8, 2026 · @Humayun Rashed

## Purpose and scope

The product is a Bangla-first exam-prep app for Bangladeshi students (Class 5 to HSC, university admission, and later BCS and job exams), built to match and improve on Chorcha.net. It combines a past-paper question bank, timed exams, recorded and live classes, an AI tutor and Duolingo-style motivation in one app.

| Item                | Decision                                                                                                             |
|---------------------|----------------------------------------------------------------------------------------------------------------------|
| Platforms           | Android and iOS app in React Native; responsive web from the same design (phone layout below 900px, side menu above) |
| First audience      | HSC 2027 and HSC 2028, Science group, plus Admission 2026                                                            |
| Language            | Bangla by default, English switch; Bangla digits in the UI                                                           |
| Business model      | Freemium: free tier with daily limits, paid plans (3, 6, 10 months), AI credit packs, affiliate sales                |
| Companion systems   | Admin panel (web) for content, scheduling, moderation and payments                                                   |
| Reference documents | Chorcha.net Feature Audit, Database Design, UX screens (25 HTML files)                                               |

**Out of scope for the first release:** BCS and job-exam track ("Chorcha Jobs" equivalent), school management system, teacher-facing app, offline download of videos, and the affiliate dashboard (handled manually at launch).

## Users and roles

Four kinds of student account use the app. Staff use the admin panel with 13 built-in roles; each role is a set of permissions, can be limited to subjects or batches, and risky actions need a second approver. The full role list, permission matrix and screens are in the Admin Panel: Roles and UX doc (`admin-roles-ux.md`).

| Role | Uses | Can do |
| --- | --- | --- |
| Guest | App | Browse subjects and a sample of questions; must sign in to answer, save or take exams |
| Free student | App | All core features within daily limits (5 explanations a day, free classes only, 50 AI credits once) |
| Premium student | App | Everything in the plan bought: all classes, unlimited exams and explanations, monthly AI credits |
| Affiliate | App + simple dashboard | Own coupon code and link, see sales and commission (phase 3) |
| Super Admin | Admin panel | Everything, including roles, system settings and payment keys |
| Admin (Operations) | Admin panel | Manage students and staff, invite staff, bans, all reports |
| Academic Head | Admin panel | Syllabus tree, assign content work, approve and publish questions and lessons |
| Content Editor | Admin panel | Write and edit draft questions in assigned subjects; cannot publish |
| Reviewer | Admin panel | Approve or send back questions; resolve student reports |
| Data Entry Operator | Admin panel | Bulk-import questions into drafts |
| Exam Manager | Admin panel | Weekly, live and model exams; results and rechecks |
| Teacher | Admin panel (Teacher portal) | Upload or link YouTube lessons to chapters and topics, explanation videos, live classes, answer comments |
| Scheduler | Admin panel | Courses, batches, routines, live class schedule |
| Support Agent | Admin panel | Tickets, masked student view, small grants within limits |
| Finance | Admin panel | Orders, refunds, reconciliation, plans and prices, teacher payouts |
| Marketing | Admin panel | Coupons, campaigns, banners, blog, segments |
| Analyst | Admin panel | Read-only dashboards, reports and anonymised exports |

## Functional requirements: student app

Requirements are numbered by module; priority is MVP (first release), P2 (within 3 months after) or P3 (later).

### Account and onboarding (ACC)

| ID     | Requirement                                                                                                                                          | Priority |
|--------|------------------------------------------------------------------------------------------------------------------------------------------------------|----------|
| ACC-01 | Sign up and sign in with phone number and a 6-digit SMS OTP                                                                                          | MVP      |
| ACC-02 | Sign in with Google; Facebook in P2                                                                                                                  | MVP      |
| ACC-03 | Onboarding picks level, group and batch; content shown depends on the batch                                                                          | MVP      |
| ACC-04 | Edit personal info (name, birth date, gender, address, photo) and academic info (institution, SSC roll, registration, board, year, optional subject) | MVP      |
| ACC-05 | Avatar builder                                                                                                                                       | P3       |
| ACC-06 | App settings: language, dark mode, answer sounds                                                                                                     | MVP      |
| ACC-07 | Log out from this device; delete account (request reviewed within 7 days)                                                                            | MVP      |

### Question bank (QB)

| ID    | Requirement                                                                                               | Priority           |
|-------|-----------------------------------------------------------------------------------------------------------|--------------------|
| QB-01 | Browse by subject \> paper \> chapter \> topic, with solved/total counts                                  | MVP                |
| QB-02 | Browse by institution (BUET, DU Ka, Medical …) and by board and year                                      | MVP                |
| QB-03 | Filter by track: Academic, Main book, Engineering, Medical, Varsity                                       | MVP                |
| QB-04 | Show MCQ, multi-statement, stimulus-set, CQ (4 parts) and written questions with maths (LaTeX) and images | MVP                |
| QB-05 | Read mode with hidden answers and a show-answer action                                                    | MVP                |
| QB-06 | Written explanation per question or CQ part; free users limited per day (see Business rules)              | MVP                |
| QB-07 | Explanation video per question, filtered by chapter                                                       | P2                 |
| QB-08 | Text search across questions; search by photo of a question                                               | MVP text, P2 photo |
| QB-09 | Bookmark a question; report a question with a reason                                                      | MVP                |

### Exams and practice (EX)

| ID    | Requirement                                                                                                               | Priority |
|-------|---------------------------------------------------------------------------------------------------------------------------|----------|
| EX-01 | Take any past paper as a timed exam                                                                                       | MVP      |
| EX-02 | Mock builder in 3 steps: topics, standard and syllabus, then count, time, negative marking and include-past-mistakes      | MVP      |
| EX-03 | Preset admission exams (BUET, DU Ka, Medical …) that prefill the builder                                                  | P2       |
| EX-04 | Quick practice: 10-question topic drills with feedback after each answer and topic progress bars                          | MVP      |
| EX-05 | Exam screen: timer, question palette, flag, skip, auto-save each answer, auto-submit at time-up, resume after app restart | MVP      |
| EX-06 | Result: marks, accuracy, time, rank, correct/wrong/skipped, full review with filters, topic-wise breakdown                | MVP      |
| EX-07 | Practice-your-mistakes drill generated from wrong answers                                                                 | P2       |
| EX-08 | Weekly live exams with a fixed window, live leaderboard and practice mode afterwards                                      | P2       |
| EX-09 | CQ and written answers uploaded as photos and checked by AI                                                               | P3       |
| EX-10 | Personalised report after 3 submitted exams                                                                               | P2       |

### Lessons (LS)

| ID    | Requirement                                                         | Priority |
|-------|---------------------------------------------------------------------|----------|
| LS-01 | Recorded classes by subject, paper and chapter; free classes marked | MVP      |
| LS-02 | Video player: resume, speed, quality, ±10 s seek, fullscreen        | MVP      |
| LS-03 | Weekly routine of live classes and exams with reminders             | P2       |
| LS-04 | Live classes with viewer count and comments                         | P2       |
| LS-05 | Likes, comments with replies, and saved clips                       | P2       |
| LS-06 | Watch progress per chapter, focus time and watch time per subject   | MVP      |

### AI (AI)

| ID    | Requirement                                                                   | Priority |
|-------|-------------------------------------------------------------------------------|----------|
| AI-01 | Chat tutor in Bangla with photo upload; answers grounded in the question bank | MVP      |
| AI-02 | Quick actions: make an exam, find questions, get advice, check progress       | P2       |
| AI-03 | Credit wallet: 50 free credits, cost shown per reply, buy packs               | MVP      |
| AI-04 | Canvas: text-to-video explainers and a community gallery                      | P3       |

### Motivation and social (GM)

| ID    | Requirement                                                                        | Priority |
|-------|------------------------------------------------------------------------------------|----------|
| GM-01 | Points, daily goal, daily points chart                                             | MVP      |
| GM-02 | Streak with freezes, week strip and month calendar                                 | MVP      |
| GM-03 | Weekly leagues (Iron to Infinity) with promotion zone; Friends and My-college tabs | P2       |
| GM-04 | Badges and setup checklist                                                         | P2       |
| GM-05 | Progress page: stats, subject report, detailed chapter report                      | MVP      |
| GM-06 | Friends: search, requests, compare, activity feed                                  | P3       |
| GM-07 | History: bookmarks, previous mistakes, past exams                                  | MVP      |

### Payments and support (PAY, SUP)

| ID     | Requirement                                                                        | Priority |
|--------|------------------------------------------------------------------------------------|----------|
| PAY-01 | Plans page with free vs premium comparison; pay with bKash                         | MVP      |
| PAY-02 | Coupon codes                                                                       | MVP      |
| PAY-03 | Other gateways (Nagad, cards via SSLCommerz)                                       | P2       |
| PAY-04 | Gift premium to a friend by phone number                                           | P3       |
| SUP-01 | In-app notifications with deep links; push notifications                           | MVP      |
| SUP-02 | Support tickets with category, description (20+ characters) and image/video upload | MVP      |
| SUP-03 | WhatsApp study messages (opt-in)                                                   | P3       |

## Functional requirements: admin panel

The admin panel is a web app for staff; without it no content reaches students, so its MVP part ships with the first app release.

| ID     | Requirement                                                                                                                                                 | Priority           |
|--------|-------------------------------------------------------------------------------------------------------------------------------------------------------------|--------------------|
| ADM-01 | Sign in with email and password plus 2-step code; role-based menus and permissions                                                                          | MVP                |
| ADM-02 | Manage catalogue: levels, groups, batches, subjects, papers, chapters, topics, institutions, admission units                                                | MVP                |
| ADM-03 | Question editor with live LaTeX preview, image upload, options, CQ parts, tags (chapter, topic, standard, difficulty) and status draft → review → published | MVP                |
| ADM-04 | Bulk import questions from Excel/CSV and Word, with a validation report before saving                                                                       | MVP                |
| ADM-05 | Source papers: create a board or admission paper and attach questions in order                                                                              | MVP                |
| ADM-06 | Explanations: write manually or generate with AI, then review and approve                                                                                   | MVP                |
| ADM-07 | Duplicate-question detection when adding or importing                                                                                                       | P2                 |
| ADM-08 | Exams: create fixed, weekly and live exams with windows; create admission presets                                                                           | MVP fixed, P2 live |
| ADM-09 | Classes: upload video (or link a streaming asset), set chapter, teacher, free flag, order                                                                   | MVP                |
| ADM-10 | Courses and routine: weeks, day-wise live classes and exams                                                                                                 | P2                 |
| ADM-11 | Reported questions queue: view report, edit question, mark fixed or rejected, notify the reporter                                                           | MVP                |
| ADM-12 | Support tickets: list, filter, reply, assign, close; view the student's payments and subscription                                                           | MVP                |
| ADM-13 | Users: search, view profile and activity, block, grant or extend premium, reset streak                                                                      | MVP                |
| ADM-14 | Plans, prices, entitlements, coupons and AI credit packs                                                                                                    | MVP                |
| ADM-15 | Payments: list, filter, verify a bKash transaction, refund                                                                                                  | MVP                |
| ADM-16 | Notifications: send push or in-app to a batch, group or segment; schedule                                                                                   | P2                 |
| ADM-17 | Comment moderation on classes                                                                                                                               | P2                 |
| ADM-18 | Blog, About, Terms and Privacy pages                                                                                                                        | P2                 |
| ADM-19 | Affiliates: approve, set commission, payouts                                                                                                                | P3                 |
| ADM-20 | Dashboard: daily active users, sign-ups, exams taken, revenue, conversion to premium                                                                        | MVP basic, P2 full |
| ADM-21 | Audit log of every admin change                                                                                                                             | MVP                |

Further admin requirements, detailed in `admin-roles-ux.md` and `admin-backend-api.md`:

| ID | Requirement | Priority |
| --- | --- | --- |
| ADM-22 | Staff accounts are invite-only, separate from student accounts, with mandatory authenticator 2FA | P1 |
| ADM-23 | 13 built-in roles made of permission codes; custom roles; a person can hold several roles | P1 |
| ADM-24 | Role assignments can be limited to levels, subjects, chapters or batches, with an optional end date | P1 |
| ADM-25 | Maker-checker approvals for publishing, imports, large refunds, large grants, price and settings changes | P1 |
| ADM-26 | Question workflow: draft, in review, changes requested, approved, published, archived, with version history and review comments | P1 |
| ADM-27 | Content tasks: assign chapter quotas with due dates and track progress | P2 |
| ADM-28 | Teachers link YouTube videos or upload protected videos to a chapter and one or more topics; nightly broken-link check | P1 |
| ADM-29 | Teacher portal with own lessons, comments, live classes and view analytics | P1 |
| ADM-30 | Personal data masked by default; reveals need a reason and are logged | P1 |
| ADM-31 | Append-only audit log with before and after values for every staff change | P1 |
| ADM-32 | Bank statement reconciliation (bKash, Nagad) and monthly teacher payouts | P2 |
| ADM-33 | Staff productivity report (written, reviewed, sent-back rate, tickets closed) | P2 |

## Business rules

All numbers below are starting defaults stored as settings, so admins can change them without a release. Every "day" runs midnight to midnight Bangladesh time (UTC+6), and a week runs Saturday to Friday.

| Area             | Rule                                                                                                                                                                               |
|------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Points           | 1 point per correct answer in any exam or practice; +5 when the daily goal (20 questions) is met; no points for repeating a question already answered correctly in the last 7 days |
| Streak           | A day counts if the student answers at least 1 question or watches 10 minutes of class                                                                                             |
| Streak freeze    | Used automatically on a missed day; 1 freeze earned per 7-day streak, maximum 5 held                                                                                               |
| Leagues          | Weekly groups of 50 students in the same league; top 10 promoted, bottom 5 demoted; bots are not used                                                                              |
| Free limits      | 5 explanations a day, 3 mock exams a day, free-marked classes only, 50 AI credits once on sign-up                                                                                  |
| Premium          | Unlimited explanations and exams, all classes in the plan, 500 AI credits a month (unused credits expire monthly)                                                                  |
| Unlocks          | Leaderboard and Progress after 1 submitted exam; personalised report after 3                                                                                                       |
| Negative marking | 0.25 marks off per wrong answer when on; skipped answers lose nothing; total never below 0                                                                                         |
| Exam timing      | The server holds the start time; resuming keeps the original deadline; unanswered questions at time-up count as skipped                                                            |
| Rank             | Higher score first, then less time taken, then earlier submission                                                                                                                  |
| AI credits       | Chat reply 1, photo question 3, generated exam 2, Canvas video 10; failed requests are refunded                                                                                    |
| Subscription     | Starts on successful payment; buying again while active extends the end date                                                                                                       |
| Coupons          | One use per student per coupon; cannot combine two coupons                                                                                                                         |
| Reports          | A question reported by 3 or more students is hidden from exams until reviewed                                                                                                      |

## Non-functional requirements

Targets are sized for 100,000 registered students and 10,000 at the same time during a live exam in the first year.

| Area               | Requirement                                                                                                                                                                |
|--------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Performance        | App screens load in under 2 s on a mid-range Android phone on 4G; API p95 under 300 ms for reads and 500 ms for exam submit                                                |
| Live exams         | 10,000 students start one exam within the same minute without errors; answers saved within 1 s                                                                             |
| Data saving        | Questions and images cached on the device; video adapts quality to the connection; app size under 40 MB                                                                    |
| Availability       | 99.5% monthly uptime; planned maintenance outside 6 PM–11 PM, the peak study hours                                                                                         |
| Security           | HTTPS only; JWT access tokens (15 min) and refresh tokens (30 days); OTP rate limits (3 per 10 min per number); admin 2-step sign-in; passwords hashed with a slow hash    |
| Privacy            | Follows Bangladesh's Personal Data Protection rules; collect only needed data; card and wallet numbers never stored; account deletion removes personal data within 30 days |
| Content protection | Video streamed with signed, expiring URLs; question bank served page by page, never in bulk                                                                                |
| Localisation       | Bangla and English UI text from resource files; Bangla digits; dates in Bangla calendar format                                                                             |
| Accessibility      | Text scales with the phone's font size; touch targets at least 44 px; colour is never the only signal (icons and labels too)                                               |
| Devices            | Android 8 and later, iOS 15 and later; phones and tablets; web on current Chrome, Safari and Edge                                                                          |
| Monitoring         | Crash reporting, API error alerts, and daily backups kept for 30 days                                                                                                      |

## Integrations

Nine outside services are needed; the vendors listed are candidates to compare on price, not final choices.

| Need            | Candidate services                                                                             | Used for                                          | Priority                |
|-----------------|------------------------------------------------------------------------------------------------|---------------------------------------------------|-------------------------|
| Mobile payment  | bKash Checkout (tokenized) API                                                                 | Plan and credit purchases, refunds                | MVP                     |
| Other payments  | SSLCommerz or Nagad                                                                            | Cards, Nagad, Rocket                              | P2                      |
| SMS OTP         | A local SMS gateway (masking sender ID)                                                        | Sign-in codes, payment confirmations              | MVP                     |
| Social sign-in  | Google Sign-In; Facebook Login                                                                 | Faster sign-up                                    | MVP Google, P2 Facebook |
| Push            | Firebase Cloud Messaging (Android, iOS via APNs)                                               | Class reminders, exam starts, streak nudges       | MVP                     |
| Video           | A streaming service with HLS, signed URLs and live streaming (e.g. Bunny Stream, Mux, AWS IVS) | Recorded and live classes, explanation videos     | MVP recorded, P2 live   |
| AI              | A large language model API with image input; a text-to-video pipeline later                    | Tutor chat, explanations, answer checking, Canvas | MVP chat                |
| Messaging       | WhatsApp Business Cloud API                                                                    | Opt-in study messages                             | P3                      |
| Storage and CDN | Object storage plus CDN                                                                        | Question images, uploads, avatars                 | MVP                     |

## Release plan

<img src="media/image1.png" style="width:6in;height:2.96428in" alt="release plan · 3 phases" />

release plan · 3 phases

The MVP is enough for a student to study, practise, sit exams and pay; each item maps to the MVP rows in the requirement tables above. Phase dates are set once the team size and start date are known.

## Assumptions, risks and open questions

**Assumptions**

- Backend in .NET (ASP.NET Core Web API) with PostgreSQL, as in the Database Design; admin panel in Next.js.

- Question content (past papers, explanations) is created or licensed by the team; nothing is copied from competitors.

- A content team of editors and teachers exists before launch to load the first 50,000+ questions.

**Risks**

| Risk                                   | Impact                                            | Mitigation                                                                         |
|----------------------------------------|---------------------------------------------------|------------------------------------------------------------------------------------|
| Not enough quality questions at launch | Students leave after the first session            | Start with 2–3 subjects done well; bulk import tools in the MVP admin              |
| Live-exam traffic spikes               | Slow or failed submits during the busiest moments | Load-test 10,000 users; queue answer writes; Redis for timers and rankings         |
| AI cost grows faster than revenue      | Losses on free users                              | Credit system from day one; cache common answers; cheaper model for simple replies |
| Video piracy                           | Paid content shared for free                      | Signed URLs, watermark with the student's phone number, device limit per account   |
| bKash integration approval takes weeks | Launch delay                                      | Apply for merchant API access at project start                                     |

**Open questions**

- Final product name and brand (SikkhaMontri is a working name).

- Which subjects and batches the MVP launches with.

- Video provider and AI provider, after comparing monthly cost at 10,000 users.

- Plan prices and whether a cheaper Practice-only plan is offered at launch.

- Who writes explanations at scale: teachers, AI with teacher review, or both.
