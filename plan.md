# Component 1 plan: Academic Structure & Course Offerings

Spec source: `C:\Users\lenovo\Downloads\GIU_2532_70_37432_2026-11-27T23_15_07.pdf` (GCAIMP Milestone 3, deadline 12/12/2026).

Specs:
- **AS-a** System Admins can add a new program to a faculty.
- **AS-b** System Admins can add a new course as a core or an elective course.
- **CO-a** System Admins can create a course offering in a semester and assign its instructor.
- **CO-b** System Admins can assign a teaching assistant to a course offering.
- **CO-c** Instructors can view the course offerings they teach in a semester.
- **CO-d** Teaching Assistants can view the course offerings they support.

Milestone procedures/functions used: `AddProgram`, `AddCourse`, `CreateCourseOffering`, `AssignTAToOffering`, `ViewMyCourseOfferings`, `ViewSupportedOfferings`.

## Notes found while reading

- The Milestone 3 PDF and `GC plan.md`, both named in CLAUDE.md, are not in the repo.
- Hooks and agents are in `claude/.claude/`, not `.claude/`, so the protected-folder guard and the compile checker are probably not active.
- `executions.sql` step 1.18 creates an offering in Semester 5 (ends 2027-01-31). Under D5 it will fail if the scripts are run after that date.

## Decisions

| # | Spec | Decision |
|---|---|---|
| D1 | AS-a | A program name is refused if the same faculty already has it. Other faculties may reuse the name. |
| D2 | AS-a | Only Name and Faculty are required. Degree level is a dropdown: Bachelor / Master / PhD / Diploma. Credit hours, duration and description are optional. |
| D3 | AS-b | Core courses pick "Required for program" from a dropdown of existing programs. Electives type a pool name, with existing pools suggested. |
| D4 | AS-b | Course codes are trimmed and uppercased, and must be 2-10 letters followed by 3-4 digits. |
| D5 | CO-a | Offerings can only be created in the current semester or a future one. Ended semesters are hidden and refused. There is no Add-semester page. |
| D6 | CO-a | Only Active instructors can be chosen. Delivery mode is In-person / Online / Hybrid. Enrolled count starts at 0 and can be edited. |
| D7 | CO-b | Any Active TA can be assigned, and the list shows each TA's supervisor. Only offerings in the current semester or a future one can get a TA. |
| D8 | CO-a/b | The admin gets browse pages: Programs (by faculty), Courses (core/elective), and Offerings (per semester, with TAs and an "Assign TA" button on each row). |
| D9 | CO-c | A semester picker defaults to the current semester. `ViewMyCourseOfferings` stays unchanged and its 5 columns are shown. |
| D10 | CO-d | `ViewSupportedOfferings` gains CourseCode, AcademicYear, DeliveryMode, OfferingStatus and StartDate. Results are grouped by semester, newest first. |
| D11 | all | No Audit_Log rows, same as Component 3. |
| D12 | all | Sidebar groups plus Home cards for Admin, Instructor and TA. |
| D13 | all | Test cases go in `tests/test-cases/component-1.md`, written by the test-case-writer agent. |
| D14 | AS-b | "Required for program" is required for a Core course, and "Elective pool" is required for an Elective. Blank is refused. |
| D15 | CO-a | Delivery mode is required. Enrolled count is prefilled with 0, and a blank value is saved as 0. |
| D16 | CO-a/b | A semester counts as current up to and including its end date (allowed while EndDate >= today). |
| D17 | CO-a/b | The admin Offerings list has only a semester selector, no instructor or TA filters. |
| D18 | CO-c | The instructor page shows no offering status (confirms D9; `ViewMyCourseOfferings` unchanged). |

## Steps

### Phase 0: Setup
- [x] You remove `DatabasesProject` from the protected list. (Not needed: the hook is not installed; settings live in `claude/.claude/`.)
- [x] Build a fresh `GCAIMP_Clean` database to start from.

