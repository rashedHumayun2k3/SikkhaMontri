# Exam Prep Platform — UX Technical Document

Dec 8, 2026 · @Humayun Rashed

> **Owner decisions (10 Dec 2026, replacing the 9 Dec "Bangla only" rule).** The student app is **Bangla and English, Bangla by
> default**. Bangla text keeps loanwords in Bangla script (কোড, গুগল, এআই, এমবি) and Bangla digits; English text uses 0–9.
> Catalogue names come from `nameBn` or `nameEn` by language. The language switch is on the sign-in screens (বাংলা | English),
> and on the profile page under App settings (language and theme).
> **Phone first:** about 90% of students use phones, so every screen is designed and checked at 360–412 px first, then at ≥900 px.
> Device storage uses Expo SecureStore (phones) and localStorage (web) behind `src/lib/storage.ts` instead of MMKV.

## Overview

This document turns the 25 HTML mockups into build rules for the React Native app: routes, theme, components, screen states and the tricky interactions. The HTML files are the visual source of truth; this document is the behavioural one.

| Layer         | Choice                                                                   | Why                                                                         |
|---------------|--------------------------------------------------------------------------|-----------------------------------------------------------------------------|
| Framework     | React Native with Expo (managed workflow, EAS builds), TypeScript        | One codebase for Android, iOS and web; over-the-air updates for small fixes |
| Navigation    | Expo Router (file-based, built on React Navigation)                      | Screen files map 1:1 to the mockups; deep links work by default             |
| Server data   | TanStack Query                                                           | Caching, retries, background refresh and offline reads                      |
| App state     | Zustand                                                                  | Small stores for auth, exam session and settings                            |
| Local storage | MMKV (settings, tokens via SecureStore), SQLite for downloaded questions | Fast and works offline                                                      |
| Styling       | A theme object plus StyleSheet; tokens from the mockups                  | Light and dark from one set of tokens                                       |
| Lists         | FlashList                                                                | Smooth long lists (questions, leaderboard, comments)                        |

## Navigation map

<img src="media/image1.png" style="width:6in;height:3.8125in" alt="navigation map · auth, 5 tabs, 3 full-screen flows" />

navigation map · auth, 5 tabs, 3 full-screen flows

> **Layout update (owner decision, 10 Dec 2026).** The phone layout follows the owner's reference screenshots (`mobile-Ui/`; layout
> only, our own colours and artwork). The five tabs are **Home · Question bank · Exam · History · Progress**. Lessons and AI are
> pages opened from Home's shortcut row (Lessons, Question bank, Exam, AI) and from the side rail. Home's top bar is streak ·
> logo · avatar; the avatar opens the **Profile page** (`/profile`): photo, name, batch, "complete your profile", then one menu
> (personal info, photo, history, upgrade, subscription, notifications, reported questions, support, about, terms, privacy,
> app settings with language and theme, delete account, sign out). Exam and History use underline tabs as their top bar;
> Exam opens on a "By subject" grid; the question bank keeps the search box on top, shows the subject grid and then the
> institution grid on one page, with a pill at the bottom that jumps between them; Progress shows header and stats, see
> friends, daily points, the subject-wise report (every subject, 0% until practised), then the streak calendar.

Signed-out users see only the auth stack (guests can still browse the question bank and lessons). Each tab keeps its own back history, so switching tabs never loses place; the three full-screen flows hide the tab bar and return to where they were opened.

## Screen inventory

Each mockup file becomes one Expo Router screen; routes in brackets take a parameter. API paths refer to the Backend API document. The question bank screens (5–8) live in a stack inside the Questions tab, so the tab bar stays visible and the tab keeps its own history.

