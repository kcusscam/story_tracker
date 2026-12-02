# Story Tracker — setup

Read this first, then read **ASSIGNMENT.md**.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download).
- [Git](https://git-scm.com/downloads) and a GitHub account.
- An editor. VS Code with the **C# Dev Kit** extension is set up for this project.
  Visual Studio or Rider also work.

TypeScript is compiled by the `Microsoft.TypeScript.MSBuild` NuGet package as part of
the normal .NET build, so you don't need Node.js or npm.

## Get the code

1. Create a new **private** repository on your own GitHub account, for example
   `story-tracker`. Leave it empty (no README, .gitignore, or license).
2. Clone the exercise and point it at your repository:

   ```bash
   git clone https://github.com/kcusscam/story_tracker.git story-tracker
   cd story-tracker
   git remote rename origin upstream
   git remote add origin https://github.com/<your-username>/story-tracker.git
   git push -u origin main
   ```

3. In your repository's **Settings → Collaborators**, invite **kcusscam** so we can see it.

Please **don't fork** the repository. Forks of a public repository are public, and we
don't want other candidates to see your work.

## Commit as you go

We read your commit history, so please commit regularly rather than once at the end.
For example, commit after each part, or whenever something starts working. Small,
honest commits with short messages ("Import skips unknown reporters") are perfect.
Work-in-progress and dead ends are fine. Please don't squash or rewrite history.
Push whenever you like. Whatever is on `main` in your repository when you hand it back
is what we'll review.

## First run

From the `story-tracker` folder:

```bash
dotnet tool restore     # installs the EF Core CLI (dotnet ef) for this project
dotnet run              # builds C# and TypeScript, then starts http://localhost:5080
```

Open http://localhost:5080. You should see four reporters in the left column.
If you do, everything is working.

## While you work

Run the app under the debugger (see **Debugging** below), or with `dotnet run`.

- **Changed C#?** Restart the app. In VS Code, that's **Ctrl+Shift+F5** (Cmd+Shift+F5 on Mac)
  while debugging. The restart rebuilds everything.
- **Changed TypeScript only?** You don't need to restart. Run the **Compile TypeScript** task
  (**Ctrl+Shift+B** / Cmd+Shift+B in VS Code), then refresh the browser. From a terminal:
  `dotnet msbuild -t:SetTscExecutable;RunTscCompile`.
- TypeScript type errors show up as build errors, with file and line, in VS Code's
  **Problems** panel.
- Compiled JavaScript goes to `wwwroot/js/`. Don't edit it, since it's overwritten on every build.

## Debugging

To hit breakpoints, start the app from your editor's debugger instead of `dotnet run`.

**C# (server)**
- **VS Code** (C# Dev Kit extension): open this folder and press **F5**. It uses the
  **StoryTracker (debug)** configuration in `.vscode/launch.json`. Click in the gutter to
  the left of a line number to set a breakpoint.
- **Visual Studio**: open `StoryTracker.csproj` and press **F5**.
- **Rider**: open the folder, then click **Debug** next to the `http` run configuration.

When the app is paused, check the **Variables** and **Watch** panels. Use step over (F10),
step into (F11), and continue (F5).

**TypeScript (browser)**
- Open the app, open DevTools (F12 or Cmd+Option+I), and go to **Sources**.
- Your TypeScript files show up as `client/*.ts` because source maps are turned on. Open one
  and click a line number to set a breakpoint.
- You can also put `debugger;` in your TypeScript. It pauses there while DevTools is open.

## Database

- SQLite file at `App_Data/storytracker.db`. It's created and migrated automatically on startup (see `Program.cs`).
- After you change an entity: `dotnet ef migrations add <Name>`, then restart the app.
- To start over: stop the app and delete `App_Data/storytracker.db`.
- To look inside: any SQLite viewer works, e.g. the "SQLite Viewer" VS Code extension or [DB Browser for SQLite](https://sqlitebrowser.org/).
- SQL statements EF runs are logged to the console, so you can see what your LINQ turns into.

## Project layout

```
Program.cs              app startup, dependency injection, endpoint mapping
appsettings.json        connection string, folder paths, holiday API settings
Models/                 EF Core entities (database shape)
Data/                   AppDbContext and seed data
Migrations/             EF Core migrations (generated)
Dtos/                   records sent to / received from the browser (API shape)
Endpoints/              minimal API endpoint groups
Services/               HolidayService (third-party API), plus anything you add
Options/                strongly typed settings classes
client/                 TypeScript source (edit these; compiled by the build)
wwwroot/                static files served to the browser (index.html, css, compiled js/)
App_Data/import/        wire feed JSON files to import
App_Data/export/        where your export writes files
```

`App_Data/` holds runtime files: the database and the import/export folders.
`Data/` holds C# code. On macOS and Windows the filesystem is case-insensitive,
so don't create a lowercase `data/` folder. It would be the same folder as `Data/`.

## Testing endpoints without the UI

Any of these work: the browser for GET requests, `curl`, the VS Code REST Client
extension, or Postman.

```bash
curl http://localhost:5080/api/reporters
```
