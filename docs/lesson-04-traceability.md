# Lesson 4 - Traceability and Test Evidence

- Date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, SQL Server LocalDB (`CampusEventsDb` for manual checks; a separate temporary database per automated test)
- Commit: [63ecbd5]
- Automated tests: 26 run, 26 passed (18 from Lessons 2 and 3, 8 new login and account HTTP tests)
- Manual checks: done in the browser on 2026-12-11. No passwords are written in this file.
- Migration: `AddIdentityAuthentication` was applied to `CampusEventsDb`. Before and after, the seed Organizer `seed-organizer-001` ("Campus Events Office") still existed, Events 1 to 5 still had that OrganizerId, and 7 `AspNet*` tables existed. The generated `Up` only adds tables and columns; all drops are in `Down`.

| Requirement | What implements it | How it was checked | Status |
| --- | --- | --- | --- |
| UC-002, FR-ACC-001 to 002 | `AccountController.Register`, Identity | HTTP test for a duplicate account; manual registration and duplicate email | VERIFIED FOR LESSON SLICE |
| FR-ACC-003 to 004 | `AccountController.Login`, `SignInManager` | HTTP test: unknown email and wrong password show the same "Invalid login attempt." message; manual login | VERIFIED FOR LESSON SLICE |
| FR-ACC-005, NFR-SEC-003 | Logout (POST with antiforgery token) | HTTP test: no token is rejected with 400, then logout ends the session | VERIFIED FOR LESSON SLICE |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | `[Authorize]` on Participant; Organizer-only test endpoint | HTTP tests: anonymous goes to Login, Participant gets 403 on the Organizer endpoint, Organizer gets 200 | VERIFIED FOR LESSON SLICE |
| FR-ACC-007 | `Url.IsLocalUrl` check in Login | HTTP test: an outside `ReturnUrl` is ignored and the user goes to `/Events` | VERIFIED FOR LESSON SLICE |
| NFR-SEC-001 to 002 | Identity options, roles, `IdentitySeedData` | Migration inspected and applied. SQL check: Administrator and Organizer seed accounts have their roles and passwords; a public account has no role; 5 Events keep their OrganizerId | VERIFIED FOR LESSON SLICE |
| NFR-SEC-004 to 005 | User secrets, generic error messages | Seed accounts kept in user secrets and not committed; no secrets found in the repository | VERIFIED FOR LESSON SLICE |
| AC-002, AC-010 | Account tests and earlier tests | 26 of 26 passed. Manual checks 1 to 12 (register, duplicate, validation, login, generic errors, return URL, outside return URL, role labels, logout, Access Denied, `/Events`) all behaved as expected | VERIFIED FOR LESSON SLICE |
