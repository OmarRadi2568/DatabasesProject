using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

public class AccountController : Controller
{
    private const long MaxPictureBytes = 2 * 1024 * 1024;

    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly PasswordService _passwords;
    private readonly IWebHostEnvironment _env;
    private readonly AttemptThrottle _throttle;

    // Failed log-ins per e-mail, and wrong setup codes per IP address, inside a 15-minute window.
    private const int MaxFailedLogins = 10;
    private const int MaxWrongSetupCodes = 30;
    private static readonly TimeSpan ThrottleWindow = TimeSpan.FromMinutes(15);
    private const string LoginFailMessage = "Login failed: Invalid e-mail or password. Check both and try again.";

    // Checked when the e-mail is unknown, so that answer takes as long as a wrong password.
    private static readonly Lazy<string> DummyHash = new(() => new PasswordService().Hash(Guid.NewGuid().ToString()));

    public AccountController(GcaimpContext db, ProcedureRunner proc, PasswordService passwords, IWebHostEnvironment env, AttemptThrottle throttle)
    {
        _db = db;
        _proc = proc;
        _passwords = passwords;
        _env = env;
        _throttle = throttle;
    }

    private string ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private int CurrentMemberId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ---------- Spec (a): System Admin registration ----------
    // Who may register a System Admin:
    //  - FirstAdmin: nobody is a System Admin yet. Open to visitors, but only with the setup code
    //    from configuration (Setup:AdminCode). The new admin chooses their own password.
    //  - ByAdmin: a logged-in System Admin registers another admin. The site generates a one-time
    //    password that must be changed at first login.
    //  - Anyone else is refused. The same check runs on GET and POST.

    private enum RegisterMode { Closed, FirstAdmin, ByAdmin }

    private async Task<RegisterMode> GetRegisterModeAsync()
    {
        if (User.IsInRole("SystemAdmin")) return RegisterMode.ByAdmin;
        if (User.Identity?.IsAuthenticated == true) return RegisterMode.Closed;
        bool adminExists = await _db.AcademicMembers.AnyAsync(m => m.IsSystemAdmin);
        return adminExists ? RegisterMode.Closed : RegisterMode.FirstAdmin;
    }

    private string? ConfiguredSetupCode =>
        HttpContext.RequestServices.GetRequiredService<IConfiguration>()["Setup:AdminCode"] is { Length: > 0 } c ? c : null;