| \#  | Screen         | Route                             | Mockup                 | Sign-in  | Main API calls                                                             |
|-----|----------------|-----------------------------------|------------------------|----------|----------------------------------------------------------------------------|
| 1   | Login          | /(auth)/login                     | 01-login.html          | No       | POST /auth/otp/send, POST /auth/google                                     |
| 2   | OTP            | /(auth)/otp                       | 02-otp.html            | No       | POST /auth/otp/verify                                                      |
| 3   | Onboarding     | /(auth)/onboarding                | 03-onboarding.html     | Yes      | GET /catalog/levels, PUT /me/academic                                      |
| 4   | Home           | /(tabs)/home                      | 04-home.html           | Yes      | GET /home (one aggregated call)                                            |
| 5   | Question bank  | /(tabs)/questions                 | 05-question-bank.html  | Guest OK | GET /catalog/subjects, GET /institutions                                   |
| 6   | Subject        | /questions/subject/\[code\]       | 06-subject.html        | Guest OK | GET /catalog/subjects/{id}/tree                                            |
| 7   | Past papers    | /questions/papers (+ /\[id\])     | 07-past-papers.html    | Guest OK | GET /papers                                                                |
| 8   | Question read  | /questions/read, /questions/search | 08-question-read.html  | Guest OK | GET /questions, POST /questions/{id}/explanation                           |
| 9   | Mock builder   | /(tabs)/exam                      | 09-mock-builder.html   | Yes      | GET /exam-presets, POST /exams/mock                                        |
| 10  | Quick practice | /(tabs)/exam?mode=practice        | 10-quick-practice.html | Yes      | GET /practice/progress, POST /exams/practice                               |
| 11  | Exam           | /exam/\[attemptId\] (full screen) | 11-exam.html           | Yes      | GET /attempts/{id}, PUT /attempts/{id}/answers, POST /attempts/{id}/submit |
| 12  | Result         | /result/\[attemptId\]             | 12-exam-result.html    | Yes      | GET /attempts/{id}/result                                                  |
| 13  | Lessons        | /lessons                          | 13-lessons.html        | Guest OK | GET /lessons                                                               |
| 14  | Routine        | /lessons/routine                  | 14-routine.html        | Yes      | GET /routine?week=                                                         |
| 15  | Video player   | /class/\[id\] (full screen)       | 15-video-player.html   | Yes      | GET /classes/{id}/play, PUT /classes/{id}/progress                         |
| 16  | AI chat        | /ai                               | 16-ai-chat.html        | Yes      | POST /ai/conversations/{id}/messages (streamed)                            |
| 17  | AI Canvas      | /ai/canvas                        | 17-ai-canvas.html      | Yes      | POST /ai/canvas, GET /ai/canvas/gallery                                    |
| 18  | Leaderboard    | /leaderboard                      | 18-leaderboard.html    | Yes      | GET /leagues/current                                                       |
| 19  | Progress       | /(tabs)/progress                  | 19-progress.html       | Yes      | GET /me/progress                                                           |
| 20  | History        | /(tabs)/history                   | 20-history.html        | Yes      | GET /me/bookmarks, GET /me/mistakes, GET /me/attempts                      |
| 21  | Friends        | /friends                          | 21-friends.html        | Yes      | GET /friends, GET /feed                                                    |
| 22  | Premium        | /premium (modal)                  | 22-premium.html        | Yes      | GET /plans, POST /orders                                                   |
| 23  | Notifications  | /notifications                    | 23-notifications.html  | Yes      | GET /notifications                                                         |
| 24  | Settings       | /settings                         | 24-settings.html       | Yes      | GET /me, PUT /me, PUT /me/settings                                         |
| 25  | Support        | /support                          | 25-support.html        | Yes      | POST /support/tickets                                                      |

## Design tokens

The theme below is copied from the CSS variables in the mockups; screens read colours only through theme.colors, never hex values, so dark mode needs no extra work.

