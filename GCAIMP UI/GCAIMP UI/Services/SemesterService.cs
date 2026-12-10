using GCAIMP_UI.Models;
using GCAIMP_UI.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Services;

/// <summary>Semester lookups for Component 1. A semester is open (current or future) while its end date
/// is today or later; it is current while today is between its start and end dates.</summary>
public class SemesterService
{
    private readonly GcaimpContext _db;

    public SemesterService(GcaimpContext db) => _db = db;

    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public static bool HasEnded(Semester s) => s.EndDate < Today;

    public static string Label(Semester s) => $"{s.SemesterName} {s.AcademicYear}";

    /// <summary>All semesters, newest first.</summary>
    public Task<List<Semester>> AllAsync() =>
        _db.Semesters.OrderByDescending(s => s.StartDate).ToListAsync();

    /// <summary>The semester containing today; otherwise the next one to start; otherwise the latest one.</summary>
    public static Semester? Current(IEnumerable<Semester> semesters)
    {
        var list = semesters.ToList();
        var today = Today;
        return list.FirstOrDefault(s => s.StartDate <= today && today <= s.EndDate)
            ?? list.Where(s => s.StartDate > today).OrderBy(s => s.StartDate).FirstOrDefault()
            ?? list.OrderByDescending(s => s.StartDate).FirstOrDefault();
    }

    /// <summary>Dropdown options; with onlyOpen, ended semesters are left out.</summary>
    public static List<SemesterOption> Options(IEnumerable<Semester> semesters, bool onlyOpen)
    {
        var list = semesters.OrderByDescending(s => s.StartDate).ToList();
        var today = Today;
        return list.Where(s => !onlyOpen || !HasEnded(s))
            .Select(s => new SemesterOption(s.SemesterId,
                Label(s) + (s.StartDate <= today && today <= s.EndDate ? " (current)" : HasEnded(s) ? " (ended)" : " (upcoming)"),
                HasEnded(s), s.StartDate <= today && today <= s.EndDate))
            .ToList();
    }
}