    private static bool SetupCodeMatches(string? entered, string expected) =>
        entered != null && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(entered.Trim()), Encoding.UTF8.GetBytes(expected));

    private IActionResult RegistrationClosed()
    {
        if (User.Identity?.IsAuthenticated == true) return Forbid();
        TempData["Error"] = "Admin registration is closed because a System Admin already exists. Ask a System Admin to register your admin account.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        var mode = await GetRegisterModeAsync();
        if (mode == RegisterMode.Closed) return RegistrationClosed();

        if (mode == RegisterMode.FirstAdmin && ConfiguredSetupCode is null)
            ViewData["Error"] = "First-admin registration is turned off because no setup code is configured. Set Setup:AdminCode in appsettings and restart the site.";

        ViewBag.ByAdmin = mode == RegisterMode.ByAdmin;
        await LoadFacultiesAsync();
        return View(new RegisterAdminVm());
    }

    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterAdminVm vm)
    {
        var mode = await GetRegisterModeAsync();
        if (mode == RegisterMode.Closed) return RegistrationClosed();
        bool byAdmin = mode == RegisterMode.ByAdmin;

        string? password = null;
        if (byAdmin)
        {
            // The admin does not choose the password; the site generates it.
            ModelState.Remove(nameof(vm.Password));
            ModelState.Remove(nameof(vm.ConfirmPassword));
        }
        else
        {
            string? expected = ConfiguredSetupCode;
            string throttleKey = "setup:" + ClientIp;
            if (expected is null)
                ModelState.AddModelError(nameof(vm.SetupCode), "First-admin registration is turned off because no setup code is configured. Set Setup:AdminCode in appsettings and restart the site.");
            else if (_throttle.IsBlocked(throttleKey, MaxWrongSetupCodes))
                ModelState.AddModelError(nameof(vm.SetupCode), "Too many wrong setup codes from this computer. Wait 15 minutes, then try again with the correct code.");
            else if (!SetupCodeMatches(vm.SetupCode, expected))
            {
                _throttle.Fail(throttleKey, ThrottleWindow);
                ModelState.AddModelError(nameof(vm.SetupCode), "The setup code is wrong. Get the code from whoever installed the site and type it exactly.");
            }

            string? pwError = PasswordService.Validate(vm.Password);
            if (pwError != null) ModelState.AddModelError(nameof(vm.Password), pwError);
            password = vm.Password;
        }

        if (ModelState.IsValid)
        {
            password ??= PasswordService.Generate();
            var result = await _proc.ExecAsync("RegisterSystemAdmin", new
            {
                FullName = vm.FullName.Trim(),
                UniversityIDNo = vm.UniversityIdNo.Trim(),
                Email = vm.Email.Trim(),
                Phone = vm.Phone,
                AcademicRank = vm.AcademicRank,
                EmploymentStatus = vm.EmploymentStatus,
                FacultyID = vm.FacultyId,
                PasswordHash = _passwords.Hash(password),
            });

            if (result.Succeeded && !byAdmin)
            {
                TempData["Success"] = "Your System Admin account was created. Log in with your e-mail and password.";
                return RedirectToAction(nameof(Login));
            }
            if (result.Succeeded)
            {
                int newId = result.Get<int>("NewMemberID");
                var pwResult = await _proc.ExecAsync("SetMemberPassword", new
                {
                    MemberID = newId,
                    PasswordHash = _passwords.Hash(password),
                    MustChangePassword = true,
                });
                if (pwResult.Succeeded)
                {
                    TempData["Success"] = $"System Admin {vm.FullName.Trim()} was registered successfully (ID {newId}).";
                    TempData["GeneratedPassword"] = password;
                }
                else
                {
                    TempData["Error"] = $"Admin was registered (ID {newId}) but the first password could not be set: {pwResult.Message}. Use Reset password on this page.";
                }
                return RedirectToAction("Details", "Members", new { id = newId });
            }
            ViewData["Error"] = $"Registration failed: {result.Message}. Correct the details below and try again.";
        }

        ViewBag.ByAdmin = byAdmin;
        await LoadFacultiesAsync();
        return View(vm);
    }

    // ---------- Spec (c): login / logout ----------

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        ViewBag.FirstAdminOpen = !await _db.AcademicMembers.AnyAsync(m => m.IsSystemAdmin);
        return View(new LoginVm { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        ViewBag.FirstAdminOpen = !await _db.AcademicMembers.AnyAsync(m => m.IsSystemAdmin);
        if (!ModelState.IsValid) return View(vm);

        string email = vm.Email.Trim();
        string throttleKey = "login:" + email.ToLowerInvariant();
        // The attempt is counted before the password is checked (so parallel guesses cannot overshoot the limit); success resets it.
        if (!_throttle.TryAttempt(throttleKey, MaxFailedLogins, ThrottleWindow))
        {
            ViewData["Error"] = "Login blocked: too many failed attempts for this e-mail. Wait 15 minutes, then try again, or ask a System Admin to reset your password.";
            return View(vm);
        }

        var result = await _proc.ExecAsync("LoginUser", new { Email = email });
        if (result.Message != "OK")
        {
            // The procedure stops before returning the hash for unknown, blocked or password-less accounts.
            // Check the password first so the account status is only revealed to someone who knows it.
            string? storedHash = await _db.AcademicMembers.Where(m => m.Email == email)
                .Select(m => m.PasswordHash).FirstOrDefaultAsync();
            bool knowsPassword = _passwords.Verify(vm.Password, storedHash ?? DummyHash.Value);

            bool noPasswordSet = result.Message?.StartsWith("No password has been set") == true;
            if (!knowsPassword && !noPasswordSet)
            {
                ViewData["Error"] = LoginFailMessage;
                return View(vm);
            }
            if (knowsPassword) _throttle.Reset(throttleKey);   // the right password is not a guess
            ViewData["Error"] = $"Login failed: {result.Message}";
            return View(vm);
        }

        string passwordHash = result.Get<string>("PasswordHash")!;
        if (!_passwords.Verify(vm.Password, passwordHash))
        {
            ViewData["Error"] = LoginFailMessage;
            return View(vm);
        }
        _throttle.Reset(throttleKey);

        bool mustChange = result.Get<bool>("MustChangePassword");
        await AuthSession.SignInAsync(HttpContext,
            result.Get<int>("MemberID"),
            result.Get<string>("FullName")!,
            result.Get<string>("Email")!,
            (result.Get<string>("Roles") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries),
            result.Get<bool>("IsSystemAdmin"),
            mustChange,
            passwordHash);

        if (mustChange) return RedirectToAction(nameof(ChangePassword));
        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl)) return Redirect(vm.ReturnUrl);
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _proc.ExecAsync("LogoutUser", new { MemberID = CurrentMemberId });
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "You have been logged out.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    // ---------- First-login / voluntary password change ----------

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        ViewData["Forced"] = User.FindFirstValue("MustChangePassword") == "1";
        return View(new ChangePasswordVm());
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordVm vm)
    {
        ViewData["Forced"] = User.FindFirstValue("MustChangePassword") == "1";

        string? pwError = PasswordService.Validate(vm.NewPassword);
        if (pwError != null) ModelState.AddModelError(nameof(vm.NewPassword), pwError);
        if (!ModelState.IsValid) return View(vm);

        var stored = await _db.AcademicMembers.Where(m => m.MemberId == CurrentMemberId)
            .Select(m => m.PasswordHash).FirstOrDefaultAsync();
        if (!_passwords.Verify(vm.CurrentPassword, stored))
        {
            ModelState.AddModelError(nameof(vm.CurrentPassword), "Current password is wrong. Type the password you use to log in now.");
            return View(vm);
        }
        if (vm.NewPassword == vm.CurrentPassword)
        {
            ModelState.AddModelError(nameof(vm.NewPassword), "The new password must be different from the current one. Choose another password.");
            return View(vm);
        }

        string newHash = _passwords.Hash(vm.NewPassword);
        var result = await _proc.ExecAsync("SetMemberPassword", new
        {
            MemberID = CurrentMemberId,
            PasswordHash = newHash,
            MustChangePassword = false,
        });
        if (!result.Succeeded)
        {
            ViewData["Error"] = $"Password not changed: {result.Message}. Try again.";
            return View(vm);
        }

        // Refresh the cookie so the forced-change flag is cleared.
        await AuthSession.RefreshAsync(HttpContext, mustChange: false, newHash);

        TempData["Success"] = "Your password was changed successfully.";
        return RedirectToAction("Index", "Home");
    }

    // ---------- Spec (c): own profile + Bonus: profile picture ----------

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var result = await _proc.SelectAsync("ViewMyProfile", new { MemberID = CurrentMemberId });
        if (result.First is null)
        {
            TempData["Error"] = "Your profile could not be loaded. Log out and log in again.";
            return RedirectToAction("Index", "Home");
        }
        return View(result.First);
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadPicture(IFormFile? picture)
    {
        if (picture is null || picture.Length == 0)
        {
            TempData["Error"] = "No picture uploaded: choose a JPG or PNG file first, then press Upload.";
            return RedirectToAction(nameof(Profile));
        }
        if (picture.Length > MaxPictureBytes)
        {
            TempData["Error"] = "Picture not uploaded: the file is larger than 2 MB. Choose a JPG or PNG under 2 MB.";
            return RedirectToAction(nameof(Profile));
        }

        string ext = Path.GetExtension(picture.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png"))
        {
            TempData["Error"] = "Picture not uploaded: only JPG and PNG files are allowed. Convert the image and try again.";
            return RedirectToAction(nameof(Profile));
        }

        // The content must really be a whole image, not a renamed or cut-off file:
        // check the start signature and the end-of-image marker.
        byte[] data;
        using (var ms = new MemoryStream())
        {
            await picture.CopyToAsync(ms);
            data = ms.ToArray();
        }
        if (!IsCompleteImage(data, ext == ".png"))
        {
            TempData["Error"] = "Picture not uploaded: the file is not a valid or complete image. Choose a real JPG or PNG file.";
            return RedirectToAction(nameof(Profile));
        }

        string dir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        string fileName = $"{CurrentMemberId}-{Guid.NewGuid():N}{ext}";
        await System.IO.File.WriteAllBytesAsync(Path.Combine(dir, fileName), data);

        string? oldPath = await _db.AcademicMembers.Where(m => m.MemberId == CurrentMemberId)
            .Select(m => m.ProfilePicturePath).FirstOrDefaultAsync();

        var result = await _proc.ExecAsync("UpdateProfilePicture", new
        {
            MemberID = CurrentMemberId,
            ProfilePicturePath = "/uploads/" + fileName,
        });
        if (!result.Succeeded)
        {
            System.IO.File.Delete(Path.Combine(dir, fileName));
            TempData["Error"] = $"Picture not saved: {result.Message}. Try again.";
            return RedirectToAction(nameof(Profile));
        }

        if (!string.IsNullOrEmpty(oldPath))
        {
            string oldFile = Path.Combine(dir, Path.GetFileName(oldPath));
            if (System.IO.File.Exists(oldFile)) System.IO.File.Delete(oldFile);
        }

        TempData["Success"] = "Profile picture updated successfully.";
        return RedirectToAction(nameof(Profile));
    }

    // ---------- helpers ----------

    private static bool IsCompleteImage(byte[] d, bool png)
    {
        int end = d.Length;
        while (end > 0 && d[end - 1] == 0) end--;          // ignore zero padding after the image
        if (png)
        {
            byte[] sig = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
            // Last chunk must be IEND: "IEND" followed by its 4-byte CRC.
            return d.Length >= 20 && d.AsSpan(0, 8).SequenceEqual(sig) && end >= 12 &&
                   d[end - 8] == 0x49 && d[end - 7] == 0x45 && d[end - 6] == 0x4E && d[end - 5] == 0x44;
        }
        // JPEG: starts with SOI (FF D8 FF) and ends with EOI (FF D9).
        return d.Length >= 4 && d[0] == 0xFF && d[1] == 0xD8 && d[2] == 0xFF && end >= 4 && d[end - 2] == 0xFF && d[end - 1] == 0xD9;
    }

    private async Task LoadFacultiesAsync()
    {
        var faculties = await _db.Faculties.OrderBy(f => f.FacultyName).ToListAsync();
        ViewBag.Faculties = new SelectList(faculties, nameof(Faculty.FacultyId), nameof(Faculty.FacultyName));
    }
}