### Phase 1: SQL fixes (`procedures.sql`)
- [x] `AddProgram`: trim the name; refuse a duplicate name in the same faculty (D1); consistent `Error:` messages.
- [x] `AddCourse`: Default study semester must be a positive number; a Core course's "Required for program" must name an existing program (D3).
- [x] `CreateCourseOffering`: refuse an ended semester (D5), a non-Active instructor and an unknown delivery mode (D6); trim the section ID.
- [x] `AssignTAToOffering`: refuse an ended semester and a non-Active TA (D7).
- [x] `ViewSupportedOfferings`: add the columns from D10.
- [x] Rerun all four scripts in a fresh database with no errors (each fix checked with direct EXEC calls in a rolled-back transaction).

### Phase 2: Test cases
- [x] The test-case-writer agent writes `tests/test-cases/component-1.md` from the spec and D1-D13 (283 cases; open assumptions A1-A21 listed in that file).

### Phase 3: Admin pages (`AcademicController`, SystemAdmin only)
- [x] Programs list and Add program (AS-a)
- [x] Courses list and Add course with Core/Elective fields that switch with the type (AS-b)
- [x] Offerings list per semester and Create offering (CO-a)
- [x] Assign TA from an offering row (CO-b)
- [x] Every form checks DB length limits before calling the procedure, so SQL text never reaches the user. On failure the form keeps what was typed and explains the reason and the fix; on success it redirects to the list with a message.

### Phase 4: Instructor and TA pages
- [x] "My course offerings" with the semester picker, Instructor only (CO-c)
- [x] "Supported offerings" grouped by semester, TA only (CO-d)
- [x] Empty states for semesters with no offerings, and for a TA with nothing assigned

### Phase 5: Navigation
- [x] Sidebar groups in `_Layout.cshtml` and Home cards (with counts) for each role
- [x] Check that wrong roles get Access denied and signed-out visitors are sent to Login

### Phase 6: Verify and document
- [x] Build, run on `GCAIMP_Clean`, and test every spec in the browser as SA 18, Instructor 4 and TA 8, positive and negative cases
- [x] Update README (roles table), `GCAIMP test members.txt` (who to use for Component 1) and CLAUDE.md, and tick `plan.md`

---

# Component 2 plan: Learning Outcomes & Assessment

Spec source: `Milestone3 DATABASES.pdf` (GCAIMP Milestone 3, deadline 12/12/2026).

Specs:
- **LO-a** Instructors can add intended learning outcomes (ILOs) to their courses.
- **LO-b** Instructors can map an ILO of their course to a program learning outcome (PLO).
- **LO-c** Curriculum Reviewers can approve or reject outcome mappings.
- **LO-d** Curriculum Reviewers can view the curriculum map of a program.
- **LO-e** Curriculum Reviewers can view the PLOs that are not covered by any approved mapping.
- **AS-a** Instructors can record the result of assessing an ILO in one of their offerings.
- **AS-b** Instructors can view the assessments that did not meet their target and add a corrective action to them.
- **AS-c** Curriculum Reviewers can view the attainment rate of a PLO in a semester.

Milestone procedures/functions used: `AddILO`, `UpdateILO`, `MapILOToPLO`, `ReviewOutcomeMapping`, `ViewCourseILOs`, `ViewProgramCurriculumMap`, `GetUncoveredPLOs`, `GetPLOCoverageSummary`, `RecordOutcomeAssessment`, `ViewOfferingAssessments`, `ViewUnmetAssessments`, `AddCorrectiveAction`, `TrackCorrectiveActionEffect`, `GetPLOAttainment`.

## Notes found while reading

- `AddILO`, `MapILOToPLO`, `RecordOutcomeAssessment` and `AddCorrectiveAction` take no InstructorID, so they do not check who owns the course or offering.
- `ReviewOutcomeMapping` takes no reviewer ID and lets a decided mapping be decided again.
- `ViewProgramCurriculumMap` returns Approved and Pending rows, with no status column.
- `GetPLOAttainment` is a scalar for one PLO. It counts assessments of every mapping, whatever its status, and returns NULL when there are none.
- `UQ_OM_Link` stops the same ILO-to-PLO pair from being mapped again after a rejection.

