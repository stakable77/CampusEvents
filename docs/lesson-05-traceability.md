# Lesson 5 - Traceability and Test Evidence

- Date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, SQL Server LocalDB (`CampusEventsDb` for manual checks; a separate temporary database per automated test)
- Commit: [d1862ce]
- Automated tests: 37 run, 37 passed (26 from Lessons 2 to 4, 11 new Organizer HTTP and database tests)
- Manual checks (browser, 2026-12-11, as the seed Organizer and as an ordinary account): the Organizer Events link and list, Create with valid and invalid data, Edit of a Draft, and `/Events/Manage` as an ordinary account all behaved as expected.

| Requirement | What implements it | How it was checked | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-005, FR-EVT-001 to 003 | `EventsController.Create`, `EventInputModel`, `Create.cshtml` | HTTP test: valid Create sets the owner, Draft status and created time on the server and ignores forged fields; manual Create | PARTIAL | Covers Draft creation and ownership; the rest of UC-005 comes later |
| FR-EVT-005, BR-AUT-002 | `Manage` and `Manage.cshtml` | HTTP test: anonymous and Participant are denied, Organizer sees only their own Events; manual list and `/Events/Manage` as an ordinary account | VERIFIED FOR LESSON SLICE | Own Events only, Organizer role only |
| FR-EVT-004, BR-EVT-001, BR-EVT-003 to 004 | `EventInputModel`, Category lookup, Create and Edit POST | Invalid Create cases (missing or blank Title, wrong dates, zero Capacity, unknown Category); nothing is saved; manual invalid Create | PARTIAL | Validation for Draft Create and Edit |
| FR-EVT-006, BR-AUT-004 | Edit GET and POST with owner and Draft checks | Refused Edit cases (someone else's Draft, own Published, own Cancelled; GET and POST) leave the row unchanged; a valid Draft edit saves only the allowed fields; manual Edit | PARTIAL | Only Draft Edit at this point |
| NFR-SEC-003, NFR-REL-001 to 002 | Antiforgery, guarded assignments and save | Rejected and invalid requests leave saved rows unchanged (HTTP tests) | PARTIAL | Continues in later lessons |
| NFR-USA-002, NFR-ACC-001 to 003, NFR-COM-002 | Organizer views and stylesheet | The values typed stay in the form after a failed Create (manual); keyboard focus and narrow screen not written down one by one | PARTIAL | Still to record |
| FR-SRH-009, FR-ACC-001 to 007, AC-010 | Catalog, Identity and earlier tests | The 26 earlier tests still pass | PARTIAL | Catalog and account behavior kept |
