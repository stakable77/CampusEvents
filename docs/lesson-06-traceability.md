# CEMS Lesson 6 — Working Traceability Evidence

- Check date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, `net10.0`, SQL Server LocalDB (`CampusEventsDb` for manual checks; an isolated per-test database for automated tests)
- Last repository commit: [pending]
- Automated results: `dotnet test`: total 57, succeeded 57, failed 0, skipped 0 (37 inherited from Lessons 2 to 5 minus one superseded case, plus the new lifecycle cases)
- Manual observations (browser, 2026-12-11, signed in as the seeded Organizer): Publish a future Draft, Cancel a Published Event, Cancelled Event direct Details, Delete Draft confirmation (Keep Event and Permanently Delete Draft) and Edit of a Published Event all worked as expected
- Observed deviation: a GET to `/Events/DeleteConfirmed/{id}` returned HTTP 404; the lesson text expects 405. In both cases the POST-only action is not served and the Draft is not deleted, so the test accepts either status.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-005, FR-EVT-007, BR-EVT-002 | `EventsController.Publish`, Manage POST form, injected clock | HTTP tests: Publish success, Published or Cancelled refused, exact-start and past-start refused, rows unchanged; manual Publish | VERIFIED FOR LESSON SLICE | Current-state eligibility and persisted transition |
| FR-EVT-008, BR-EVT-005, FR-SRH-001–002, FR-SRH-009 | Inherited Index search, category and page-size query | HTTP test: Event absent before Publish, present after Publish, absent after Cancel with search, Category and page size 25; manual `/Events` check | VERIFIED FOR LESSON SLICE | 10/25/50 page sizes and ordering retained |
| FR-EVT-009, BR-EVT-006 | `EventsController.Cancel`, Manage POST form | HTTP tests: Cancel success, Draft or Cancelled refused, exact-start and past-start refused; manual Cancel | VERIFIED FOR LESSON SLICE | Rows compared before and after each refusal |
| FR-EVT-010, FR-SRH-008, BR-EVT-007 | Persisted Cancelled state; Details accepts Published and Cancelled | HTTP test: Cancelled Details returns 200 with the cancellation notice and is absent from the catalog; manual direct link | VERIFIED FOR LESSON SLICE | Draft and missing Details still return 404 |
| FR-EVT-011, BR-EVT-008 | Delete confirmation GET; guarded `DeleteConfirmed` POST | HTTP tests: GET does not write, POST deletes an owned Draft, Published, Cancelled and foreign IDs refused; manual Keep Event and delete | PARTIAL | Needs a current-Registration count check (Registrations not built yet) |
| FR-EVT-004, FR-EVT-006, BR-EVT-009–010 | Draft and Published Edit; Category validation; Cancelled rejection | HTTP tests: valid Published update keeps owner, status and creation time; invalid Category leaves the row unchanged; Cancelled Edit refused; manual Published Edit | PARTIAL | Needs an authoritative Registration count and capacity floor |
| FR-EVT-005, FR-ACC-006, BR-AUT-001–002, BR-AUT-004 | Owned Manage and per-action role and ownership checks | HTTP tests: anonymous and Participant denied, foreign owner gets 404 on Publish and Cancel with the row unchanged | PARTIAL | Organizer endpoints secured; Participant and Administrator endpoints are still to come |
| NFR-SEC-001, NFR-SEC-003 | Role and owner guards; POST antiforgery | HTTP tests: Publish, Cancel, DeleteConfirmed and Edit without a token or without the role make no change | VERIFIED FOR LESSON SLICE | Checks are enforced on the server, not by hidden buttons |
| NFR-USA-003–004, NFR-ACC-001–003 | Confirmation View, status and error messages, semantic controls and CSS | Messages and confirmation page seen in the browser; keyboard-only, focus and narrow-viewport checks not recorded | IMPLEMENTED—UNVERIFIED | Record focus order and responsive observations |
| NFR-REL-001–002, AC-003, AC-005, AC-009–010 | Guarded mutations, persisted Event entity, cumulative suite | 57 of 57 tests passed | PARTIAL | One workflow only; Registration and capacity coverage still to come |