// src/theme/tokens.ts  
export const palette = {  
light: {  
primary: '#4F46E5', primary600: '#4338CA', primary50: '#EEF0FF', onPrimary: '#FFFFFF',  
accent: '#F59E0B', accent50: '#FFF6E5',  
success: '#10B981', success50: '#E7F8F1',  
danger: '#EF4444', danger50: '#FDECEC',  
info: '#0EA5E9', info50: '#E6F5FD',  
purple: '#8B5CF6', pink: '#EC4899', teal: '#14B8A6',  
bg: '#F5F6FA', surface: '#FFFFFF', surface2: '#F0F2F7', border: '#E3E6EE',  
text: '#0F172A', text2: '#475569', text3: '#94A3B8',  
},  
dark: {  
primary: '#6D6AF6', primary600: '#5B57F0', primary50: 'rgba(109,106,246,0.16)', onPrimary: '#FFFFFF',  
accent: '#F59E0B', accent50: 'rgba(245,158,11,0.14)',  
success: '#10B981', success50: 'rgba(16,185,129,0.14)',  
danger: '#EF4444', danger50: 'rgba(239,68,68,0.14)',  
info: '#0EA5E9', info50: 'rgba(14,165,233,0.14)',  
purple: '#8B5CF6', pink: '#EC4899', teal: '#14B8A6',  
bg: '#0B1020', surface: '#121A2E', surface2: '#1A2440', border: '#26324D',  
text: '#E8ECF5', text2: '#A9B3C7', text3: '#6C7791',  
},  
};  
  
export const space = { xs: 4, sm: 8, md: 12, lg: 16, xl: 24, xxl: 32 };  
export const radius = { sm: 8, md: 12, lg: 16, xl: 24, full: 999 };  
export const font = {  
family: { regular: 'HindSiliguri_400Regular', medium: 'HindSiliguri_500Medium',  
semibold: 'HindSiliguri_600SemiBold', bold: 'HindSiliguri_700Bold' },  
size: { xs: 12, sm: 13.5, md: 15, lg: 17, xl: 22, xxl: 30 },  
lineHeight: 1.5,  
};  
export const layout = { topBar: 56, tabBar: 68, touchMin: 44, wideBreakpoint: 900 };

| Token use        | Rule                                                                                                                                    |
|------------------|-----------------------------------------------------------------------------------------------------------------------------------------|
| Primary          | Main actions, active tab, selected option, progress bars                                                                                |
| Accent (amber)   | Points, streak flame, warnings, skipped answers                                                                                         |
| Success / Danger | Correct / wrong answers, live badge, destructive actions                                                                                |
| Subject tiles    | Each subject has a fixed colour pair (indigo for Physics, green for Chemistry, sky for Maths …) stored with the subject in the database |

## Component library

About 25 shared components cover every screen; each maps to a CSS class in the mockups, so the HTML shows exactly how it should look.

