# Chorcha.net — Feature Audit

Dec 8, 2026 · @Humayun Rashed

## Overview

Chorcha is a Bangla-language exam-prep web app for HSC, SSC, university admission and BCS students, with a sister app, Chorcha Jobs. This audit was done on an HSC 2027 account with no premium plan. It started with no exams and 0 points; one short mock exam was then submitted to see scoring and results.

**Layout:** a collapsible left sidebar with the logo and a class badge ("HSC 2027"). The top bar has a breadcrumb, a streak counter, a points counter, a notification bell linking to Settings \> Notifications, and a light/dark theme toggle. The user card (name, class, settings icon) sits at the bottom of the sidebar.

| Menu item (Bangla) | English         | URL                  |
|--------------------|-----------------|----------------------|
| ড্যাশবোর্ড           | Dashboard       | /dashboard           |
| প্রশ্নব্যাংক          | Question Bank   | /question-bank       |
| লেসন'স             | Lessons         | /lessons             |
| পরীক্ষা             | Exam            | /exam                |
| চর্চা AI            | Chorcha AI      | /chorcha-ai          |
| হিস্ট্রি             | History         | /history             |
| লিডারবোর্ড          | Leaderboard     | /leaderboard         |
| প্রোগ্রেস            | Progress        | /profile             |
| চর্চা প্রিমিয়াম      | Chorcha Premium | /upgrade?source=menu |
| (user card)        | Settings        | /settings            |

## Dashboard

The dashboard has a two-column layout: a main column with learning content on the left and a gamification column on the right.

**Main column**

- **Shortcuts:** four large tiles for Question Bank, Exam, Lessons and Chorcha AI.

- **Finish watching (দেখা শেষ করো):** a horizontal carousel of video lesson cards with a "See all" button. Each card shows the teacher's thumbnail, a progress label ("0/21 videos watched"), the lecture title and the chapter. Cards cover Chemistry, Bangla (poetry), ICT, Bangladesh & Global Studies and Math.

- **Today's class (আজকের ক্লাস):** live-class cards with a LIVE badge, subject, chapter and date/time (e.g. Biology, Genetics & Evolution 2, 8 Dec, 4 PM), plus a "See full routine" link to /lessons?tab=routine.

- **Personalized report:** locked until you've taken 3 exams.

- **Recent exams:** a list of recent exams, empty here.

**Right column**

- **Leaderboard \| Iron League:** locked until you take one exam, with a "Continue" button that goes to /exam. The league name suggests tiered leagues.

- **Complete your setup:** a progress bar (17%) and a checklist: complete profile (gender and institution), create an avatar, take 2 mock exams, do 3 quick practices, earn 100 points (0/100, with a "What are points?" info button) and build a 3-day streak (with a "What is a streak?" info button).

- **Streak:** a day count, "freezes left" (streak freeze), and a week strip from Saturday to Friday with previous/next week arrows.

- **Active friends:** shows active friends, with a "See all" link to /profile/friends.

- **Daily points:** a bar chart of the current week (e.g. Dec 6 to Dec 12) with an info button.

## Question Bank

The question bank has two tabs, Subject-based (বিষয় ভিত্তিক) and Institution-based (প্রতিষ্ঠান ভিত্তিক), plus a search box. Each tab is a grid of colourful illustrated tiles.

**Subject-based (17 HSC subjects):** Bangla 1st and 2nd paper, English 1st and 2nd paper, ICT, Physics 1st and 2nd, Chemistry 1st and 2nd, Higher Math 1st and 2nd, Biology 1st and 2nd, Statistics 1st and 2nd, and Agriculture 1st and 2nd.

**Institution-based (past admission papers, about 33 tiles):** DU and 7 Colleges, BUET, CKRUET, RUET, KUET, CUET, IUT, BUTEX, MIST, Maritime University, Medical, Dental, AFMC, IBA, Nursing, GST cluster, DU, RU, Jagannath University, the Agriculture cluster, BCS Preliminary and the Teacher Registration (NTRCA) exam, among others.

### Inside a subject (e.g. Physics 1st Paper)

The subject page offers five tracks: Academic, Main book (মূলবই), Engineering, Medical and Varsity 'Ka' unit.

