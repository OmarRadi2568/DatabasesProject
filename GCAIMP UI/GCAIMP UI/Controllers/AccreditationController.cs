using System.Linq.Expressions;
using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 5, Accreditation (Curriculum Reviewer, own-faculty programs only, C5-5):
/// (a) open an accreditation review for a program (CreateAccreditationReview);
/// (b) update its status and decision (UpdateAccreditationStatus).
/// Extras (C5-9): attach the program's approved mappings (AttachMappingsToReview) and view the
/// accreditation pack (GenerateAccreditationPack). The rules of C5-6 to C5-8 are checked here first.</summary>
[Authorize(Roles = "CurriculumReviewer")]
public class AccreditationController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly OutcomeQueries _q;

    public AccreditationController(GcaimpContext db, ProcedureRunner proc, OutcomeQueries q)
    {
        _db = db;
        _proc = proc;
        _q = q;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    // =====================================================================
    // Review list
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var programs = await _q.FacultyProgramsAsync(Me);
        ViewBag.HasPrograms = programs.Count > 0;
        var ids = programs.Select(p => p.ProgramId).ToList();
        var rows = await Reviews(r => ids.Contains(r.ProgramId)).ToListAsync();
        return View(rows.OrderBy(r => r.Status == "Completed").ThenBy(r => r.NextReviewDue ?? DateOnly.MaxValue).ToList());
    }

    /// <summary>Reviews matching the filter (applied to the table before the projection, so EF can translate it).</summary>
    private IQueryable<ReviewRow> Reviews(Expression<Func<AccreditationReview, bool>> where) =>
        _db.AccreditationReviews.Where(where).Select(r => new ReviewRow(r.ReviewId, r.ProgramId, r.Program.ProgramName, r.AccreditingBody,
            r.ReviewType, r.ReviewCycle, r.ReviewStatus, r.Decision, r.SubmissionDate, r.NextReviewDue, r.Mappings.Count));

    /// <summary>The review if it exists and belongs to one of the reviewer's faculty programs; otherwise an error for TempData.</summary>
    private async Task<(ReviewRow? Review, string? Error)> FindMineAsync(int? id)
    {
        if (id is null) return (null, "No accreditation review was chosen. Choose a review from the list.");
        var review = await Reviews(r => r.ReviewId == id).FirstOrDefaultAsync();
        if (review is null) return (null, $"Accreditation review #{id} does not exist. Choose a review from the list.");
        var programs = await _q.FacultyProgramsAsync(Me);
        if (!programs.Any(p => p.ProgramId == review.ProgramId))
            return (null, $"Accreditation review #{id} belongs to {review.Program}, which is outside your faculty. You can only work on reviews of your faculty's programs.");
        return (review, null);
    }

    private IActionResult BackToList(string error)
    {
        TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // (a) Open a review
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Open(int? programId)
    {
        var programs = await _q.FacultyProgramsAsync(Me);
        if (programs.Count == 0)
            return BackToList("Your faculty has no programs yet, so no accreditation review can be opened. Ask a System Admin to add a program first.");
        ViewBag.Programs = new SelectList(programs, "ProgramId", "ProgramName", programId);
        return View(new OpenReviewVm { ProgramId = programs.Any(p => p.ProgramId == programId) ? programId : null });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Open(OpenReviewVm vm)
    {
        var programs = await _q.FacultyProgramsAsync(Me);
        vm.AccreditingBody = vm.AccreditingBody?.Trim();
        if (vm.AccreditingBody == "")
            ModelState.AddModelError(nameof(vm.AccreditingBody), "Enter the accrediting body. It cannot be only spaces.");
        if (vm.ProgramId != null && !programs.Any(p => p.ProgramId == vm.ProgramId))
            ModelState.AddModelError(nameof(vm.ProgramId), "This program is not one of your faculty's programs. Choose a program from the list.");
        if (vm.ReviewType != null && !C5Lists.ReviewTypes.Contains(vm.ReviewType))
            ModelState.AddModelError(nameof(vm.ReviewType), "Choose a review type from the list.");
        if (vm.ReviewCycle != null && !C5Lists.Cycles.Contains(vm.ReviewCycle))
            ModelState.AddModelError(nameof(vm.ReviewCycle), "Choose a review cycle from the list.");
        if (vm.NextReviewDue is DateOnly due && due <= Today)
            ModelState.AddModelError(nameof(vm.NextReviewDue), $"The next review must be due after today ({Today:d MMM yyyy}). Choose a later date.");

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("CreateAccreditationReview", new
            {
                ProgramID = vm.ProgramId,
                vm.AccreditingBody,
                vm.ReviewType,
                vm.ReviewCycle,
                NextReviewDue = vm.NextReviewDue!.Value.ToDateTime(TimeOnly.MinValue),
            });
            if (result.Succeeded)
            {
                int newId = Convert.ToInt32(result.First!["NewReviewID"]);
                string program = programs.First(p => p.ProgramId == vm.ProgramId).ProgramName;
                TempData["Success"] = $"Accreditation review #{newId} of {program} by {vm.AccreditingBody} was opened successfully. Its status is Open.";
                return RedirectToAction(nameof(Details), new { id = newId });
            }
            ViewData["Error"] = $"The review was not opened: {Reason(result)}. Check the fields and try again.";
        }
        else
        {
            ViewData["Error"] = "The review was not opened: correct the fields marked below and try again.";
        }
        ViewBag.Programs = new SelectList(programs, "ProgramId", "ProgramName", vm.ProgramId);
        return View(vm);
    }

    // =====================================================================
    // Review details: accreditation pack and attaching approved mappings (C5-9)
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        var (review, error) = await FindMineAsync(id);
        if (review is null) return BackToList(error!);
        return View(await DetailsVmAsync(review));
    }

    private async Task<ReviewDetailsVm> DetailsVmAsync(ReviewRow review) => new()
    {
        Review = review,
        NewApprovedMappings = await NewApprovedMappingsAsync(review),
        Pack = (await _proc.SelectAsync("GenerateAccreditationPack", new { ReviewID = review.ReviewId })).Rows,
    };

    private Task<int> NewApprovedMappingsAsync(ReviewRow review) =>
        _db.OutcomeMappings.CountAsync(m => m.ProgramId == review.ProgramId && m.MappingStatus == "Approved"
            && !m.Reviews.Any(r => r.ReviewId == review.ReviewId));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AttachMappings(int? id)
    {
        var (review, error) = await FindMineAsync(id);
        if (review is null) return BackToList(error!);
        if (review.Status == "Completed")
            return BackToDetails(review.ReviewId, $"Review #{review.ReviewId} is Completed, and a completed review is final. No mappings were attached.");
        if (await NewApprovedMappingsAsync(review) == 0)
            return BackToDetails(review.ReviewId, review.Mappings > 0
                ? $"Every approved mapping of {review.Program} is already attached to review #{review.ReviewId}. Nothing was changed."
                : $"{review.Program} has no approved outcome mappings to attach yet. Approve mappings under Pending mappings first, then try again.");

        var result = await _proc.ExecAsync("AttachMappingsToReview", new { ReviewID = review.ReviewId });
        if (result.Succeeded)
        {
            int n = result.Get<int>("AttachedMappings");
            TempData["Success"] = $"{(n == 1 ? "1 approved mapping was" : $"{n} approved mappings were")} attached successfully to review #{review.ReviewId}. They now appear in the accreditation pack.";
        }
        else
        {
            TempData["Error"] = $"No mappings were attached: {Reason(result)}. Try again.";
        }
        return RedirectToAction(nameof(Details), new { id = review.ReviewId });
    }

    private IActionResult BackToDetails(int id, string error)
    {
        TempData["Error"] = error;
        return RedirectToAction(nameof(Details), new { id });
    }

    // =====================================================================
    // (b) Update status and decision
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Update(int? id)
    {
        var (review, error) = await FindMineAsync(id);
        if (review is null) return BackToList(error!);
        if (review.Status == "Completed")
            return BackToDetails(review.ReviewId, $"Review #{review.ReviewId} is Completed with the decision {review.Decision ?? "(none)"}, and a completed review is final. It cannot be updated.");
        ViewBag.Review = review;
        return View(new UpdateReviewVm
        {
            ReviewId = review.ReviewId,
            Status = review.Status,
            Decision = review.Decision,
            SubmissionDate = review.SubmissionDate,
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(UpdateReviewVm vm)
    {
        var (review, error) = await FindMineAsync(vm.ReviewId);
        if (review is null) return BackToList(error!);
        if (review.Status == "Completed")
            return BackToDetails(review.ReviewId, $"Review #{review.ReviewId} is Completed, and a completed review is final. Nothing was changed.");

        vm.Decision = string.IsNullOrWhiteSpace(vm.Decision) ? null : vm.Decision.Trim();
        if (vm.Status != null && !C5Lists.Statuses.Contains(vm.Status))
            ModelState.AddModelError(nameof(vm.Status), "Choose a status from the list.");
        if (vm.Decision != null && !C5Lists.Decisions.Contains(vm.Decision))
            ModelState.AddModelError(nameof(vm.Decision), "Choose a decision from the list.");

        // C5-7: a decision only with Completed, and Completed needs one.
        if (vm.Status == "Completed" && vm.Decision is null)
            ModelState.AddModelError(nameof(vm.Decision), "A completed review needs a decision. Choose the decision of the accrediting body.");
        if (vm.Status != null && vm.Status != "Completed" && vm.Decision != null)
            ModelState.AddModelError(nameof(vm.Decision), "A decision can only be recorded when the status is Completed. Set the status to Completed, or set the decision to (none).");

        // C5-7: submission date rules.
        if (vm.Status != null && C5Lists.NeedSubmissionDate.Contains(vm.Status) && vm.SubmissionDate is null)
            ModelState.AddModelError(nameof(vm.SubmissionDate), $"A review that is {vm.Status} needs the date it was submitted. Enter the submission date.");
        if (vm.Status == "Open" && vm.SubmissionDate != null)
            ModelState.AddModelError(nameof(vm.SubmissionDate), "An Open review has not been submitted yet. Clear the submission date, or choose another status.");
        if (vm.SubmissionDate is DateOnly sub && sub > Today)
            ModelState.AddModelError(nameof(vm.SubmissionDate), $"The submission date cannot be in the future. Enter today ({Today:d MMM yyyy}) or an earlier date.");

        if (ModelState.IsValid && vm.Status == review.Status && vm.Decision == review.Decision && vm.SubmissionDate == review.SubmissionDate)
            ViewData["Error"] = $"Nothing was changed: review #{review.ReviewId} already has these values. Change the status, decision or submission date first.";
        else if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("UpdateAccreditationStatus", new
            {
                ReviewID = review.ReviewId,
                Status = vm.Status,
                Decision = vm.Decision,
                SubmissionDate = vm.SubmissionDate?.ToDateTime(TimeOnly.MinValue),
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"Review #{review.ReviewId} of {review.Program} was updated successfully: status {vm.Status}"
                    + (vm.Decision is null ? "" : $", decision {vm.Decision}") + "."
                    + (vm.Status == "Completed" ? " The review is now final." : "");
                return RedirectToAction(nameof(Details), new { id = review.ReviewId });
            }
            ViewData["Error"] = $"Review #{review.ReviewId} was not updated: {Reason(result)}. Check the fields and try again.";
        }
        else
        {
            ViewData["Error"] = $"Review #{review.ReviewId} was not updated: correct the fields marked below and try again.";
        }
        ViewBag.Review = review;
        return View(vm);
    }

    private static string Reason(ProcResult result)
    {
        string reason = (result.Message ?? "the database did not confirm the change").Trim().TrimEnd('.');
        return reason.StartsWith("Error:", StringComparison.OrdinalIgnoreCase) ? reason[6..].Trim() : reason;
    }
}
