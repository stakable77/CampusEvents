# CEMS Lesson 4 — Working Traceability Evidence

- Check date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, `net10.0`, SQL Server LocalDB (`CampusEventsDb` for Development; a per-test isolated LocalDB database for automated tests)
- Last repository commit: [63ecbd5]
- Automated results: `dotnet test`: total 26, succeeded 26, failed 0, skipped 0 (18 inherited from Lessons 2 and 3, 8 new authentication HTTP tests)
- Manual observations: browser, 2026-12-11, no credentials recorded
- Migration upgrade: `AddIdentityAuthentication` applied to `CampusEventsDb`. Before and after, `seed-organizer-001` ("Campus Events Office") still exists, Events 1 to 5 keep `OrganizerId = seed-organizer-001`, and 7 `AspNet*` tables exist. The generated `Up` only adds columns and tables; every `Drop` operation is inside `Down`.

| SRS reference | Implementation | Check | Result |
| --- | --- | --- | --- |
| UC-002, FR-ACC-001–002 | `AccountController.Register`, Identity store | Duplicate-registration HTTP test; manual registration and duplicate email | VERIFIED FOR LESSON SLICE |
| FR-ACC-003–004 | `AccountController.Login`, `SignInManager` | Same `Invalid login attempt.` for unknown email and wrong password (HTTP test); manual valid login | VERIFIED FOR LESSON SLICE |
| FR-ACC-005, NFR-SEC-003 | `AccountController.Logout` (POST, antiforgery) | HTTP test: missing token rejected (400), then logout ends the session | VERIFIED FOR LESSON SLICE |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | `[Authorize]` on `Participant`; Organizer-only test endpoint | HTTP tests: anonymous redirected to Login, participant gets 403 on the Organizer endpoint, Organizer gets 200 | VERIFIED FOR LESSON SLICE |
| FR-ACC-007 | `Url.IsLocalUrl` check in `Login` | HTTP test: external `ReturnUrl` falls back to `/Events` | VERIFIED FOR LESSON SLICE |
| NFR-SEC-001–002 | Identity options, roles, `IdentitySeedData` | Migration inspected and applied; read-only SQL: Administrator `seed-administrator-001` and Organizer `seed-organizer-001` have their roles, passwords set and normalized fields filled; a public registration has no role; 5 Events keep `OrganizerId = seed-organizer-001` | VERIFIED FOR LESSON SLICE |
| NFR-SEC-004–005 | User secrets, generic errors | Seed accounts stored in user secrets, not committed; no secrets found in repository files | VERIFIED FOR LESSON SLICE |
| AC-002, AC-010 | Account and regression suites | 26 of 26 tests passed; manual browser checks 1 to 12 (register, duplicate, validation, login, generic errors, return URL, external return URL, role labels, logout, AccessDenied, `/Events`) all behaved as expected | VERIFIED FOR LESSON SLICE |
