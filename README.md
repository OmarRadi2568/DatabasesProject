# GCAIMP

**GIU Curriculum and Academic Innovation Management Platform.** A university databases course project in two parts:

- **Milestone 2:** a SQL Server database (51 tables, about 120 stored procedures and table-valued functions) in `DatabasesProject/`.
- **Milestone 3:** an ASP.NET Core MVC website on top of that database, in `GCAIMP UI/`.

## Repository layout

```
Whole Project/
├── DatabasesProject/          SQL Server scripts (Milestone 2)
│   ├── tables.sql             schema
│   ├── procedures.sql         stored procedures and table-valued functions
│   ├── Insertions.sql         seed data
│   └── executions.sql         sample calls (also exercise the procedures)
├── GCAIMP UI/
│   ├── GCAIMP UI.slnx         solution
│   └── GCAIMP UI/             the web app (.NET 11, root namespace GCAIMP_UI)
├── tests/test-cases/          manual black-box test cases (no automated tests)
│   ├── general-component.md
│   └── component-3.md
└── GCAIMP test members.txt    seeded accounts and which to use for what
```

The SQL scripts contain no `USE` statements, so they run against whichever database you pass to `sqlcmd`.

## Requirements

- .NET 11 SDK
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) and the `sqlcmd` tool

## Setup

Run from `Whole Project/`. The `-I` flag (QUOTED_IDENTIFIER ON) is required. Without it, inserts into tables with filtered indexes fail and the scripts stop part-way.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "CREATE DATABASE [GCAIMP]"
foreach ($f in 'tables','procedures','Insertions','executions') {
  sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d GCAIMP -I -i "DatabasesProject\$f.sql"
}
```

## Run

```powershell
dotnet build "GCAIMP UI\GCAIMP UI"
dotnet run --project "GCAIMP UI\GCAIMP UI" --urls http://localhost:5080
```

Then open <http://localhost:5080>.

The app reads `ConnectionStrings:Default` from `appsettings.json` (LocalDB database `GCAIMP`). To use another database without editing the file:

```powershell
$env:ConnectionStrings__Default='Server=(localdb)\MSSQLLocalDB;Database=GCAIMP_Clean;Integrated Security=true;TrustServerCertificate=true'
```

Stop a running copy of the site before rebuilding. It locks `bin/.../GCAIMP UI.exe` and the build fails with MSB3027.

## Sign-in

- **System Admin:** member 18, `amr.shawky@giu-demo.edu` / `Admin2026`.
- **Other seeded members:** `Welcome2026`. Every member is sent to *Change password* at first login.
- If the database has no System Admin yet, `/Account/Register` accepts the first one, but only with the setup code `Setup:AdminCode` from `appsettings.Development.json`.

`GCAIMP test members.txt` lists all 18 seeded members with roles and faculties, and says which to use for each feature.

## Roles and features

Each role sees only its own menu links. Other roles get *Access denied*.

| Role | Area | What it does |
|---|---|---|
| Any signed-in member | Account | Profile, profile picture (JPEG or PNG, up to 2 MB), change password |
| Any signed-in member | Notifications | "My notifications": decisions on your proposals and initiatives and announcements for your role, newest first, All / Unread, mark one or all as read |
| System Admin | Members | Find members, view details, set status, reset password, add members, assign Instructor or Teaching Assistant roles, register other admins |
| System Admin | Academic structure | List and add programs and courses (Core or Elective), list offerings per semester, create offerings and assign teaching assistants (current and future semesters only) |
| Instructor | Teaching | "My course offerings": the offerings you teach, per semester |
| Teaching Assistant | Teaching | "Supported offerings": the offerings you support, grouped by semester, newest first |
| Instructor | Proposals | Submit a modification proposal, list your own, view its history, revise it |
| Instructor | Learning outcomes | "My courses" (courses you teach now or next): add and edit their ILOs, map an ILO to a PLO, list your mappings with their status. "My offerings" (any semester): record ILO assessments and list them per offering. "Unmet assessments": add or edit a corrective action and see the trend of an ILO over semesters |
| Curriculum Reviewer | Reviews | List pending proposals (optionally by program), record a decision |
| Curriculum Reviewer | Accreditation | For your faculty's programs: list accreditation reviews, open a review, update its status, decision and submission date (a decision only when Completed; Completed is final), attach the program's approved mappings and view the accreditation pack |
| Curriculum Reviewer | Outcomes review | For your faculty's programs: approve or reject pending ILO-to-PLO mappings, curriculum map (matrix or table, with a coverage summary), uncovered PLOs, PLO attainment per semester |
| Dean | Approvals | Decide on pending proposals, approve curriculum versions, "Faculty dashboard" of your faculty per semester |
| Instructor | Innovation | Register an innovation initiative (with its type) for an offering you teach now or next, "My initiatives": add milestones, mark them completed or change their status, upload evidence (file or link), request dean approval, track progress and the approval history |
| Dean | Approvals | "Faculty initiatives": approve, reject, return for revision or escalate your faculty's initiatives (comments required except for Approve); "Schedule training" for an Approved or Under Review tool |
| Any signed-in member | Training | "Upcoming sessions" of a tool (Full sessions marked), session details (deans also see who registered), register; "My trainings": upcoming registrations (cancel until the day before), attended sessions and mandatory training still needed |
| University Management | University | Decide on escalated proposals, broadcast an announcement to every member of a role, "University dashboard" per semester, "Tool adoption" |

## Architecture

- **Data access is mixed on purpose.**
  - `Services/ProcedureRunner` calls the Milestone 2 stored procedures with ADO.NET. `ExecAsync` runs a procedure and `SelectAsync` runs `SELECT * FROM fn(...)` for table-valued functions, and `ScalarAsync` runs `SELECT dbo.fn(...)` for scalar functions such as `GetPLOAttainment`.
  - Every procedure returns a `ConfirmationMessage` column. A call succeeds when the message contains "successfully".
  - SQL errors are logged and replaced by a generic message. Users never see exception text.
  - `Models/GcaimpContext` (EF Core, scaffolded) is used only for plain table reads such as lookups and dropdowns.
  - All writes go through procedures.
- **Credentials** live on `Academic_Member` (`PasswordHash`, `MustChangePassword`, `IsSystemAdmin`, `ProfilePicturePath`). `PasswordService` writes salted PBKDF2 hashes (`v1.<iter>.<salt>.<key>`).
- **Authentication** uses cookie auth with a server-side ticket store, so logout really ends the session and restarting the app logs everyone out.
  - Every request re-reads the member. It signs them out if the account is no longer Active or the password changed.
  - Failed logins and wrong setup codes are throttled.
  - Security headers are added in middleware.
- **Views** use Bootstrap restyled by `wwwroot/css/site.css`. Every action shows a success message, or a failure message with the reason and the step to fix it. Nothing changes in the database on failure.

## Testing

There is no automated test project. Test cases are written by hand in `tests/test-cases/`, and `GCAIMP test members.txt` says which account to use for each case.
