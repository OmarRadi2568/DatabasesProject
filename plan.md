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
