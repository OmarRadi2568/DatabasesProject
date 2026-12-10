using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 3, Modification Proposals a-c: instructors submit, follow and revise their proposals.</summary>
[Authorize(Roles = "Instructor")]
public class ProposalsController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly ProposalQueries _queries;
    private readonly IMemoryCache _cache;

    public ProposalsController(GcaimpContext db, ProcedureRunner proc, ProposalQueries queries, IMemoryCache cache)
    {
        _db = db;
        _proc = proc;
        _queries = queries;
        _cache = cache;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ---------- P-a: submit a proposal ----------

    [HttpGet]
    public async Task<IActionResult> Submit()
    {
        var vm = new SubmitProposalVm();
        await LoadListsAsync(vm);
        return View(vm);
    }

    /// <param name="refresh">Set when a program, version or course was changed: reload the dependent lists only.</param>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(SubmitProposalVm vm, string? refresh)
    {
        if (refresh != null)
        {
            ModelState.Clear();
            await LoadListsAsync(vm);
            return View(vm);
        }

        // The same form sent twice within a few seconds (double-click, double submit) creates one proposal only.
        string formToken = Request.Form["__RequestVerificationToken"].ToString();
        string dupKey = $"submit:{Me}:{formToken}";
        if (formToken.Length > 0 && _cache.TryGetValue(dupKey, out int earlierId))
        {
            TempData["Error"] = $"This form was already submitted a moment ago, so it was not saved twice. Your proposal is #{earlierId}.";
            return RedirectToAction(nameof(History), new { id = earlierId });
        }

        (string? label, string? year) = SplitVersion(vm.VersionKey);
        // D5: the type must be exactly one of the four listed values (no case or spacing variants).
        if (vm.ModificationType != null && !SubmitProposalVm.Types.Contains(vm.ModificationType, StringComparer.Ordinal))
            ModelState.AddModelError(nameof(vm.ModificationType), "Choose one of the listed types: Content Update, Semester Change, Course Addition or Prerequisite Change.");
        // Course codes are stored as listed (upper case, no spaces).
        vm.CourseCode = Clean(vm.CourseCode)?.ToUpperInvariant();
        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("SubmitModificationProposal", new
            {
                ProposerID = Me,
                Title = vm.Title.Trim(),
                Rationale = Clean(vm.Rationale),
                ModificationType = vm.ModificationType,
                CurrentStateSummary = Clean(vm.CurrentStateSummary),
                ProposedStateSummary = Clean(vm.ProposedStateSummary),
                CourseCode = Clean(vm.CourseCode),
                ProgramID = vm.ProgramId,
                VersionLabel = label,
                AcademicYear = year,
                AssessmentID = vm.AssessmentId,
            });
            if (result.Succeeded)
            {
                int id = result.Get<int>("NewProposalID");
                if (formToken.Length > 0) _cache.Set(dupKey, id, TimeSpan.FromSeconds(10));
                TempData["Success"] = $"Proposal \"{vm.Title.Trim()}\" was submitted successfully (ID {id}). It now waits for a curriculum reviewer.";
                return RedirectToAction(nameof(History), new { id });
            }
            ViewData["Error"] = $"Proposal not submitted: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Proposal not submitted: some fields need attention. Correct the fields marked below and submit again.";
        }

        await LoadListsAsync(vm);
        return View(vm);
    }

    // ---------- P-b: my proposals and their approval history ----------

    [HttpGet]
    public async Task<IActionResult> Mine() => View(await _queries.ListMineAsync(Me));

    [HttpGet]
    public async Task<IActionResult> History(int id)
    {
        var vm = await _queries.LoadAsync(id);
        if (vm is null || vm.ProposerId != Me)
        {
            TempData["Error"] = $"Proposal {id} was not found among your proposals. Choose one from My proposals.";
            return RedirectToAction(nameof(Mine));
        }

        // The history itself comes from the Milestone 2 function (owner-checked).
        var rows = await _proc.SelectAsync("ViewProposalStatus", new { ProposalID = id, ProposerID = Me });
        vm.History = rows.Rows
            .Select(r => new HistoryRow(
                Convert.ToInt32(r["ApprovalID"]),
                r["Decision"]?.ToString() ?? "",
                r["DecisionLevel"]?.ToString() ?? "",
                r["Approver"]?.ToString() ?? "",
                r["DecisionDate"] is DateTime d ? DateOnly.FromDateTime(d) : default,
                r["Comments"]?.ToString()))
            .OrderBy(h => h.ApprovalId)
            .ToList();
        return View(vm);
    }

    // ---------- P-c: revise a proposal returned for revision ----------

    [HttpGet]
    public async Task<IActionResult> Revise(int id)
    {
        var details = await _queries.LoadAsync(id);
        if (details is null || details.ProposerId != Me)
        {
            TempData["Error"] = $"Proposal {id} was not found among your proposals. Choose one from My proposals.";
            return RedirectToAction(nameof(Mine));
        }
        if (!details.CanRevise)
        {
            TempData["Error"] = $"Proposal {id} cannot be revised now: its status is \"{details.Status}\". Only a proposal returned for revision can be revised, until a reviewer decides on it again.";
            return RedirectToAction(nameof(History), new { id });
        }
        return View(ToReviseVm(details, null));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Revise(ReviseProposalVm vm)
    {
        var details = await _queries.LoadAsync(vm.ProposalId);
        if (details is null || details.ProposerId != Me)
        {
            TempData["Error"] = $"Proposal {vm.ProposalId} was not found among your proposals. Choose one from My proposals.";
            return RedirectToAction(nameof(Mine));
        }

        if (string.IsNullOrWhiteSpace(vm.Rationale) && string.IsNullOrWhiteSpace(vm.ProposedStateSummary))
            ModelState.AddModelError("", "Enter the rationale or the proposed state (or both).");

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("ReviseModificationProposal", new
            {
                ProposalID = vm.ProposalId,
                ProposerID = Me,
                Rationale = Clean(vm.Rationale),
                ProposedStateSummary = Clean(vm.ProposedStateSummary),
            });
            if (result.Succeeded)
            {
                TempData["Success"] = "Proposal revised successfully. It goes back to the curriculum reviewers.";
                return RedirectToAction(nameof(History), new { id = vm.ProposalId });
            }
            ViewData["Error"] = $"Proposal not revised: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Proposal not revised: correct the fields marked below and save again.";
        }
        return View(ToReviseVm(details, vm));
    }

    // ---------- helpers ----------

    private static ReviseProposalVm ToReviseVm(ProposalDetailsVm d, ReviseProposalVm? posted)
    {
        var lastReturn = d.History.LastOrDefault(h => h.Decision == "Returned for Revision");
        return new ReviseProposalVm
        {
            ProposalId = d.ProposalId,
            Title = d.Title,
            Rationale = posted is null ? d.Rationale : posted.Rationale,
            ProposedStateSummary = posted is null ? d.ProposedStateSummary : posted.ProposedStateSummary,
            ReturnComments = lastReturn?.Comments,
            ReturnedBy = lastReturn is null ? null
                : $"{lastReturn.Approver} ({lastReturn.Level}) on {lastReturn.Date.ToString("d MMM yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-GB"))}",
        };
    }

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private static (string?, string?) SplitVersion(string? key)
    {
        if (string.IsNullOrEmpty(key)) return (null, null);
        int bar = key.IndexOf('|');
        return bar < 0 ? (key, null) : (key[..bar], key[(bar + 1)..]);
    }

    /// <summary>Fills the dropdowns: own-faculty programs, then that program's Active/Draft versions,
    /// that version's courses, and the member's missed-target assessments of the chosen course.</summary>
    private async Task LoadListsAsync(SubmitProposalVm vm)
    {
        int faculty = await _queries.FacultyOfAsync(Me);

        var programs = await _db.Programs.Where(p => p.FacultyId == faculty)
            .OrderBy(p => p.ProgramName)
            .Select(p => new { p.ProgramId, p.ProgramName }).ToListAsync();
        if (vm.ProgramId != null && !programs.Any(p => p.ProgramId == vm.ProgramId)) vm.ProgramId = null;
        ViewBag.Programs = new SelectList(programs, "ProgramId", "ProgramName", vm.ProgramId);

        var versions = vm.ProgramId is null ? new List<SelectListItem>() : await _db.CurriculumVersions
            .Where(v => v.ProgramId == vm.ProgramId && (v.VersionStatus == "Active" || v.VersionStatus == "Draft"))
            .OrderByDescending(v => v.AcademicYear)
            .Select(v => new SelectListItem(v.VersionLabel + " (" + v.AcademicYear + ") - " + v.VersionStatus,
                                            v.VersionLabel + "|" + v.AcademicYear))
            .ToListAsync();
        if (vm.VersionKey != null && !versions.Any(v => v.Value == vm.VersionKey)) vm.VersionKey = null;
        ViewBag.Versions = versions;

        (string? label, string? year) = SplitVersion(vm.VersionKey);
        var courses = label is null ? new List<SelectListItem>() : await _db.VersionCourses
            .Where(c => c.ProgramId == vm.ProgramId && c.VersionLabel == label && c.AcademicYear == year)
            .OrderBy(c => c.CourseCode)
            .Select(c => new SelectListItem(c.CourseCode + " - " + c.CourseCodeNavigation.Title, c.CourseCode))
            .ToListAsync();
        if (vm.CourseCode != null && !courses.Any(c => c.Value == vm.CourseCode)) vm.CourseCode = null;
        ViewBag.Courses = courses;

        var assessments = vm.CourseCode is null ? new List<SelectListItem>() : await (
            from a in _db.OutcomeAssessments
            join o in _db.CourseOfferings on new { a.CourseCode, a.SemesterId, a.SectionId }
                equals new { o.CourseCode, o.SemesterId, o.SectionId }
            where o.InstructorId == Me && a.TargetMet == false && a.CourseCode == vm.CourseCode
            orderby a.AssessmentId
            select new SelectListItem(
                "#" + a.AssessmentId + " " + a.Ilocode + " · " + a.Instrument + " (attained " + a.AttainedValue + " of target " + a.TargetThreshold + ")",
                a.AssessmentId.ToString())).ToListAsync();
        if (vm.AssessmentId != null && !assessments.Any(a => a.Value == vm.AssessmentId.ToString())) vm.AssessmentId = null;
        ViewBag.Assessments = assessments;
    }
}
