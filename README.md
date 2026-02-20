# TodoApp (Console)

Simple C# console todo application using EF Core + SQLite. Supports create, edit, complete, delete, and list tasks.

Prerequisites
- .NET 7 SDK or newer

Run

1. Restore packages:

```
dotnet restore
```

2. Run the app:

```
dotnet run --project TodoApp.csproj
```

Notes
- The app uses a local SQLite database file named `todo.db` created in the project folder.
- No migrations are required; the app calls `EnsureCreated()` on startup.
