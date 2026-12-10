using System.Globalization;
using System.Text.RegularExpressions;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 2 (Instructor), Assessment part: record ILO assessments in any offering the instructor
/// teaches (C2-9, C2-10), list them per offering, and add or edit corrective actions of unmet ones (C2-11).</summary>
public partial class OutcomesController
{
    // =====================================================================
    // Assessment (a): the instructor's offerings and the Record assessment form
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Offerings()
    {
        var offerings = await _q.MyOfferingsAsync(Me);
        var counts = await _db.OutcomeAssessments.Where(a => a.CourseOffering.InstructorId == Me)
            .GroupBy(a => new { a.CourseCode, a.SemesterId, a.SectionId })
            .Select(g => new { g.Key.CourseCode, g.Key.SemesterId, g.Key.SectionId, Count = g.Count(), Unmet = g.Count(a => a.TargetMet == false) })
            .ToListAsync();
        ViewBag.Counts = counts.ToDictionary(c => $"{c.CourseCode}|{c.SemesterId}|{c.SectionId}", c => (c.Count, c.Unmet));
        return View(offerings);
    }

    private IActionResult BackToOfferings(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Offerings));
    }

    /// <summary>Why an offering key cannot be used by this instructor.</summary>
    private async Task<string> NotMyOfferingReasonAsync(string? courseCode, int? semesterId, string? sectionId)
    {
        if (string.IsNullOrWhiteSpace(courseCode) || semesterId is null || string.IsNullOrWhiteSpace(sectionId))
            return "No offering was chosen. Open My offerings and choose one of your offerings.";
        string code = courseCode.Trim(), section = sectionId.Trim();
        bool exists = await _db.CourseOfferings.AnyAsync(o => o.CourseCode == code && o.SemesterId == semesterId && o.SectionId == section);
        return exists
            ? $"You do not teach {code} section {section} in that semester, so you cannot record or view its assessments. Choose one of your offerings from My offerings."
            : $"The offering {code} section {section} in semester {semesterId} does not exist. Choose one of your offerings from My offerings.";
    }

    [HttpGet]
    public async Task<IActionResult> RecordAssessment(string? courseCode, int? semesterId, string? sectionId)
    {
        var offering = await _q.MyOfferingAsync(Me, courseCode, semesterId, sectionId);
        if (offering is null) return BackToOfferings(await NotMyOfferingReasonAsync(courseCode, semesterId, sectionId));
        await LoadRecordFormAsync(offering);
        return View(new RecordAssessmentVm { CourseCode = offering.CourseCode, SemesterId = offering.SemesterId, SectionId = offering.SectionId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RecordAssessment(RecordAssessmentVm vm)
    {
        var offering = await _q.MyOfferingAsync(Me, vm.CourseCode, vm.SemesterId, vm.SectionId);
        if (offering is null) return BackToOfferings("Assessment not recorded. " + await NotMyOfferingReasonAsync(vm.CourseCode, vm.SemesterId, vm.SectionId));
        vm.CourseCode = offering.CourseCode;
        vm.SectionId = offering.SectionId;

        // The ILO must be one of the course's, and the mapping must link that ILO (not Rejected, C2-9).
        var ilo = vm.IloCode is null ? null : await FindIloAsync(offering.CourseCode, vm.IloCode);
        if (vm.IloCode != null && ilo is null)
            ModelState.AddModelError(nameof(vm.IloCode), $"{offering.CourseCode} has no ILO with the code \"{vm.IloCode.Trim()}\". Choose an ILO from the list.");
        if (ilo != null) vm.IloCode = ilo.Ilocode;

        if (ModelState.GetFieldValidationState(nameof(vm.MappingId)) == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid
            && Request.Form.TryGetValue(nameof(vm.MappingId), out var rawMapping) && !string.IsNullOrWhiteSpace(rawMapping))
        {
            ModelState.Remove(nameof(vm.MappingId));
            ModelState.AddModelError(nameof(vm.MappingId), "That mapping does not exist. Choose a mapping from the list.");
        }
        else if (vm.MappingId is int mid && ilo != null)
        {
            var mapping = await _db.OutcomeMappings.Include(m => m.Plo).ThenInclude(p => p.Program).FirstOrDefaultAsync(m => m.MappingId == mid);
            if (mapping is null)
                ModelState.AddModelError(nameof(vm.MappingId), $"Mapping #{mid} does not exist. Choose a mapping from the list.");
            else if (mapping.CourseCode != offering.CourseCode || mapping.Ilocode != ilo.Ilocode)
                ModelState.AddModelError(nameof(vm.MappingId), $"Mapping #{mid} belongs to {mapping.CourseCode} {mapping.Ilocode}, not to {offering.CourseCode} {ilo.Ilocode}. Choose a mapping of the chosen ILO.");
            else if (mapping.MappingStatus == "Rejected")
                ModelState.AddModelError(nameof(vm.MappingId), $"Mapping #{mid} ({ilo.Ilocode} → {mapping.Plocode}) was rejected, so it cannot be used. Choose an approved or pending mapping.");
        }

        decimal? target = ParsePercent(vm.TargetThreshold, nameof(vm.TargetThreshold), "Target threshold");
        decimal? attained = ParsePercent(vm.AttainedValue, nameof(vm.AttainedValue), "Attained value");
        int? sample = null;
        if (!string.IsNullOrWhiteSpace(vm.SampleSize))
        {
            string s = vm.SampleSize.Trim();
            if (!Regex.IsMatch(s, @"^\d+$"))
                ModelState.AddModelError(nameof(vm.SampleSize), "Sample size must be a whole number, 0 or more (for example 30), or left empty.");
            else if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int n))
                ModelState.AddModelError(nameof(vm.SampleSize), "Sample size is too large: it can be at most 2147483647.");
            else sample = n;
        }

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("RecordOutcomeAssessment", new
            {
                CourseCode = offering.CourseCode,
                ILOCode = ilo!.Ilocode,
                SemesterID = offering.SemesterId,
                SectionID = offering.SectionId,
                MappingID = vm.MappingId!.Value,
                Instrument = vm.Instrument.Trim(),
                Description = Clean(vm.Description),
                TargetThreshold = target!.Value,
                AttainedValue = attained!.Value,
                SampleSize = sample,
                AnalysisNotes = Clean(vm.AnalysisNotes),
            });
            if (result.Succeeded)
            {
                bool met = attained >= target;
                string pct(decimal d) => d.ToString("0.##", CultureInfo.InvariantCulture) + "%";
                TempData["Success"] = $"Assessment #{result.Get<int>("NewAssessmentID")} of {offering.CourseCode} {ilo.Ilocode} ({offering.SemesterLabel}, section {offering.SectionId}) was recorded successfully. "
                    + (met ? $"Target met: {pct(attained!.Value)} attained against a target of {pct(target!.Value)}."
                           : $"Target not met: {pct(attained!.Value)} attained against a target of {pct(target!.Value)}. You can add a corrective action under Unmet assessments.");
                return RedirectToAction(nameof(Assessments), new { courseCode = offering.CourseCode, semesterId = offering.SemesterId, sectionId = offering.SectionId });
            }
            ViewData["Error"] = $"Assessment not recorded: {Reason(result.Message)}. Correct the details below and try again.";
        }
        else ViewData["Error"] = "Assessment not recorded. Correct the fields marked below and try again.";

        await LoadRecordFormAsync(offering);
        return View(vm);
    }

    /// <summary>A percentage from 0 to 100 with at most 2 decimals, written with a decimal point (C2-10).</summary>
    private decimal? ParsePercent(string? raw, string field, string label)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null; // [Required] already reports it
        string s = raw.Trim();
        if (Regex.IsMatch(s, @"^-?\d+,\d+$"))
            ModelState.AddModelError(field, $"{label}: use a decimal point, not a comma (for example 72.5).");
        else if (!Regex.IsMatch(s, @"^-?\d+(\.\d+)?$"))
            ModelState.AddModelError(field, $"{label} must be a number from 0 to 100, for example 70 or 72.5 (no % sign).");
        else if (Regex.IsMatch(s, @"\.\d{3,}$"))
            ModelState.AddModelError(field, $"{label} can have at most 2 decimals, for example 72.25.");
        else if (!decimal.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal d) || d < 0 || d > 100)
            ModelState.AddModelError(field, $"{label} must be between 0 and 100.");
        else return d;
        return null;
    }

    private async Task LoadRecordFormAsync(OfferingInfo offering)
    {
        ViewBag.Offering = offering;
        ViewBag.Ilos = (await _db.Ilos.Where(i => i.CourseCode == offering.CourseCode).ToListAsync())
            .OrderBy(i => OutcomeQueries.PloSortKey(i.Ilocode)).ToList();
        ViewBag.Mappings = (await MappingsOfAsync(new[] { offering.CourseCode })).Where(m => m.Status != "Rejected").ToList();
    }

    // ---------- assessments of one offering (C2-13) ----------

    [HttpGet]
    public async Task<IActionResult> Assessments(string? courseCode, int? semesterId, string? sectionId)
    {
        var offering = await _q.MyOfferingAsync(Me, courseCode, semesterId, sectionId);
        if (offering is null) return BackToOfferings(await NotMyOfferingReasonAsync(courseCode, semesterId, sectionId));
        ViewBag.Offering = offering;

        var result = await _proc.SelectAsync("ViewOfferingAssessments", new { CourseCode = offering.CourseCode, SemesterID = offering.SemesterId, SectionID = offering.SectionId });
        if (result.Message != null && result.Rows.Count == 0)
            ViewData["Error"] = "The assessments could not be loaded: a database error occurred. Try again; if it keeps failing, contact the site administrator.";
        var ids = result.Rows.Select(r => Convert.ToInt32(r["AssessmentID"])).ToList();
        var extra = await _db.OutcomeAssessments.Where(a => ids.Contains(a.AssessmentId))
            .Select(a => new { a.AssessmentId, a.MappingId, a.Mapping.Plocode, a.SampleSize, a.CorrectiveAction }).ToDictionaryAsync(a => a.AssessmentId);
        var rows = result.Rows.Select(r =>
        {
            int id = Convert.ToInt32(r["AssessmentID"]);
            var x = extra.GetValueOrDefault(id);
            return new AssessmentRow(id, r["ILOCode"]!.ToString()!, r["Instrument"]!.ToString()!,
                Convert.ToDecimal(r["TargetThreshold"]), Convert.ToDecimal(r["AttainedValue"]), r["TargetMet"] is bool b && b,
                x?.MappingId ?? 0, x?.Plocode ?? "", x?.SampleSize, x?.CorrectiveAction);
        }).OrderBy(r => r.AssessmentId).ToList();
        return View(rows);
    }

    // =====================================================================
    // Assessment (b): unmet assessments, corrective actions and their effect
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Unmet()
    {
        var result = await _proc.SelectAsync("ViewUnmetAssessments", new { InstructorID = Me });
        if (result.Message != null && result.Rows.Count == 0)
            ViewData["Error"] = "The unmet assessments could not be loaded: a database error occurred. Try again; if it keeps failing, contact the site administrator.";
        var ids = result.Rows.Select(r => Convert.ToInt32(r["AssessmentID"])).ToList();
        var extra = await _db.OutcomeAssessments.Where(a => ids.Contains(a.AssessmentId))
            .Select(a => new { a.AssessmentId, a.Instrument, a.CourseOffering.Semester.StartDate }).ToDictionaryAsync(a => a.AssessmentId);
        var rows = result.Rows.Select(r =>
        {
            int id = Convert.ToInt32(r["AssessmentID"]);
            var x = extra.GetValueOrDefault(id);
            return new UnmetRow(id, r["CourseCode"]!.ToString()!, r["ILOCode"]!.ToString()!, r["ILOStatement"]!.ToString()!,
                $"{r["SemesterName"]} {r["AcademicYear"]}", x?.StartDate ?? default, r["SectionID"]!.ToString()!, x?.Instrument ?? "",
                Convert.ToDecimal(r["TargetThreshold"]), Convert.ToDecimal(r["AttainedValue"]), r["CorrectiveAction"] as string);
        }).OrderByDescending(r => r.SemesterStart).ThenBy(r => r.CourseCode).ThenBy(r => r.AssessmentId).ToList();
        return View(rows);
    }

    private IActionResult BackToUnmet(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Unmet));
    }

    /// <summary>The unmet assessment the instructor may change, or the reason they may not.</summary>
    private async Task<(Models.OutcomeAssessment? a, string? reason)> MyUnmetAssessmentAsync(int? assessmentId)
    {
        if (assessmentId is null) return (null, "No assessment was chosen. Choose an assessment from the list below.");
        var a = await _db.OutcomeAssessments.Include(x => x.Ilo).Include(x => x.CourseOffering).ThenInclude(o => o.Semester)
            .FirstOrDefaultAsync(x => x.AssessmentId == assessmentId);
        if (a is null) return (null, $"Assessment #{assessmentId} does not exist. Choose an assessment from the list below.");
        if (a.CourseOffering.InstructorId != Me)
            return (null, $"Assessment #{a.AssessmentId} was recorded in an offering you do not teach, so you cannot change it. Choose one of your assessments from the list below.");
        if (a.TargetMet != false)
            return (null, $"Assessment #{a.AssessmentId} met its target, and a corrective action only applies to assessments that did not. Choose an assessment from the list below.");
        return (a, null);
    }

    [HttpGet]
    public async Task<IActionResult> CorrectiveAction(int? assessmentId)
    {
        var (a, reason) = await MyUnmetAssessmentAsync(assessmentId);
        if (a is null) return BackToUnmet(reason!);
        ViewBag.Assessment = a;
        return View(new CorrectiveActionVm { AssessmentId = a.AssessmentId, CorrectiveAction = a.CorrectiveAction ?? "" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CorrectiveAction(CorrectiveActionVm vm)
    {
        var (a, reason) = await MyUnmetAssessmentAsync(vm.AssessmentId > 0 ? vm.AssessmentId : null);
        if (a is null) return BackToUnmet("Corrective action not saved. " + reason);

        string text = vm.CorrectiveAction?.Trim() ?? "";
        bool had = !string.IsNullOrWhiteSpace(a.CorrectiveAction);
        if (ModelState.IsValid && text == a.CorrectiveAction)
        {
            TempData["Success"] = $"Nothing to save: assessment #{a.AssessmentId} already has this corrective action.";
            return RedirectToAction(nameof(Unmet));
        }
        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("AddCorrectiveAction", new { AssessmentID = a.AssessmentId, CorrectiveAction = text });
            if (result.Succeeded)
            {
                TempData["Success"] = $"The corrective action of assessment #{a.AssessmentId} ({a.CourseCode} {a.Ilocode}) was {(had ? "updated" : "added")} successfully.";
                return RedirectToAction(nameof(Unmet));
            }
            ViewData["Error"] = $"Corrective action not saved: {Reason(result.Message)}. Try again.";
        }
        else ViewData["Error"] = "Corrective action not saved. Correct the field marked below and try again.";

        ViewBag.Assessment = a;
        return View(vm);
    }

    // ---------- effect of corrective actions over semesters (C2-13) ----------

    [HttpGet]
    public async Task<IActionResult> Trend(string? courseCode, string? iloCode)
    {
        if (string.IsNullOrWhiteSpace(courseCode) || string.IsNullOrWhiteSpace(iloCode))
            return BackToUnmet("No course ILO was chosen. Open the trend from one of your assessments below.");
        string code = courseCode.Trim(), ilo = iloCode.Trim();
        // Allowed only for an ILO the instructor has assessed; the trend then shows every semester of it (A11).
        bool mine = await _db.OutcomeAssessments.AnyAsync(a => a.CourseCode == code && a.Ilocode == ilo && a.CourseOffering.InstructorId == Me);
        if (!mine)
            return BackToUnmet($"You have no assessment of {code} {ilo}, so you cannot view its trend. Open the trend from one of your assessments below.");

        var result = await _proc.SelectAsync("TrackCorrectiveActionEffect", new { CourseCode = code, ILOCode = ilo });
        if (result.Message != null && result.Rows.Count == 0)
            ViewData["Error"] = "The trend could not be loaded: a database error occurred. Try again; if it keeps failing, contact the site administrator.";
        var i = await _db.Ilos.FirstOrDefaultAsync(x => x.CourseCode == code && x.Ilocode == ilo);
        ViewBag.CourseCode = i?.CourseCode ?? code;
        ViewBag.IloCode = i?.Ilocode ?? ilo;
        ViewBag.Statement = i?.Ilostatement;
        var rows = result.Rows.Select(r => new TrendRow($"{r["SemesterName"]} {r["AcademicYear"]}", DateOnly.FromDateTime(Convert.ToDateTime(r["StartDate"])),
                Convert.ToDecimal(r["TargetThreshold"]), Convert.ToDecimal(r["AttainedValue"]), r["Result"] is bool b && b, r["CorrectiveAction"] as string))
            .OrderBy(r => r.Start).ToList();
        return View(rows);
    }
}
