# Lesson 2 Exercises

## Exercise 1: Persistence boundary diagram

```mermaid
erDiagram
    Categories ||--o{ Events : "has many (Events.CategoryId)"
    AspNetUsers ||--o{ Events : "organizes (Events.OrganizerId)"
    Categories {
        int Id PK
        string Name
    }
    AspNetUsers {
        string Id PK
        string DisplayName
    }
    Events {
        int Id PK
        string Title
        int Status
        datetime StartDateTime
        datetime EndDateTime
        int Capacity
        int CategoryId FK
        string OrganizerId FK
    }
```

**Request path for `GET /Events/Details/{id}`:**

| Step | Published Event (ID 1) | Draft Event (ID 3) |
| --- | --- | --- |
| Routing | `{id}` = 1 binds to `Details(int id)` | `{id}` = 3 binds to `Details(int id)` |
| Query predicate | `Id == 1 && Status == Published` | `Id == 3 && Status == Published` |
| Joins | `Include(Category)` and `Include(Organizer)` follow `CategoryId` and `OrganizerId` | Same query |
| Execution (SQL Server) | One row matches | The Draft row exists, but `Status` is not Published, so no row matches |
| Materialization | `SingleOrDefaultAsync()` returns an `Event` with Category and Organizer loaded | `SingleOrDefaultAsync()` returns `null` |
| Result | `Details` view, HTTP **200** | `EventNotFound` view, HTTP **404** |

**Why a navigation property is not stored as a column:** The database is relational. `Event` stores only the keys `CategoryId` and `OrganizerId`. These point to a single row in `Categories` and in `AspNetUsers`, so each Category or Organizer exists once and is not copied into every Event. If a Category name changes, only one row changes. The foreign keys (`ReferentialAction.Restrict`) stop an Event from pointing to a missing row and stop a Category or Organizer from being deleted while Events use it. The `Category` and `Organizer` properties in C# are filled in by `Include(...)` when the query runs. They are not columns.

## Exercise 2: Inspect a query without broadening access

Not executed yet.

## Exercise 3: Extend the Development seed dataset safely

Not executed yet.

## Exercise 4: Challenge an automated result

**Test added:** `Details_PublishedEvent_ReturnsEventWithCategoryAndOrganizer` in `tests/CampusEvents.Tests/EventsControllerTests.cs`.

- **Arrange:** a new GUID-named SQL Server database is created from the real migration. One Category, one Organizer and one Published Event are inserted. The clock is fixed at UTC-04.
- **Act:** `controller.Details(publishedId)` runs against a fresh context.
- **Assert:** the result is a `ViewResult` whose model is the requested Event, with its Category and Organizer loaded, and the status code is 200.
- **Cleanup:** the fixture drops only its own GUID-named database when the test ends.
- **Complementary check:** the browser scenario that opens `/Events/Details/1` and shows the rendered fields.

Execution result (2026-12-11, `dotnet test`, LocalDB): total 3, succeeded 3, failed 0, skipped 0.
