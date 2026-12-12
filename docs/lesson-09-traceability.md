# Lesson 9 traceability: hardening, CI/CD and delivery

Branch: `lesson-09-hardening-release`

Commit: [5a1f873]

## What was done

| Area | Change | Status |
| --- | --- | --- |
| Error handling | Shared Error page returns HTTP 500, shows a generic message and a reference id, no exception details | VERIFIED (test) |
| Rate limiting | Fixed-window limiter (`account-post`) on Account Login and Register POST; 429 with `Retry-After`; budget is configurable | VERIFIED (tests) |
| HTTP logging | Method, path, status and duration only; no query string, body, headers or cookies | VERIFIED (test) |
| Security logging | Organizer role grant/removal logs actor id, target id, outcome and trace id | IMPLEMENTED, not covered by a test |
| Event write lock | One shared helper (`EventWriteLock`) used by Registration, Edit, Delete, Publish, Organizer Cancel, Administrator Cancel and participant Cancel | IMPLEMENTED; 89 earlier tests pass |
| CI | `.github/workflows/cems-ci.yml`: restore, Release build, SQL Server tests, publish, SHA-256 | VERIFIED: green on pull request #1 (runs #1 to #3, about 8.5 minutes each) |
| CD | `.github/workflows/cems-deploy-azure.yml`: CI first, then OIDC deploy to Azure App Service | VERIFIED: `CEMS Azure Deploy` run #1 on `main` (merge commit `df6aa15`) was green, including the smoke test of `/Events` |
| README | Rewritten with layout, prerequisites, configuration, tests, roles, deployment steps | DONE, with the deployed URL |
| Production bootstrap | `Bootstrap:Enabled` setting lets the first Administrator be created once in a hosted environment; off by default | USED ONCE in Azure, then the setting and the seed settings were removed; no automated test |

## Tests

- New file `Lesson09HardeningTests.cs`: 6 tests, all passed (login 429 plus Retry-After, refused Register creates no account and Login keeps its own budget, public GET is not limited, generic 500 page without details, HTTP log has only metadata, policy sits on the Account actions and not on `RegistrationsController`).
- Full suite result: 95 total, 95 passed, 0 failed (334.3 s)

## Deployment (Azure)

- Resources: Azure SQL free database in France Central (the subscription only allowed five regions, and the free database was available in France Central), and a Windows Free F1 Web App in Spain Central (F1 quota was 0 in the other allowed regions we tried). The two regions differ, so the SQL firewall allows the two outbound IPs of the Web App.
- URL: https://cems-esteban-123-h2f8azh0cde9ftc0.spaincentral-01.azurewebsites.net/Events
- Schema: the four migrations were applied with the SQL administrator. The app runs with a limited SQL user that can only read and write data.
- Settings and secrets are in App Service and GitHub (OIDC secrets made by Deployment Center), not in the repository.
- Checked by hand on the live site: the catalog loads; the Administrator can sign in; a second account was registered, given the Organizer role by the Administrator, and could sign in.
- Not checked on the live site yet: registration persistence after a restart, and the other Step 9 items of the lesson.

## Not done yet (recorded honestly)

- Interleaving tests with explicit synchronization gates (Edit vs Publish, cancel paths, Register vs cancel).
- Time-zone policy: the course does not name a zone, so this stays undecided.
- Identity lockout: unchanged (`lockoutOnFailure: false`); not evaluated further.
- Dependency audit: the NU1902 and NU1903 warnings on Identity 10.0.13 are known; no decision recorded yet.
- Operations documents (`Production-Readiness`, `Operations-SOP`, `Recovery-and-Incident-Response`) are not written.

## Notes

- The rate limiter budget is read when the app starts, so test hosts set it with `UseSetting`. Existing test hosts use a budget of 1000 so their many logins are not blocked.
- Secrets stay in user-secrets (local) or App Service settings (hosted). Nothing secret is in the repository.
