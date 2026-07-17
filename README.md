# MSSQLBackupTool

**A Windows desktop utility for automated, scheduled backups of Microsoft SQL Server databases — built in C# / .NET 8 (WinForms).**

---
## Remarks
By default passwords won't be saved by "Save Config" button, that's intended.
Make sure that if you alter the application to your needs you need to store your password properly and not in plain text !
---
## Overview

MSSQLBackupTool is a standalone WinForms application that connects to any SQL Server instance, lists its user databases, and lets the user select which ones to back up — either on demand or on a recurring schedule. Each backup run is compressed into a single archive and optionally cleaned up automatically, with all user preferences persisted between sessions.

Built as a self-contained tool with no external dependencies beyond the .NET runtime and SQL Server itself.

---

## Key Features

- **Live database discovery** — connects via `Microsoft.Data.SqlClient` and lists all user databases (system databases excluded), sorted by size, with real-time size reporting.
- **Selective, multi-database backups** — checkbox-driven selection in a `ListView`; users choose exactly which databases to back up in a given run.
- **Native SQL Server backups** — uses `BACKUP DATABASE` via ADO.NET, compatible across all SQL Server editions/versions (including Express).
- **Scheduled automation** — a configurable interval timer triggers unattended backup runs, with a live countdown to the next scheduled run.
- **Per-run compression** — after a run completes, the entire backup folder is compressed into a single `.zip` archive using `System.IO.Compression` (no external tools required), with optional automatic cleanup of the original `.bak` files.
- **Live progress feedback** — per-database status tracking (Queued → Backing up → Done/Failed) and a real-time log panel streaming SQL Server's own backup progress output.
- **Persistent user settings** — connection details, backup folder, compression preferences, and schedule interval are saved automatically (and on demand) to a local JSON settings file, so the app remembers configuration between sessions.
- **Quality-of-life UX** — direct "open backup folder" access, one-click log clearing, and post-run folder opening.

---

## Tech Stack

| Layer | Technology |
|---|---|
| UI | C# / WinForms (.NET 8) |
| Database access | `Microsoft.Data.SqlClient` (ADO.NET) |
| Compression | `System.IO.Compression` |
| Persistence | `System.Text.Json` (local settings file) |
| Concurrency | `async`/`await`, `System.Windows.Forms.Timer` |

---

## Architecture

The application is organized around a clean separation between UI and services:

```
MSSQLBackupTool/
  MainForm.cs / MainForm.Designer.cs   — UI and orchestration
  Services/
    SqlBackupService.cs                — database discovery + BACKUP DATABASE execution
    CompressionService.cs              — zip compression of backup output
    SettingsService.cs                 — settings persistence (load/save)
  Models/
    DatabaseItem.cs                    — database list-view model
    AppSettings.cs                     — persisted user preferences
```

Backup and compression operations run asynchronously off the UI thread, with progress relayed back to the log panel via `IProgress<string>`, keeping the interface responsive during long-running operations.
---

## Todo
Integrate MEGA API to allow uploads.


