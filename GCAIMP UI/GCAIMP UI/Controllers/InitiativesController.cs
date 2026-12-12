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

/// <summary>Component 4, Innovation Initiatives a-e: instructors register initiatives, add and complete milestones,
/// upload evidence, request their dean's approval and track progress. Only the submitter manages an initiative (C4-3).
/// Rules that compare with today's date are checked here only (C4-1); the others also in the procedures.</summary>
[Authorize(Roles = "Instructor")]
public class InitiativesController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly InitiativeQueries _queries;
    private readonly IMemoryCache _cache;
    private readonly IWebHostEnvironment _env;

    public InitiativesController(GcaimpContext db, ProcedureRunner proc, InitiativeQueries queries, IMemoryCache cache, IWebHostEnvironment env)
    {
        _db = db;
        _proc = proc;
        _queries = queries;
        _cache = cache;
        _env = env;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static DateOnly Today => SemesterService.Today;

    // ---------- I-a: register an initiative ----------

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        var vm = new RegisterInitiativeVm();
        await LoadRegisterListsAsync(vm);
        return View(vm);
    }

    /// <param name="refresh">Set when the offering changed: reload the assessment list only.</param>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterInitiativeVm vm, string? refresh)
    {
        if (refresh != null)
        {
            ModelState.Clear();
            await LoadRegisterListsAsync(vm);
            return View(vm);
        }

        // The same form sent twice within a few seconds creates one initiative only.
        string formToken = Request.Form["__RequestVerificationToken"].ToString();
        string dupKey = $"initiative:{Me}:{formToken}";
        if (formToken.Length > 0 && _cache.TryGetValue(dupKey, out int earlierId))
        {
            TempData["Error"] = $"This form was already submitted a moment ago, so it was not saved twice. Your initiative is #{earlierId}.";
            return RedirectToAction(nameof(Details), new { id = earlierId });
        }

        var offerings = await _queries.MyOpenOfferingsAsync(Me);
        var key = InitiativeQueries.SplitKey(vm.OfferingKey);
        if (vm.OfferingKey != null && (key is null || !offerings.Any(o => o.Key == vm.OfferingKey)))
            ModelState.AddModelError(nameof(vm.OfferingKey), "Choose one of the offerings you teach in the current or a future semester. Ask a System Admin if an offering is missing.");
        if (vm.ImplementationDeadline is DateOnly dl && dl <= Today)
            ModelState.AddModelError(nameof(vm.ImplementationDeadline), "The implementation deadline must be after today. Choose a later date.");
        if (vm.TargetStartSemesterId is int ts && !(await _queries.OpenSemestersAsync()).Any(s => s.Id == ts))
            ModelState.AddModelError(nameof(vm.TargetStartSemesterId), "The target start semester has ended or does not exist. Choose the current or a future semester.");
        if (vm.AssessmentId is int aid && key is not null && !(await _queries.MyUnmetAssessmentsAsync(Me, key.Value.Course)).Any(a => a.Id == aid))
            ModelState.AddModelError(nameof(vm.AssessmentId), "Choose one of your unmet assessments of this course, or none.");

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("RegisterInnovationInitiative", new
            {
                SubmitterID = Me,
                FacultyID = await _queries.FacultyOfAsync(Me),
                Title = vm.Title.Trim(),
                Description = Clean(vm.Description),
                Motivation = Clean(vm.Motivation),
                CourseCode = key!.Value.Course,
                SemesterID = key.Value.Semester,
                SectionID = key.Value.Section,
                TargetStartSemesterID = vm.TargetStartSemesterId,
                ImplementationDeadline = vm.ImplementationDeadline,
                AssessmentID = vm.AssessmentId,
            });
            if (result.Succeeded)
            {
                int id = result.Get<int>("NewInitiativeID");
                if (formToken.Length > 0) _cache.Set(dupKey, id, TimeSpan.FromSeconds(10));
                vm.InitiativeId = id;
                var typeResult = await SaveTypeAsync(vm);
                if (typeResult.Succeeded)
                    TempData["Success"] = $"Initiative \"{vm.Title.Trim()}\" was registered successfully (ID {id}) as a Draft, with its type {vm.InitiativeType}. Add milestones, then request your dean's approval.";
                else
                    TempData["Error"] = $"Initiative #{id} was registered, but its type was not saved: {typeResult.Message}. Use \"Add type\" on this page to add it.";
                return RedirectToAction(nameof(Details), new { id });
            }
            ViewData["Error"] = $"Initiative not registered: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Initiative not registered: some fields need attention. Correct the fields marked below and register again.";
        }

        await LoadRegisterListsAsync(vm);
        return View(vm);
    }

    // ---------- I-e: my initiatives and an initiative's progress ----------

    [HttpGet]
    public async Task<IActionResult> Mine() => View(await _queries.MineAsync(Me));

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!await _queries.CanViewAsync(id, Me)) return NotMine(id);
        return View(await _queries.LoadAsync(id, Me));
    }

    // ---------- type of an initiative registered without one ----------

    [HttpGet]
    public async Task<IActionResult> AddType(int id)
    {
        var page = await OwnedAsync(id);
        if (page is null) return NotMine(id);
        if (page.Types.Count > 0)
        {
            TempData["Error"] = $"Initiative #{id} already has a type ({string.Join(", ", page.Types)}).";
            return RedirectToAction(nameof(Details), new { id });
        }
        ViewBag.Page = page;
        return View(new InitiativeTypeVm { InitiativeId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddType(InitiativeTypeVm vm)
    {
        var page = await OwnedAsync(vm.InitiativeId);
        if (page is null) return NotMine(vm.InitiativeId);
        if (page.Types.Count > 0)
        {
            TempData["Error"] = $"Initiative #{vm.InitiativeId} already has a type ({string.Join(", ", page.Types)}).";
            return RedirectToAction(nameof(Details), new { id = vm.InitiativeId });
        }
        if (ModelState.IsValid)
        {
            var result = await SaveTypeAsync(vm);
            if (result.Succeeded)
            {
                TempData["Success"] = $"The type {vm.InitiativeType} was added successfully to initiative #{vm.InitiativeId}.";
                return RedirectToAction(nameof(Details), new { id = vm.InitiativeId });
            }
            ViewData["Error"] = $"Type not saved: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Type not saved: correct the fields marked below and save again.";
        }
        ViewBag.Page = page;
        return View(vm);
    }

    // ---------- I-b: milestones ----------

    [HttpGet]
    public async Task<IActionResult> AddMilestone(int id)
    {
        var page = await OwnedAsync(id);
        if (page is null) return NotMine(id);
        if (!page.CanManage) return Closed(page, "add milestones to");
        ViewBag.Page = page;
        return View(new AddMilestoneVm { InitiativeId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMilestone(AddMilestoneVm vm)
    {
        var page = await OwnedAsync(vm.InitiativeId);
        if (page is null) return NotMine(vm.InitiativeId);
        if (!page.CanManage) return Closed(page, "add milestones to");

        if (vm.DueDate is DateOnly due)
        {
            if (due < Today)
                ModelState.AddModelError(nameof(vm.DueDate), "The due date is in the past. Choose today or a later date.");
            else if (page.Deadline is DateOnly dl && due > dl)
                ModelState.AddModelError(nameof(vm.DueDate), $"The due date is after the implementation deadline ({C4Lists.D(dl)}). Choose a date on or before it.");
        }

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("AddMilestone", new
            {
                InitiativeID = vm.InitiativeId,
                Title = vm.Title.Trim(),
                Description = Clean(vm.Description),
                DueDate = vm.DueDate,
                MemberID = Me,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"Milestone \"{vm.Title.Trim()}\" was added successfully as number {result.Get<int>("NewSeqNo")}.";
                return RedirectToAction(nameof(Details), new { id = vm.InitiativeId });
            }
            ViewData["Error"] = $"Milestone not added: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Milestone not added: correct the fields marked below and add it again.";
        }
        ViewBag.Page = page;
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> CompleteMilestone(int id, int seq)
    {
        var page = await OwnedAsync(id);
        if (page is null) return NotMine(id);
        if (!page.CanManage) return Closed(page, "change milestones of");
        var m = page.Milestones.FirstOrDefault(x => x.SeqNo == seq);
        if (m is null) return NoMilestone(id, seq);
        if (m.Status == "Completed")
        {
            TempData["Error"] = $"Milestone {seq} \"{m.Title}\" is already completed.";
            return RedirectToAction(nameof(Details), new { id });
        }
        ViewBag.Page = page;
        ViewBag.Milestone = m;
        return View(new CompleteMilestoneVm { InitiativeId = id, SeqNo = seq, CompletionDate = Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteMilestone(CompleteMilestoneVm vm)
    {
        var page = await OwnedAsync(vm.InitiativeId);
        if (page is null) return NotMine(vm.InitiativeId);
        if (!page.CanManage) return Closed(page, "change milestones of");
        var m = page.Milestones.FirstOrDefault(x => x.SeqNo == vm.SeqNo);
        if (m is null) return NoMilestone(vm.InitiativeId, vm.SeqNo);

        if (vm.CompletionDate is DateOnly cd)
        {
            if (cd > Today)
                ModelState.AddModelError(nameof(vm.CompletionDate), "The completion date is in the future. Choose today or an earlier date.");
            else if (cd < page.RegistrationDate)
                ModelState.AddModelError(nameof(vm.CompletionDate), $"The completion date is before the initiative was registered ({C4Lists.D(page.RegistrationDate)}). Choose a later date.");
        }

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("CompleteMilestone", new
            {
                InitiativeID = vm.InitiativeId,
                SeqNo = vm.SeqNo,
                CompletionDate = vm.CompletionDate,
                MemberID = Me,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"Milestone {vm.SeqNo} \"{m.Title}\" was marked as completed successfully on {C4Lists.D(vm.CompletionDate)}.";
                return RedirectToAction(nameof(Details), new { id = vm.InitiativeId });
            }
            ViewData["Error"] = $"Milestone not completed: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Milestone not completed: correct the date and try again.";
        }
        ViewBag.Page = page;
        ViewBag.Milestone = m;
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetMilestoneStatus(int id, int seq, string? status)
    {
        var page = await OwnedAsync(id);
        if (page is null) return NotMine(id);
        if (!page.CanManage) return Closed(page, "change milestones of");
        var m = page.Milestones.FirstOrDefault(x => x.SeqNo == seq);
        if (m is null) return NoMilestone(id, seq);

        if (status is null || !C4Lists.MilestoneStatuses.Contains(status, StringComparer.Ordinal))
            TempData["Error"] = "Status not changed: choose Pending, In Progress or Delayed. To complete a milestone, use Mark completed.";
        else if (m.Status == "Completed")
            TempData["Error"] = $"Status not changed: milestone {seq} is already completed, so its status is final.";
        else if (m.Status == status)
            TempData["Error"] = $"Status not changed: milestone {seq} is already {status}. Choose a different status.";
        else
        {
            var result = await _proc.ExecAsync("UpdateMilestoneStatus", new { InitiativeID = id, SeqNo = seq, Status = status, MemberID = Me });
            if (result.Succeeded)
                TempData["Success"] = $"Milestone {seq} \"{m.Title}\" is now {status}. Status updated successfully.";
            else
                TempData["Error"] = $"Status not changed: {result.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------- I-c: evidence ----------

    [HttpGet]
    public async Task<IActionResult> UploadEvidence(int id)
    {
        var page = await OwnedAsync(id);
        if (page is null) return NotMine(id);
        if (!page.CanManage) return Closed(page, "upload evidence for");
        ViewBag.Page = page;
        return View(new UploadEvidenceVm { InitiativeId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(12 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 12 * 1024 * 1024)]
    public async Task<IActionResult> UploadEvidence(UploadEvidenceVm vm)
    {
        var page = await OwnedAsync(vm.InitiativeId);
        if (page is null) return NotMine(vm.InitiativeId);
        if (!page.CanManage) return Closed(page, "upload evidence for");

        if (vm.MilestoneSeqNo is int ms && !page.Milestones.Any(m => m.SeqNo == ms))
            ModelState.AddModelError(nameof(vm.MilestoneSeqNo), "Choose one of this initiative's milestones, or none.");

        byte[]? data = null;
        string ext = "";
        if (vm.File is not null && ModelState.IsValid)
        {
            ext = Path.GetExtension(vm.File.FileName).ToLowerInvariant();
            if (vm.File.Length == 0)
                ModelState.AddModelError(nameof(vm.File), "The chosen file is empty. Choose a file with content.");
            else if (vm.File.Length > UploadEvidenceVm.MaxBytes)
                ModelState.AddModelError(nameof(vm.File), "The file is larger than 10 MB. Choose a smaller file or upload it elsewhere and paste a link.");
            else if (!AllowedExtensions.Contains(ext))
                ModelState.AddModelError(nameof(vm.File), "This file type is not allowed. Upload a PDF, Word (.docx), Excel (.xlsx), PowerPoint (.pptx), JPEG, PNG or ZIP file.");
            else
            {
                using var stream = new MemoryStream();
                await vm.File.CopyToAsync(stream);
                data = stream.ToArray();
                if (!SignatureMatches(data, ext))
                    ModelState.AddModelError(nameof(vm.File), $"The file content is not a real {ext} file (it may have been renamed). Choose the original file.");
            }
        }

        if (ModelState.IsValid)
        {
            string? savedPath = null;
            string target;
            if (data is not null)
            {
                string dir = Path.Combine(_env.ContentRootPath, "App_Data", "evidence");
                Directory.CreateDirectory(dir);
                string fileName = $"{Guid.NewGuid():N}{ext}";
                savedPath = Path.Combine(dir, fileName);
                await System.IO.File.WriteAllBytesAsync(savedPath, data);
                target = "/uploads/evidence/" + fileName;
            }
            else
            {
                target = vm.Link!.Trim();
            }

            var result = await _proc.ExecAsync("UploadEvidence", new
            {
                InitiativeID = vm.InitiativeId,
                MilestoneSeqNo = vm.MilestoneSeqNo,
                Title = vm.Title.Trim(),
                ArtifactType = vm.ArtifactType,
                FilePathOrURL = target,
                Description = Clean(vm.Description),
                MemberID = Me,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"Evidence \"{vm.Title.Trim()}\" was uploaded successfully.";
                return RedirectToAction(nameof(Details), new { id = vm.InitiativeId });
            }
            if (savedPath != null && System.IO.File.Exists(savedPath)) System.IO.File.Delete(savedPath);
            ViewData["Error"] = $"Evidence not uploaded: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Evidence not uploaded: correct the fields marked below and try again. If you chose a file, choose it again.";
        }
        ViewBag.Page = page;
        return View(vm);
    }

    // ---------- I-d: request the dean's approval ----------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestApproval(int id)
    {
        var page = await OwnedAsync(id);
        if (page is null) return NotMine(id);
        if (!page.CanRequest)
        {
            TempData["Error"] = $"Approval not requested: initiative #{id} is \"{page.Status}\". Only a Draft or Returned for Revision initiative can be sent to your dean.";
            return RedirectToAction(nameof(Details), new { id });
        }
        var result = await _proc.ExecAsync("RequestInitiativeApproval", new { InitiativeID = id, MemberID = Me });
        if (result.Succeeded)
            TempData["Success"] = $"Approval requested successfully. Initiative #{id} is now Pending Approval and waits for your dean's decision.";
        else
            TempData["Error"] = $"Approval not requested: {result.Message}";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------- helpers ----------

    private static readonly HashSet<string> AllowedExtensions = new() { ".pdf", ".docx", ".xlsx", ".pptx", ".jpg", ".jpeg", ".png", ".zip" };

    /// <summary>The first bytes must match the extension: PDF "%PDF", Office files and ZIP "PK\x03\x04", JPEG FF D8 FF, PNG 89 50 4E 47.</summary>
    private static bool SignatureMatches(byte[] d, string ext)
    {
        bool Starts(params byte[] sig) => d.Length >= sig.Length && d.AsSpan(0, sig.Length).SequenceEqual(sig);
        return ext switch
        {
            ".pdf" => Starts(0x25, 0x50, 0x44, 0x46),
            ".docx" or ".xlsx" or ".pptx" or ".zip" => Starts(0x50, 0x4B, 0x03, 0x04),
            ".jpg" or ".jpeg" => Starts(0xFF, 0xD8, 0xFF),
            ".png" => Starts(0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A),
            _ => false,
        };
    }

    /// <summary>The initiative if I registered it, otherwise null.</summary>
    private async Task<InitiativePageVm?> OwnedAsync(int id)
    {
        var page = await _queries.LoadAsync(id, Me);
        return page is { IsOwner: true } ? page : null;
    }

    private async Task<ProcResult> SaveTypeAsync(InitiativeTypeVm vm) => vm.InitiativeType switch
    {
        C4Lists.AiType => await _proc.ExecAsync("AddAIToolIntegration", new
        {
            InitiativeID = vm.InitiativeId,
            IntegrationObjective = Clean(vm.IntegrationObjective),
            ToolCategory = Clean(vm.ToolCategory),
            DataPrivacyNotes = Clean(vm.DataPrivacyNotes),
            AcademicIntegrityNotes = Clean(vm.AcademicIntegrityNotes),
        }),
        C4Lists.MethodType => await _proc.ExecAsync("AddMethodologyChange", new
        {
            InitiativeID = vm.InitiativeId,
            PedagogicalApproach = Clean(vm.PedagogicalApproach),
            DeliveryChange = Clean(vm.DeliveryChange),
            ReferenceFramework = Clean(vm.ReferenceFramework),
        }),
        _ => await _proc.ExecAsync("AddAssessmentRedesign", new
        {
            InitiativeID = vm.InitiativeId,
            AssessmentTypeAffected = Clean(vm.AssessmentTypeAffected),
            RubricWeightingChanges = Clean(vm.RubricWeightingChanges),
            FairnessSafeguards = Clean(vm.FairnessSafeguards),
        }),
    };

    private async Task LoadRegisterListsAsync(RegisterInitiativeVm vm)
    {
        var offerings = await _queries.MyOpenOfferingsAsync(Me);
        if (vm.OfferingKey != null && !offerings.Any(o => o.Key == vm.OfferingKey)) vm.OfferingKey = null;
        ViewBag.Offerings = offerings.Select(o => new SelectListItem(o.Label, o.Key)).ToList();

        ViewBag.Semesters = (await _queries.OpenSemestersAsync()).Select(s => new SelectListItem(s.Label, s.Id.ToString())).ToList();

        var key = InitiativeQueries.SplitKey(vm.OfferingKey);
        var assessments = key is null ? new List<(int Id, string Label)>() : await _queries.MyUnmetAssessmentsAsync(Me, key.Value.Course);
        if (vm.AssessmentId != null && !assessments.Any(a => a.Id == vm.AssessmentId)) vm.AssessmentId = null;
        ViewBag.Assessments = assessments.Select(a => new SelectListItem(a.Label, a.Id.ToString())).ToList();
    }

    private IActionResult NotMine(int id)
    {
        TempData["Error"] = $"Initiative {id} was not found among your initiatives. Choose one from My initiatives.";
        return RedirectToAction(nameof(Mine));
    }

    private IActionResult Closed(InitiativePageVm page, string action)
    {
        TempData["Error"] = $"You cannot {action} initiative #{page.InitiativeId}: it is {page.Status}. Only initiatives that are not Rejected or Completed can change.";
        return RedirectToAction(nameof(Details), new { id = page.InitiativeId });
    }

    private IActionResult NoMilestone(int id, int seq)
    {
        TempData["Error"] = $"Milestone {seq} does not exist in initiative #{id}. Choose one from the milestone list.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
