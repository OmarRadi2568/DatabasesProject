using System.Security.Claims;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 5, Notifications:
/// (a) decision notifications are created by the decision procedures themselves (C5-1) and shown here;
/// (b) University Management broadcast an announcement to every member of a role (BroadcastNotification);
/// (c) every member views their notifications and marks them as read (ViewMyNotifications, MarkNotificationRead).</summary>
[Authorize]
public class NotificationsController : Controller
{
    private readonly ProcedureRunner _proc;

    public NotificationsController(ProcedureRunner proc) => _proc = proc;

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // =====================================================================
    // (c) My notifications
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Index(string? show)
    {
        bool unreadOnly = string.Equals(show, "unread", StringComparison.OrdinalIgnoreCase);
        var all = await LoadAsync();
        return View(new NotificationsVm
        {
            UnreadOnly = unreadOnly,
            AllCount = all.Count,
            UnreadCount = all.Count(n => !n.Read),
            Rows = unreadOnly ? all.Where(n => !n.Read).ToList() : all,
        });
    }

    /// <summary>All of the member's notifications, newest first (the function has no ORDER BY).</summary>
    private async Task<List<NotificationRow>> LoadAsync() =>
        (await _proc.SelectAsync("ViewMyNotifications", new { MemberID = Me, UnreadOnly = false })).Rows
            .Select(r => new NotificationRow(
                Convert.ToInt32(r["NotificationID"]),
                r["MessageContent"] as string ?? "",
                (DateTime)r["CreatedAt"]!,
                r["Urgency"] as string,
                r["Category"] as string,
                Convert.ToBoolean(r["ReadStatus"])))
            .OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id)
            .ToList();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int? id, string? show)
    {
        if (id is null)
        {
            TempData["Error"] = "No notification was chosen. Use the Mark as read button next to a notification.";
            return RedirectToAction(nameof(Index), new { show });
        }
        var mine = (await LoadAsync()).FirstOrDefault(n => n.Id == id);
        if (mine is null)
        {
            TempData["Error"] = $"Notification #{id} is not one of your notifications, so it was not changed. Choose a notification from your list.";
            return RedirectToAction(nameof(Index), new { show });
        }
        if (mine.Read)
        {
            TempData["Error"] = $"Notification #{id} is already marked as read. Nothing was changed.";
            return RedirectToAction(nameof(Index), new { show });
        }

        var result = await _proc.ExecAsync("MarkNotificationRead", new { NotificationID = mine.Id, MemberID = Me });
        if (result.Succeeded)
            TempData["Success"] = $"Notification #{mine.Id} was marked as read successfully.";
        else
            TempData["Error"] = $"Notification #{mine.Id} was not marked as read: {Reason(result)}. Try again.";
        return RedirectToAction(nameof(Index), new { show });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead(string? show)
    {
        var unread = (await LoadAsync()).Where(n => !n.Read).ToList();
        if (unread.Count == 0)
        {
            TempData["Error"] = "You have no unread notifications, so nothing was changed.";
            return RedirectToAction(nameof(Index), new { show });
        }

        int marked = 0;
        string? failure = null;
        foreach (var n in unread)
        {
            var result = await _proc.ExecAsync("MarkNotificationRead", new { NotificationID = n.Id, MemberID = Me });
            if (result.Succeeded) marked++;
            else { failure = Reason(result); break; }
        }
        if (failure is null)
            TempData["Success"] = marked == 1 ? "1 notification was marked as read successfully." : $"{marked} notifications were marked as read successfully.";
        else
            TempData["Error"] = $"Only {marked} of {unread.Count} notifications were marked as read: {failure}. Select Mark all as read again to finish.";
        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // (b) Broadcast an announcement (University Management only)
    // =====================================================================

    [HttpGet, Authorize(Roles = "Management")]
    public IActionResult Broadcast() => View(new BroadcastVm());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Management")]
    public async Task<IActionResult> Broadcast(BroadcastVm vm)
    {
        vm.Message = vm.Message?.Trim();
        if (string.IsNullOrEmpty(vm.Message))
        {
            ModelState.Remove(nameof(vm.Message));
            ModelState.AddModelError(nameof(vm.Message), "Write the announcement. It cannot be empty or only spaces.");
        }
        if (vm.TargetRole != null && !C5Lists.TargetRoles.Any(r => r.Value == vm.TargetRole))
            ModelState.AddModelError(nameof(vm.TargetRole), "Choose one of the listed roles.");
        if (vm.Urgency != null && !C5Lists.Urgencies.Contains(vm.Urgency))
            ModelState.AddModelError(nameof(vm.Urgency), "Choose Low, Normal or High.");
        if (vm.Category != null && !C5Lists.Categories.Contains(vm.Category))
            ModelState.AddModelError(nameof(vm.Category), "Choose one of the listed categories.");

        if (!ModelState.IsValid)
        {
            ViewData["Error"] = "The announcement was not sent: correct the fields marked below and try again.";
            return View(vm);
        }

        string roleText = C5Lists.TargetRoles.First(r => r.Value == vm.TargetRole).Text;
        var result = await _proc.ExecAsync("BroadcastNotification", new
        {
            MessageContent = vm.Message,
            vm.Urgency,
            vm.Category,
            TargetRole = vm.TargetRole,
        });
        if (result.Succeeded)
        {
            TempData["Success"] = $"Your announcement was sent successfully to {roleText}: {result.Message!.Replace("Notification sent successfully to ", "").TrimEnd('.')}.";
            return RedirectToAction(nameof(Broadcast));
        }

        string reason = Reason(result);
        ViewData["Error"] = reason.StartsWith("No member holds this role", StringComparison.OrdinalIgnoreCase)
            ? $"The announcement was not sent: no member holds the role {roleText} yet. Choose another role, or ask a System Admin to assign this role first."
            : $"The announcement was not sent: {reason}. Check the fields and try again.";
        return View(vm);
    }

    /// <summary>The procedure's message without a trailing period or an "Error:" prefix.</summary>
    private static string Reason(ProcResult result)
    {
        string reason = (result.Message ?? "the database did not confirm the change").Trim().TrimEnd('.');
        return reason.StartsWith("Error:", StringComparison.OrdinalIgnoreCase) ? reason[6..].Trim() : reason;
    }
}
