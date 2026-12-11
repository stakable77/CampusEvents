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

**Prediction:** `/Events` returns Library Research Night, then Career Networking Lunch. They are the only Published Events with a start date in the future.

**Before (original query), 2026-12-11:** SQL from the EF Core command log:

```sql
SELECT [e].[Id], [e].[Capacity], [e].[CategoryId], [e].[CreatedAt], [e].[Description], [e].[EndDateTime], [e].[Location], [e].[OrganizerId], [e].[StartDateTime], [e].[Status], [e].[Title], [c].[Id], [c].[Name]
FROM [Events] AS [e]
INNER JOIN [Categories] AS [c] ON [e].[CategoryId] = [c].[Id]
WHERE [e].[Status] = 1 AND [e].[StartDateTime] > @now
ORDER BY [e].[StartDateTime], [e].[Id]
```

| C# | SQL |
| --- | --- |
| `Include(Category)` | `INNER JOIN [Categories]` |
| `Where(Status == Published && StartDateTime > now)` | `WHERE [e].[Status] = 1 AND [e].[StartDateTime] > @now` (Published = 1) |
| `OrderBy(StartDateTime).ThenBy(Id)` | `ORDER BY [e].[StartDateTime], [e].[Id]` |

**Result:** `/Events` showed 2 Events, as predicted.

**Experiment (on a throwaway branch):** I removed one predicate, so the query became `Where(eventItem => eventItem.StartDateTime > now)` (no `Status` condition). `/Events` then showed 4 Events: the 2 public ones plus the Draft ("Welcome Mixer Planning Draft") and the Cancelled one ("Outdoor Movie Night").

**Restored:** I restored the original `Where` and `/Events` showed the same 2 Events again. The broken query was not committed, and the throwaway branch was deleted.

**Which layer enforces public visibility:** The controller builds the query and the database enforces the rule. `Status == Published && StartDateTime > now` becomes the SQL `WHERE`, so SQL Server returns only eligible rows. The Razor view only displays the Events it receives and does not filter. Removing the `Status` condition from the query made Draft and Cancelled Events appear immediately.

## Exercise 3: Extend the Development seed dataset safely

**Change:** I added one Published Event to `DbInitializer.cs`: **Study Skills Workshop**, starting at `today.AddDays(60).AddHours(16)`, one hour long, Capacity 40, Category Academic, with the existing seed Organizer.

**Prediction:** The existing database `CampusEventsDb` will not change. `SeedAsync` first checks `Events.AnyAsync()` and returns if the table already has rows, so the new Event is never inserted there.

**Existing database (`CampusEventsDb`):** After the change, `/Events` still showed the same 2 Events (Library Research Night and Career Networking Lunch). Confirmed.

**Fresh database:** I pointed the Development connection string at a new, empty database named `CampusEventsPractice` (User Secrets), applied the existing `InitialCemsCatalog` migration with `dotnet ef database update`, and started the app. The seeder ran on the empty `Events` table and `/Events` showed **3 Events**, including Study Skills Workshop. Its start time is 60 days out, so it sorts after Career Networking Lunch (50 days) in the chronological list.

**Restored:** I set the connection string back to `CampusEventsDb`. `/Events` showed the original 2 Events again. No database was deleted.

**Why editing the seed code does not update existing rows:** The seed code is only a recipe that runs when the Events table is empty. Once rows are stored in SQL Server, the persisted records are the data, and changing C# code does not change them. A fresh database was needed so the seeder could run again.

## Exercise 4: Challenge an automated result

**Test added:** `Details_PublishedEvent_ReturnsEventWithCategoryAndOrganizer` in `tests/CampusEvents.Tests/EventsControllerTests.cs`.

- **Arrange:** a new GUID-named SQL Server database is created from the real migration. One Category, one Organizer and one Published Event are inserted. The clock is fixed at UTC-04.
- **Act:** `controller.Details(publishedId)` runs against a fresh context.
- **Assert:** the result is a `ViewResult` whose model is the requested Event, with its Category and Organizer loaded, and the status code is 200.
- **Cleanup:** the fixture drops only its own GUID-named database when the test ends.
- **Complementary check:** the browser scenario that opens `/Events/Details/1` and shows the rendered fields.

Execution result (2026-12-11, `dotnet test`, LocalDB): total 3, succeeded 3, failed 0, skipped 0.
