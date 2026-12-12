using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Serves uploaded evidence files (kept outside wwwroot) to the initiative's submitter and members,
/// and to the dean of the initiative's faculty. Everyone else gets 404, like a missing file.</summary>
[Authorize]
public class EvidenceFilesController : Controller
{
    private readonly GcaimpContext _db;
    private readonly InitiativeQueries _queries;
    private readonly IWebHostEnvironment _env;

    public EvidenceFilesController(GcaimpContext db, InitiativeQueries queries, IWebHostEnvironment env)
    {
        _db = db;
        _queries = queries;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        int me = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var ev = await _db.Evidences.Where(e => e.EvidenceId == id)
            .Select(e => new { e.InitiativeId, e.FilePathOrUrl }).FirstOrDefaultAsync();
        if (ev is null || !ev.FilePathOrUrl.StartsWith("/uploads/evidence/", StringComparison.Ordinal)) return NotFound();

        bool allowed = await _queries.CanViewAsync(ev.InitiativeId, me)
            || await _db.InnovationInitiatives.AnyAsync(i => i.InitiativeId == ev.InitiativeId && i.Faculty.DeanId == me);
        if (!allowed) return NotFound();

        string name = Path.GetFileName(ev.FilePathOrUrl);
        string path = Path.Combine(_env.ContentRootPath, "App_Data", "evidence", name);
        if (!System.IO.File.Exists(path)) return NotFound();

        string type = Path.GetExtension(name).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            ".zip" => "application/zip",
            _ => "application/octet-stream",
        };
        Response.Headers["Cache-Control"] = "private, no-store";
        return PhysicalFile(path, type);
    }
}
