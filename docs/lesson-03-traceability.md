# Lesson 3 - Traceability and Test Evidence

- Date: 2026-12-11
- Environment: Windows 11, .NET SDK 10.0.404, SQL Server LocalDB
- Data: `CampusEventsDb` (2 public Events) for search and Category checks; a throwaway database `CampusEventsPractice` (55 public Events) for pagination checks
- Commit: [47b559f]
- Automated tests: 18 run, 18 passed (14 controller tests, 3 HTTP tests, 1 test from Lesson 2)

| Requirement | What implements it | How it was checked | Status | Notes |
| --- | --- | --- | --- | --- |
| FR-SRH-001 to 002 | `EventsController.Index` | Database tests; `/Events` showed only the 2 public Events in start-time order | VERIFIED FOR LESSON SLICE | Only Published, upcoming Events are listed |
| FR-SRH-003 | `Details` action and view | 404 test and Published Details test; links and 404 page in the browser | VERIFIED FOR LESSON SLICE | Draft and missing IDs return 404 |
| FR-SRH-005 to 006 | Search and Category filters | Combined-filter test; searches and Category filters in the browser | VERIFIED FOR LESSON SLICE | Draft, Cancelled and past Events stay hidden |
| FR-SRH-007 | Empty results message | Zero-match test; `/Events?search=unmatched-value` returned 200 with the no-results message | VERIFIED FOR LESSON SLICE | No page links when there are no results |
| FR-SRH-009 | Count, Skip/Take, page links, page sizes | Page size and page number tests; 55 Events at sizes 10, 25 and 50 in the browser | VERIFIED FOR LESSON SLICE | First/Previous/Next/Last links and filters kept between pages |
| SRS section 11 | Page and page size validation, BadRequest view | Invalid size tests and 3 HTTP tests; `pageSize=abc`, `0` and `37` returned 400 | VERIFIED FOR LESSON SLICE | A bad `page` number falls back to a valid page |
| NFR-PER-002 | Count, Skip and Take run in SQL | Query design reviewed; limited results seen in the browser | PARTIAL | No performance measurements |
| NFR-ACC-001 to 003, NFR-COM-002 | `Index.cshtml`, `site.css` | Keyboard and narrow screen checks not written down one by one | PARTIAL | Still to record |
| UC-001, AC-001, AC-010 | Catalog and tests | See rows above | PARTIAL | Registration availability and Cancelled Details still open at this point |
