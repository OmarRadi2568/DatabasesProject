using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly GcaimpContext _db;
        private readonly ProcedureRunner _proc;
        private readonly ProposalQueries _queries;
        private readonly SemesterService _semesters;
        private readonly OutcomeQueries _outcomes;

        public HomeController(GcaimpContext db, ProcedureRunner proc, ProposalQueries queries, SemesterService semesters, OutcomeQueries outcomes)
        {
            _outcomes = outcomes;
            _db = db;
            _proc = proc;
            _queries = queries;
            _semesters = semesters;
        }

        /// <summary>Component 3 quick links for the signed-in member's roles, with what is waiting for them.</summary>
        private async Task<List<RoleCard>> RoleCardsAsync()
        {
            var cards = new List<RoleCard>();
            int me = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Component 1: teaching pages of instructors and teaching assistants.
            if (User.IsInRole("Instructor") || User.IsInRole("TeachingAssistant"))
            {
                var current = SemesterService.Current(await _semesters.AllAsync());
                string term = current is null ? "this semester" : SemesterService.Label(current);
                if (User.IsInRole("Instructor"))
                {
                    int teaching = current is null ? 0
                        : (await _proc.SelectAsync("ViewMyCourseOfferings", new { InstructorID = me, SemesterID = current.SemesterId })).Rows.Count;
                    cards.Add(new RoleCard("My course offerings", $"You teach {Plural(teaching, "offering", "offerings")} in {term}.", -1, "Teaching", "MyOfferings", "calendar"));
                }
                if (User.IsInRole("TeachingAssistant"))
                {
                    var rows = (await _proc.SelectAsync("ViewSupportedOfferings", new { TAID = me })).Rows;
                    int now = current is null ? 0 : rows.Count(r => Convert.ToInt32(r["SemesterID"]) == current.SemesterId);
                    cards.Add(new RoleCard("Supported offerings", $"You support {Plural(now, "offering", "offerings")} in {term} ({rows.Count} in all).", -1, "Teaching", "SupportedOfferings", "users"));
                }
            }

            if (User.IsInRole("Instructor"))
            {
                int returned = (await _queries.ListMineAsync(me)).Count(p => p.Status == ProposalStatus.Returned);
                cards.Add(new RoleCard("My proposals", Plural(returned, "proposal was", "proposals were") + " returned to you for revision.", returned, "Proposals", "Mine", "list"));
                cards.Add(new RoleCard("Submit a proposal", "Propose a change to a course or a curriculum version.", -1, "Proposals", "Submit", "file-plus"));

                // Component 2: learning outcomes and assessments.
                var unmetRows = (await _proc.SelectAsync("ViewUnmetAssessments", new { InstructorID = me })).Rows;
                int unmet = unmetRows.Count;
                int withoutAction = unmetRows.Count(r => string.IsNullOrWhiteSpace(r["CorrectiveAction"] as string));
                cards.Add(new RoleCard("Unmet assessments", Plural(unmet, "assessment", "assessments") + $" in your offerings missed the target ({withoutAction} without a corrective action).", unmet, "Outcomes", "Unmet", "alert"));
                int courses = (await _outcomes.MyCourseCodesAsync(me)).Count;
                cards.Add(new RoleCard("Learning outcomes", $"Add and map the ILOs of the {Plural(courses, "course", "courses")} you teach now or next.", courses, "Outcomes", "Courses", "target"));
            }
            if (User.IsInRole("CurriculumReviewer"))
            {
                int faculty = await _queries.FacultyOfAsync(me);
                var programIds = await _db.Programs.Where(p => p.FacultyId == faculty).Select(p => p.ProgramId).ToListAsync();
                var pending = new HashSet<int>();
                foreach (int pid in programIds)
                    foreach (var r in (await _proc.SelectAsync("ViewPendingProposals", new { ProgramID = pid })).Rows)
                        pending.Add(Convert.ToInt32(r["ProposalID"]));
                cards.Add(new RoleCard("Pending proposals", Plural(pending.Count, "proposal awaits", "proposals await") + " a review in your faculty's programs.", pending.Count, "Reviews", "Pending", "check"));

                // Component 2: outcome mappings waiting for a review.
                int mappings = (await _outcomes.PendingMappingsAsync(programIds)).Count;
                cards.Add(new RoleCard("Pending mappings", Plural(mappings, "ILO-to-PLO mapping awaits", "ILO-to-PLO mappings await") + " your review.", mappings, "OutcomeReview", "Pending", "link"));
            }
            if (User.IsInRole("Dean"))
            {
                int waiting = (await _proc.SelectAsync("ViewFacultyPendingApprovals", new { DeanID = me })).Rows.Count;
                cards.Add(new RoleCard("Awaiting my decision", Plural(waiting, "item of your faculty waits", "items of your faculty wait") + " for your decision.", waiting, "Approvals", "Pending", "inbox"));
                cards.Add(new RoleCard("Curriculum versions", "Approve a draft version to make it active.", -1, "Approvals", "Versions", "layers"));
                // Component 5: the faculty dashboard.
                cards.Add(new RoleCard("Faculty dashboard", "Initiatives, approvals, overdue milestones and assessment results of your faculty by semester.", -1, "Dashboards", "Faculty", "chart"));
            }
            if (User.IsInRole("Management"))
            {
                int escalated = (await _proc.SelectAsync("ViewEscalatedItems")).Rows.Count;
                cards.Add(new RoleCard("Escalated items", Plural(escalated, "item waits", "items wait") + " for a university decision.", escalated, "University", "Escalated", "flag"));
                // Component 5: announcements, the university dashboard and tool adoption.
                cards.Add(new RoleCard("Broadcast announcement", "Send an announcement to every member of a role.", -1, "Notifications", "Broadcast", "megaphone"));
                cards.Add(new RoleCard("University dashboard", "Initiatives of every faculty by status, for a semester.", -1, "Dashboards", "University", "chart"));
                cards.Add(new RoleCard("Tool adoption", "How many initiatives, faculties and trained members use each tool.", -1, "Dashboards", "Tools", "tool"));
            }
            if (User.IsInRole("CurriculumReviewer"))
            {
                // Component 5: accreditation reviews of the reviewer's faculty that are not completed yet.
                int faculty = await _queries.FacultyOfAsync(me);
                int open = await _db.AccreditationReviews.CountAsync(r => r.Program.FacultyId == faculty && r.ReviewStatus != "Completed");
                cards.Add(new RoleCard("Accreditation reviews", Plural(open, "review of your faculty is", "reviews of your faculty are") + " not completed yet.", open, "Accreditation", "Index", "award"));
            }

            // Component 4: innovation initiatives and training.
            var c4Today = SemesterService.Today;
            if (User.IsInRole("Instructor"))
            {
                int returnedInitiatives = await _db.InnovationInitiatives.CountAsync(i => i.SubmitterId == me && i.InitiativeStatus == "Returned for Revision");
                cards.Add(new RoleCard("My initiatives", Plural(returnedInitiatives, "initiative was", "initiatives were") + " returned to you for revision.", returnedInitiatives, "Initiatives", "Mine", "flag"));
            }
            if (User.IsInRole("Dean"))
            {
                int pendingInitiatives = await _db.InnovationInitiatives.CountAsync(i => i.InitiativeStatus == "Pending Approval" && i.Faculty.DeanId == me);
                cards.Add(new RoleCard("Faculty initiatives", Plural(pendingInitiatives, "initiative waits", "initiatives wait") + " for your decision.", pendingInitiatives, "InitiativeDecisions", "Index", "flag"));
            }
            int upcomingTrainings = await _db.TrainingSessions.CountAsync(s => s.SessionDate >= c4Today && s.Members.Any(m => m.MemberId == me));
            cards.Add(new RoleCard("My trainings", $"You are registered for {Plural(upcomingTrainings, "upcoming session", "upcoming sessions")}.", -1, "Training", "Mine", "book"));

            // Component 5: every member's notifications.
            var unreadValue = (await _proc.ScalarAsync("GetUnreadNotificationCount", new { MemberID = me })).First?["Value"];
            int unread = unreadValue is null ? 0 : Convert.ToInt32(unreadValue);
            cards.Add(new RoleCard("Notifications", unread == 0 ? "You have no unread notifications." : Plural(unread, "notification is", "notifications are") + " unread.", unread, "Notifications", "Index", "bell"));
            return cards;
        }

        private static string Plural(int n, string one, string many) => n == 1 ? $"1 {one}" : $"{n} {many}";

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true) return View(null);

            var now = DateTime.Now;
            string fullName = User.Identity!.Name ?? "";
            bool isAdmin = User.IsInRole("SystemAdmin");
            var vm = new DashboardVm
            {
                FirstName = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? fullName,
                Greeting = now.Hour < 12 ? "Good morning" : now.Hour < 18 ? "Good afternoon" : "Good evening",
                Today = now.ToString("dddd, d MMMM", CultureInfo.GetCultureInfo("en-GB")),
                IsAdmin = isAdmin,
                RoleCards = await RoleCardsAsync(),
            };
            if (!isAdmin) return View(vm);

            var byStatus = await _db.AcademicMembers.GroupBy(m => m.AccountStatus)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync();
            int Status(string s) => byStatus.FirstOrDefault(x => x.Key == s)?.Count ?? 0;

            // Recent activity from the audit log (log-outs left out: they would crowd everything else).
            var activity = await _db.AuditLogs
                .Where(a => a.ActionType != "Logout")
                .OrderByDescending(a => a.LoggedAt).ThenByDescending(a => a.LogId)
                .Take(5)
                .Select(a => new ActivityItem(a.ChangeSummary ?? a.ActionType, a.ActionType, a.Actor.FullName, a.LoggedAt))
                .ToListAsync();

            return View(new DashboardVm
            {
                FirstName = vm.FirstName, Greeting = vm.Greeting, Today = vm.Today, IsAdmin = true,
                Members = byStatus.Sum(x => x.Count),
                Active = Status("Active"), Suspended = Status("Suspended"), Deactivated = Status("Deactivated"),
                PendingFirstLogin = await _db.AcademicMembers.CountAsync(m => m.MustChangePassword),
                Instructors = await _db.AcademicInstructors.CountAsync(),
                TeachingAssistants = await _db.TeachingAssistants.CountAsync(),
                Deans = await _db.Deans.CountAsync(),
                Management = await _db.UniversityManagements.CountAsync(),
                Reviewers = await _db.CurriculumReviewers.CountAsync(),
                Activity = activity,
                RoleCards = vm.RoleCards,
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
