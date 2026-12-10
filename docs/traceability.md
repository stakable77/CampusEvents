# CEMS Lesson 1 — Working Traceability Evidence

- SDK: [10.0.404]
- OS: Windows [11]
- Browser: [Brave]
- Check date: 2026-12-09
- Last repository commit: [1a5a2cc]

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| SRS §3.1‑3.2 | `Program.cs`, MVC project, `wwwroot/css/site.css`, `tests/CampusEvents.Tests`, Git repository | `dotnet build` succeeded; `dotnet test`: 1 passed, 0 failed; staged diff reviewed before commit 1 | **PARTIAL** | MVC architecture contributes to the broader design constraints; database, authentication and other SRS work remain for later lessons |
| SRS §9.2 | `GET /Events` → controller → Razor → HTML | `/Events` returned 200 with `Content-Type: text/html` (Network tab), showing Student Research Showcase | **VERIFIED FOR LESSON SLICE** | HTML response observed in the browser |

**Evidence context:** Date: 2026-12-09 | Environment / dataset: .NET SDK [10.0.404], Windows [11], [Brave]; no database in this slice | Procedure / command or scenario: `dotnet test` and the 9 manual checks below | Observed outcome: test passed and all 9 manual checks passed | Commit / repository reference: 1a5a2cc

## Manual check results (2026-12-09)

| Scenario | Actual result |
| --- | --- |
| Root page | Passed: Home content, header, nav and footer render |
| Events route | Passed: `/Events` shows Student Research Showcase |
| HTML contract | Passed: 200, `text/html`, HTML response (not Razor source) |
| Static CSS | Passed: `/css/site.css` loads and styles apply |
| Shared navigation | Passed: Home → Events → Privacy → Home all reach the right pages |
| Keyboard access | Passed: Tab, Shift+Tab and Enter work, focus is visible |
| Narrow viewport | Passed: readable at 375px, no horizontal scrolling |
| Invalid action | Passed: `/Events/NoSuchAction` returns 404 |
| Diagnostic trace | Passed: log shows "Handling request for the CEMS Events page." |