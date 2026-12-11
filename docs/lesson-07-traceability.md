# CEMS Lesson 7 — Working Traceability Evidence

- Check date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, `net10.0`, SQL Server LocalDB (`CampusEventsDb` for manual checks; an isolated per-test database with real migrations for automated tests), fixed UTC-04 test clock
- Last repository commit: Pending (recorded in the reference commit that follows)
- Automated results: `dotnet test`: total 68, succeeded 68, failed 0, skipped 0 (57 inherited plus 3 `RegistrationServiceTests` and 8 new HTTP cases, which include 2 `[Theory]` cases for ordered Register and Edit)
- Manual observations (browser, 2026-12-11, Development database, a normal account plus the seeded Organizer): Register on a future Published Event confirmed and raised the current count; My Registrations listed the Event; Cancel My Registration removed it and released the place; all worked as expected
- Not executed: the two-session SQL lock observation, and the manual duplicate, forged-ID, exact-start and Cancelled-Event cancellation scenarios (the first two have automated coverage)
- Not added: the independent exercise `CancelledEvent_IsUnavailable`

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-003, FR-REG-001–005, BR-REG-001–004 | `Registration`, `RegistrationService`, protected Register POST, unique `(UserId, EventId)` index, `UPDLOCK, HOLDLOCK` transaction | Service tests: Draft unavailable, same user twice gives one row, competing final seat gives one Success and one Full; HTTP tests: valid POST persists and confirms, anonymous and tokenless POST refused; manual Register | VERIFIED FOR LESSON SLICE | Cancelled and exact-start eligibility not tested separately |
| UC-004, FR-REG-006–008, BR-REG-005–006 | Mine, owner-scoped Cancel, derived counts | HTTP test: foreign Registration ID gives 404 and the row stays, own cancellation removes only its row; manual Mine and Cancel | PARTIAL | Exact-start and Cancelled Event cancellation not exercised |
| FR-SRH-004, FR-SRH-008 | `EventDetailsViewModel`, persisted counts, retained Cancelled visibility | Direct Details test with the view model, HTTP Details assertions of count and remaining capacity; retained catalog and paging tests pass | VERIFIED FOR LESSON SLICE | Public Catalog predicates and 10/25/50 paging unchanged |
| FR-EVT-011, BR-EVT-008 | Transactional `DeleteConfirmed` and Registration existence check | HTTP test: Draft with a Registration is refused and both rows remain; earlier Delete tests still pass | VERIFIED FOR LESSON SLICE | Ownership and Draft status guards retained |
| FR-EVT-004, FR-EVT-006, BR-EVT-009 | Edit transaction with a Registration count floor | HTTP tests: Capacity below the count rejected with other fields unchanged; Register then Edit and Edit then Register; two simultaneous posts | VERIFIED FOR LESSON SLICE | Previously inherited Edit tests still pass |
| NFR-REL-001–003, AC-005, AC-009 | SQL Server persistence, constraints, locked decisions, controlled rejections | Competing final-seat and Register versus Edit tests checked against committed rows | PARTIAL | Two-session SQL lock observation not run |
| AC-004 | Participant Register, Mine, Cancel | Manual happy path in the browser plus automated HTTP tests | PARTIAL | Manual duplicate, full-Event and ineligible-Event scenarios not recorded |
| AC-010 | Existing suite plus registration tests | 68 of 68 tests passed | PARTIAL | Independent discovery output and the exercise test not recorded |
| FR-ACC-006 | Participant and Organizer authorization retained | Prior tests plus new role, ownership and authentication cases | PARTIAL | Administrator scope still to come |
