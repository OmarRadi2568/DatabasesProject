# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

GCAIMP (GIU Curriculum and Academic Innovation Management Platform), a university databases course project.
- **Milestone 2:** the SQL Server database, in `DatabasesProject/`.
- **Milestone 3:** an ASP.NET Core MVC site on top of it, in `GCAIMP UI/GCAIMP UI/`.

The assignment PDFs (Milestone 2 and Milestone 3) are not in the repository. `plan.md` holds the Component 1 plan (Academic Structure & Course Offerings, decisions D1-D18) then the Component 2 plan (Learning Outcomes & Assessment, decisions C2-1 to C2-18) and the Component 5 plan (Notifications, Accreditation & Dashboards, decisions C5-1 to C5-14) and the Component 4 plan (Innovation Initiatives & Training, decisions C4-1 to C4-15), with their progress in tick boxes. Keep it updated when finishing work.

Layout:
- `DatabasesProject/`: `tables.sql`, `procedures.sql` (procedures and table-valued functions), `Insertions.sql` (seed data), `executions.sql` (sample calls). No `USE` statements: they run against whichever database you pass.
- `GCAIMP UI/GCAIMP UI/`: the web app (.NET 11, `RootNamespace` `GCAIMP_UI`). The solution file is `GCAIMP UI/GCAIMP UI.slnx`.
- `tests/test-cases/`: manual black-box test cases, one file per component: `general-component.md`, `component-1.md`, `component-2.md`, `component-3.md`, `component-4.md`, `component-5.md`. There is no automated test project.

## Hooks and protected folders (`claude/.claude/`)

These live in `claude/.claude/`, not `.claude/`, so Claude Code does not load them: the hooks and agents below are not active until that folder is moved to `.claude/`. `.claude/` holds only `launch.json` (runs the site on `GCAIMP_Clean` at port 5080).

- `hooks/ProtectedFolders.cs` (PreToolUse) makes `DatabasesProject/` and `tests/test-cases/` read-only. It also blocks shell commands that mention those paths together with anything that looks like a write. Read them with the Read, Grep and Glob tools. Only the `test-case-writer` subagent may write in `tests/test-cases/`. Changing SQL needs the user to remove `DatabasesProject` from the `Protected` array first, then put it back.
- `hooks/CompileChecker.cs` (PostToolUse) runs `dotnet build` on the owning project after every edit to `.cs`, `.cshtml`, `.razor` or `.csproj`, and reports compile errors. A running copy of the site locks `bin/.../GCAIMP UI.exe` and makes this build fail with MSB3027. Stop it before editing.
- Agents:
  - `test-case-writer`: black-box cases from specs only. It must never read `.cs`, `.cshtml` or `procedures.sql`.
  - `portal-researcher`: UI benchmarks from real university portals.

## Commands

```powershell
# Build / run (from the repo root). The app reads ConnectionStrings:Default (appsettings.json -> LocalDB database GCAIMP).
dotnet build "GCAIMP UI\GCAIMP UI"
dotnet run --project "GCAIMP UI\GCAIMP UI" --urls http://localhost:5080

# Point a run at another database without editing appsettings:
$env:ConnectionStrings__Default='Server=(localdb)\MSSQLLocalDB;Database=GCAIMP_Clean;Integrated Security=true;TrustServerCertificate=true'

# Build a fresh database. -I (QUOTED_IDENTIFIER ON) is REQUIRED: without it, inserts into tables with
# filtered indexes fail and the scripts stop part-way.
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "CREATE DATABASE [GCAIMP_Clean]"
foreach ($f in 'tables','procedures','Insertions','executions') { sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d GCAIMP_Clean -I -i "DatabasesProject\$f.sql" }
```

With go-sqlcmd (the `winget` `Microsoft.Sqlcmd` package) `(localdb)\MSSQLLocalDB` does not resolve: run `SqlLocalDB info MSSQLLocalDB`, and pass its "Instance pipe name" (`np:\\.\pipe\LOCALDB#...\tsql\query`) to `-S` instead.

Seed logins (from `Insertions.sql` and `executions.sql`):
- System Admin: member 18, `amr.shawky@giu-demo.edu` / `Admin2026`.
- Seeded members: `Welcome2026`, and they must change it at first login.

`executions.sql` suspends member 15 and then re-activates them, so all 18 seeded members end Active.

Component 1 rules use today's date: offerings and TA assignments are refused for semesters whose `EndDate` has passed, and `Services/SemesterService` picks the current semester the same way. So `executions.sql` step 1.18 (an offering in Winter 2026/2027) fails once that semester ends on 2027-01-31.

## Architecture (web app)

**Data access is deliberately mixed:**
- `Services/ProcedureRunner` calls the Milestone 2 stored procedures with ADO.NET:
  - `ExecAsync`: `EXEC` a procedure.
  - `SelectAsync`: `SELECT * FROM fn(@args)`, for table-valued functions such as `ViewMemberInfo` and `ViewMyProfile`.
  - `ScalarAsync`: `SELECT dbo.fn(@args) AS Value`, for scalar functions such as `GetPLOAttainment`.
  - Every procedure returns a `ConfirmationMessage` column. `ProcResult.Succeeded` is true when that message contains "successfully".
  - New IDs come back as columns, for example `NewMemberID`.
  - SQL exceptions are logged and replaced by a generic message. Never show `ex.Message` to users.
