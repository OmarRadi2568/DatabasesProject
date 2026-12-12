using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace GCAIMP_UI.Services;

/// <summary>
/// Double-click protection for every form: when the same member posts the same data to the same action
/// again within a few seconds (double-click, parallel submit, Back and resubmit), the second post is not run.
/// The member is sent back to the page they came from with a message, and nothing is saved twice.
/// Login and logout are left alone so failed logins keep being counted one by one.
/// </summary>
public class DuplicateSubmitFilter : IAsyncActionFilter
{
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(4);
    private readonly IMemoryCache _cache;
    private readonly object _gate = new();

    public DuplicateSubmitFilter(IMemoryCache cache) => _cache = cache;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var req = context.HttpContext.Request;
        if (!HttpMethods.IsPost(req.Method) || !req.HasFormContentType ||
            context.HttpContext.User.Identity?.IsAuthenticated != true ||
            req.Path.StartsWithSegments("/Account/Login") || req.Path.StartsWithSegments("/Account/Logout"))
        {
            await next();
            return;
        }

        var sb = new StringBuilder();
        sb.Append(context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)).Append('|').Append(req.Path.Value?.ToLowerInvariant()).Append('|');
        foreach (var kv in req.Form.OrderBy(k => k.Key, StringComparer.Ordinal))
        {
            if (kv.Key == "__RequestVerificationToken") continue;
            sb.Append(kv.Key).Append('=').Append(kv.Value.ToString()).Append('&');
        }
        foreach (var f in req.Form.Files) sb.Append("file:").Append(f.FileName).Append(':').Append(f.Length).Append('&');
        string key = "dup:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString())));

        bool duplicate;
        lock (_gate)
        {
            duplicate = _cache.TryGetValue(key, out _);
            if (!duplicate) _cache.Set(key, true, Window);
        }

        if (duplicate && context.Controller is Controller c)
        {
            c.TempData["Error"] = "This form was already submitted a moment ago, so it was not saved twice. Check the page below to see the result of the first submission.";
            string back = req.Headers.Referer.ToString();
            context.Result = new LocalRedirectResult(Uri.TryCreate(back, UriKind.Absolute, out var u) && u.Host == req.Host.Host ? u.PathAndQuery : "/");
            return;
        }
        await next();
    }
}
