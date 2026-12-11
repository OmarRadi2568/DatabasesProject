using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<GcaimpContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<PasswordService>();
builder.Services.AddScoped<ProcedureRunner>();
builder.Services.AddScoped<ProposalQueries>();
builder.Services.AddScoped<SemesterService>();
builder.Services.AddScoped<OutcomeQueries>();
builder.Services.AddScoped<InitiativeQueries>();   // Component 4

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
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Basic security headers: no MIME sniffing (uploads are served from wwwroot), no framing (clickjacking).
app.Use(async (context, next) =>
{
    var h = context.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";
    h["X-Frame-Options"] = "DENY";
    h["Referrer-Policy"] = "same-origin";
    h["Content-Security-Policy"] = "frame-ancestors 'none'; object-src 'none'; base-uri 'self'";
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
