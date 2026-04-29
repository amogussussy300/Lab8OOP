# SQLApp — Lab 8 (RSS + SQLite + MySQL)

WinForms app: downloads an RSS feed, parses XML, displays items, and persists them to either **SQLite** (base task) or **MySQL/MariaDB via XAMPP** (complicated task +4). Backend is selected at runtime via radio buttons.

## Quick install (fresh Windows machine)

```powershell
# Run PowerShell as Administrator
git clone <this-repo-url> SQLApp
cd SQLApp
Set-ExecutionPolicy -Scope Process Bypass -Force
.\install.ps1
```

The script installs:
- .NET 8 SDK (via winget)
- XAMPP 8.2 with MariaDB/MySQL (via winget) at `C:\xampp`
- Starts MySQL on port 3306
- Restores NuGet packages and builds the project

## Run

```powershell
dotnet run --project SQLApp\SQLApp.csproj
```

Or open `SQLApp.sln` in Visual Studio 2022 and press F5.

## Usage

1. Enter an RSS URL (default: `https://lenta.ru/rss/news`).
2. Click **Load** — fetches feed, shows raw XML, populates the grid.
3. Pick a backend: **SQLite** (zero setup) or **MySQL (XAMPP)** (needs MySQL running).
4. **Save to DB** — wipes old rows, inserts current feed.
5. **Load from DB** — re-reads the table to confirm persistence.

## Database schema (same on both backends)

| Column      | Type                    |
|-------------|-------------------------|
| Id          | INTEGER PRIMARY KEY (auto) |
| Title       | TEXT                    |
| Link        | TEXT                    |
| Description | TEXT                    |
| PubDate     | TEXT                    |

- **SQLite**: file `dataBase.db` is auto-created next to the exe.
- **MySQL**: database `rss`, table `News` are auto-created on first save. Connection string in `SQLApp/Form1.cs:18` (`localhost:3306`, user `root`, no password — XAMPP defaults).

## Manual MySQL control

If MySQL isn't running, open `C:\xampp\xampp-control.exe` (run as Administrator) and click **Start** next to MySQL. phpMyAdmin lives at `http://localhost/phpmyadmin` once Apache is also started.
