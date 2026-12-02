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

You'll receive a GitHub invitation to collaborate on **kcusscam/story_tracker**. Accept
it first (check your email or https://github.com/notifications), then:

1. Clone the repository.
2. Create your own branch off `main` to work on, e.g. `solution/<your-name>`.
   **Don't commit to `main`.**

How you do this is up to you (command line, VS Code, GitHub Desktop, etc.). Using Git
is part of the exercise.

## Commit as you go

We read your commit history, so please commit regularly rather than once at the end.
For example, commit after each part, or whenever something starts working. Small,
honest commits with short messages ("Import skips unknown reporters") are perfect.
Work-in-progress and dead ends are fine. Please don't squash or rewrite history.
Push your branch to GitHub as you go, so your work is backed up.

## Handing it in

When you're done, open a **pull request** from your branch into `main`. Give it a clear
title, and use the description to summarize what you built and anything that's
unfinished. Then send us the link. Don't merge it; we'll review it there.

## First run

From the folder you cloned into:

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