## Decisions

| # | Spec | Decision |
|---|---|---|
| C2-1 | LO-a/b | An instructor's courses are the ones they teach in the current or a future semester (EndDate >= today, as in D16). |
| C2-2 | all | Ownership and business rules are checked in C# only. The write procedures keep their signatures and are not changed. |
| C2-3 | LO-a | The ILO code is prefilled with the next free `ILOn` and can be edited. Cognitive level is a required dropdown: Remember / Understand / Apply / Analyze / Evaluate / Create. |
| C2-4 | LO-b | The PLO dropdown shows only the PLOs of the program the course is core for (`Core_Course.RequiredForProgram`). For an elective, it shows the PLOs of any program in the instructor's faculty. |
| C2-5 | LO-b | Mapping an ILO to the same PLO again after a rejection is refused, with the reason and "choose a different PLO". A pair that already exists in any status is refused too. Coverage level (Introduced / Reinforced / Mastered) and assessment point are required. |
| C2-6 | LO-c | Reviewers see only the Pending mappings of their own faculty's programs. Decisions are final: a decided mapping is refused. |
| C2-7 | LO-d | The curriculum map shows Approved mappings only. Matrix view (courses × PLOs, cells I/R/M plus an assessment-point marker) and grouped table view are on one page, with a toggle. |
| C2-8 | LO-e | Uncovered PLOs get their own page and sidebar link, with a program picker. |
| C2-9 | AS-a | Assessments can be recorded for any offering the instructor teaches, in any semester, through an Approved or Pending mapping of that ILO (never a Rejected one). |
| C2-10 | AS-a | Target and attained values are required, 0-100, with up to 2 decimals. Sample size is optional, a whole number >= 0. |
| C2-11 | AS-b | The corrective action can be added or edited at any time. The form shows the existing text. |
| C2-12 | AS-c | The reviewer picks a program and a semester and sees a table of every PLO with its attainment rate, one `GetPLOAttainment` call per PLO. The function is unchanged. NULL shows as "No assessments". |
| C2-13 | extras | Edit an ILO (`UpdateILO`, same course rule as C2-1). Coverage summary (`GetPLOCoverageSummary`) on the map page. Corrective-action trend (`TrackCorrectiveActionEffect`), linked from unmet assessments. Assessment list per offering (`ViewOfferingAssessments`). |
| C2-14 | SQL | Only function outputs change. `ViewProgramCurriculumMap` returns Approved rows only. `ViewOfferingAssessments` adds AssessmentID and ILOCode. `ViewUnmetAssessments` adds SemesterName and AcademicYear. |
| C2-15 | all | No Audit_Log rows (same as D11). Sidebar groups ("Learning outcomes" for Instructors, "Outcomes review" for Curriculum Reviewers) and Home cards with counts. |
| C2-16 | all | Test cases go in `tests/test-cases/component-2.md`, written before the pages. |
| C2-17 | LO-d/e, AS-c | The curriculum map, uncovered PLOs and attainment pages list only the programs of the reviewer's own faculty, the same rule as C2-6. |
| C2-18 | AS-c | The semester picker lists every semester and starts on the current one. |

## Steps

### Phase 0: Setup
- [x] Build a fresh `GCAIMP_Clean` database to start from.

### Phase 1: SQL fixes (`procedures.sql`, function outputs only, C2-14)
- [x] `ViewProgramCurriculumMap`: return Approved mappings only.
- [x] `ViewOfferingAssessments`: add AssessmentID and ILOCode.
- [x] `ViewUnmetAssessments`: add SemesterName and AcademicYear.
- [x] `GetPLOCoverageSummary` (found in Phase 4): count assessment points per PLO and coverage level, not the PLO's total repeated on every level.
- [x] Rerun all four scripts in a fresh database with no errors. Check that `executions.sql` still works with the changed outputs.

### Phase 2: Test cases
- [x] Write `tests/test-cases/component-2.md` from the spec and C2-1 to C2-18 (306 cases; assumptions A1-A18 listed in that file, accepted as-is on 2026-12-10).

