# Lesson 9 traceability: hardening, CI/CD and delivery

Branch: `lesson-09-hardening-release`

Commit: [fill in after the commit]

## What was done

| Area | Change | Status |
| --- | --- | --- |
| Error handling | Shared Error page returns HTTP 500, shows a generic message and a reference id, no exception details | VERIFIED (test) |
| Rate limiting | Fixed-window limiter (`account-post`) on Account Login and Register POST; 429 with `Retry-After`; budget is configurable | VERIFIED (tests) |
| HTTP logging | Method, path, status and duration only; no query string, body, headers or cookies | VERIFIED (test) |
| Security logging | Organizer role grant/removal logs actor id, target id, outcome and trace id | IMPLEMENTED, not covered by a test |
| Event write lock | One shared helper (`EventWriteLock`) used by Registration, Edit, Delete, Publish, Organizer Cancel, Administrator Cancel and participant Cancel | IMPLEMENTED; 89 earlier tests pass |
| CI | `.github/workflows/cems-ci.yml`: restore, Release build, SQL Server tests, publish, SHA-256 | WRITTEN; first GitHub run not yet seen |
| CD | `.github/workflows/cems-deploy-azure.yml`: CI first, then OIDC deploy to Azure App Service | WRITTEN; Azure not set up yet |
| README | Rewritten with layout, prerequisites, configuration, tests, roles, deployment steps | DONE; deployed URL still to fill in |
| Production bootstrap | `Bootstrap:Enabled` setting lets the first Administrator be created once in a hosted environment; off by default | IMPLEMENTED, not tested |

## Tests

- New file `Lesson09HardeningTests.cs`: 6 tests, all passed (login 429 plus Retry-After, refused Register creates no account and Login keeps its own budget, public GET is not limited, generic 500 page without details, HTTP log has only metadata, policy sits on the Account actions and not on `RegistrationsController`).
- Full suite result: 95 total, 95 passed, 0 failed (334.3 s)

## Not done yet (recorded honestly)

- Interleaving tests with explicit synchronization gates (Edit vs Publish, cancel paths, Register vs cancel).
- Time-zone policy: the course does not name a zone, so this stays undecided.
- Identity lockout: unchanged (`lockoutOnFailure: false`); not evaluated further.
- Dependency audit: the NU1902 and NU1903 warnings on Identity 10.0.13 are known; no decision recorded yet.
- Operations documents (`Production-Readiness`, `Operations-SOP`, `Recovery-and-Incident-Response`) are not written.
- Azure SQL and Web App not created; no live URL yet.

## Notes

- The rate limiter budget is read when the app starts, so test hosts set it with `UseSetting`. Existing test hosts use a budget of 1000 so their many logins are not blocked.
- Secrets stay in user-secrets (local) or App Service settings (hosted). Nothing secret is in the repository.
