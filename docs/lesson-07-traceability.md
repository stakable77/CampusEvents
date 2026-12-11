# Lesson 7 - Traceability and Test Evidence

- Date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, SQL Server LocalDB. Manual checks used `CampusEventsDb`; automated tests use a separate temporary database per test.
- Commit: [bf33ce8]
- Automated tests: 68 run, 68 passed (57 from earlier lessons, 3 new service tests, 8 new HTTP tests).
- Manual checks: I registered for a future Published Event, saw the registered count go up, saw it in My Registrations, and cancelled it. The place became available again. Everything worked.
- Not done: the two-session SQL lock experiment, and the manual checks for duplicate, full Event, forged ID, exact start time and Cancelled Event cancellation. The duplicate and forged ID cases are covered by automated tests.
- Not added: the optional exercise `CancelledEvent_IsUnavailable`.

| Requirement | What implements it | How it was checked | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-003, FR-REG-001 to 005, BR-REG-001 to 004 | `Registration`, `RegistrationService`, Register POST, unique (UserId, EventId) index, locked transaction | Service tests (Draft refused, same user twice gives one row, two users for the last seat gives one success). HTTP tests (valid POST saves, no login or no token refused). Manual Register. | VERIFIED FOR LESSON SLICE | Cancelled Events and exact start time not tested separately |
| UC-004, FR-REG-006 to 008, BR-REG-005 to 006 | My Registrations page, Cancel for own Registration | HTTP test: another user's ID gives 404 and the row stays; own cancel removes only that row. Manual Mine and Cancel. | PARTIAL | Exact start time and Cancelled Event cancellation not checked |
| FR-SRH-004, FR-SRH-008 | Details page with registration count and remaining places | Controller test and HTTP checks of count and remaining places. Catalog and paging tests still pass. | VERIFIED FOR LESSON SLICE | Catalog and 10/25/50 paging unchanged |
| FR-EVT-011, BR-EVT-008 | Delete Draft refuses when Registrations exist | HTTP test: Draft with a Registration is refused and both rows remain | VERIFIED FOR LESSON SLICE | Owner and Draft checks still apply |
| FR-EVT-004, FR-EVT-006, BR-EVT-009 | Edit cannot lower Capacity below the registered count | HTTP tests: lower Capacity is rejected and other fields stay the same; Register and Edit in both orders; two requests at the same time | VERIFIED FOR LESSON SLICE | Earlier Edit tests still pass |
| NFR-REL-001 to 003, AC-005, AC-009 | SQL Server constraints, locked decisions, controlled refusals | Last-seat and Register-versus-Edit tests checked against saved rows | PARTIAL | Manual SQL lock experiment not run |
| AC-004 | Register, My Registrations, Cancel | Manual happy path plus automated HTTP tests | PARTIAL | Manual duplicate, full Event and ineligible Event not recorded |
| AC-010 | Full test suite | 68 of 68 passed | PARTIAL | Optional exercise test not added |
| FR-ACC-006 | Participant and Organizer access still enforced | Earlier tests plus new role, owner and login cases | PARTIAL | Administrator part comes in Lesson 8 |
