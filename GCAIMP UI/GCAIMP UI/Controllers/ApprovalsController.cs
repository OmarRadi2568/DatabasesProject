using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 3, Approvals a-c: deans see what awaits them, decide on proposals and approve curriculum versions.</summary>
[Authorize(Roles = "Dean")]
public class ApprovalsController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly ProposalQueries _queries;

    public ApprovalsController(GcaimpContext db, ProcedureRunner proc, ProposalQueries queries)
    {
        _db = db;
        _proc = proc;
        _queries = queries;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ---------- A-a: proposals and initiatives awaiting my decision ----------

    [HttpGet]
    public async Task<IActionResult> Pending()
    {
        ViewBag.FacultyName = await _db.Faculties.Where(f => f.DeanId == Me).Select(f => f.FacultyName).FirstOrDefaultAsync();
        var rows = (await _proc.SelectAsync("ViewFacultyPendingApprovals", new { DeanID = Me })).Rows
            .OrderBy(r => r["SubmissionDate"] as DateTime?).ToList();
        return View(rows);
    }

    // ---------- A-b: approve, reject or return a proposal ----------

    [HttpGet]
    public async Task<IActionResult> Decide(int id)
    {
        var details = await _queries.LoadAsync(id);
        if (details is null || !await _queries.InDeanFacultyAsync(id, Me)) return NotFoundRedirect(id);
        if (details.Status != "Awaiting Dean")
        {
            TempData["Error"] = $"Proposal #{id} is no longer awaiting your decision (current status: {details.Status}). Choose another item from this list.";
            return RedirectToAction(nameof(Pending));
        }
        ViewBag.Details = details;
        return View(new DecisionVm { ItemId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(DecisionVm vm)
    {
        var details = await _queries.LoadAsync(vm.ItemId);
        if (details is null || !await _queries.InDeanFacultyAsync(vm.ItemId, Me)) return NotFoundRedirect(vm.ItemId);

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("DecideOnProposal", new
            {
                ProposalID = vm.ItemId,
                DeanID = Me,
                Decision = vm.Decision,
                Comments = string.IsNullOrWhiteSpace(vm.Comments) ? null : vm.Comments.Trim(),
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"Your decision \"{vm.Decision}\" on proposal #{vm.ItemId} was recorded successfully, and the proposer was notified.";
                return RedirectToAction(nameof(Pending));
            }
            ViewData["Error"] = $"Decision not recorded: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Decision not recorded: correct the fields marked below and try again.";
        }
        ViewBag.Details = details;
        return View(vm);
    }

    // ---------- A-c: approve a curriculum version, making it active ----------

    [HttpGet]
    public async Task<IActionResult> Versions()
    {
        var faculty = await _db.Faculties.Where(f => f.DeanId == Me)
            .Select(f => new { f.FacultyId, f.FacultyName }).FirstOrDefaultAsync();
        ViewBag.FacultyName = faculty?.FacultyName;

        var programs = faculty is null ? new List<ProgramVersionsVm>() : await _db.Programs
            .Where(p => p.FacultyId == faculty.FacultyId)
            .OrderBy(p => p.ProgramName)
            .Select(p => new ProgramVersionsVm
            {
                ProgramId = p.ProgramId,
                ProgramName = p.ProgramName,
                Active = p.CurriculumVersions.Where(v => v.VersionStatus == "Active")
                    .Select(v => v.VersionLabel + " (" + v.AcademicYear + ")").FirstOrDefault(),
                Drafts = p.CurriculumVersions.Where(v => v.VersionStatus == "Draft")
                    .OrderBy(v => v.AcademicYear)
                    .Select(v => new DraftVersionVm(v.VersionLabel, v.AcademicYear, v.EffectivePeriod,
                        v.VersionCourses.Count))
                    .ToList(),
            })
            .ToListAsync();
        return View(programs);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveVersion(int programId, string versionLabel, string academicYear)
    {
        var result = await _proc.ExecAsync("ApproveCurriculumVersion", new
        {
            ProgramID = programId,
            VersionLabel = versionLabel,
            AcademicYear = academicYear,
            DeanID = Me,
        });
        if (result.Succeeded)
            TempData["Success"] = $"Curriculum version {versionLabel} ({academicYear}) was approved successfully and is now the active version; the previous active version was archived.";
        else
            TempData["Error"] = $"Version not approved: {result.Message}";
        return RedirectToAction(nameof(Versions));
    }

    private IActionResult NotFoundRedirect(int id)
    {
        TempData["Error"] = $"Proposal {id} was not found among your faculty's proposals. Choose an item from Awaiting my decision.";
        return RedirectToAction(nameof(Pending));
    }
}
