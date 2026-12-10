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
