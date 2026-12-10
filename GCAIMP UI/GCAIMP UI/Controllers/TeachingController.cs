using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 1 (Course Offerings c, d): an instructor's offerings in a semester and a TA's supported offerings.
/// Both pages read the Milestone 2 table functions ViewMyCourseOfferings and ViewSupportedOfferings.</summary>
[Authorize]
public class TeachingController : Controller
{
    private readonly ProcedureRunner _proc;
    private readonly SemesterService _semesters;

    public TeachingController(ProcedureRunner proc, SemesterService semesters)
    {
        _proc = proc;
        _semesters = semesters;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ---------- Course Offerings (c): instructors view the offerings they teach in a semester ----------

    [HttpGet, Authorize(Roles = "Instructor")]
    public async Task<IActionResult> MyOfferings(int? semesterId)
    {
        var all = await _semesters.AllAsync();
        ViewBag.Semesters = SemesterService.Options(all, onlyOpen: false);
        if (all.Count == 0) return View(new List<Dictionary<string, object?>>());

        Semester? semester = semesterId is int sid ? all.FirstOrDefault(s => s.SemesterId == sid) : null;
        if (semesterId != null && semester is null)
            TempData["Error"] = $"Semester {semesterId} was not found, so the current semester is shown. Choose a semester from the list.";
        semester ??= SemesterService.Current(all)!;
        ViewBag.Semester = semester;

        var result = await _proc.SelectAsync("ViewMyCourseOfferings", new { InstructorID = Me, SemesterID = semester.SemesterId });
        if (result.Message != null && result.Rows.Count == 0)
            ViewData["Error"] = $"Your offerings could not be loaded: {result.Message}.";
        return View(result.Rows);
    }

    // ---------- Course Offerings (d): teaching assistants view the offerings they support ----------

    [HttpGet, Authorize(Roles = "TeachingAssistant")]
    public async Task<IActionResult> SupportedOfferings()
    {
        var result = await _proc.SelectAsync("ViewSupportedOfferings", new { TAID = Me });
        if (result.Message != null && result.Rows.Count == 0)
            ViewData["Error"] = $"Your offerings could not be loaded: {result.Message}.";

        // Grouped by semester, newest first.
        var groups = result.Rows
            .GroupBy(r => Convert.ToInt32(r["SemesterID"]))
            .Select(g => new SupportedTerm(
                $"{g.First()["SemesterName"]} {g.First()["AcademicYear"]}",
                g.First()["StartDate"] is DateTime d ? d : DateTime.MinValue,
                g.OrderBy(r => r["CourseCode"]?.ToString()).ThenBy(r => r["SectionID"]?.ToString()).ToList()))
            .OrderByDescending(t => t.Start)
            .ToList();
        var current = SemesterService.Current(await _semesters.AllAsync());
        ViewBag.CurrentLabel = current is null ? null : SemesterService.Label(current);
        return View(groups);
    }
}

public record SupportedTerm(string Label, DateTime Start, List<Dictionary<string, object?>> Rows);