### Phase 3: Instructor ILO pages (`OutcomesController`, Instructor only)
- [x] "My courses" list: the instructor's current and future courses (C2-1).
- [x] The ILOs of a course (`ViewCourseILOs`) and the Add ILO form (LO-a, C2-3).
- [x] Edit ILO (`UpdateILO`, C2-13).
- [x] Map ILO to PLO form (LO-b, C2-4, C2-5), and a list of the instructor's mappings with their status.
- [x] Every form checks the DB length limits and rules first. On failure it keeps what was typed and gives the reason and the fix. On success it redirects with a message.

### Phase 4: Curriculum Reviewer pages (Curriculum Reviewer only)
- [x] Pending mappings of the reviewer's faculty programs, with Approve and Reject (LO-c, C2-6).
- [x] Curriculum map with the matrix/table toggle and the coverage summary (LO-d, C2-7, C2-13).
- [x] Uncovered PLOs page (LO-e, C2-8).
- [x] PLO attainment per program and semester (AS-c, C2-12, C2-18).

### Phase 5: Instructor assessment pages
- [x] Record an assessment from an offering row: choose the ILO, then the mapping (AS-a, C2-9, C2-10).
- [x] Assessment list per offering (`ViewOfferingAssessments`, C2-13).
- [x] Unmet assessments with an add/edit corrective action form (AS-b, C2-11).
- [x] Corrective-action trend for an ILO (`TrackCorrectiveActionEffect`), linked from unmet assessments.
- [x] Empty states for no courses, ILOs, mappings, assessments or unmet assessments.

### Phase 6: Navigation
- [x] Sidebar groups in `_Layout.cshtml` and Home cards with counts for Instructors and Curriculum Reviewers (C2-15).
- [x] Check that wrong roles get Access denied and signed-out visitors are sent to Login.

### Phase 7: Verify and document
- [x] Build, run on `GCAIMP_Clean`, and test every spec in the browser as Instructor 4 and Reviewer 13, positive and negative cases.
- [x] Update the README (roles table), `GCAIMP test members.txt` (who to use for Component 2) and CLAUDE.md, and tick `plan.md`.

# Component 5 plan: Notifications, Accreditation & Dashboards

Spec source: `GCAIMP_Milestone_3_.pdf` (GCAIMP Milestone 3, deadline 12/12/2026). Work happens on the local branch `component-5`.

Specs:
- **N-a** Academic members receive a notification when a decision is made on their proposal or initiative.
- **N-b** University Management members can broadcast an announcement to all members of a role.
- **N-c** Academic members can view their notifications and mark a notification as read.
- **A-a** Curriculum Reviewers can open an accreditation review for a program.
- **A-b** Curriculum Reviewers can update the status and decision of an accreditation review.
- **D-a** Deans can view the dashboard of their faculty for a semester.
- **D-b** University Management members can view the university-wide dashboard for a semester.
- **D-c** University Management members can view how widely each tool has been adopted.

Milestone procedures/functions used: `NotifyApprovalDecision`, `BroadcastNotification`, `ViewMyNotifications`, `GetUnreadNotificationCount`, `MarkNotificationRead`, `CreateAccreditationReview`, `UpdateAccreditationStatus`, `AttachMappingsToReview`, `GenerateAccreditationPack`, `GetFacultyDashboard`, `GetApprovalTurnaround`, `GetUniversityDashboard`, `GetAccreditationOverview`, `GetInitiativeStatsByType`, `GetToolAdoptionReport`.

## Notes found while reading

