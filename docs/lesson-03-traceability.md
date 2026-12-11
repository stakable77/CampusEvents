# CEMS Lesson 3 — Working Traceability Evidence

- Check date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, SQL Server LocalDB
- Datasets: `CampusEventsDb` (2 public Events) for the search and Category checks; the disposable `CampusEventsPractice` database (55 public Events) for the pagination checks
- Last repository commit: [47b559f]

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| FR-SRH-001–002 | `EventsController.Index` | Isolated SQL Server tests; `/Events` showed only the 2 public Events in start-time order | VERIFIED FOR LESSON SLICE | Published/upcoming eligibility and ordering retained |
| FR-SRH-003 | `Details` action and View | Details 404 test and Published Details test; Details links and 404 pages in the browser | VERIFIED FOR LESSON SLICE | Draft and missing IDs return HTTP 404 |
| FR-SRH-005–006 | Search and Category predicates, GET form | Combined-filter test; browser searches and Category filters | VERIFIED FOR LESSON SLICE | Predicates intersect; Draft, Cancelled and past Events stay hidden |
| FR-SRH-007 | Index empty state | Zero-match test; `/Events?search=unmatched-value` returned HTTP 200 with the no-results message | VERIFIED FOR LESSON SLICE | No range or page links on zero results |
| FR-SRH-009 | Count, `Skip`/`Take`, page links, page size choices | Page-size and page-number tests; browser checks with 55 Events at sizes 10, 25 and 50 | VERIFIED FOR LESSON SLICE | First/Previous/Next/Last, ranges and preserved criteria observed |
| SRS §11 | Page and page-size validation, `BadRequest` View | Invalid-size tests; 3 HTTP tests; `pageSize=abc`, `0`, `37` returned HTTP 400 | VERIFIED FOR LESSON SLICE | Invalid `page` normalizes to a valid page |
| NFR-PER-002 | `CountAsync`, `Skip`, `Take` in SQL | Query design reviewed; bounded results seen in browser | PARTIAL | No measured performance evidence |
| NFR-ACC-001–003 / NFR-COM-002 | `Index.cshtml`, `site.css` | Keyboard and narrow-viewport observation: not individually recorded | PARTIAL | Record the actual observations |
| UC-001 / AC-001 / AC-010 | Catalog and automated checks | See rows above | PARTIAL | Registration availability and Cancelled Details remain open |

**Evidence context:** Date: 2026-12-11 | Environment / dataset: Windows 11, LocalDB, `CampusEventsDb` and `CampusEventsPractice` | Procedure: `dotnet test` and manual browser scenarios | Observed outcome: `dotnet test`: total 18, succeeded 18, failed 0, skipped 0 (14 direct-controller cases, 3 HTTP cases, 1 Lesson 2 Details test); manual scenarios as listed above | Commit: 47b559f
