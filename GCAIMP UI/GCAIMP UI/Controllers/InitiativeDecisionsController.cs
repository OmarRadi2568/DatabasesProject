using System.Security.Claims;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 4, Innovation Initiatives f: deans approve, reject or return an initiative of their faculty,
/// or escalate it to University Management (C4-7). The decision procedures notify the submitter themselves
/// (NotifyApprovalDecision inside their transaction), so the site sends no notification of its own.</summary>
[Authorize(Roles = "Dean")]
public class InitiativeDecisionsController : Controller
{
    public static readonly string[] Statuses =
        { "Pending Approval", "Draft", "Returned for Revision", "Approved", "Rejected", "Escalated", "In Progress", "Completed" };

    private readonly ProcedureRunner _proc;
    private readonly InitiativeQueries _queries;

    public InitiativeDecisionsController(ProcedureRunner proc, InitiativeQueries queries)
    {
        _proc = proc;
        _queries = queries;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <param name="status">A status from <see cref="Statuses"/>, "All", or empty for Pending Approval.</param>
    [HttpGet]
    public async Task<IActionResult> Index(string? status)
    {
        status = string.IsNullOrEmpty(status) ? "Pending Approval" : status;
        if (status != "All" && !Statuses.Contains(status, StringComparer.Ordinal))
        {
            TempData["Error"] = $"\"{status}\" is not an initiative status. Showing initiatives Pending Approval.";
            status = "Pending Approval";
        }
        ViewBag.Status = status;

        var faculty = await _queries.DeanFacultyAsync(Me);
        ViewBag.FacultyName = faculty?.FacultyName;
        if (faculty is null) return View(new List<FacultyInitiativeRow>());

        var rows = await _proc.SelectAsync("ViewFacultyInitiatives", new { FacultyID = faculty.FacultyId, Status = status == "All" ? null : status });
        var list = rows.Rows.Select(r => new FacultyInitiativeRow(
                Convert.ToInt32(r["InitiativeID"]),
                r["Title"]?.ToString() ?? "",
                $"{r["CourseCode"]} {r["SectionID"]} · {r["SemesterName"]}",
                r["Submitter"]?.ToString() ?? "",
                r["ImplementationDeadline"] is DateTime d ? DateOnly.FromDateTime(d) : null,
                r["InitiativeStatus"]?.ToString() ?? ""))
            .OrderBy(r => r.Status == "Pending Approval" ? 0 : 1).ThenBy(r => r.InitiativeId).ToList();
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Decide(int id)
    {
        var page = await MyFacultyInitiativeAsync(id);
        if (page is null) return NotFoundRedirect(id);
        ViewBag.Page = page;
        return View(new InitiativeDecisionVm { ItemId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(InitiativeDecisionVm vm)
    {
        var page = await MyFacultyInitiativeAsync(vm.ItemId);
        if (page is null) return NotFoundRedirect(vm.ItemId);

        string? refusal = page.SubmitterId == Me
            ? "You registered this initiative yourself, so you cannot decide on or escalate it."
            : page.Status != "Pending Approval"
                ? $"This initiative is {page.Status}, not Pending Approval, so it cannot be decided. Choose one from Faculty initiatives."
                : null;

        if (refusal is not null)
        {
            ViewData["Error"] = $"Decision not recorded: {refusal}";
        }
        else if (ModelState.IsValid)
        {
            string? comments = string.IsNullOrWhiteSpace(vm.Comments) ? null : vm.Comments.Trim();
            var result = vm.Decision == InitiativeDecisionVm.Escalate
                ? await _proc.ExecAsync("EscalateToUniversity", new { InitiativeID = vm.ItemId, DeanID = Me, Comments = comments })
                : await _proc.ExecAsync("DecideOnInitiative", new { InitiativeID = vm.ItemId, DeanID = Me, Decision = vm.Decision, Comments = comments });
            if (result.Succeeded)
            {
                TempData["Success"] = vm.Decision == InitiativeDecisionVm.Escalate
                    ? $"Initiative #{vm.ItemId} was escalated to University Management successfully, and the submitter was notified."
                    : $"Your decision \"{vm.Decision}\" on initiative #{vm.ItemId} was recorded successfully, and the submitter was notified.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["Error"] = $"Decision not recorded: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Decision not recorded: correct the fields marked below and try again.";
        }
        ViewBag.Page = page;
        return View(vm);
    }

    /// <summary>The initiative, if it belongs to the faculty this dean heads.</summary>
    private async Task<InitiativePageVm?> MyFacultyInitiativeAsync(int id)
    {
        var faculty = await _queries.DeanFacultyAsync(Me);
        if (faculty is null) return null;
        var page = await _queries.LoadAsync(id, Me);
        return page is not null && page.Faculty == faculty.FacultyName ? page : null;
    }

    private IActionResult NotFoundRedirect(int id)
    {
        TempData["Error"] = $"Initiative {id} was not found among your faculty's initiatives. Choose one from Faculty initiatives.";
        return RedirectToAction(nameof(Index));
    }
}
