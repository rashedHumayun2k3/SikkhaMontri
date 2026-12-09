# Admin Side Change Log — 9 Dec 2026

The admin side is now defined by two new docs, and six existing documents were changed to match them.

## New documents
- `docs/admin-roles-ux.md` — 13 staff roles, permission matrix, scopes, maker-checker approvals, content lifecycle, sidebar and dashboards per role, 44 screens (A01–A44), 7 workflows, Teacher portal and YouTube rules, UI conventions.
- `docs/admin-backend-api.md` — staff auth with mandatory 2FA, authorization flow and .NET implementation, permission codes, new tables, all `/v1/admin` endpoints with permission and screen, background jobs, test checklist.

## Changes to existing documents
- **requirement-analysis.md** — roles table: 4 student roles + 13 staff roles (was 8). Added ADM-22 to ADM-33.
- **database-design.md** — new section "Staff, permissions and content workflow"; `users.role` keeps only student and affiliate; `video_assets` extended for YouTube; about 130 tables.
- **backend-api.pdf** — admin table replaced by a pointer to `admin-backend-api.md`; its endpoints moved there.
- **system-architecture.md** — new "Admin side" section (admin hostname, staff token audience, permission policies, approvals, audit, jobs, YouTube adapter, File Service purposes `lesson_notes` and `export`).
- **CLAUDE.md** — docs map lists the admin docs; new rules 10–13.
- **BUILD_PLAN.md** — T1.8–T1.11, updated T2.4/T2.5, new T2.9, T5.5, T5.6, T9.5, T9.6.

## Decisions
- Staff and students are separate accounts and token audiences.
- Code checks permission codes, never role names.
- Class videos go to the managed video provider; YouTube for free lessons; YouTube on premium lessons blocked by default.
- Questions are versioned; imports only create drafts.

## Open questions
- Trusted teachers self-publish from day one, or after N approved lessons?
- Teacher pay: fixed fee, per-view share, or both?
- Is a second Super Admin available at launch? If not, settings changes use the 24-hour delay.