| Component        | Mockup class          | Key props                                                                         | Notes                                                                 |
|------------------|-----------------------|-----------------------------------------------------------------------------------|-----------------------------------------------------------------------|
| AppShell         | .app, .rail, .tabbar  | —                                                                                 | Bottom tabs under 900 px, side rail above                             |
| TopBar           | .topbar               | title, back, right                                                                | Root tabs show streak, points, bell; pushed screens show back + title |
| TabBar           | .tabbar               | —                                                                                 | 5 tabs, AI as raised centre button                                    |
| Button           | .btn                  | variant (primary \| secondary \| outline \| ghost \| danger), size, loading, icon | Shows a spinner and blocks double taps while loading                  |
| IconButton       | .icon-btn             | icon, badge                                                                       | 40 px circle, 44 px touch area                                        |
| Card             | .card                 | variant (default \| tight \| hero)                                                | Hero uses the primary-to-purple gradient                              |
| Chip / ChipRow   | .chip, .scroll-x      | selected, count                                                                   | Horizontal scroll with snapping                                       |
| Segmented        | .seg                  | options, value                                                                    | 2–4 options                                                           |
| Tabs             | .tabs                 | items, value                                                                      | Underline tabs inside a screen                                        |
| Badge            | .badge                | tone (primary \| success \| danger \| warn \| info \| neutral \| live)            |                                                                       |
| ProgressBar      | .progress             | value, tone, thin                                                                 | Animated width                                                        |
| ProgressRing     | hero ring             | value, label                                                                      | Daily goal                                                            |
| Avatar           | .avatar               | name, colour, image, size, online                                                 | Initials when no image                                                |
| SubjectTile      | .tile-icon            | subject                                                                           | Colour and glyph from subject data                                    |
| ListItem         | .list-item            | left, title, subtitle, right, onPress                                             |                                                                       |
| SearchBar        | .search               | value, onPhoto                                                                    | Photo button opens camera                                             |
| OptionButton     | .opt                  | label (ক/খ/গ/ঘ), body, state (idle \| selected \| correct \| wrong)               | Body renders maths                                                    |
| MathText         | .math                 | source (Markdown + LaTeX)                                                         | See Key interaction specs                                             |
| QuestionCard     | read-mode card        | question, mode (read \| exam \| review)                                           | Includes source tag, flag, bookmark, explanation                      |
| ExplanationPanel | green explanation box | questionId, remaining                                                             | Asks before using a daily explanation                                 |
| QuestionPalette  | palette grid          | answers, current, onJump                                                          | Bottom sheet on phones                                                |
| Timer            | .timer                | deadline                                                                          | Red under 5 minutes                                                   |
| VideoThumb       | .thumb                | image, duration, progress, live                                                   |                                                                       |
| BottomSheet      | .sheet                | open, children                                                                    | Submit confirm, filters, report reason                                |
| EmptyState       | .empty                | icon, title, text, action                                                         |                                                                       |
| Skeleton         | —                     | shape                                                                             | Loading placeholders                                                  |

## Screen states

The mockups show the happy path; every data screen must also handle the seven states below, using shared components so they look the same everywhere.

| State         | When                                                         | What the student sees                                                                                                          |
|---------------|--------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------|
| Loading       | First load with no cache                                     | Skeleton blocks in the final layout; no full-screen spinner. Cached data shows at once and refreshes quietly                   |
| Empty         | Nothing to show yet (no bookmarks, no exams)                 | EmptyState with an icon, one line of text and the next action (e.g. "Start a quick practice")                                  |
| Error         | Request failed                                               | Inline card: "Couldn't load. Try again" with a retry button; never a blank screen                                              |
| Offline       | No connection                                                | Top banner "You're offline"; cached questions and history still work; actions that need the network are disabled with a reason |
| Locked        | Premium content for a free user                              | Lock badge on the item; tapping opens the Premium sheet, not an error                                                          |
| Limit reached | Free daily limit used (explanations, mock exams, AI credits) | Bottom sheet: what the limit is, when it resets (midnight), and an upgrade button                                              |
| Not unlocked  | Leaderboard or report before enough exams                    | Blurred preview plus "Take 1 more exam to unlock" and a button to the exam builder                                             |

Toasts (short messages at the bottom) confirm small actions: bookmark saved, report sent, settings saved.

## Key interaction specs

These six behaviours carry the most risk; each is specified so the app and the API agree on it.

### Exam engine

1.  Starting an exam calls POST /exams/{examId}/attempts; the server returns the attempt id, questions and a deadline timestamp.

2.  The timer counts down to deadline using the server time offset, so changing the phone clock does nothing.

3.  Each answer is saved locally first (MMKV), then sent in batches every 5 seconds or on question change with PUT /attempts/{id}/answers.

4.  If the app is killed or goes offline, reopening the exam restores answers from local storage and resyncs; the deadline does not move.

5.  At 5 minutes left the timer turns red; at 1 minute a toast warns.

6.  Submit opens a confirmation sheet with answered, skipped and left counts. At the deadline the app submits automatically; if offline, the server closes the attempt at the deadline with the answers it has.

7.  Leaving the screen (back gesture, hardware back) asks for confirmation; the exam keeps running.

8.  Android: block screenshots during live exams (FLAG_SECURE).

