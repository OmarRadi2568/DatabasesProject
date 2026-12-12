using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 3, Modification Proposals d-e: curriculum reviewers see pending proposals and record decisions.</summary>
[Authorize(Roles = "CurriculumReviewer")]
public class ReviewsController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly ProposalQueries _queries;

    public ReviewsController(GcaimpContext db, ProcedureRunner proc, ProposalQueries queries)
    {
        _db = db;
        _proc = proc;
        _queries = queries;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ---------- P-d: pending proposals of a program ----------

    [HttpGet]
    public async Task<IActionResult> Pending(int? programId)
    {
        int faculty = await _queries.FacultyOfAsync(Me);
        var programs = await _db.Programs.Where(p => p.FacultyId == faculty)
            .OrderBy(p => p.ProgramName)
            .Select(p => new { p.ProgramId, p.ProgramName }).ToListAsync();

        bool asked = Request.Query.ContainsKey("programId");
        if (asked && programId is null)
        {
            // Sent empty, or not a valid number (e.g. "abc" or too large).
            ViewData["Error"] = "No program chosen. Choose a program from the list, then select Show proposals.";
        }
        else if (programId != null && !programs.Any(p => p.ProgramId == programId))
        {
            ViewData["Error"] = "That program is not one of your faculty's programs. Choose a program from the list.";
            programId = null;
        }
        if (!asked && programId is null && programs.Count == 1) programId = programs[0].ProgramId;

        ViewBag.Programs = new SelectList(programs, "ProgramId", "ProgramName", programId);
        ViewBag.ProgramId = programId;
        ViewBag.ProgramName = programs.FirstOrDefault(p => p.ProgramId == programId)?.ProgramName;
        ViewBag.HasPrograms = programs.Count > 0;

        var rows = programId is null ? new List<Dictionary<string, object?>>()
            : (await _proc.SelectAsync("ViewPendingProposals", new { ProgramID = programId })).Rows
                .OrderBy(r => r["SubmissionDate"] as DateTime?).ToList();
        return View(rows);
    }

    // ---------- P-e: record a review decision ----------

    [HttpGet]
    public async Task<IActionResult> Decide(int id, int? programId)
    {
        var details = await _queries.LoadAsync(id);
        if (details is null || !await _queries.InReviewerFacultyAsync(id, await _queries.FacultyOfAsync(Me))) return NotFoundRedirect(id, programId);
        ViewBag.Details = details;
        ViewBag.ProgramId = programId;
        return View(new DecisionVm { ItemId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(DecisionVm vm, int? programId)
    {
        var details = await _queries.LoadAsync(vm.ItemId);
        if (details is null || !await _queries.InReviewerFacultyAsync(vm.ItemId, await _queries.FacultyOfAsync(Me))) return NotFoundRedirect(vm.ItemId, programId);

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("ReviewModificationProposal", new
            {
                ProposalID = vm.ItemId,
                ReviewerID = Me,
                Decision = vm.Decision,
                Comments = string.IsNullOrWhiteSpace(vm.Comments) ? null : vm.Comments.Trim(),
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"Your decision \"{vm.Decision}\" on proposal #{vm.ItemId} was recorded successfully, and the proposer was notified.";
                return RedirectToAction(nameof(Pending), new { programId });
            }
            ViewData["Error"] = $"Decision not recorded: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Decision not recorded: correct the fields marked below and try again.";
        }
        ViewBag.Details = details;
        ViewBag.ProgramId = programId;
        return View(vm);
    }

    private IActionResult NotFoundRedirect(int id, int? programId)
    {
        TempData["Error"] = $"Proposal {id} was not found among your faculty's proposals. Choose a proposal from the pending list.";
        return RedirectToAction(nameof(Pending), new { programId });
    }
}
