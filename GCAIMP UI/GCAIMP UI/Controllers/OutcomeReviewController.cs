using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 2 (Curriculum Reviewer): approve or reject outcome mappings, the curriculum map of a program,
/// its uncovered PLOs and the attainment of its PLOs in a semester. Reviewers work only on their own faculty's
/// programs (C2-6, C2-17). Uses ReviewOutcomeMapping, ViewProgramCurriculumMap, GetPLOCoverageSummary,
/// GetUncoveredPLOs and GetPLOAttainment.</summary>
[Authorize(Roles = "CurriculumReviewer")]
public class OutcomeReviewController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly OutcomeQueries _q;
    private readonly SemesterService _semesters;

    public OutcomeReviewController(GcaimpContext db, ProcedureRunner proc, OutcomeQueries q, SemesterService semesters)
    {
        _db = db;
        _proc = proc;
        _q = q;
        _semesters = semesters;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public static readonly string[] Decisions = { "Approved", "Rejected" };

    // =====================================================================
    // Learning Outcomes (c): approve or reject outcome mappings
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Pending()
    {
        var programs = await _q.FacultyProgramsAsync(Me);
        ViewBag.HasPrograms = programs.Count > 0;
        return View(await _q.PendingMappingsAsync(programs.Select(p => p.ProgramId)));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(int? mappingId, string? decision)
    {
        if (mappingId is null)
            return Refuse("No mapping was chosen. Choose a mapping from the list below and select Approve or Reject.");
        var mapping = await _db.OutcomeMappings.Include(m => m.Plo).ThenInclude(p => p.Program)
            .FirstOrDefaultAsync(m => m.MappingId == mappingId);
        if (mapping is null)
            return Refuse($"Mapping #{mappingId} does not exist. Choose a mapping from the list below.");
        var programs = await _q.FacultyProgramsAsync(Me);
        if (!programs.Any(p => p.ProgramId == mapping.ProgramId))
            return Refuse($"Mapping #{mapping.MappingId} belongs to {mapping.Plo.Program.ProgramName}, which is outside your faculty. You can only review mappings of your faculty's programs.");
        if (decision is null || !Decisions.Contains(decision))
            return Refuse($"Mapping #{mapping.MappingId} was not decided: the decision must be Approve or Reject. Use one of the two buttons.");
        if (mapping.MappingStatus != "Pending")
            return Refuse($"Mapping #{mapping.MappingId} was already {mapping.MappingStatus.ToLowerInvariant()}, and decisions are final. Nothing was changed.");

        var result = await _proc.ExecAsync("ReviewOutcomeMapping", new { MappingID = mapping.MappingId, MappingStatus = decision });
        if (result.Succeeded)
        {
            TempData["Success"] = $"Mapping #{mapping.MappingId} ({mapping.CourseCode} {mapping.Ilocode} → {mapping.Plocode} of {mapping.Plo.Program.ProgramName}) was {decision.ToLowerInvariant()} successfully."
                + (decision == "Approved" ? " It now appears on the program's curriculum map." : "");
            return RedirectToAction(nameof(Pending));
        }
        string reason = (result.Message ?? "the database did not confirm the change").Trim().TrimEnd('.');
        if (reason.StartsWith("Error:", StringComparison.OrdinalIgnoreCase)) reason = reason[6..].Trim();
        return Refuse($"Mapping #{mapping.MappingId} was not decided: {reason}. Try again.");
    }

    private IActionResult Refuse(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Pending));
    }

    // =====================================================================
    // Learning Outcomes (d): curriculum map of a program, with its coverage summary
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Map(int? programId)
    {
        var program = await ChooseProgramAsync(programId, "Show map");
        if (program is null) return View(new CurriculumMapVm());

        var rows = await _proc.SelectAsync("ViewProgramCurriculumMap", new { ProgramID = program.ProgramId });
        var summary = await _proc.SelectAsync("GetPLOCoverageSummary", new { ProgramID = program.ProgramId });
        if (rows.Message != null && rows.Rows.Count == 0 || summary.Message != null && summary.Rows.Count == 0)
            ViewData["Error"] = "The curriculum map could not be loaded: a database error occurred. Try again; if it keeps failing, contact the site administrator.";

        var plos = await PlosAsync(program.ProgramId);
        var courseCodes = rows.Rows.Select(r => r["CourseCode"]!.ToString()!).Distinct().ToList();
        var statements = await _db.Ilos.Where(i => courseCodes.Contains(i.CourseCode))
            .Select(i => new { i.CourseCode, i.Ilocode, i.Ilostatement }).ToListAsync();

        var entries = rows.Rows.Select(r => new MapEntry(
            r["PLOCode"]!.ToString()!, r["CourseCode"]!.ToString()!, r["CourseTitle"]!.ToString()!, r["ILOCode"]!.ToString()!,
            statements.FirstOrDefault(s => s.CourseCode == r["CourseCode"]!.ToString() && s.Ilocode == r["ILOCode"]!.ToString())?.Ilostatement ?? "",
            r["CoverageLevel"]!.ToString()!, Convert.ToBoolean(r["IsAssessmentPoint"])))
            .OrderBy(e => OutcomeQueries.PloSortKey(e.PloCode)).ThenBy(e => e.CourseCode).ThenBy(e => OutcomeQueries.PloSortKey(e.IloCode))
            .ToList();
        var coverage = summary.Rows.Select(r => new CoverageLine(r["PLOCode"]!.ToString()!, r["CoverageLevel"]!.ToString()!,
                Convert.ToInt32(r["CourseCount"]), Convert.ToInt32(r["AssessmentPoints"])))
            .OrderBy(c => OutcomeQueries.PloSortKey(c.PloCode)).ThenBy(c => Array.IndexOf(OutcomeQueries.CoverageLevels, c.Level)).ToList();

        return View(new CurriculumMapVm { Program = program, Plos = plos, Entries = entries, Coverage = coverage });
    }

    // =====================================================================
    // Learning Outcomes (e): PLOs not covered by any approved mapping
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Uncovered(int? programId)
    {
        var program = await ChooseProgramAsync(programId, "Show PLOs");
        ViewBag.Program = program;
        if (program is null) return View(new List<PloInfo>());

        var result = await _proc.SelectAsync("GetUncoveredPLOs", new { ProgramID = program.ProgramId });
        if (result.Message != null && result.Rows.Count == 0)
            ViewData["Error"] = "The uncovered PLOs could not be loaded: a database error occurred. Try again; if it keeps failing, contact the site administrator.";
        var plos = await PlosAsync(program.ProgramId);
        ViewBag.PloCount = plos.Count;
        var uncovered = result.Rows.Select(r => r["PLOCode"]!.ToString()!).ToHashSet();
        return View(plos.Where(p => uncovered.Contains(p.Code)).ToList());
    }

    // =====================================================================
    // Assessment (c): attainment rate of each PLO of a program in a semester
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Attainment(int? programId, int? semesterId)
    {
        var all = await _semesters.AllAsync();
        ViewBag.Semesters = SemesterService.Options(all, onlyOpen: false);
        Semester? semester = semesterId is int sid ? all.FirstOrDefault(s => s.SemesterId == sid) : null;
        if (Request.Query.ContainsKey("semesterId") && semester is null)
            ViewData["Error"] = "That semester does not exist, so the current semester is shown. Choose a semester from the list.";
        semester ??= SemesterService.Current(all);
        ViewBag.Semester = semester;

        var program = await ChooseProgramAsync(programId, "Show attainment", keepError: ViewData["Error"] != null);
        if (program is null || semester is null) return View(new List<AttainmentRow>());

        var rows = new List<AttainmentRow>();
        foreach (var plo in await PlosAsync(program.ProgramId))
        {
            var r = await _proc.ScalarAsync("GetPLOAttainment", new { ProgramID = program.ProgramId, PLOCode = plo.Code, SemesterID = semester.SemesterId });
            if (r.Message != null)
            {
                ViewData["Error"] = "The attainment rates could not be loaded: a database error occurred. Try again; if it keeps failing, contact the site administrator.";
                return View(new List<AttainmentRow>());
            }
            rows.Add(new AttainmentRow(plo.Code, plo.Statement, plo.Category, r.Get<decimal?>("Value")));
        }
        return View(rows);
    }

    // =====================================================================
    // helpers
    // =====================================================================

    /// <summary>Fills the program picker with the reviewer's faculty programs and returns the chosen one, or null
    /// (with a message) when none is chosen or the choice is not allowed. One program is chosen automatically.</summary>
    private async Task<Models.Program?> ChooseProgramAsync(int? programId, string button, bool keepError = false)
    {
        var programs = await _q.FacultyProgramsAsync(Me);
        bool asked = Request.Query.ContainsKey("programId");
        Models.Program? program = programId is int pid ? programs.FirstOrDefault(p => p.ProgramId == pid) : null;
        string? error = null;
        if (asked && programId is null)
            error = $"No program was chosen. Choose a program from the list, then select {button}.";
        else if (programId != null && program is null)
            error = await _db.Programs.AnyAsync(p => p.ProgramId == programId)
                ? "That program is outside your faculty. You can only view your faculty's programs: choose one from the list."
                : $"Program {programId} does not exist. Choose a program from the list.";
        if (error != null && !keepError) ViewData["Error"] = error;
        if (!asked && program is null && programs.Count == 1) program = programs[0];

        ViewBag.Programs = new SelectList(programs, nameof(Models.Program.ProgramId), nameof(Models.Program.ProgramName), program?.ProgramId);
        ViewBag.HasPrograms = programs.Count > 0;
        ViewBag.Program = program;
        return program;
    }

    private async Task<List<PloInfo>> PlosAsync(int programId) =>
        (await _db.Plos.Where(p => p.ProgramId == programId)
            .Select(p => new PloInfo(p.Plocode, p.Plostatement, p.Category)).ToListAsync())
        .OrderBy(p => OutcomeQueries.PloSortKey(p.Code)).ToList();
}