As built (T4.4–T4.6, 10 Dec 2026):

- Quick practice is the second tab of the Exam screen (`/exam?mode=practice`), as in mockups 09 and 10, instead of a separate `/practice/[chapterId]` route. Home's buttons open `?mode=practice` and `?mode=mock`.
- Local copy: answers not yet confirmed by the server are kept per attempt under `sm.exam.<attemptId>` through `src/lib/storage.ts` (localStorage on the web, SecureStore on phones) until MMKV arrives with the development build. Only unsent answers are stored, so the value stays small.
- Quick practice sends each answer at once and shows the correct option from the save response (`feedback`); there is no timer and a checked answer is final.
- The exam screen uses `beforeRemove` to ask before leaving; the result screen refreshes Home (points, streak, recent exams) and the practice list.
- Not done yet: FLAG_SECURE (needs `expo-screen-capture` in a development build) and the admission presets row (needs `GET /exam-presets`, Premium).

### Video player

- react-native-video (or expo-video) with HLS; the play URL is signed and expires after 2 hours, so it is fetched when the screen opens.

- Progress saved every 15 seconds and on pause or exit; opening again resumes at that point.

- Speeds 0.75–2x; quality Auto, 360p, 720p; rotate for fullscreen.

- A faint watermark with the student's masked phone number moves every 30 seconds.

- Clip: tap once for start, again for end (15–60 seconds), then name it.

### AI chat

- Replies stream token by token (Server-Sent Events); a stop button cancels.

- The credit cost shows under each reply; if credits run out mid-chat, the composer is replaced by the limit sheet.

- Photos are compressed to under 1 MB before upload.

- Action cards inside replies (a ready exam, matching questions) are native components, not text.

### Maths and rich text

- Question and explanation text is Markdown with LaTeX between \$...\$ or \$\$...\$\$.

- Render with a KaTeX-based component (e.g. react-native-math-view, or a small WebView for long explanations); cache rendered output per question id.

- Bangla and maths in the same line must keep the Hind Siliguri font for text and KaTeX fonts for maths.

### Deep links and push

| Link                      | Opens                         |
|---------------------------|-------------------------------|
| app://exam/{attemptId}    | Exam (resumes if running)     |
| app://class/{id}          | Video player                  |
| app://result/{attemptId}  | Result                        |
| app://leaderboard         | Leaderboard                   |
| app://premium?coupon=CODE | Premium with coupon filled in |

Push notifications carry one of these links; tapping opens the right screen even from a cold start.

### Payments

- bKash checkout opens in an in-app browser; the app polls GET /orders/{id} until the status is paid or failed (the server learns the result from the bKash callback, never from the app).

- On success, show a confirmation screen and refresh entitlements.

## Localisation, accessibility and responsive rules

**Localisation**

- All UI text lives in src/i18n/bn.json and src/i18n/en.json (i18next, same keys, Bangla by default); no text is written inside components. `locales.test.ts` fails if a key or a {{placeholder}} is missing in either file, or if English text contains Bangla script.

- The language is kept in the settings store (`sm.settings` on the device) and in `/me/settings`. A device where the student never picked a language takes the account's language after sign-in; a language picked on the device is saved to the account. Changing language refetches every query, because the API builds some text (exam titles, history headings, problem titles) in the `Accept-Language` it receives.

- Catalogue names go through `useI18n().name(x)` (nameEn in English, nameBn otherwise), loose pairs through `pick(bn, en)`, and subject tiles through `glyph(subject)` (English initial in place of a Bangla letter). Option and creative-part letters are ক খ গ ঘ in Bangla and A B C D in English.

- English plurals: use i18next `_one` / `_other` keys with `count` where a count can be 1 (streak days, "N more exams"), otherwise a count-neutral wording ("Marks: 1", "Freezes left: 1").

- Numbers, dates and durations go through one formatter that converts to Bangla digits when the language is Bangla (১২৩ not 123), and prints dates like ৮ ডিসেম্বর ২০২৬ (8 December 2026 in English).

