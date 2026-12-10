using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>System Admin pages: add members, view any member, change account status, assign roles.</summary>
[Authorize(Roles = "SystemAdmin")]
public class MembersController : Controller
{
    private static readonly string[] Statuses = { "Active", "Suspended", "Deactivated" };

    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly PasswordService _passwords;
    private readonly IWebHostEnvironment _env;

    public MembersController(GcaimpContext db, ProcedureRunner proc, PasswordService passwords, IWebHostEnvironment env)
    {
        _db = db;
        _proc = proc;
        _passwords = passwords;
        _env = env;
    }

    private int CurrentMemberId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ---------- Spec (d): find a member by ID ----------

    [HttpGet]
    public IActionResult Find() => View();

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            TempData["Error"] = "Enter a member ID (a whole number) to search.";
            return RedirectToAction(nameof(Find));
        }

        var vm = await LoadMemberAsync(id.Value);
        if (vm is null)
        {
            TempData["Error"] = $"Member {id} was not found. Check the ID and try again.";
            return RedirectToAction(nameof(Find));
        }

        // Names for the IDs the procedure returns, so the page reads well.
        if (int.TryParse(vm.Text("FacultyID"), out int facultyId))
            ViewBag.FacultyName = await _db.Faculties.Where(f => f.FacultyId == facultyId)
                .Select(f => f.FacultyName).FirstOrDefaultAsync();
        if (int.TryParse(vm.Text("SupervisorID"), out int supervisorId))
            ViewBag.SupervisorName = await _db.AcademicMembers.Where(m => m.MemberId == supervisorId)
                .Select(m => m.FullName).FirstOrDefaultAsync();
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, string status)
    {
        if (id == CurrentMemberId && status != "Active")
        {
            TempData["Error"] = "Status not changed: you cannot suspend or deactivate your own account. Ask another System Admin to do it.";
            return RedirectToAction(nameof(Details), new { id });
        }
        if (!Statuses.Contains(status))
        {
            TempData["Error"] = "Status not changed: choose Active, Suspended or Deactivated.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await _proc.ExecAsync("UpdateAccountStatus", new { MemberID = id, AccountStatus = status });
        if (result.Succeeded)
        {
            TempData["Success"] = $"Account status set to {status} successfully.";
            if (status == "Deactivated" && await RemovePictureAsync(id))
                TempData["Success"] += " The member's profile picture was removed, so their initials show again.";
        }
        else TempData["Error"] = $"Status not changed: {result.Message}";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(int id)
    {
        string password = PasswordService.Generate();
        string hash = _passwords.Hash(password);
        var result = await _proc.ExecAsync("SetMemberPassword", new
        {
            MemberID = id,
            PasswordHash = hash,
            MustChangePassword = true,
        });
        if (result.Succeeded && id == CurrentMemberId)
        {
            // Own account: the reset ends the old session, so sign in again on the new password
            // and go straight to Change password, where the temporary password is shown once.
            await AuthSession.RefreshAsync(HttpContext, mustChange: true, hash);
            TempData["Success"] = "Your password was reset successfully. Use the temporary password below as the current password and choose a new one now.";
            TempData["GeneratedPassword"] = password;
            return RedirectToAction("ChangePassword", "Account");
        }
        if (result.Succeeded)
        {
            TempData["Success"] = "Password reset successfully. The member must change it at the next login.";
            TempData["GeneratedPassword"] = password;
        }
        else TempData["Error"] = $"Password not reset: {result.Message}";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------- Spec (b): add a new academic member ----------

    [HttpGet]
    public async Task<IActionResult> Add()
    {
        await LoadFacultiesAsync();
        return View(new AddMemberVm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddMemberVm vm)
    {
        if (!Statuses.Contains(vm.AccountStatus))
            ModelState.AddModelError(nameof(vm.AccountStatus), "Choose Active, Suspended or Deactivated.");

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("AddAcademicMember", new
            {
                FullName = vm.FullName.Trim(),
                UniversityIDNo = vm.UniversityIdNo.Trim(),
                Email = vm.Email.Trim(),
                Phone = vm.Phone,
                AcademicRank = vm.AcademicRank,
                EmploymentStatus = vm.EmploymentStatus,
                AccountStatus = vm.AccountStatus,
                FacultyID = vm.FacultyId,
            });

            if (result.Succeeded)
            {
                int newId = result.Get<int>("NewMemberID");
                string password = PasswordService.Generate();
                var pwResult = await _proc.ExecAsync("SetMemberPassword", new
                {
                    MemberID = newId,
                    PasswordHash = _passwords.Hash(password),
                    MustChangePassword = true,
                });

                if (pwResult.Succeeded)
                {
                    TempData["Success"] = $"Member {vm.FullName.Trim()} was added successfully (ID {newId}).";
                    TempData["GeneratedPassword"] = password;
                }
                else
                {
                    TempData["Error"] = $"Member was added (ID {newId}) but the password could not be set: {pwResult.Message}. Use Reset password on this page.";
                }
                return RedirectToAction(nameof(Details), new { id = newId });
            }
            ViewData["Error"] = $"Member not added: {result.Message}. Correct the details below and try again.";
        }

        await LoadFacultiesAsync();
        return View(vm);
    }

    // ---------- Spec (e): register an existing member as Instructor / TA ----------

    [HttpGet]
    public async Task<IActionResult> AssignInstructor(int id)
    {
        var member = await _db.AcademicMembers.FindAsync(id);
        if (member is null) return MemberNotFound(id);
        return View(new AssignInstructorVm { MemberId = id, MemberName = member.FullName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignInstructor(AssignInstructorVm vm)
    {
        var member = await _db.AcademicMembers.FindAsync(vm.MemberId);
        if (member is null) return MemberNotFound(vm.MemberId);
        vm.MemberName = member.FullName;

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("AssignInstructorRole", new
            {
                MemberID = vm.MemberId,
                ResearchArea = vm.ResearchArea,
                OfficeLocation = vm.OfficeLocation,
                TeachingLoad = vm.TeachingLoad,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"{member.FullName} is now an Academic Instructor (role assigned successfully).";
                return RedirectToAction(nameof(Details), new { id = vm.MemberId });
            }
            ViewData["Error"] = $"Role not assigned: {result.Message}. Correct the details below and try again.";
        }
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> AssignTeachingAssistant(int id)
    {
        var member = await _db.AcademicMembers.FindAsync(id);
        if (member is null) return MemberNotFound(id);
        await LoadSupervisorsAsync(id);
        return View(new AssignTaVm { MemberId = id, MemberName = member.FullName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTeachingAssistant(AssignTaVm vm)
    {
        var member = await _db.AcademicMembers.FindAsync(vm.MemberId);
        if (member is null) return MemberNotFound(vm.MemberId);
        vm.MemberName = member.FullName;

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("AssignTeachingAssistantRole", new
            {
                MemberID = vm.MemberId,
                AssistantLevel = vm.AssistantLevel,
                SupervisorID = vm.SupervisorId,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"{member.FullName} is now a Teaching Assistant (role assigned successfully).";
                return RedirectToAction(nameof(Details), new { id = vm.MemberId });
            }
            ViewData["Error"] = $"Role not assigned: {result.Message}. Correct the details below and try again.";
        }

        await LoadSupervisorsAsync(vm.MemberId);
        return View(vm);
    }

    // ---------- helpers ----------

    /// <summary>Clears a member's profile picture (their initials show again) and deletes the uploaded file.
    /// Returns true when a picture was removed.</summary>
    private async Task<bool> RemovePictureAsync(int memberId)
    {
        string? path = await _db.AcademicMembers.Where(m => m.MemberId == memberId)
            .Select(m => m.ProfilePicturePath).FirstOrDefaultAsync();
        if (string.IsNullOrEmpty(path)) return false;

        var cleared = await _proc.ExecAsync("UpdateProfilePicture", new { MemberID = memberId, ProfilePicturePath = (string?)null });
        if (!cleared.Succeeded) return false;

        // Only files this site saved itself (/uploads/<file name>) are deleted.
        if (path.StartsWith("/uploads/", StringComparison.Ordinal))
        {
            string name = Path.GetFileName(path);
            string file = Path.Combine(_env.WebRootPath, "uploads", name);
            if (name.Length > 0 && System.IO.File.Exists(file))
            {
                try { System.IO.File.Delete(file); } catch (IOException) { /* the path is already cleared; a leftover file is harmless */ }
            }
        }
        return true;
    }

    private IActionResult MemberNotFound(int id)
    {
        TempData["Error"] = $"Member {id} was not found. Check the ID and try again.";
        return RedirectToAction(nameof(Find));
    }

    private async Task<MemberDetailsVm?> LoadMemberAsync(int id)
    {
        var result = await _proc.SelectAsync("ViewMemberInfo", new { MemberID = id });
        if (result.First is null) return null;

        // ViewMemberInfo returns one row per access scope.
        return new MemberDetailsVm
        {
            Info = result.First,
            AccessScopes = result.Rows
                .Select(r => r.TryGetValue("AccessScope", out var s) ? s?.ToString() : null)
                .Where(s => !string.IsNullOrEmpty(s)).Select(s => s!).Distinct().ToList(),
        };
    }

    private async Task LoadFacultiesAsync()
    {
        var faculties = await _db.Faculties.OrderBy(f => f.FacultyName).ToListAsync();
        ViewBag.Faculties = new SelectList(faculties, nameof(Faculty.FacultyId), nameof(Faculty.FacultyName));
    }

    private async Task LoadSupervisorsAsync(int excludeMemberId)
    {
        var instructors = await (from i in _db.AcademicInstructors
                                 join m in _db.AcademicMembers on i.MemberId equals m.MemberId
                                 where i.MemberId != excludeMemberId
                                 orderby m.FullName
                                 select new { i.MemberId, Label = m.FullName + " (ID " + i.MemberId + ")" }).ToListAsync();
        ViewBag.Supervisors = new SelectList(instructors, "MemberId", "Label");
    }
}