- Proposal decisions already notify: Component 3 made `ReviewModificationProposal`, `DecideOnProposal` and `MakeUniversityDecision` call `NotifyApprovalDecision` (`@Silent = 1`) inside their transaction. `DecideOnInitiative` and `EscalateToUniversity` do not notify.
- `BroadcastNotification` ("Notification sent to N member(s)."), `MarkNotificationRead` ("Notification marked as read.") and `NotifyApprovalDecision` (called directly, returns the message text) do not say "successfully", so `ProcResult.Succeeded` is false for them.
- `BroadcastNotification` expects role names with spaces ("Teaching Assistant", "Curriculum Reviewer"); the site's role claims are `TeachingAssistant` and `CurriculumReviewer`.
- `CreateAccreditationReview` and `UpdateAccreditationStatus` accept any text for type, cycle, status and decision, and take no reviewer ID. Seed values: statuses Open / Under Review / Submitted / Completed, decision Accredited or NULL.
- No function lists every accreditation review (`GetAccreditationOverview` gives the latest per program), so the review list is a plain EF table read.
- `ViewMyNotifications` has no ORDER BY; the page sorts newest first.

## Decisions

| # | Spec | Decision |
|---|---|---|
| C5-1 | N-a | `DecideOnInitiative` and `EscalateToUniversity` call `NotifyApprovalDecision @Silent = 1` inside their transaction, the same way Component 3 did for proposals; the decision is rolled back if notifying fails. The Component 4 teammate is told. |
| C5-2 | all | Only the success messages of `BroadcastNotification`, `MarkNotificationRead` and `NotifyApprovalDecision` change, so they contain "successfully". No C# workaround. No new procedures or functions. |
| C5-3 | N-b | Broadcast form (Management only): message required, up to 1000 characters; Urgency dropdown Low / Normal / High; Category dropdown Announcement / Training / Accreditation / Deadline / General; Target role dropdown of the 5 roles, sent with the names the procedure expects. |
| C5-4 | N-c | Notifications page for every signed-in member: newest first, All / Unread tabs, Mark as read per notification, and Mark all as read (one `MarkNotificationRead` call per unread notification, reporting how many). Plain sidebar link (no badge) and a Home card "Notifications (N unread)". |
| C5-5 | A-a/b | Reviewers see, open and update reviews only for programs of their own faculty (same rule as C2-17). |
| C5-6 | A-a/b | Fixed dropdowns, checked in C#: Status Open / Under Review / Submitted / Completed; Decision (none) / Accredited / Accredited with Conditions / Not Accredited / Deferred; Review type Program Accreditation / Interim Review; Cycle Annual / 5 years / 6 years. |
| C5-7 | A-b | A decision is allowed only with status Completed, and Completed requires one. Submitted, Under Review and Completed need a submission date that is not in the future. A Completed review is final. |
| C5-8 | A-a | Accrediting body required (up to 150 characters). Next review due date must be after today. |
| C5-9 | extras | A review's page has "Attach approved mappings" (`AttachMappingsToReview`) and a read-only accreditation pack (`GenerateAccreditationPack`). |
| C5-10 | D-a | Dean dashboard for the Dean's own faculty (`Faculty.DeanID`): `GetFacultyDashboard` tiles plus average approval turnaround (`GetApprovalTurnaround`). |
| C5-11 | D-b/c | University dashboard: `GetUniversityDashboard` per faculty with a totals row, plus `GetAccreditationOverview` and `GetInitiativeStatsByType`. Tool adoption (`GetToolAdoptionReport`) on its own page as a table with bars. |
| C5-12 | D-a/b | The semester picker lists every semester and starts on the current one (as C2-18). |
| C5-13 | all | Team patterns: `ProcedureRunner`, TempData Success/Error with the reason and the fix, sidebar groups by role, `[Authorize(Roles = ...)]` so wrong roles get Access denied, site.css theme and `Icons`. |
| C5-14 | all | Test cases go in `tests/test-cases/component-5.md`, written by the `test-case-writer` agent before the pages. |

## Steps

### Phase 0: Setup
- [x] Create the local branch `component-5` and add the agents to `.claude/agents/`.
- [x] Build a fresh `GCAIMP_Clean` database to start from.

### Phase 1: SQL fixes (`procedures.sql`, existing procedures only)
- [x] `DecideOnInitiative` and `EscalateToUniversity` notify the submitter in the same transaction (C5-1).
- [x] Success messages of `BroadcastNotification`, `MarkNotificationRead` and `NotifyApprovalDecision` contain "successfully" (C5-2).
- [x] Rerun all four scripts in a fresh database with no errors. Check that `executions.sql` still works.