- Question content and source-paper titles are not translated; they are shown as stored.

- Bundle Hind Siliguri (400, 500, 600, 700) with the app so Bangla never falls back to a system font.

**Accessibility**

- Every icon-only button has an accessibilityLabel in the current language.

- Text uses scalable font sizes; layouts are tested at 130% system font size.

- Correct and wrong answers use colour plus an icon and a word ("সঠিক", "ভুল").

- Touch targets are at least 44 × 44 px; the exam option rows are full-width.

- Colour contrast is at least 4.5:1 for body text in both themes.

**Responsive**

| Width                                           | Layout                                                                                                                             |
|-------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------|
| Under 600 px (phones)                           | Single column, bottom tab bar, palette in a bottom sheet                                                                           |
| 600–899 px (small tablets, phones in landscape) | Grids grow to 3 columns; still bottom tabs                                                                                         |
| 900 px and up (tablets, web)                    | Side rail instead of tabs; main content plus a right column on Home, Exam, Result, Video, AI chat; content width capped at 1080 px |

## Project structure, libraries and analytics

**Folder structure**

app/ \# Expo Router screens (one file per mockup)  
(auth)/login.tsx, otp.tsx, onboarding.tsx  
(tabs)/home.tsx, questions.tsx, ai.tsx, exam.tsx, lessons.tsx  
subject/\[id\].tsx exam/\[attemptId\].tsx result/\[attemptId\].tsx class/\[id\].tsx …  
src/  
api/ \# typed API client + TanStack Query hooks per module  
components/ \# shared components from the Component library  
features/exam/ \# exam engine: store, sync queue, timer  
features/player/ \# video player wrapper  
theme/ \# tokens.ts, ThemeProvider, useTheme  
i18n/ \# bn.json, formatters (Bangla digits, dates)  
store/ \# Zustand: auth, settings, examSession  
lib/ \# storage (MMKV, SecureStore), analytics, push, deep links

**Libraries**

| Need                | Library                                                                           |
|---------------------|-----------------------------------------------------------------------------------|
| Routing             | expo-router                                                                       |
| Server state        | @tanstack/react-query (persisted to MMKV for offline reads)                       |
| App state           | zustand                                                                           |
| Storage             | react-native-mmkv, expo-secure-store (tokens), expo-sqlite (downloaded questions) |
| Lists               | @shopify/flash-list                                                               |
| Bottom sheets       | @gorhom/bottom-sheet                                                              |
| Animations          | react-native-reanimated                                                           |
| Video               | expo-video or react-native-video                                                  |
| Maths               | react-native-math-view or a KaTeX WebView                                         |
| Forms               | react-hook-form + zod                                                             |
| i18n                | i18next + react-i18next                                                           |
| Auth                | @react-native-google-signin/google-signin                                         |
| Push                | expo-notifications + Firebase Cloud Messaging                                     |
| Images              | expo-image (caching)                                                              |
| Crash and analytics | Sentry; Firebase Analytics or PostHog                                             |

**Caching rules**

| Data                           | Stale after                                  | Offline                    |
|--------------------------------|----------------------------------------------|----------------------------|
| Catalogue (subjects, chapters) | 24 hours                                     | Yes                        |
| Questions already viewed       | 7 days                                       | Yes                        |
| Home, progress, leaderboard    | 1 minute                                     | Last copy shown            |
| Exam attempt in progress       | Never stale; local copy wins until submitted | Yes                        |
| Plans and prices               | 1 hour                                       | No (must be online to pay) |

**Analytics events** (minimum set, used for the admin dashboard and funnel)

sign_up_completed, onboarding_completed, question_viewed, explanation_opened, limit_reached (type), exam_started (kind), exam_submitted (score, time), practice_completed, class_played, class_completed, ai_message_sent, premium_viewed (source), checkout_started, payment_succeeded, streak_extended, league_promoted.
