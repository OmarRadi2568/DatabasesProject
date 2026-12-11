using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 5, Dashboards & Reporting:
/// (a) Deans view their own faculty's dashboard for a semester (GetFacultyDashboard, plus GetApprovalTurnaround);
/// (b) University Management view the university-wide dashboard for a semester (GetUniversityDashboard,
///     plus GetAccreditationOverview and GetInitiativeStatsByType);
/// (c) University Management view how widely each tool has been adopted (GetToolAdoptionReport).
/// The semester picker lists every semester and starts on the current one (C5-12).</summary>
[Authorize]
public class DashboardsController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly SemesterService _semesters;

    public DashboardsController(GcaimpContext db, ProcedureRunner proc, SemesterService semesters)
    {
        _db = db;
        _proc = proc;
        _semesters = semesters;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Resolves the chosen semester (or the current one) and fills the picker. Null when no semester exists.</summary>
    private async Task<Semester?> PickSemesterAsync(int? semesterId)
    {
        var all = await _semesters.AllAsync();
        Semester? chosen = null;
        if (semesterId is not null)
        {
            chosen = all.FirstOrDefault(s => s.SemesterId == semesterId);
            if (chosen is null)
                ViewData["Error"] = $"Semester {semesterId} does not exist, so the current semester is shown instead. Choose a semester from the list.";
        }
        chosen ??= SemesterService.Current(all);
        ViewBag.Semesters = SemesterService.Options(all, onlyOpen: false);
        ViewBag.Semester = chosen;
        return chosen;
    }

    private static int Int(object? v) => v is null ? 0 : Convert.ToInt32(v);
    private static decimal? Dec(object? v) => v is null ? null : Convert.ToDecimal(v);

    // =====================================================================
    // (a) Faculty dashboard (Dean)
    // =====================================================================

    [HttpGet, Authorize(Roles = "Dean")]
    public async Task<IActionResult> Faculty(int? semesterId)
    {
        var faculty = await _db.Faculties.FirstOrDefaultAsync(f => f.DeanId == Me);
        if (faculty is null)
        {
            ViewData["Error"] = "You are not the dean of any faculty yet, so there is no faculty dashboard to show. Ask a System Admin to set you as the dean of your faculty.";
            return View((FacultyDashboardVm?)null);
        }
        var semester = await PickSemesterAsync(semesterId);
        if (semester is null) return View((FacultyDashboardVm?)null);

        var row = (await _proc.SelectAsync("GetFacultyDashboard", new { FacultyID = faculty.FacultyId, SemesterID = semester.SemesterId })).First;
        var turnaround = (await _proc.ScalarAsync("GetApprovalTurnaround", new { FacultyID = faculty.FacultyId })).First?["Value"];
        if (row is null)
            ViewData["Error"] = "The dashboard could not be loaded. Try again; if it keeps failing, contact the site administrator.";

        return View(new FacultyDashboardVm
        {
            Faculty = faculty.FacultyName,
            Semester = SemesterService.Label(semester),
            ActiveInitiatives = Int(row?["ActiveInitiatives"]),
            PendingApprovals = Int(row?["PendingApprovals"]),
            OverdueMilestones = Int(row?["OverdueMilestones"]),
            PercentMet = Dec(row?["PercentAssessmentsMetTarget"]),
            TurnaroundDays = turnaround is null ? null : Convert.ToInt32(turnaround),
        });
    }

    // =====================================================================
    // (b) University-wide dashboard (University Management)
    // =====================================================================

    [HttpGet, Authorize(Roles = "Management")]
    public async Task<IActionResult> University(int? semesterId)
    {
        var semester = await PickSemesterAsync(semesterId);
        if (semester is null) return View((UniversityDashboardVm?)null);

        var rows = (await _proc.SelectAsync("GetUniversityDashboard", new { SemesterID = semester.SemesterId })).Rows
            .Select(r => new UniversityRow(r["Faculty"] as string ?? "",
                Int(r["Draft"]), Int(r["PendingApproval"]), Int(r["Approved"]), Int(r["Rejected"]), Int(r["ReturnedForRevision"]),
                Int(r["Escalated"]), Int(r["InProgress"]), Int(r["Completed"]), Dec(r["ApprovalRate"]) ?? 0, Dec(r["AverageFeedbackRating"])))
            .OrderBy(r => r.Faculty).ToList();

        return View(new UniversityDashboardVm
        {
            Semester = SemesterService.Label(semester),
            Rows = rows,
            Accreditation = (await _proc.SelectAsync("GetAccreditationOverview")).Rows,
            StatsByType = (await _proc.SelectAsync("GetInitiativeStatsByType")).Rows,
        });
    }

    // =====================================================================
    // (c) Tool adoption (University Management)
    // =====================================================================

    [HttpGet, Authorize(Roles = "Management")]
    public async Task<IActionResult> Tools()
    {
        var rows = (await _proc.SelectAsync("GetToolAdoptionReport")).Rows
            .Select(r => new ToolRow(r["Tool"] as string ?? "", Int(r["NumberOfInitiatives"]), Int(r["NumberOfFaculties"]), Int(r["NumberOfTrainedMembers"])))
            .OrderByDescending(t => t.Initiatives).ThenByDescending(t => t.TrainedMembers).ThenBy(t => t.Tool)
            .ToList();
        return View(rows);
    }
}
