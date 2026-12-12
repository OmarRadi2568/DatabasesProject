using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 4, Training a-c: deans schedule sessions for a tool (C4-8); every signed-in member views the
/// upcoming sessions of a tool, opens a session and registers (C4-9, C4-10). Rules that compare with today's date
/// (session date, past sessions, cancelling) are checked here only (C4-1).</summary>
[Authorize]
public class TrainingController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;

    public TrainingController(GcaimpContext db, ProcedureRunner proc)
    {
        _db = db;
        _proc = proc;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static DateOnly Today => SemesterService.Today;

    // ---------- T-a: schedule a session (Dean) ----------

    [Authorize(Roles = "Dean")]
    [HttpGet]
    public async Task<IActionResult> Schedule(int? toolId)
    {
        await LoadToolsAsync(toolId);
        return View(new ScheduleSessionVm { ToolId = toolId, Mode = "Online" });
    }

    [Authorize(Roles = "Dean")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Schedule(ScheduleSessionVm vm)
    {
        if (vm.ToolId is int tid && !await _db.Tools.AnyAsync(t => t.ToolId == tid && C4Lists.SchedulableToolStatuses.Contains(t.ToolStatus)))
            ModelState.AddModelError(nameof(vm.ToolId), "Training can only be scheduled for a tool that is Approved or Under Review. Choose a tool from the list.");

        if (ModelState.IsValid)
        {
            bool online = vm.Mode == "Online";
            var result = await _proc.ExecAsync("ScheduleTrainingSession", new
            {
                ToolID = vm.ToolId,
                Title = vm.Title.Trim(),
                Topic = Clean(vm.Topic),
                Description = Clean(vm.Description),
                SessionDate = vm.SessionDate,
                DurationMinutes = vm.DurationMinutes,
                Trainer = Clean(vm.Trainer),
                Capacity = vm.Capacity,
                Mode = vm.Mode,
                Platform = online ? Clean(vm.Platform) : null,
                MeetingLink = online ? Clean(vm.MeetingLink) : null,
                RecordingAvailable = online && vm.RecordingAvailable,
                Venue = online ? null : Clean(vm.Venue),
                Campus = online ? null : Clean(vm.Campus),
                RequiredEquipment = online ? null : Clean(vm.RequiredEquipment),
                DeanID = Me,
            });
            if (result.Succeeded)
            {
                int id = result.Get<int>("SessionID");
                TempData["Success"] = $"Training session \"{vm.Title.Trim()}\" was scheduled successfully for {C4Lists.D(vm.SessionDate)} with {vm.Capacity} seats. Members can now register.";
                return RedirectToAction(nameof(Session), new { id });
            }
            ViewData["Error"] = $"Session not scheduled: {result.Message}";
        }
        else
        {
            ViewData["Error"] = "Session not scheduled: some fields need attention. Correct the fields marked below and schedule again.";
        }
        await LoadToolsAsync(vm.ToolId);
        return View(vm);
    }

    // ---------- T-b: upcoming sessions of a tool ----------

    [HttpGet]
    public async Task<IActionResult> Upcoming(int? toolId)
    {
        var tools = await _db.Tools.OrderBy(t => t.ToolName)
            .Select(t => new { t.ToolId, t.ToolName, Count = t.TrainingSessions.Count(s => s.SessionDate >= Today && s.SessionStatus == "Scheduled") })
            .ToListAsync();
        ViewBag.Tools = tools.Select(t => new SelectListItem($"{t.ToolName} ({t.Count} upcoming)", t.ToolId.ToString(), t.ToolId == toolId)).ToList();

        if (toolId is int id && !tools.Any(t => t.ToolId == id))
        {
            TempData["Error"] = $"Tool {id} does not exist. Choose a tool from the list.";
            return RedirectToAction(nameof(Upcoming));
        }
        ViewBag.ToolId = toolId;
        ViewBag.ToolName = tools.FirstOrDefault(t => t.ToolId == toolId)?.ToolName;
        if (toolId is null) return View(new List<UpcomingSessionRow>());

        var mine = await MySessionIdsAsync();
        var rows = await _proc.SelectAsync("ViewAvailableTrainingSessions", new { ToolID = toolId });
        var list = rows.Rows.Select(r =>
            {
                int sid = Convert.ToInt32(r["SessionID"]);
                return new UpcomingSessionRow(sid, r["Title"]?.ToString() ?? "",
                    DateOnly.FromDateTime((DateTime)r["SessionDate"]!), r["Mode"]?.ToString(), r["Trainer"]?.ToString(),
                    Convert.ToInt32(r["RemainingSeats"]), mine.Contains(sid));
            })
            .OrderBy(s => s.SessionDate).ThenBy(s => s.SessionId).ToList();
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Session(int id)
    {
        var vm = await LoadSessionAsync(id);
        if (vm is null)
        {
            TempData["Error"] = $"Training session {id} does not exist. Choose one from Upcoming sessions.";
            return RedirectToAction(nameof(Upcoming));
        }
        return View(vm);
    }

    // ---------- T-c: register (and cancel) ----------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(int id, string? from)
    {
        var s = await LoadSessionAsync(id);
        if (s is null)
            TempData["Error"] = $"Not registered: training session {id} does not exist. Choose one from Upcoming sessions.";
        else if (s.Registered)
            TempData["Error"] = $"Not registered: you are already registered for \"{s.Title}\".";
        else if (s.IsPast)
            TempData["Error"] = $"Not registered: \"{s.Title}\" took place on {C4Lists.D(s.SessionDate)}. Choose an upcoming session.";
        else if (s.Status != "Scheduled")
            TempData["Error"] = $"Not registered: \"{s.Title}\" is {s.Status}, so it takes no registrations. Choose another session.";
        else if (s.RemainingSeats <= 0)
            TempData["Error"] = $"Not registered: \"{s.Title}\" is full. Choose another session of this tool.";
        else
        {
            var result = await _proc.ExecAsync("RegisterForTraining", new { SessionID = id, MemberID = Me });
            if (result.Succeeded)
                TempData["Success"] = $"You registered successfully for \"{s.Title}\" on {C4Lists.D(s.SessionDate)}.";
            else
                TempData["Error"] = $"Not registered: {result.Message}";
        }
        return Back(from, id, s?.ToolId);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string? from)
    {
        var s = await LoadSessionAsync(id);
        if (s is null)
            TempData["Error"] = $"Not cancelled: training session {id} does not exist.";
        else if (!s.Registered)
            TempData["Error"] = $"Not cancelled: you are not registered for \"{s.Title}\".";
        else if (!s.CanCancel)
            TempData["Error"] = $"Not cancelled: \"{s.Title}\" is today or has already taken place, so the registration can no longer be cancelled.";
        else
        {
            var result = await _proc.ExecAsync("CancelTrainingRegistration", new { SessionID = id, MemberID = Me });
            if (result.Succeeded)
                TempData["Success"] = $"Your registration for \"{s.Title}\" was cancelled successfully. The seat is free again.";
            else
                TempData["Error"] = $"Not cancelled: {result.Message}";
        }
        return Back(from, id, s?.ToolId);
    }

    // ---------- my trainings ----------

    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var vm = new MyTrainingsVm();
        vm.Upcoming = await _db.TrainingSessions
            .Where(s => s.Members.Any(m => m.MemberId == Me) && s.SessionDate >= Today)
            .OrderBy(s => s.SessionDate)
            .Select(s => new MyTrainingRow(s.SessionId, s.Title, s.Tool.ToolName, s.SessionDate,
                s.OnlineTraining != null ? "Online" : s.InPersonTraining != null ? "In Person" : null, s.SessionStatus))
            .ToListAsync();

        var history = await _proc.SelectAsync("ViewMyTrainingHistory", new { MemberID = Me });
        vm.Attended = history.Rows.Select(r => new MyTrainingRow(Convert.ToInt32(r["SessionID"]), r["SessionTitle"]?.ToString() ?? "",
                r["Tool"]?.ToString() ?? "", DateOnly.FromDateTime((DateTime)r["SessionDate"]!), r["Mode"]?.ToString(), ""))
            .Where(r => r.SessionDate < Today)
            .OrderByDescending(r => r.SessionDate).ToList();

        var pending = await _proc.SelectAsync("ViewMyPendingTraining", new { MemberID = Me });
        vm.Pending = pending.Rows.Select(r => new PendingTrainingRow(r["Initiative"]?.ToString() ?? "", r["Requirement"]?.ToString(),
                r["Tool"]?.ToString() ?? "", r["RequiredByDate"] is DateTime d ? DateOnly.FromDateTime(d) : null))
            .OrderBy(r => r.RequiredBy).ToList();
        // Each needed item links to that tool's upcoming sessions (C4-X-06).
        var toolIds = await _db.Tools.ToDictionaryAsync(t => t.ToolName, t => t.ToolId);
        vm.PendingToolIds = toolIds;
        return View(vm);
    }

    // ---------- helpers ----------

    private async Task<HashSet<int>> MySessionIdsAsync() =>
        (await _db.TrainingSessions.Where(s => s.Members.Any(m => m.MemberId == Me)).Select(s => s.SessionId).ToListAsync()).ToHashSet();

    private async Task<SessionDetailsVm?> LoadSessionAsync(int id)
    {
        var vm = await _db.TrainingSessions.Where(s => s.SessionId == id)
            .Select(s => new SessionDetailsVm
            {
                SessionId = s.SessionId,
                Title = s.Title,
                Topic = s.Topic,
                Description = s.SessionDescription,
                SessionDate = s.SessionDate,
                DurationMinutes = s.DurationMinutes,
                Trainer = s.Trainer,
                Capacity = s.Capacity,
                Status = s.SessionStatus,
                ToolId = s.ToolId,
                Tool = s.Tool.ToolName,
                Mode = s.OnlineTraining != null ? "Online" : s.InPersonTraining != null ? "In Person" : "—",
                Platform = s.OnlineTraining != null ? s.OnlineTraining.TrainingPlatform : null,
                MeetingLink = s.OnlineTraining != null ? s.OnlineTraining.MeetingLink : null,
                RecordingAvailable = s.OnlineTraining != null && s.OnlineTraining.RecordingAvailable,
                Venue = s.InPersonTraining != null ? s.InPersonTraining.Venue : null,
                Campus = s.InPersonTraining != null ? s.InPersonTraining.Campus : null,
                RequiredEquipment = s.InPersonTraining != null ? s.InPersonTraining.RequiredEquipment : null,
                Registered = s.Members.Any(m => m.MemberId == Me),
            })
            .FirstOrDefaultAsync();
        if (vm is null) return null;

        var seats = await _proc.ScalarAsync("GetRemainingSeats", new { SessionID = id });
        vm.RemainingSeats = seats.First?["Value"] is int n ? n : 0;

        if (User.IsInRole("Dean"))
        {
            var att = await _proc.SelectAsync("ViewTrainingAttendance", new { SessionID = id });
            vm.Attendees = att.Rows.Select(r => (r["FullName"]?.ToString() ?? "", r["AcademicRank"]?.ToString(), r["Email"]?.ToString() ?? ""))
                .OrderBy(a => a.Item1).ToList();
        }
        return vm;
    }

    private async Task LoadToolsAsync(int? selected)
    {
        var tools = await _db.Tools.Where(t => C4Lists.SchedulableToolStatuses.Contains(t.ToolStatus))
            .OrderBy(t => t.ToolName).Select(t => new { t.ToolId, t.ToolName, t.ToolStatus }).ToListAsync();
        ViewBag.Tools = tools.Select(t => new SelectListItem($"{t.ToolName} ({t.ToolStatus})", t.ToolId.ToString(), t.ToolId == selected)).ToList();
    }

    private IActionResult Back(string? from, int sessionId, int? toolId) => from switch
    {
        "session" => RedirectToAction(nameof(Session), new { id = sessionId }),
        "mine" => RedirectToAction(nameof(Mine)),
        _ => RedirectToAction(nameof(Upcoming), new { toolId }),
    };

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