- **Academic (test paper):** four sub-tiles: MCQ, CQ (creative questions), Ka-bhandar (ক ভাণ্ডার, knowledge questions) and Kha-bhandar (খ ভাণ্ডার, comprehension questions).

- **MCQ board papers:** a grid of past papers, one card per board and year (All Boards 2026, Dhaka 2025, Rajshahi 2024 and so on). Each card shows the duration (25 min), number of questions (25) and total marks. There are filter chips for Madrasa, Board and College, and an exam search box. Three buttons sit at the top: Topic-wise questions, Explanation videos and Practice. Clicking a paper opens it as a timed exam (/live-exam/...?archive=1).

- **Engineering / Medical / Varsity (read archive):** a horizontal chip bar of chapters, each with its question count (e.g. Vectors 134, Newtonian Mechanics 260, Waves 187), and a question-type filter (MCQ or Written).

### Question card (read archive)

- Numbered question with LaTeX-rendered math

- Source tag showing where it appeared (e.g. "BUET 25-26", "BUTEX 25-26")

- Report/flag button and bookmark button

- Collapsible **Explanation (ব্যাখ্যা)** panel with a free-tier counter: "Daily explanations left 5/5"

- Floating eye button, probably to hide or show answers

### Explanations

- Clicking Explanation reveals an AI-generated (sparkle icon), step-by-step written solution in Bangla with full LaTeX derivations. Free users get 5 per day, and each one opened counts down the daily limit everywhere on the site.

- Every question group (MCQ, CQ, admission papers) has its own **Explanation videos** page (/question-bank/{id}/explanation-video). It's a grid of short videos, one per question, filtered by chapter chips with counts (e.g. Vectors 182). Each card shows the question text, likes, views, comments, the boards/universities where it appeared (e.g. "DU A 15-16", "CTG.B 19") and the teacher's name.

### CQ (creative question) papers

- Board CQ papers are listed the same way as MCQ papers (e.g. Chattogram Board 2026: 8 questions, 2 h 35 min, 80 marks), with Madrasa/Board/College filters, search, Topic-wise questions and Practice.

- In read mode each CQ shows its stimulus (text plus diagram images), then parts ক/খ/গ/ঘ, each with its own Explanation panel.

### Admission paper series (e.g. BUET)

- Each institution has a full archive going back about 25 years (BUET has 2001–02 to 2025–26), with prelim MCQ and written papers listed separately, showing duration, question count and marks.

- Each series also offers Topic-wise questions, Explanation videos and Practice.

## Lessons

Lessons are recorded and live video classes for 7 subjects: Physics, Bangla, English, Higher Math, Chemistry, ICT and Biology. They are organised under four tabs, with a right-hand rail on every tab.

| Tab                      | What it shows                                                                                                                                                                                                                                                                                            |
|--------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Dashboard                | Hero carousel of featured classes (subject · type, title, "Watch" button, about 10 dots); a "For you" carousel with per-chapter watch progress ("0/10 videos watched"); "Today's classes and exams" with a "See full routine" link                                                                       |
| Lesson (?tab=classes)    | Subject chips, then 1st/2nd paper tabs, then a chapter accordion. Each chapter shows its class count and total duration (e.g. Vectors: 22 classes, 13 h 8 min). Each class row has a thumbnail, duration, title, subject and chapter, a like count, and a "Watch free" (ফ্রিতে দেখো) badge on free videos |
| Routine (?tab=routine)   | Subject filter (All subjects + 7), a List/Table view toggle, and a weekly accordion (Week 1 to Week 18+). Each week shows its number of live classes and exams, and the current week is marked "Running now". Inside a week there are Sat–Fri day tabs, each listing that day's live classes             |
| Progress (?tab=progress) | "Focus time" weekly bar chart in minutes with previous/next week arrows; "Watch time" per subject as watched/total minutes (e.g. Physics 0/5593 min) with progress bars and a "See all" link                                                                                                             |

**Right rail:** Class history, grouped by subject (collapsible, "Show 3 more"). Recent exams shows Weekly exam cards with a "Weekly" ribbon, programme name (HSC 27 Final Revision), duration, question count, total marks, the top mark (e.g. 62.5), a "Practice" tag and a participants link ("15 examinees", which goes to /live_leaderboard/...).

### Video player page