### Phase 2: Test cases
- [x] Write `tests/test-cases/component-5.md` from the spec and C5-1 to C5-14 (239 cases by the `test-case-writer` agent; assumptions A1-A20 in that file). Three assumptions differ from the site: A5 (a broadcast to a role with no members is refused with "No member holds this role", nothing sent), A6 (`BroadcastNotification` also reaches suspended or deactivated holders of the role), A8 (the site makes "Next review due" required, C5-8).

### Phase 3: Notifications
- [x] My notifications page with All / Unread, Mark as read and Mark all as read (N-c, C5-4).
- [x] Broadcast form for Management (N-b, C5-3).
- [x] Check that approve, reject, return and escalate decisions on proposals and initiatives reach the submitter (N-a, C5-1).

### Phase 4: Accreditation (Curriculum Reviewer only)
- [x] Review list of the reviewer's faculty programs and the Open review form (A-a, C5-5, C5-6, C5-8).
- [x] Update status and decision form (A-b, C5-6, C5-7).
- [x] Review details with Attach approved mappings and the accreditation pack (C5-9).

### Phase 5: Dashboards
- [x] Dean faculty dashboard with semester picker (D-a, C5-10, C5-12).
- [x] University dashboard with semester picker (D-b, C5-11, C5-12).
- [x] Tool adoption page (D-c, C5-11).

### Phase 6: Navigation
- [x] Sidebar groups in `_Layout.cshtml` and Home cards for every role (C5-4, C5-13).
- [x] Check that wrong roles get Access denied and signed-out visitors are sent to Login.

### Phase 7: Verify and document
- [x] Build, run on `GCAIMP_Clean`, and test every spec as Dean, Management, Curriculum Reviewer and Instructor, positive and negative cases: 100 scripted HTTP checks through the real pages plus database checks, all passing on 2026-12-11 (not yet clicked through by hand in a browser).
- [x] Update the README, `GCAIMP test members.txt` (who to use for Component 5) and CLAUDE.md, tick `plan.md`, and list the changed files for the user to commit and push.

# Component 4 plan: Innovation Initiatives & Training

Spec source: `GCAIMP_Milestone_3_.pdf` (GCAIMP Milestone 3, deadline 12/12/2026). Work happens on the local branch `component-4`. Nothing is committed or pushed without the user's OK.

Specs:
- **I-a** Instructors can register an innovation initiative for a course offering.
- **I-b** Instructors can add milestones to an initiative and mark them as completed.
- **I-c** Instructors can upload evidence for an initiative.
- **I-d** Instructors can request the approval of an initiative from their dean.
- **I-e** Instructors can track the progress of an initiative's milestones.
- **I-f** Deans can approve, reject or return an initiative for revision, or escalate it to University Management.
- **T-a** Deans can schedule a training session for a tool.
- **T-b** Academic members can view the upcoming training sessions of a tool.
- **T-c** Academic members can register for a training session.

Milestone procedures/functions used: `RegisterInnovationInitiative`, `AddAIToolIntegration`, `AddMethodologyChange`, `AddAssessmentRedesign`, `AddMilestone`, `CompleteMilestone`, `UpdateMilestoneStatus`, `UploadEvidence`, `RequestInitiativeApproval`, `ViewMyInitiatives`, `ViewInitiativeProgress`, `CalculateInitiativeCompletion`, `ViewInitiativeEvidence`, `ViewFacultyInitiatives`, `DecideOnInitiative`, `EscalateToUniversity`, `ScheduleTrainingSession`, `ViewAvailableTrainingSessions`, `GetRemainingSeats`, `ViewTrainingAttendance`, `RegisterForTraining`, `CancelTrainingRegistration`, `ViewMyTrainingHistory`, `ViewMyPendingTraining`.

## Notes found while reading

