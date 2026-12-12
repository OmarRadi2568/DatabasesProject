using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace GCAIMP_UI.Services;

/// <summary>
/// Keeps login sessions on the server. The cookie only holds a random key, so logging out
/// removes the session and an old or copied cookie stops working at once.
/// Sessions are held in memory: restarting the site logs everyone out.
/// </summary>
public class MemoryTicketStore : ITicketStore
{
    private readonly IMemoryCache _cache;
    public MemoryTicketStore(IMemoryCache cache) => _cache = cache;

    public async Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        string key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        await RenewAsync(key, ticket);
        return key;
    }

    public Task RenewAsync(string key, AuthenticationTicket ticket)
    {
        var options = new MemoryCacheEntryOptions();
        if (ticket.Properties.ExpiresUtc is { } expires) options.SetAbsoluteExpiration(expires);
        _cache.Set(key, ticket, options);
        return Task.CompletedTask;
    }

    public Task<AuthenticationTicket?> RetrieveAsync(string key) =>
        Task.FromResult(_cache.TryGetValue(key, out AuthenticationTicket? t) ? t : null);

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }
}

/// <summary>A short fingerprint of the stored password hash, kept in the login cookie.
/// When the password changes (by the member or an admin reset) older sessions no longer match.</summary>
public static class SessionStamp
{
    public const string ClaimType = "pwstamp";

    public static string For(string? passwordHash) =>
        passwordHash is null ? "" : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(passwordHash)))[..16];
}

/// <summary>Counts failed attempts per key (an e-mail or an IP address) inside a time window.</summary>
public class AttemptThrottle
{
    private readonly IMemoryCache _cache;
    public AttemptThrottle(IMemoryCache cache) => _cache = cache;

    private sealed class Counter { public int Count; }

    public bool IsBlocked(string key, int max) =>
        _cache.TryGetValue("throttle:" + key, out Counter? c) && c!.Count >= max;

    private readonly object _gate = new();

    /// <summary>Counts one attempt and says whether it may go ahead. Check and count happen together, so parallel
    /// requests cannot all slip in before the counter reaches the limit. Call <see cref="Reset"/> on success.</summary>
    public bool TryAttempt(string key, int max, TimeSpan window)
    {
        lock (_gate)
        {
            if (IsBlocked(key, max)) return false;
            Fail(key, window);
            return true;
        }
    }

    public void Fail(string key, TimeSpan window)
    {
        var c = _cache.GetOrCreate("throttle:" + key, e => { e.AbsoluteExpirationRelativeToNow = window; return new Counter(); })!;
        Interlocked.Increment(ref c.Count);
    }

    public void Reset(string key) => _cache.Remove("throttle:" + key);
}

/// <summary>Creates the login session (cookie key + server-side ticket) with the member's claims.</summary>
public static class AuthSession
{
    public static Task SignInAsync(HttpContext http, int memberId, string fullName, string email,
        IEnumerable<string> roles, bool isSystemAdmin, bool mustChange, string passwordHash)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, memberId.ToString()),
            new(ClaimTypes.Name, fullName),
            new(ClaimTypes.Email, email),
            new("MustChangePassword", mustChange ? "1" : "0"),
            new(SessionStamp.ClaimType, SessionStamp.For(passwordHash)),
        };
        claims.AddRange(roles.Where(r => r != "SystemAdmin").Select(r => new Claim(ClaimTypes.Role, r)));
        if (isSystemAdmin) claims.Add(new Claim(ClaimTypes.Role, "SystemAdmin"));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }

    /// <summary>Signs the current user in again (same roles) after their own password changed.</summary>
    public static Task RefreshAsync(HttpContext http, bool mustChange, string newPasswordHash)
    {
        var u = http.User;
        var roles = u.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();
        return SignInAsync(http, int.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier)!), u.Identity!.Name!,
            u.FindFirstValue(ClaimTypes.Email)!, roles, roles.Contains("SystemAdmin"), mustChange, newPasswordHash);
    }
}