- Custom player: play/pause, ±10 s seek, seek bar, volume, timestamp, a **Clip (ক্লিপ)** button that saves a clip of the video, quality (Auto), playback speed (1x) and fullscreen

- Title, a like ("Love this class") count, and avatars with a "9+ watching" counter for live presence

- Side panel tabs: **Library** (other classes in the chapter), **Comments (n)** and **Clips** (saved clips)

- Live classes use the same page, scheduled with a startsAt timestamp

## Exam

The Exam section (/exam) has two tabs: **Mock Exam (মক পরীক্ষা)**, a custom test you build in 3 steps, and **Quick Practice (দ্রুত প্র্যাকটিস)**, topic drills. For this audit one 5-question Physics (Vectors) mock exam was taken and submitted to check scoring and results (see below).

**Subjects (14):** Physics, Bangla, English, Higher Math, Chemistry, General Knowledge, ICT, Biology, Statistics, Home Science, Agriculture, Mental Ability, Psychology and IBA.

**Preset exams (about 27 chips):** IUT, DU Ka, CoU A, SUST A, DU Kha, JU A, BUET, BUP FSSS/FASS, RU A, Agri cluster, IBA, BUP FBS, Medical + Dental, Jagannath Ka, KU A, CU Science, RU Ga (Science), BUP FST, GST cluster Ka (Science), JU D, HSTU A, KU B and HSTU B.

### Mock exam builder (3 steps)

1.  **Select topics:** 1st/2nd paper columns, each with a paper-level checkbox and a total question count (Physics 1st paper: 14,128 questions; 2nd paper: 13,756). Every chapter has a checkbox, a "solved/total" count (e.g. Vectors 0/1708) and an expand arrow for sub-topics, and selected items get an "All topics" tag. The bottom bar has a question count (default 25), "+ Add another subject" and Continue.

2.  **Question standard:** checkboxes for Engineering, Varsity, Medical, Academic and Main Book; Type is Full syllabus or Short.

3.  **Confirm:** question type (MCQ / CQ / Written), total questions, a toggle to include **questions you previously got wrong in the selected topics**, a collapsible list of selected topics, total time in minutes (default 25), a **Negative marking** toggle, and "Start exam".

### Quick practice

Subject list, then paper (with a progress bar), then chapter (with progress), then sub-topic. For example, Vectors has 11 sub-topics: Quantities, Vector types and formulas, Resultant, Angle and direction, Dot/cross product, Components and projection, Area/volume, Relative velocity, Rain/car/man, River and boat, and Vector calculus (gradient, divergence, curl). Each sub-topic shows its own progress bar.

### Fixed exams (board papers, weekly exams)

- Pre-start screen with duration, question count and marks, plus two buttons: **Start exam** and **View questions** (read mode at /read/{id})

- Weekly live exams (HSC 27 Final Revision series) show the top mark, participant count and a live leaderboard (/live_leaderboard/{id}); after the live window they become available as Practice

### Question UI (read mode)

- Questions are grouped by subject with a count (e.g. Physics (23))

- Four options labelled ক/খ/গ/ঘ in a 2×2 grid, with LaTeX math

- Supports all three Bangladeshi MCQ formats: simple, multi-statement (i/ii/iii, "which is correct?") and stimulus-based question sets (7.1, 7.2)

- Each question has a source tag ("All Board 26"), Report and Bookmark (দাগাও) buttons, and an Explanation panel limited to 5 per day on the free plan

- A floating eye toggle hides or reveals answers

### Submitting an exam and scoring

- The exam screen has a running timer, the questions with ক/খ/গ/ঘ options, a floating **Question list (প্রশ্ন লিস্ট)** button to jump between questions, and a Submit button. After submitting you land straight on the results page.

- Scoring seen: 1 point per correct answer (5/5 correct gave 5 points). The first exam also started a 1-day streak and placed the account in the Iron League at rank 1,261.

### Results page (/exam/{id})

- Three summary cards: **Marks** (5/5), **Accuracy** (100%) and **Time taken** (minutes).

- Three chips with counts: correct (সঠিক), skipped (স্কিপ) and wrong (ভুল).

