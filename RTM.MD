# Requirements Traceability Matrix (RTM) - CEMS

Project: Campus Events Management System (COMP2052, Project 1)
Repository: https://github.com/stakable77/CampusEvents
Deployed application: https://cems-esteban-123-h2f8azh0cde9ftc0.spaincentral-01.azurewebsites.net/Events

This file summarizes the final status of each requirement group. The detailed evidence
for each lesson (what was tested, what was checked by hand, what was not done) is in `docs/`:
`traceability.md` (Lessons 1-2), `lesson-03-traceability.md` to `lesson-09-traceability.md`.

Status words: VERIFIED = checked by an automated test and by hand where it applies.
PARTIAL = implemented, but some check is missing (listed in the notes).
NOT DONE = not implemented or not decided.

Automated tests at the end of Lesson 9: 95 run, 95 passed (real SQL Server LocalDB, one temporary database per test).
The same tests run in GitHub Actions (`CEMS CI`).

## Use cases

| Use case | Implementation | Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 Browse and view Events | `EventsController.Index`, `Details`, views | Lessons 2-3 tests and browser checks; Details shows counts and remaining places (Lesson 7) | VERIFIED | Keyboard and narrow-screen checks are only partly recorded |
| UC-002 Register / sign in | `AccountController`, ASP.NET Core Identity | Lesson 4 tests (26) and 12 manual checks | VERIFIED | Rate limited in Lesson 9 |
| UC-003 Register for an Event | `RegistrationService`, `RegistrationsController` | Lesson 7 service and HTTP tests, including last seat and duplicates | PARTIAL | Manual duplicate, full-Event and ineligible-Event checks not written down |
| UC-004 View and cancel own Registration | `RegistrationsController.Mine`, `Cancel` | Lesson 7 tests; Lesson 9 cancel uses the shared Event lock | PARTIAL | Cancel at the exact start time covered by logic, not by a separate manual check |
| UC-005 Organizer creates, edits, publishes Events | `EventsController` (Create, Edit, Publish) | Lessons 5-6 tests and manual checks | VERIFIED | Publish uses the shared Event lock (Lesson 9) |
| UC-006 Organizer views registrations | `EventsController.Registrations` | Lesson 8 HTTP tests (owner, other Organizer 404, Participant denied, Organizer+Administrator) | VERIFIED | |
| UC-007 Administrator manages Organizer access and Categories | `AdminUsersController`, `AdminCategoriesController` | Lesson 8 tests and manual checks | VERIFIED | Role change needs a new sign-in; security events are logged (Lesson 9) |
| UC-008 Administrator oversees and cancels Events | `AdminController` | Lesson 8 tests: paging 10/25/50, cancel rules | VERIFIED | |

## Functional requirements

| Requirements | Implementation | Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| FR-SRH-001 to 009 (catalog, search, filter, paging, Details) | `EventsController.Index`, `Details` | Lesson 3 tests and browser checks | VERIFIED | Performance not measured (NFR-PER-002 PARTIAL) |
| FR-ACC-001 to 007 (accounts, login, logout, return URL) | `AccountController`, Identity | Lesson 4 tests | VERIFIED | |
| FR-EVT-001 to 011 (Event lifecycle) | `EventsController` | Lessons 5-7 tests | VERIFIED | Concurrent schedules: see open items |
| FR-REG-001 to 010 (Registration and roster) | `Registration`, `RegistrationService`, controllers | Lessons 7-8 tests | PARTIAL | See UC-003 and UC-004 |
| FR-ADM-001 to 007 (Administrator) | Admin controllers | Lesson 8 tests | VERIFIED | |

## Business rules

| Requirements | Implementation | Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| BR-EVT-001 to 010 | `EventInputModel`, controllers, database constraints | Lessons 2-7 tests, SQL checks | VERIFIED | |
| BR-REG-001 to 006 | `RegistrationService`, unique index (UserId, EventId) | Lesson 7 tests | VERIFIED | |
| BR-AUT-001 to 004 | `[Authorize]` roles, owner checks | Lessons 4-8 tests per role | VERIFIED | |
| BR-CAT-001 to 002 | Unique case-insensitive Category name, foreign key | Lesson 8 tests and SQL check | VERIFIED | |

## Non-functional requirements and acceptance criteria

| Requirements | Implementation | Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| NFR-SEC-001 to 005 | Identity, antiforgery, user secrets, generic errors, rate limiting (Lesson 9) | Lessons 4-9 tests | VERIFIED | Account lockout is not enabled (`lockoutOnFailure: false`); rate limiting is the control used |
| NFR-REL-001 to 003 | Transactions, `EventWriteLock` row lock, database constraints | Lesson 7 concurrency tests; 95 of 95 tests | PARTIAL | Interleaving tests with synchronization gates for every writer pair are not written |
| NFR-ACC-001 to 003, NFR-COM-002, NFR-USA | Razor views, `site.css` | Checked by hand in Lessons 1-2 | PARTIAL | Keyboard and narrow-screen checks not recorded for Lessons 3-9 |
| NFR-PER-002 | Count/Skip/Take in SQL | Query design reviewed | PARTIAL | No measurements |
| AC-001 to AC-010 | See use cases above | 95 of 95 tests | PARTIAL | AC-005, AC-009 and AC-010 depend on the open items below |
| AC-008, AC-012 (deployment) | GitHub Actions CI and CD, Azure App Service and Azure SQL | CI green on the pull request; CD green on `main`; live site checked by hand (catalog, Administrator and Organizer sign-in) | PARTIAL | Persistence after a restart and the remaining live checks are not recorded; see `docs/lesson-09-traceability.md` |

## Lesson 9 additions

| Item | Evidence | Status |
| --- | --- | --- |
| Generic Error page (HTTP 500, reference id, no details) | `Lesson09HardeningTests` | VERIFIED |
| Rate limiting on account POSTs (429 plus Retry-After) | `Lesson09HardeningTests` | VERIFIED |
| HTTP logging with metadata only | `Lesson09HardeningTests` | VERIFIED |
| Security-event logging for Organizer role changes | Code review only | IMPLEMENTED, no test |
| Shared Event row lock for all Event writers | Full suite passes | IMPLEMENTED |
| CI workflow (`.github/workflows/cems-ci.yml`) | Run green on pull request #1 (95 tests, Release ZIP, SHA-256) | VERIFIED |
| CD workflow (`.github/workflows/cems-deploy-azure.yml`) | `CEMS Azure Deploy` run #1 on `main` was green (CI, deploy, smoke test of `/Events`) | VERIFIED |

## Open items (not done)

- Interleaving tests with explicit gates for every pair of Event writers (Edit, Publish, Cancel, Admin Cancel, participant Cancel, Register).
- Application time-zone policy (the course does not name a zone).
- Dependency audit decisions for the NU1902 / NU1903 advisories on Identity 10.0.13 (the lesson pins that version).
- Operations documents named in Lesson 9 (`Production-Readiness`, `Operations-SOP`, `Recovery-and-Incident-Response`).
- Keyboard and narrow-screen checks for Lessons 3-9; the Guided Exercises were not done.
