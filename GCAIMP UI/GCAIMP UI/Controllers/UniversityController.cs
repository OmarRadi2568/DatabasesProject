using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 3, Approvals d: University Management view escalated items and record a university-level decision.</summary>
[Authorize(Roles = "Management")]
public class UniversityController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;

    public UniversityController(GcaimpContext db, ProcedureRunner proc)
    {
        _db = db;
        _proc = proc;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Escalated()
    {
        var rows = (await _proc.SelectAsync("ViewEscalatedItems")).Rows
            .OrderBy(r => r["EscalationDate"] as DateTime?).ToList();
        return View(rows);
    }

    [HttpGet]
    public async Task<IActionResult> Decide(int id)
    {
        var details = await LoadInitiativeAsync(id);
        if (details is null) return NotFoundRedirect(id);
        ViewBag.Details = details;
        return View(new DecisionVm { ItemId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(DecisionVm vm)
    {
        // D18: only escalated initiatives are decided here. A posted item type other than Initiative is refused.
        if (Request.HasFormContentType && Request.Form.TryGetValue("ItemType", out var itemType)
            && !string.Equals(itemType.ToString(), "Initiative", StringComparison.Ordinal))
        {
            TempData["Error"] = $"Decision not recorded: \"{itemType}\" is not a decidable item type. Only initiatives escalated by a dean are decided here; proposals are never escalated. Choose an item from Escalated items.";
            return RedirectToAction(nameof(Escalated));
        }

        var details = await LoadInitiativeAsync(vm.ItemId);
        if (details is null) return NotFoundRedirect(vm.ItemId);

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("MakeUniversityDecision", new
            {
                ItemType = "Initiative",
                ItemID = vm.ItemId,
                ManagerID = Me,
                Decision = vm.Decision,
                Comments = string.IsNullOrWhiteSpace(vm.Comments) ? null : vm.Comments.Trim(),
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"University decision \"{vm.Decision}\" on initiative #{vm.ItemId} was recorded successfully, and the submitter was notified.";
                return RedirectToAction(nameof(Escalated));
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

    /// <summary>Initiative details and its approval history, for the decision page.</summary>
    private async Task<InitiativeDetailsVm?> LoadInitiativeAsync(int id)
    {
        var vm = await _db.InnovationInitiatives.Where(i => i.InitiativeId == id)
            .Select(i => new InitiativeDetailsVm
            {
                InitiativeId = i.InitiativeId,
                Title = i.Title,
                Description = i.InitiativeDescription,
                Motivation = i.Motivation,
                Status = i.InitiativeStatus,
                Course = i.CourseCode + " / " + i.SectionId,
                Faculty = i.Faculty.FacultyName,
                Submitter = i.Submitter.FullName,
                RegistrationDate = i.RegistrationDate,
                Deadline = i.ImplementationDeadline,
            })
            .FirstOrDefaultAsync();
        if (vm is null) return null;

        vm.History = await _db.ApprovalRecords.Where(a => a.InitiativeId == id)
            .OrderBy(a => a.ApprovalId)
            .Select(a => new HistoryRow(a.ApprovalId, a.Decision, a.DecisionLevel, a.Decider.FullName, a.DecisionDate, a.Comments))
            .ToListAsync();
        return vm;
    }

    private IActionResult NotFoundRedirect(int id)
    {
        TempData["Error"] = $"Initiative {id} was not found. Choose an item from Escalated items.";
        return RedirectToAction(nameof(Escalated));
    }
}