- `Models/GcaimpContext` (EF Core, scaffolded from the database) is used only for plain table reads: lookups, counts and dropdowns.
- Writes go through procedures (milestone rule). The milestone allows only a few new procedures: `RegisterSystemAdmin`, `LoginUser`, `LogoutUser`, `SetMemberPassword`, `UpdateProfilePicture`. A missing input or output is fixed in the existing procedure.

**Credentials** live on `Academic_Member`:
- Columns: `PasswordHash`, `MustChangePassword`, `IsSystemAdmin` and `ProfilePicturePath`.
- `Services/PasswordService` writes salted PBKDF2 hashes in the format `v1.<iter>.<salt>.<key>`. It also generates the 10-character first passwords, which admins see once through `TempData["GeneratedPassword"]`.

**Authentication** (`Program.cs`, `Services/SecurityServices.cs`):
- **Sessions:** cookie auth (`GCAIMP.Auth`) with a server-side `MemoryTicketStore`. The cookie holds only a key, so logout really ends the session, and restarting the app logs everyone out.
- **Sign-in:** always through `AuthSession.SignInAsync` / `RefreshAsync`, which add the role claims and a `pwstamp` claim (a fingerprint of the password hash).
- **Every request:** `OnValidatePrincipal` re-reads the member. It signs them out with a TempData message if the account is no longer Active or `pwstamp` no longer matches. After changing your own password, call `RefreshAsync` with the new hash, or you sign yourself out.
- **Roles:** come from `LoginUser`, plus `SystemAdmin` when `IsSystemAdmin` is set. `MembersController` and `AcademicController` (Component 1: programs, courses, offerings, TA assignment) are `[Authorize(Roles = "SystemAdmin")]`. `TeachingController` has `MyOfferings` (Instructor) and `SupportedOfferings` (TeachingAssistant). Component 2: `OutcomesController` (Instructor; ILOs, mappings, assessments, corrective actions; split into `OutcomesController.cs` and `OutcomesController.Assessments.cs`) and `OutcomeReviewController` (CurriculumReviewer; own-faculty programs only). Their ownership and business rules are checked in C# before the procedure runs (`Services/OutcomeQueries`). Component 5: `NotificationsController` (every member: `Index`, `MarkRead`, `MarkAllRead`; `Broadcast` is Management only), `AccreditationController` (CurriculumReviewer; own-faculty programs only) and `DashboardsController` (`Faculty` for Dean, `University` and `Tools` for Management). Decision notifications are created inside the decision procedures (`NotifyApprovalDecision @Silent = 1`), not by the site. Component 4: `InitiativesController` (Instructor; submitter-only initiatives, milestones, evidence files in `wwwroot/uploads/evidence/`, approval requests; rules in `Services/InitiativeQueries` and C#), `InitiativeDecisionsController` (Dean; own-faculty initiatives) and `TrainingController` (every member; `Schedule` is Dean only). Rules that compare with today's date (C4-1) are checked in C# only, never in the procedures, so `executions.sql` runs on any date.
- **Forced change:** an inline middleware sends anyone with `MustChangePassword=1` to `/Account/ChangePassword`.
- **Throttling:** `AttemptThrottle` (`IMemoryCache`) limits failed logins per e-mail (10 per 15 minutes) and wrong setup codes per IP (30 per 15 minutes).
- **Security headers** are added in middleware.
- **Login order:** check the password before revealing the account status.

**System Admin registration** (`AccountController.Register`) has three modes, chosen on both GET and POST:
- **FirstAdmin:** no admin exists yet. Visitors may register, but only with the setup code `Setup:AdminCode` from `appsettings.Development.json`, compared after trimming and case-sensitively.
- **ByAdmin:** a logged-in admin registers another admin, who gets a generated password and must change it.
- **Closed:** everyone else is refused.

**Views:**
- `_Layout.cshtml` draws the sidebar (role-based links) and a page `<h1>` from `ViewData["Title"]`. Views that draw their own header set `ViewData["OwnHeader"] = true` (Home, Members/Details).
- `_Alerts.cshtml` shows `TempData`/`ViewData` keys `"Success"` and `"Error"`. The layout already renders it on signed-in pages, so a view must not render it again. Guest pages (Login, first-admin Register) render it themselves.
- Styling is Bootstrap restyled by `wwwroot/css/site.css`. Its theme tokens are in `:root`: ink sidebar, warm page, teal accent, Space Grotesk and Inter from Google Fonts.
- Icons come from `Services/Icons.Get("name")`. The logo is `wwwroot/img/gcaimp-logo.jpg`, a 256 px copy of `Views/Icon.jpg`.
- Profile pictures go to `wwwroot/uploads/` with GUID file names. They must be complete JPEG or PNG files: start signature and end-of-image marker, at most 2 MB. The old file is deleted.

## Milestone 3 rules the site must keep

- Every action shows a success message, or a failure message with the reason and the step to fix it. Nothing changes in the database on failure.
- Pages are reached through links and menus, not by typing URLs. Each role sees only its own links, and wrong roles get Access denied.
- Use the Milestone 2 procedures and functions. Fix a procedure that is missing an input or output the site needs.