- A full review of every question below, with your chosen answer highlighted, the source tag (e.g. "SMCC 24", "BB 25", or a teacher's name), Report and Bookmark buttons, and the Explanation panel (it uses the same 5-per-day limit).

- Some questions also have a **Watch concept video (কনসেপ্ট ভিডিও দেখো)** card.

- The Question list button is also on this page.

### What changes after the first exam

- **History \> Exams (/exams):** one card per exam with subject, paper, chapter, date, a score bar (5/5) and a class tag (HSC). Each card opens its results page.

- **Dashboard:** the Recent exams card shows the exam with its marks and a "See all" link to /exams. The Leaderboard card unlocks and shows you between your two neighbours (ranks 1,260 to 1,262, all on 5 points). The Daily points chart shows today's 5 points, and the Streak card shows 1 day with 5 freezes left.

- **Setup checklist** stays at 17%; the next steps are 2 mock exams, 3 quick practices, 100 points and a 3-day streak.

- **Progress (/profile)** and the full Leaderboard unlock.

- **Personalized report** is still locked: the dashboard says to take 3 exams to unlock it. Only 1 exam was taken, so its content was not seen.

## Chorcha AI

Chorcha AI (/chorcha-ai) is a credit-based AI workspace with three tabs at the bottom. The page title pitches it as "Unlimited doubt solving from your own book". Free accounts get **50 credits**, with a "Buy credits" link under every input.

| Tab                           | What it does                                                                                                                                                                                                                                                                                                      |
|-------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Chorcha AI                    | Chat tutor. Greets by first name, has a "+" attach button (image upload) and five quick-action chips: Make an exam (পরীক্ষা বানাও), Find questions (প্রশ্ন খোজো), Get advice (পরামর্শ নাও), Know my progress (প্রোগ্রেস জানো) and Send a photo (ছবি দাও). The right panel holds chat history with "New chat" and search |
| Chorcha Canvas (?tab=canvas)  | Text-to-video generator: you describe a topic and it makes a short explainer video. Has an attachment button, a Subject dropdown and Send. The right panel lists your videos ("New video")                                                                                                                        |
| Videos Gallery (?tab=gallery) | Vertical (reel-style) AI-generated explainer videos. Has Community / My videos toggles, search, an "All subjects" filter, "Create new video", and cards showing creator name and view count                                                                                                                       |

The AI tools are linked to the rest of the product: the chips hand off to the exam builder, question search and progress data, so the AI works as a front door to existing features rather than a separate chatbot.

## History, Leaderboard, Progress and gamification

The gamification is Duolingo-style: points, streaks with freezes, tiered leagues and friends. Profile and progress stay locked until you have finished at least one exam.

**History (/history):** three tabs: **Bookmarked questions (দাগানো প্রশ্ন)**, **Previous mistakes (পূর্বের ভুল)** and **Exams**, each with a subject filter.

**Leaderboard (/leaderboard):** six leagues: Iron, Bronze, Silver, Gold, Diamond and Infinity. A points bar (0/100) shows progress to the next league, followed by a ranked list (avatar, name, rank, points) where each name links to a public profile (/users/{id}). Before your first exam, a modal blurs the page: "Take an exam first to see your progress."

- Observation: the user IDs of the top 67 entries in the Iron League all start with "BOT\_", and they score 174–401 points against about 99 for the first real-looking IDs. This suggests the league is seeded with bot players to make it look busy.

- Each live exam also has its own leaderboard (/live_leaderboard/{examId}).

**Progress (/profile):** locked until you finish one exam. The dashboard links to /profile/completion (gender and institution) and /profile/friends.

**Gamification elements:**

| Element         | Detail                                                                                          |
|-----------------|-------------------------------------------------------------------------------------------------|
| Points          | Shown in the top bar; daily points chart; 100 points needed for setup and the next league       |
| Streak          | Day counter in the top bar; weekly Sat–Fri strip; "streak freeze" count                         |
| Leagues         | Iron → Bronze → Silver → Gold → Diamond → Infinity                                              |
| Setup checklist | Profile, avatar, 2 mock exams, 3 quick practices, 100 points, 3-day streak, shown as % complete |
| Avatar          | Custom avatar builder (/settings/avatar)                                                        |
| Social          | Active friends, "N watching" on videos, examinee counts on exams                                |
| Unlocks         | Leaderboard after 1 exam, personalised report after 3 exams                                     |

**Public profile (/users/{id}):** banner with name, batch and league badge; stats for points, rank, exams taken and streak; an "Add as friend" button; a **"You vs {name}" points chart** for the week; a subject-wise report; a badges section; and "People you may know" suggestions. The top-ranked bot profile shows 401 points but 0 exams, which supports the bot finding above.

**Friends (/profile/friends):** search by name, school or district; incoming friend requests; your friends list with an active count; and a Sent requests tab.

**Activity feed (/profile/activities):** two tabs, Friends (what friends studied or scored) and My activity, with a Refresh button. It's empty until you add friends.

## Premium

Premium (/upgrade) has two tabs: **Full preparation (সম্পূর্ণ প্রস্তুতি)**, a full course with classes, and **Practice only (শুধু প্র্যাকটিস)**, which covers the question bank, exams and AI.

| Plan: HSC 27 Full Academic Prep (Science) | Price  |
|-------------------------------------------|--------|
| 3 months                                  | ৳1,999 |
| 6 months                                  | ৳2,999 |
| 10 months (marked "Popular")              | ৳3,499 |

- **Included:** live and recorded classes for every chapter, weekly and monthly exams, full Chorcha Premium plus Chorcha AI, and past board and university test papers. Advertised as "600+ classes and 45+ weekly exams".

- **Checkout options:** "Enroll" button, a separate "Pay with bKash" button and a "Have a coupon?" link.

- **Social proof:** "8,227+ students in HSC 27 upgraded" with avatars, a teacher panel (photo, subject, university and department, years of teaching, e.g. BUET EEE, 3+ years) and a "See all teachers" button.

- **Course page content:** the same 18-week routine accordion with live classes and exams per week, plus "Upcoming exams" with a "View syllabus" link.

- **Practice-only tab features:** a 1,000,000+ question past-paper database, unlimited exams and explanations, an AI assistant and doubt solver (answer-script checking, chat and video generation), and live weekly admission-standard model tests. It shows phone screenshots in a carousel. The price is not shown until you click "Upgrade", which was not clicked.

- **Free-tier limits seen:** 5 explanations per day, 50 AI credits, and most recorded classes locked except those marked "Watch free".

## Other features

| Feature                        | What it does                                                                                                                                                                                                                                                                                                                        |
|--------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Audiences and batches          | One platform for Class 5–8, SSC, Dakhil, HSC/Admission and Alim, with groups Science, English Version, Humanities and Commerce, plus batches such as Re-admission 2025, Admission 2026, HSC 2027 and HSC 2028. The batch decides all content shown. The sign-in screen also has a separate **Chorcha Jobs** app (BCS and job exams) |
| Answer sound effects           | Sound on/off, with selectable sounds for correct answers (Classic, New, Message) and wrong answers (Classic, New, Faaah, No, Duck)                                                                                                                                                                                                  |
| Language                       | The app interface can switch between Bangla and English                                                                                                                                                                                                                                                                             |
| WhatsApp messages              | Students can get study and exam messages on WhatsApp after adding a phone number                                                                                                                                                                                                                                                    |
| Gift Premium                   | Buy Premium for a friend: search them by phone number, or pick from your contact list                                                                                                                                                                                                                                               |
| Report a question              | Flag button on every question; reported questions are tracked with a count                                                                                                                                                                                                                                                          |
| Support tickets                | Categories: Payment, App crash, Loading, OTP/Password, Wrong question/answer, AI issue, Notification, General feedback, Feature request and Other. Requires a description of at least 20 characters and accepts image (10 MB) or video (100 MB) uploads                                                                             |
| Notifications                  | Bell in the top bar with a count, plus a notifications list                                                                                                                                                                                                                                                                         |
| Affiliate program (/affiliate) | Anyone can sell Chorcha packages (HSC, Admission, BCS/job) using their own coupon or link and earn up to 30% commission. Affiliates get a daily KPI dashboard, marketing content and live training sessions. The page claims 1K affiliates, 500K sales and ৳7.5K average earnings                                                   |
| Blog (/blog)                   | Articles filtered by Academic, Admission and Career                                                                                                                                                                                                                                                                                 |
| Mobile apps                    | Android (com.chorcha.ai) and iOS apps with the same features                                                                                                                                                                                                                                                                        |
| Sister product                 | OurSchool (ourschool.io), a school management system from the same company, Chorcha Tech Ltd (Rajshahi)                                                                                                                                                                                                                             |
