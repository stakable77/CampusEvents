# CEMS Lesson 5 — Working Traceability Evidence

- Check date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, `net10.0`, SQL Server LocalDB (`CampusEventsDb` for manual checks; an isolated per-test database for automated tests)
- Last repository commit: [d1862ce]
- Automated results: `dotnet test`: total 37, succeeded 37, failed 0, skipped 0 (26 inherited from Lessons 2 to 4, 11 new Organizer HTTP and persistence cases)
- Manual observations (browser, 2026-12-11, signed in as the seeded Organizer and as an ordinary account): Organizer Events link and Manage list, Create with valid and invalid input, Edit of a Draft, and `/Events/Manage` as an ordinary account all behaved as expected

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-005, FR-EVT-001–003 | `EventsController.Create`, `EventInputModel`, `Create.cshtml` | Valid-Create HTTP test (owner, Draft status and created timestamp assigned by the server, forged fields ignored); manual Create | PARTIAL | Draft creation and server-assigned ownership; other UC-005 behavior remains tracked |
| FR-EVT-005, BR-AUT-002 | `Manage`, `Manage.cshtml` | HTTP test: anonymous and Participant denied, Organizer sees only owned Events; manual list and `/Events/Manage` as an ordinary account | VERIFIED FOR LESSON SLICE | Owner-scoped query and role restriction |
| FR-EVT-004, BR-EVT-001, BR-EVT-003–004 | `EventInputModel`, Category lookup, Create/Edit POST | Invalid-Create theory cases (missing and whitespace Title, chronology, zero Capacity, unknown Category); no Event inserted; manual invalid Create | PARTIAL | Field, time, capacity and Category validation for Draft Create/Edit |
| FR-EVT-006, BR-AUT-004 | Edit GET/POST with ownership and Draft predicates | Disallowed-Edit theory cases (foreign Draft, owned Published, owned Cancelled; GET and POST) leave rows unchanged; owned-Draft edit persists approved fields only; manual Edit | PARTIAL | Owned-Draft Edit; wider lifecycle scope remains tracked |
| NFR-SEC-003, NFR-REL-001–002 | Antiforgery, guarded assignments and save | Rejected and invalid requests leave stored rows unchanged (HTTP tests) | PARTIAL | Cross-feature obligations continue |
| NFR-USA-002, NFR-ACC-001–003, NFR-COM-002 | Organizer Razor views and stylesheet | Attempted values retained after a failed Create (manual); keyboard focus and narrow-viewport layout not individually recorded | PARTIAL | Record keyboard and responsive observations |
| FR-SRH-009, FR-ACC-001–007, AC-010 | Inherited catalog, Identity and cumulative suite | 26 inherited tests still pass | PARTIAL | Retained catalog and account contracts |