- Component 5 made `DecideOnInitiative` and `EscalateToUniversity` notify the submitter (`NotifyApprovalDecision @Silent = 1`) inside their transaction. Both notifications stay; the site sends no second one.
- Component 3's "Awaiting my decision" lists initiatives with the note "Decided on the initiatives page".
- `RegisterInnovationInitiative`, `AddMilestone`, `CompleteMilestone`, `UploadEvidence` take no member ID, so they do not check who owns the initiative or its status.
- `DecideOnInitiative` does not require comments (unlike `DecideOnProposal`); `EscalateToUniversity` lets a dean escalate their own initiative.
- `ScheduleTrainingSession` takes no dean ID and accepts any tool. `RegisterForTraining` accepts a duplicate (PK error text), a past session and a non-Scheduled one.
- No procedure sets an initiative to In Progress or Completed, and none edits an initiative's fields.
- `executions.sql` calls these procedures with fixed dates (for example `ScheduleTrainingSession` on 2027-02-20), and step 2.13 registers Initiative 8 on an ended offering.

## Decisions

| # | Spec | Decision |
|---|---|---|
| C4-1 | all | Rules are checked in C# first and, where they do not depend on today's date, also in the existing procedures (no new procedures; new inputs are optional `= NULL` so `executions.sql` calls still work). **Every rule that compares with today's date stays in C# only** (offering current/future, deadlines after today, due dates from today, completion not in the future, session date today or later, registering for a past session), so `executions.sql` keeps working on any date. |
| C4-2 | I-a | Only offerings the instructor teaches in the current or a future semester. Required: title (up to 150), description, motivation, implementation deadline (after today). Optional: target start semester (current or future) and one of the instructor's unmet assessments for that course. Faculty is the instructor's own. One type is required (AI tool integration / methodology change / assessment redesign) with its fields, all checked before saving; if the type step still fails, the initiative page offers "Add type". |
| C4-3 | I-b | Submitter only. Any status except Rejected and Completed. Due date from today (C#) up to the implementation deadline (SQL too). Complete with a date: today by default, not in the future (C#), not before the registration date, not twice. Status can be set to Pending / In Progress / Delayed; a completed milestone is final. |
| C4-4 | I-c | File or http/https link. Files: PDF, Word, Excel, PowerPoint, JPEG, PNG, ZIP, checked by signature, at most 10 MB, saved in `wwwroot/uploads/evidence/` with a GUID name and deleted again if the database refuses. Title required, artifact type dropdown, optional milestone of that initiative. Not for Rejected or Completed initiatives. |
| C4-5 | I-d | "Request approval" for the submitter on Draft and Returned for Revision initiatives; the dean's comments are shown when it was returned. No editing of fields (re-request only). |
| C4-6 | I-e | "My initiatives" list; initiative page with progress bar (`CalculateInitiativeCompletion`), milestones with Overdue badge (`ViewInitiativeProgress`), evidence with open links (`ViewInitiativeEvidence` adds EvidenceID and FilePathOrURL) and approval history. Initiatives where the instructor is only a member are read-only. |
| C4-7 | I-f | "Faculty initiatives" page in the Dean's Approvals group, decision page with Approve / Reject / Return for revision / Escalate. Comments required except for Approve. Uses `DecideOnInitiative` / `EscalateToUniversity` (their notifications stay). SQL: comments required for reject and return; escalate requires comments and refuses the dean's own initiative. Component 3's `Approvals/Pending.cshtml` note becomes a "Decide" link (tell the Component 3 teammate). |
| C4-8 | T-a | Dean only. Tools Approved or Under Review (SQL too). Date today or later (C#). Title and capacity (> 0) required, duration > 0 if given. Online: meeting link (http/https) required, platform and recording. In person: venue required, campus and equipment. `ScheduleTrainingSession` gains optional `@DeanID`. |
| C4-9 | T-b | Every signed-in member. Tool picker, sessions dated today or later with status Scheduled (`ViewAvailableTrainingSessions` adds the status filter); full sessions show "Full" and no Register button. Session details page with remaining seats (`GetRemainingSeats`); deans also see the attendee list. |
| C4-10 | T-c | Registration refused for a session that is not Scheduled, already registered or full (SQL and C#), or in the past (C# only). Extras: cancel a future registration, and "My trainings" (upcoming registrations, attended sessions, mandatory training still needed). |
| C4-11 | extras | Only evidence list and approval history on the initiative page. No adopt-tools, team-member or training-requirement pages. |
| C4-12 | nav | Sidebar: "Innovation" for Instructors (Register initiative, My initiatives), "Training" for every member (Upcoming sessions, My trainings); Dean's Approvals group gains Faculty initiatives and Schedule training. Home cards last. |
| C4-13 | tests | Test cases go in `tests/test-cases/component-4.md`, written by the `test-case-writer` agent before the pages. |
| C4-14 | all | No Audit_Log rows. |
| C4-15 | order | Because of the deadline, the specs (I-a to I-f, T-a to T-c) are built and tested first. Cancel registration, the mandatory-training list and the Home cards come last and may be dropped if time runs out. |

## Steps

### Phase 0: Setup
- [x] Create the local branch `component-4` from the updated `master`.
- [x] Build a fresh `GCAIMP_Clean` database to start from.

### Phase 1: SQL fixes (`procedures.sql`, existing procedures only, no today-date rules)
- [x] `RegisterInnovationInitiative`: title required; submitter is an instructor who teaches the offering; faculty must be the submitter's.
- [x] `AddMilestone`, `CompleteMilestone`, `UpdateMilestoneStatus`, `UploadEvidence`: optional `@MemberID` owner check, status not Rejected/Completed, due date not after the deadline, completion not before registration and not twice, completed milestone final, evidence milestone belongs to the initiative, title required.
- [x] `DecideOnInitiative` / `EscalateToUniversity`: comments rules from C4-7; notifications unchanged.
- [x] `ScheduleTrainingSession`: optional `@DeanID`, tool status Approved or Under Review.
- [x] `RegisterForTraining`: refuse non-Scheduled sessions and duplicates.
- [x] Today-date rules already in `ScheduleTrainingSession` (session date) and `CancelTrainingRegistration` (session today or past) moved to C#, so `executions.sql` (sessions on 2027-02-20) keeps working on any date (C4-1).
- [x] `ViewAvailableTrainingSessions` (Scheduled only), `ViewInitiativeEvidence` (EvidenceID, FilePathOrURL).
- [x] Rebuild a fresh database from all 4 scripts with 0 errors; check that a dean decision and an escalation still give the submitter an "Approval Decision" notification.

### Phase 2: Test cases
- [x] The `test-case-writer` agent writes `tests/test-cases/component-4.md` from the specs and C4-1 to C4-15.

### Phase 3: Instructor initiative pages (Instructor only)
- [x] Register initiative with its type (I-a, C4-2).
- [x] My initiatives and the initiative page: progress, milestones, evidence, history (I-e, C4-6).
- [x] Add milestone, complete milestone, change milestone status (I-b, C4-3).
- [x] Upload evidence: file or link (I-c, C4-4).
- [x] Request approval (I-d, C4-5).

### Phase 4: Dean decisions (Dean only)
- [x] Faculty initiatives page and decision page with the four outcomes (I-f, C4-7); Decide link on Awaiting my decision.

### Phase 5: Training
- [x] Schedule a session, Dean only (T-a, C4-8).
- [x] Upcoming sessions of a tool and session details with attendees for deans (T-b, C4-9).
- [x] Register for a session; My trainings with upcoming and attended sessions (T-c, C4-10).

### Phase 6: Navigation and checks
- [x] Sidebar groups in `_Layout.cshtml` (C4-12).
- [x] Wrong roles get Access denied; signed-out visitors are sent to Login.
- [x] Build, run on `GCAIMP_Clean` and test every spec, positive and negative cases. 98 scripted checks through the site passed on a fresh `GCAIMP_Clean` (2026-12-11).

### Phase 7: Last (may be dropped if time runs out)
- [x] Cancel registration and the mandatory-training list (C4-10).
- [x] Home cards (C4-12).
- [x] Update README, `GCAIMP test members.txt`, CLAUDE.md, tick `plan.md`, and list the changed files for the user to commit.
