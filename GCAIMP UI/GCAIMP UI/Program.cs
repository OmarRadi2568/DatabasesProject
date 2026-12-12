using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(o =>
{
    o.Filters.AddService<DuplicateSubmitFilter>();
    o.ModelBinderProviders.Insert(0, new StrictIntModelBinderProvider());
});
builder.Services.AddSingleton<DuplicateSubmitFilter>();
builder.Services.AddDbContext<GcaimpContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<PasswordService>();
builder.Services.AddScoped<ProcedureRunner>();
builder.Services.AddScoped<ProposalQueries>();
builder.Services.AddScoped<SemesterService>();
builder.Services.AddScoped<OutcomeQueries>();
builder.Services.AddScoped<InitiativeQueries>();   // Component 4

builder.Services.AddAntiforgery(o =>
{
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<MemoryTicketStore>();
builder.Services.AddSingleton<AttemptThrottle>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.Name = "GCAIMP.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        // Secure outside Development; Development runs on plain http (port 5080), where a Secure cookie would never be sent.
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
        options.Events.OnValidatePrincipal = async context =>
        {
            // Every request: end the session if the account was suspended/deactivated/removed,
            // or if the password changed since this session logged in (member change or admin reset).
            var idClaim = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out int memberId)) { context.RejectPrincipal(); return; }
            var db = context.HttpContext.RequestServices.GetRequiredService<GcaimpContext>();
            var member = await db.AcademicMembers.Where(m => m.MemberId == memberId)
                .Select(m => new { m.AccountStatus, m.PasswordHash }).FirstOrDefaultAsync();

            string? reason =
                member is null ? "You have been signed out: your account no longer exists."
                : member.AccountStatus != "Active" ? $"You have been signed out. Your account is {member.AccountStatus}. Contact a System Admin to have it activated."
                : SessionStamp.For(member.PasswordHash) != context.Principal!.FindFirstValue(SessionStamp.ClaimType)
                    ? "You have been signed out because your password was changed. Log in with the new password."
                : null;
            if (reason is null) return;

            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var tempData = context.HttpContext.RequestServices.GetRequiredService<ITempDataDictionaryFactory>()
                .GetTempData(context.HttpContext);
            tempData["Error"] = reason;
            tempData.Save();
        };
    });
// Sessions live on the server; the cookie only carries a key (logout really ends the session).
builder.Services.AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
    .Configure<MemoryTicketStore>((options, store) => options.SessionStore = store);

var app = builder.Build();

// Evidence files are private: move any left in the public wwwroot folder to App_Data, which is served only
// through EvidenceFilesController after an access check.
{
    string oldDir = Path.Combine(app.Environment.WebRootPath ?? "", "uploads", "evidence");
    string newDir = Path.Combine(app.Environment.ContentRootPath, "App_Data", "evidence");
    Directory.CreateDirectory(newDir);
    if (Directory.Exists(oldDir))
        foreach (var f in Directory.GetFiles(oldDir))
        {
            string dest = Path.Combine(newDir, Path.GetFileName(f));
            if (!File.Exists(dest)) File.Move(f, dest);
        }
}

// Configure the HTTP request pipeline.
// Unhandled errors (for example the database being offline) show the friendly error page in every environment,
// never the developer exception page with SQL Server text and a stack trace.
// The page is written here, not by a view: the layout reads the database, which may be the very thing that failed.
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.WriteAsync(
        "<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>Something went wrong</title>" +
        "<style>body{font-family:Inter,Arial,sans-serif;background:#f6f3ee;color:#1b1f23;display:flex;justify-content:center;padding:4rem 1rem}" +
        ".box{max-width:34rem;background:#fff;border:1px solid #e1d9cc;border-radius:12px;padding:2rem}a{color:#0f766e}</style></head><body><div class=\"box\">" +
        "<h1 style=\"font-size:1.4rem\">Something went wrong</h1>" +
        "<p>The page could not be completed, most likely because of a database error. Nothing was changed.</p>" +
        "<p>Go back and try again. If it keeps failing, contact the site administrator.</p>" +
        "<p><a href=\"/\">Back to the home page</a></p></div></body></html>");
}));
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Basic security headers: no MIME sniffing (uploads are served from wwwroot), no framing (clickjacking).
app.Use(async (context, next) =>
{
    if (HttpMethods.IsTrace(context.Request.Method))
    {
        context.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
        return;
    }
    // Set when the response starts, because the exception handler clears headers on an error response.
    context.Response.OnStarting(() =>
    {
        var h = context.Response.Headers;
        h["X-Content-Type-Options"] = "nosniff";
        h["X-Frame-Options"] = "DENY";
        h["Referrer-Policy"] = "same-origin";
        h["Content-Security-Policy"] = "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
                                       "font-src 'self' https://fonts.gstatic.com; img-src 'self' data:; form-action 'self'; " +
                                       "frame-ancestors 'none'; object-src 'none'; base-uri 'self'";
        h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
        return Task.CompletedTask;
    });
    await next();
});
// A post larger than the 12 MB limit gets a friendly message instead of a dropped connection.
app.Use(async (context, next) =>
{
    if (HttpMethods.IsPost(context.Request.Method) && context.Request.ContentLength > 12 * 1024 * 1024)
    {
        context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
        context.Response.Headers.Connection = "close";
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync(
            "<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>File too large</title></head><body style=\"font-family:Arial,sans-serif;padding:3rem\">" +
            "<h1>File too large</h1><p>The upload is larger than 10 MB, so nothing was saved. Choose a smaller file, or upload it elsewhere and paste a link.</p>" +
            "<p>Use your browser's Back button, or <a href=\"/\">return to the home page</a>.</p></body></html>");
        return;
    }
    await next();
});
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Members with a default/reset password must choose their own before using anything else.
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true &&
        context.User.FindFirstValue("MustChangePassword") == "1")
    {
        var path = context.Request.Path;
        bool allowed = path.StartsWithSegments("/Account/ChangePassword") ||
                       path.StartsWithSegments("/Account/Logout") ||
                       path.StartsWithSegments("/lib") || path.StartsWithSegments("/css") ||
                       path.StartsWithSegments("/js") || path.StartsWithSegments("/favicon.ico");
        if (!allowed)
        {
            context.Response.Redirect("/Account/ChangePassword");
            return;
        }
    }
    await next();
});

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
