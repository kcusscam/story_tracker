# Story Tracker — technical exercise

## The scenario

A newsroom's editors need a small internal tool to track story assignments. Each
**reporter** has many **stories**. Stories arrive as JSON files from a wire desk.
Editors need to review them, reassign or update them, check whether each deadline is
realistic, and export a reporter's assignments to a file.

The stack is **C#, ASP.NET Core, Entity Framework Core, LINQ, SQLite, and TypeScript**.
We don't expect you to know all of it already. This exercise is about how you learn
and how you reason about what you build.

## Ground rules

**Time: aim for about 4 hours.** That's a target, not a hard deadline. Going a little
over is fine. Record how long you actually spent in `NOTES.md`. If you're well past it
and still not done, stop and write down where you got to. We'd much rather see four
parts done well and understood than everything rushed.

**Work in Git and commit as you go.** Clone the repository, work on your own branch,
and hand in with a pull request, as described in `README.md`. Commit regularly as you
finish pieces. We'll read the history, and seeing how you built it up is as useful to
us as the finished code. Using Git well is part of what we're looking at.

**AI tools are allowed, with one firm expectation.** Use them the way you'd use
documentation or a senior colleague: to explain a concept, help with a specific
piece, or get unstuck. Don't use them to generate the whole solution. In a follow-up
session we'll ask you to:

- walk us through every piece of your code and explain how a request flows from the browser to the database and back
- make a small change live, without AI help

If you can't explain a piece of code, treat it as unfinished. Please note in
`NOTES.md` where you used AI and what for. That's useful to us, and it won't count
against you.

**Learning from the scaffold is part of the test.** The **Reporter** feature is fully
built from database to browser:

| Layer | File |
|---|---|
| Entity | `Models/Reporter.cs` |
| EF Core config + seed | `Data/AppDbContext.cs`, `Data/SeedData.cs` |
| DTO | `Dtos/ReporterDto.cs` |
| Endpoints (LINQ query + projection) | `Endpoints/ReporterEndpoints.cs` |
| TypeScript type | `client/types.ts` |
| Typed fetch + rendering | `client/api.ts`, `client/main.ts` |

Study it first. Most of what you need to do follows the same pattern. All the HTML you
need already exists in `wwwroot/index.html`. Focus on the code, not the styling.

---

## Part 1 — Model the data (C#, EF Core)

Create a `Story` entity with a one-to-many relationship to `Reporter` (one reporter, many stories).

| Property | Type | Rules |
|---|---|---|
| `Id` | int | primary key |
| `ExternalId` | string | the wire desk's ID (e.g. `WD-1001`); **unique** |
| `Headline` | string | required, max 200 |
| `Section` | string | required, max 50 |
| `Status` | `StoryStatus` enum | `Assigned`, `InProgress`, `Filed`, `Published` |
| `DueDate` | `DateOnly` | |
| `TargetWordCount` | int | must be greater than 0 |
| `ReporterId` / `Reporter` | | required; navigation property both ways |

- Register it in `AppDbContext` and configure it.
- Add a migration (`dotnet ef migrations add AddStories`) and confirm the table exists.

## Part 2 — Import the wire feed (JSON deserialization, LINQ)

`POST /api/import` reads **every** `*.json` file in the import folder (`Feeds:ImportFolder`
in `appsettings.json`) and saves the stories to the database.

Look at the files in `App_Data/import/` and create C# classes that model the file format.

Rules:

- Match each story to a reporter by `reporterEmail`. Matching is case-insensitive.
- **Skip** a story if its `externalId` is already in the database, or has already
  appeared earlier in the same import.
- **Skip** a story whose reporter email doesn't match anyone.
- A file that can't be parsed must not stop the import. Skip it and report it.
- Return a summary: how many files were read, how many stories were imported, and a
  list of what was skipped with a reason for each.
- Running the import a second time should import 0 stories.

> The feed files are not all perfect. That's deliberate.

## Part 3 — Story API (LINQ, DTOs, HTTP)

| Method | Route | Behavior |
|---|---|---|
| GET | `/api/stories` | All stories sorted by due date. Include the reporter's name. Optional `?status=` and `?section=` filters. |
| GET | `/api/stories/{id}` | One story, including deadline info (Part 5). `404` if not found. |
| PUT | `/api/stories/{id}` | Update headline, section, status, due date, word count, and reporter. `404` if not found. `400` with field errors if invalid, e.g. empty headline, word count ≤ 0, or a reporter that doesn't exist. |

- Don't return EF entities directly. Create DTOs (records) for what goes over the wire,
  as `ReporterDto` does.
- Use LINQ to filter, sort, and project into those DTOs.
- Tip: `TypedResults.ValidationProblem(...)` returns a 400 response in the shape that
  `client/api.ts` already understands.

## Part 4 — Edit in the browser (TypeScript)

In `client/main.ts` and `client/types.ts`:

1. Add TypeScript interfaces that **exactly mirror** your C# DTOs. No `any`.
2. Render the story list into `#story-rows`. Clicking a row opens it in the editor.
3. Fill in the edit form, including a reporter dropdown built from the reporters you
   already loaded.
4. Save sends your typed update object to `PUT /api/stories/{id}`. On success, refresh
   the list. On a 400, show the field errors in `#form-errors`.
5. Wire up the **Import wire feed** button and show the summary.

The full round trip is what we're testing: the database row becomes a C# object, then
JSON, then a TypeScript object. The user edits it, then the TypeScript object goes back
as JSON, becomes a C# object, and is saved to the database. Reload the page to confirm
the change stuck.

## Part 5 — Deadline check (third-party API)

Each story's detail should say whether its deadline is realistic. Working days come
from a free public API with no key: **Nager.Date**.

```
GET https://date.nager.at/api/v3/PublicHolidays/{year}/US
```

Try it in your browser first and look at the shape of the response.

1. Create C# classes that model the response. Only include what you need.
2. Implement `HolidayService.GetHolidaysAsync` in `Services/HolidayService.cs`. It's already
   registered as a typed `HttpClient`, so call it with a relative URL.
3. A holiday counts as a day off in Maine if `global` is `true`, **or** its `counties`
   list contains `US-ME` (`Holidays:Subdivision` in settings). Watch for the same date
   appearing more than once.
4. Calculate, from today:
   - **Working days remaining**: weekdays (Mon–Fri) that are not holidays, counting from
     tomorrow up to and including the due date.
   - **Days needed**: `TargetWordCount ÷ reporter's WordsPerDay`, rounded **up**.
   - **Deadline status**:
     - `Complete` if the story is `Filed` or `Published`
     - else `Overdue` if the due date is before today
     - else `AtRisk` if working days remaining < days needed
     - else `OnTrack`
5. Include these in the `GET /api/stories/{id}` response and show them in `#story-deadline`.
   The CSS already has `.status-OnTrack`, `.status-AtRisk`, and so on.

> A due date can be in next year. Make sure you have the holidays you need.

## Part 6 — Export (JSON serialization)

`POST /api/reporters/{id}/export` writes that reporter's stories to
`App_Data/export/reporter-{id}.json` and returns the file path and story count. Hook it up to
the **Export** buttons that already exist.

- Use **the same format as the import files**, so an exported file could be dropped into
  `App_Data/import/`. Reuse your Part 2 classes.
- Indented JSON, camelCase property names, status as a string (`"InProgress"`, not `1`).
- `404` for an unknown reporter.

## Part 7 — Breakpoints on the server AND the client (required)

We want to see that you can use a debugger on **both sides** of the app, not just
`Console.WriteLine` or `console.log`. Do this as you go rather than at the end. It's
most useful while you're working something out. See **Debugging** in `README.md` for setup.

Put screenshots in a `screenshots/` folder and list them in `NOTES.md`. **Please include
both: one from the server and one from the client.**

1. **Server side: C# breakpoint.** Pause inside your `PUT /api/stories/{id}` endpoint after
   saving from the browser. The screenshot must show the paused line and the **Variables**
   (Locals) or **Watch** panel with the values of the incoming update object.
2. **Client side: TypeScript breakpoint in the browser.** In the browser's DevTools
   (**Sources** tab), pause in your save code in `main.ts`, just before the request is sent.
   The screenshot must show the object you're about to send.

Then add two or three sentences to `NOTES.md`: a time the debugger helped you understand
something or find a bug during the exercise. If it never did, say what you'd use it for
next time.

**Optional extras:** a conditional breakpoint (e.g. stop only when
`item.ExternalId == "WD-1003"` in your import loop), or stepping into the holiday
calculation.

---

## Stretch goals (only if you have time; pick any)

- If the holiday API is down or slow, the story still loads and shows the deadline as unknown, not a 500.
- Cache holidays per year so the API isn't called on every request.
- `GET /api/stats/sections`: story count, total words, and overdue count per section, using LINQ `GroupBy`.
- Populate the section filter from the data instead of hard-coding it.
- Optimistic concurrency: two editors saving the same story shouldn't silently overwrite each other.
- A few xUnit tests for the working-days calculation. Hint: how would you control what "today" is?

## What to hand back

A **pull request** from your branch into `main` on kcusscam/story_tracker (don't merge
it), with a short description of what you did. Send us the link. The branch should contain:

1. Your code, with the commit history from while you worked.
2. `NOTES.md`, filled in. Keep it short.
3. The `screenshots/` folder from Part 7, committed to the branch.

`bin/`, `obj/`, `wwwroot/js/`, and the database are already in `.gitignore`, so you
don't need to do anything to leave them out.

## What we're looking for

- Does it work end to end?
- Is the code clear, and does it follow the patterns in the scaffold?
- Do the TypeScript types really match the C# DTOs?
- How are errors and bad input handled?
- Can you use a debugger to see what your code is actually doing?
- In the follow-up: can you explain it, and can you change it?
