# GCAIMP Milestone 3 - Component 1 (Academic Structure & Course Offerings) Test Cases

Black-box, derived from the Milestone 3 text (Component 1 specs AS-a, AS-b, CO-a .. CO-d and general notes a-e), the Milestone 2 user stories behind each action (AddProgram, AddCourse, CreateCourseOffering, AssignTAToOffering, ViewMyCourseOfferings, ViewSupportedOfferings), the confirmed decisions D1-D13, `tables.sql` limits and the seed data (`Insertions.sql`, `executions.sql`, `GCAIMP test members.txt`). No implementation code was read. Format and common rules follow `component-3.md` and `general-component.md`.

Specs covered (IDs `C1-<spec>-<nn>`; `C1-X-nn` are cross-cutting cases):
- C1-AS-a System Admins can add a new program to a faculty.
- C1-AS-b System Admins can add a new course as a core or an elective course.
- C1-CO-a System Admins can create a course offering in a semester and assign its instructor.
- C1-CO-b System Admins can assign a teaching assistant to a course offering.
- C1-CO-c Instructors can view the course offerings they teach in a semester.
- C1-CO-d Teaching Assistants can view the course offerings they support.

Limits from tables.sql used below: Program.ProgramName 150 (required), DegreeLevel 50, TotalCreditHours INT (> 0 if given), StandardDuration 50, ProgramDescription 1000, FacultyID required (FK). Course.CourseCode 20 (PK), Title 150 (required), CourseDescription 1000, CreditHours INT required (> 0), CourseLevel 50. Core_Course.DefaultStudySemester INT, RequiredForProgram 150. Elective_Course.ElectivePool 150, MinSelectionRule 150. Course_Offering key (CourseCode, SemesterID, SectionID), SectionID 20 (required), DeliveryMode 50, EnrolledCount INT >= 0 (default 0), OfferingStatus default 'Open', InstructorID must be an Academic_Instructor. Offering_TA key (CourseCode, SemesterID, SectionID, TAID), TAID must be a Teaching_Assistant. Semester has no editor in this component (D5). INT overflow = 2147483648.

## Decisions applied

| Decision | Spec | Effect on this file |
|---|---|---|
| D1 | AS-a | Program name refused when the SAME faculty already has that name (compared after trimming). Another faculty may reuse the name. |
| D2 | AS-a | Required: Name, Faculty. Degree level dropdown Bachelor / Master / PhD / Diploma (other values refused if tampered). Total credit hours optional, > 0 if given. Standard duration and Description optional. |
| D3 | AS-b | Type Core or Elective (required). Core: Required for program = dropdown of existing program names (tampered non-existing name refused), Default study semester optional, positive whole number if given. Elective: Elective pool free text with existing pools suggested ('CS Electives', 'Business Electives'), Min selection rule optional free text. Core fields only for Core, elective fields only for Elective. |
| D4 | AS-b | Course code trimmed and uppercased, 2-10 letters followed by 3-4 digits (e.g. CSEN330). Duplicate codes refused regardless of case. Title required. Credit hours required, > 0. |
| D5 | CO-a | Offerings only in the CURRENT or a FUTURE semester (end date not passed). Ended semesters not offered and refused if tampered. No Add-semester page. Section ID required (max 20), trimmed; duplicate (course, semester, section) refused. |
| D6 | CO-a | Instructor dropdown lists only Academic Instructors whose account is Active; non-Active or non-instructor refused if tampered. Delivery mode dropdown In-person / Online / Hybrid. Enrolled count starts at 0, editable, whole number >= 0. New offering status Open. |
| D7 | CO-b | Any Active Teaching Assistant can be assigned; the TA list shows each TA's supervisor. Only offerings whose semester has not ended accept a TA (refused otherwise). Same TA twice on the same offering refused. Several TAs per offering allowed. No un-assign. |
| D8 | CO-a/b, AS | Admin browse pages: Programs list (grouped/filterable by faculty), Courses list (core/elective shown), Offerings list per semester (instructor and TAs per row, "Assign TA" button per row). After a successful add/create/assign the admin lands on the related list with a success message; on failure the form keeps what was typed. |
| D9 | CO-c | Instructor page: semester picker (all semesters) defaulting to the current semester; own offerings with course code, course title, section, delivery mode, enrolled count. Friendly empty state. |
| D10 | CO-d | TA page: all supported offerings grouped by semester, newest first; each shows course code, course title, semester name AND academic year, section, delivery mode, offering status, instructor name. Friendly empty state. |
| D11 | all | No Audit_Log rows are written by Component 1; there is no audit page. Audit_Log row count must stay unchanged. |
| D12 | all | Navigation: System Admin sidebar group "Academic structure" (Programs, Add program, Courses, Add course, Offerings, Create offering) plus Home quick-action cards; Instructors: sidebar "My course offerings" + Home card; TAs: sidebar "Supported offerings" + Home card. Each role sees only its own links; wrong roles get Access denied; ANON is redirected to Login. Labels are working names. |
| D13 | - | This file. |
| D14 | AS-b | Core: "Required for program" is required. Elective: "Elective pool" is required. Blank is refused (confirms A2, A3). |
| D15 | CO-a | Delivery mode is required (confirms A5). Enrolled count is prefilled with 0; a blank value is saved as 0 (replaces A6). |
| D16 | CO-a/b | A semester is current up to and including its end date: allowed while EndDate >= TODAY (confirms A16). |
| D17 | CO-a/b | The admin Offerings list has only a semester selector, no instructor or TA filter. |
| D18 | CO-c | The instructor page shows no offering status (confirms D9). |

## Baseline (read this first)

Database built with tables.sql, procedures.sql, Insertions.sql, executions.sql (in that order). Cases start from the POST-executions state (BASELINE). Restore BASELINE before each group of cases that changes data (rows say "BASELINE" or "continues from C1-..-nn" when they depend on an earlier row). New identity ids are "previous max + 1"; assert by name/code when an earlier failed insert could have consumed an identity value.

TODAY = 2026-12-10. The classification of semesters below depends on the run date; re-evaluate it if the suite is run on another day (see C1-X-14).

### Faculties
| ID | Name | Dean | Programs in BASELINE |
|---|---|---|---|
| 1 | Faculty of Informatics and Computer Science | member 1 Mona Farouk | P1, P4, P5 |
| 2 | Faculty of Engineering | member 2 Karim Nabil | P2 |
| 3 | Faculty of Business Informatics | member 3 Hala Samir | P3 |
| 4 | Faculty of Applied Arts (created by executions.sql 1.12) | member 15 Mahmoud Gaber | none |

### Programs (BASELINE: 5)
| ID | Name | Faculty | Degree level | Credit hours | Duration |
|---|---|---|---|---|---|
| P1 | BSc Computer Science | 1 | Bachelor | 180 | 8 semesters |
| P2 | BSc Mechatronics Engineering | 2 | Bachelor | 180 | 8 semesters |
| P3 | BSc Business Informatics | 3 | Bachelor | 180 | 8 semesters |
| P4 | MSc Artificial Intelligence | 1 | Master | 90 | 4 semesters |
| P5 | BSc Data Science (executions.sql 1.13) | 1 | Bachelor | 180 | 8 semesters |

P5 has no curriculum version and no PLO.

### Courses (BASELINE: 14)
Core (11): CSEN101 Introduction to Computer Programming (req. BSc Computer Science, default sem 1); CSEN201 Data Structures and Algorithms (BSc CS, 3); CSEN290 Legacy Systems Programming (BSc CS, 3); CSEN301 Database Systems (BSc CS, 4); CSEN401 Software Engineering (BSc CS, 6); MATH101 Calculus I (BSc CS, 1); MECH101 Engineering Mechanics (BSc Mechatronics Engineering, 1); MECH201 Control Systems (BSc Mechatronics Engineering, 3); BINF101 Introduction to Business Informatics (BSc Business Informatics, 1); BINF201 Enterprise Systems (BSc Business Informatics, 3); CSEN330 Computer Networks (BSc CS, 5; executions.sql 1.14, credit hours 6, Level 3).
Elective (3): CSEN310 Machine Learning (pool 'CS Electives'); CSEN320 Cybersecurity Fundamentals (pool 'CS Electives'); BINF301 Business Analytics (pool 'Business Electives'). All three have rule 'Choose at least 1 course from the pool'. Distinct existing pools: 2.
All other courses have 6 credit hours.

### Semesters (6) and their status on TODAY = 2026-12-10
| ID | Name | Dates | Status |
|---|---|---|---|
| 1 | Winter 2024/2025 | 2024-09-15 .. 2025-01-31 | ENDED |
| 2 | Spring 2024/2025 | 2025-02-15 .. 2025-06-30 | ENDED |
| 3 | Winter 2025/2026 | 2025-09-15 .. 2026-01-31 | ENDED |
| 4 | Spring 2025/2026 | 2026-02-15 .. 2026-06-30 | ENDED |
| 5 | Winter 2026/2027 | 2026-09-15 .. 2027-01-31 | CURRENT |
| 6 | Spring 2026/2027 (executions.sql 1.16) | 2027-02-15 .. 2027-06-30 | FUTURE |

So the semester dropdown of Create offering offers exactly semesters 5 and 6; the picker of the instructor page offers all six.

### Course offerings in BASELINE (15)
| Sem | Course | Section | Instructor | Mode | Enrolled | Status | TAs |
|---|---|---|---|---|---|---|---|
| 3 | CSEN101 | S1 | 4 Youssef Adel | In-person | 45 | Closed | TA8 |
| 3 | CSEN201 | S1 | 5 Rania Mostafa | In-person | 38 | Closed | TA9 |
| 3 | MATH101 | S1 | 6 Tarek Salem | In-person | 60 | Closed | - |
| 4 | CSEN101 | S1 | 4 | In-person | 42 (executions 3.5) | Closed | - |
| 4 | CSEN201 | S2 | 5 | Hybrid | 35 | Closed | TA9 |
| 4 | CSEN301 | S1 | 14 Sara Eid | In-person | 42 | Closed | - |
| 4 | CSEN310 | S1 | 14 | Online | 28 | Closed | - |
| 4 | MECH201 | S1 | 6 | In-person | 25 | Closed | - |
| 4 | BINF201 | S1 | 7 Dina Wahba | Hybrid | 33 | Closed | - |
| 5 | CSEN301 | S1 | 4 | In-person | 44 | Open | TA8 |
| 5 | CSEN401 | S1 | 5 | Hybrid | 30 | Open | TA9 |
| 5 | CSEN310 | S1 | 14 | Online | 31 | Open | TA8 |
| 5 | MECH201 | S1 | 6 | In-person | 27 | Open | TA10 |
| 5 | BINF201 | S1 | 7 | Hybrid | 36 | Open | - |
| 5 | CSEN330 | S1 | 4 | In-person | 30 | Open | TA8 |
Semester 6 has no offering. Offering_TA has 7 rows.

### Per-person expectations (BASELINE)
- Instructors (all Active; all offered in the instructor dropdown): INS4 Youssef Adel, INS5 Rania Mostafa, INS6 Tarek Salem, INS7 Dina Wahba, INS14 Sara Eid (also Curriculum Reviewer), INS16 Heba Lotfy (member 16: Instructor + University Management + Curriculum Reviewer; no offering in any semester). Offerings per instructor: INS4 sem3: CSEN101 S1; sem4: CSEN101 S1; sem5: CSEN301 S1, CSEN330 S1. INS5 sem3: CSEN201 S1; sem4: CSEN201 S2; sem5: CSEN401 S1. INS6 sem3: MATH101 S1; sem4: MECH201 S1; sem5: MECH201 S1. INS7 sem4: BINF201 S1; sem5: BINF201 S1. INS14 sem4: CSEN301 S1, CSEN310 S1; sem5: CSEN310 S1. INS16: none.
- Teaching Assistants (all Active): TA8 Omar Fathy (supervisor Youssef Adel, Faculty 1); TA9 Salma Ibrahim (supervisor Rania Mostafa); TA10 Nour Hesham (supervisor Tarek Salem, Faculty 2); TA17 Nadia Hamed (supervisor Youssef Adel; added by executions.sql 1.2; no offering; logs in with Welcome2026 and does the forced change). Supported offerings: TA8: sem5 CSEN301 S1, CSEN310 S1, CSEN330 S1; sem3 CSEN101 S1. TA9: sem5 CSEN401 S1; sem4 CSEN201 S2; sem3 CSEN201 S1. TA10: sem5 MECH201 S1. TA17: none.
- Other accounts (all Active): SA18 Amr Shawky (System Admin, no academic role, Admin2026), DEAN1/DEAN2/DEAN3/DEAN15, REV13, UM11, UM12, ANON (not logged in). Member 15 is Active (re-activated at the end of executions 8.3). Every account has done the forced first password change (members log in with their new passwords; member 4 with NewPass2026).
- Audit_Log: the cases never assert an absolute count, only "unchanged" (D11).

### Test-data conventions and shorthand
- New program `QA Program 01`; new course codes `QA101`..; new section ids `QA1`..; TXT_N = a text of exactly N characters (letters, unique per attempt where uniqueness matters); 99999 = nonexistent id.
- UNCH = row counts unchanged in Program, Course, Core_Course, Elective_Course, Course_Offering, Offering_TA, PLO, Curriculum_Version, Version_Course, Audit_Log (and no existing row modified).
- FAIL(x) = an error banner that names the problem (x) and the step to correct it, shown on the same form with the typed values still in the fields (D8), no SQL Server text, UNCH.
- Setup S-SUSP-n: SA18 suspends member n (C0-d); S-REACT-n re-activates; S-DEACT-n deactivates. S-END(date): a DBA sets Semester 5 EndDate to the date, restored afterwards (tester-only). S-NEWINS: SA18 adds a Faculty-1 member `QA Instructor` and registers it as Instructor (C0-b, C0-e) = member 19; S-NEWTA: SA18 adds a Faculty-1 member `QA Assistant` and registers it as TA under supervisor 4 = member 20 (when S-NEWINS was done first).

### Common rules (as in general-component.md / component-3.md)
- R-a: every action shows a success banner, or an error banner stating the reason and the step to correct it; nothing changes in the DB on failure.
- R-c: pages are reached through sidebar/menu links, Home cards or page links, never by typing a URL (direct URLs only in authorization cases).
- R-d: a user sees only pages and actions of their own role(s); wrong roles get the Access denied page; ANON is redirected to Login and returned to the requested page after login.
- R-e: the site uses the Milestone 2 procedures/functions (checked by behaviour and DB effect).
- R-s: a Suspended or Deactivated member cannot use any page (STATUS_OUT_MSG on the next request; Deactivated cannot log in); SQL Server text is never shown, only a friendly or generic message (DB_ERR_MSG rule).
- R-f: on failure the form is shown again with the typed values and nothing is written (FAIL).
- R-g: success lands on the related admin list with a success banner naming what was created (D8).

---

### C1-AS-a - System Admins can add a new program to a faculty.
Required (D2): Name, Faculty. Duplicate rule (D1): same name in the SAME faculty (after trimming) is refused.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C1-AS-a-01 | Positive | SA18 | BASELINE; logged in | Sidebar > Academic structure > Add program; fill all fields; submit | Name `QA Program 01`, Faculty 1, Degree level Master, Credit hours 120, Duration `4 semesters`, Description `QA description` | Success banner naming `QA Program 01` and the faculty; lands on the Programs list (R-g) with the program under Faculty 1; DB: new Program row with exactly these values, FacultyID 1 |
| C1-AS-a-02 | Positive | SA18 | BASELINE | Submit with only the required fields | Name `QA Program 02`, Faculty 2, rest empty | Success; DegreeLevel, TotalCreditHours, StandardDuration, ProgramDescription are NULL in DB; list shows them empty or "-" without error |
| C1-AS-a-03 | Positive | SA18 | BASELINE | Add one program to each of the four faculties | `QA Program 03a` F1, `03b` F2, `03c` F3, `03d` F4 (Applied Arts) | Four successes; Faculty 4, which had no program, now lists `QA Program 03d`; each row has the chosen FacultyID |
| C1-AS-a-04 | Positive | SA18 | BASELINE | Add four programs, one per degree level | `QA Program 04a` Bachelor, `04b` Master, `04c` PhD, `04d` Diploma (Faculty 1) | All four accepted; DegreeLevel stored exactly as chosen and shown on the list |
| C1-AS-a-05 | Positive | SA18 | BASELINE | Add a program whose name exists in ANOTHER faculty (D1) | Name `BSc Computer Science`, Faculty 2 | Success; two programs named `BSc Computer Science` exist (Faculty 1 and Faculty 2); list shows each under its own faculty |
| C1-AS-a-06 | Positive | SA18 | BASELINE | Leading/trailing spaces around the name | `   QA Program 06   `, Faculty 1 | Success; stored and shown as `QA Program 06` (trimmed) |
| C1-AS-a-07 | Positive | SA18 | Form open | Inspect the dropdowns | - | Faculty dropdown lists exactly the four faculties by name (plus an empty "choose" entry); Degree level dropdown offers exactly Bachelor, Master, PhD, Diploma (plus an empty entry as it is optional); no free-text degree field |
| C1-AS-a-08 | Positive | SA18 | BASELINE | Add a near-duplicate name in the same faculty | `BSc Computer Science (Honours)`, Faculty 1; then `BSc Computer`, Faculty 1 | Both accepted (only exact trimmed matches are duplicates) |
| C1-AS-a-09 | Positive | SA18 | Form open | Leave each optional field empty one at a time (others filled) | Credit hours empty / Duration empty / Description empty / Degree level empty (each separately, names `QA Program 09a..d`) | Each accepted (D2); the empty column is NULL |
| C1-AS-a-10 | Positive | SA18 | Logged in at Home | Reach the form from the Home quick-action card and from the Programs list (Add button, if present); leave the form with the sidebar | - | Both entries open the same form; leaving without submitting creates nothing (UNCH) |
| C1-AS-a-11 | Negative | SA18 | Form open | Name empty | Name blank, Faculty 1 | FAIL(name required: enter a program name) |
| C1-AS-a-12 | Negative | SA18 | Form open | Name whitespace only | `     `, Faculty 1 | Treated as empty: FAIL(name required) |
| C1-AS-a-13 | Negative | SA18 | Form open | Faculty not chosen | Name `QA Program 13`, Faculty empty | FAIL(choose the faculty) |
| C1-AS-a-14 | Negative | SA18 | Form open | Everything empty | all blank | FAIL naming both the name and the faculty (or the first missing one with the fix) |
| C1-AS-a-15 | Negative | SA18 | BASELINE | Duplicate name in the same faculty (D1) | `BSc Computer Science`, Faculty 1 | FAIL(a program with this name already exists in this faculty; choose another name or another faculty); no new row |
| C1-AS-a-16 | Negative | SA18 | BASELINE | Duplicate name with padding | `   BSc Computer Science   `, Faculty 1; `MSc Artificial Intelligence `, Faculty 1 | FAIL(duplicate) for both: comparison is after trimming (D1) |
| C1-AS-a-17 | Negative | SA18 | BASELINE | Duplicate name differing only in letter case (A1) | `bsc computer science`, Faculty 1; `BSC COMPUTER SCIENCE`, Faculty 1 | FAIL(duplicate) for both (A1: comparison is case-insensitive) |
| C1-AS-a-18 | Negative | SA18 | After C1-AS-a-01 | Submit the identical form again (program just created) | `QA Program 01`, Faculty 1 | FAIL(duplicate); exactly one `QA Program 01` row |
| C1-AS-a-19 | Negative | SA18 | Form open | Faculty tampered (forced values) | 99999; 0; -1; `abc`; 2.5 | FAIL(choose a valid faculty) each time; no row; no SQL text |
| C1-AS-a-20 | Negative | SA18 | Form open | Degree level tampered | `Associate`; `bachelor`; `Bachelor ` (trailing space); `PHD`; TXT_51 | FAIL(choose one of Bachelor, Master, PhD, Diploma); no row |
| C1-AS-a-21 | Negative | SA18 | Form open | Credit hours zero or negative | 0; -1; -180 | FAIL(credit hours must be a whole number greater than 0); no row |
| C1-AS-a-22 | Negative | SA18 | Form open | Credit hours not a whole number | `abc`; `12.5`; `1e3`; `18 0`; `0x10`; `--5` | FAIL(enter whole credit hours) each time; no row |
| C1-AS-a-23 | Negative | SA18 | Form open | Script and SQL text in Name and Description | Name `'; DROP TABLE Program;--`, then `<script>alert(1)</script>` (Faculty 1) | Stored as plain text and HTML-encoded on the list (no script runs, tables intact), or rejected with FAIL; never a SQL error |
| C1-AS-a-24 | Negative | SA18 | Failed attempt shown | After a failure (e.g. duplicate C1-AS-a-15 with all fields filled) look at the form | all fields filled | Every typed value and the chosen faculty/level are still in the fields (D8); correct the name and resubmit succeeds without retyping the rest |
| C1-AS-a-25 | Boundary | SA18 | Form open | Name of 150 and 151 characters | TXT_150 / TXT_151 (Faculty 1) | 150 accepted and shown completely; 151 FAIL(name too long, max 150); no row, no SQL text |
| C1-AS-a-26 | Boundary | SA18 | Form open | Name of 1 character; name with 150 characters plus surrounding spaces | `Q`; ` ` + TXT_150 + ` ` | Both accepted (the padded one stored as the 150-character trimmed text; A12) |
| C1-AS-a-27 | Boundary | SA18 | Form open | Credit hours smallest and largest valid | 1; 2147483647 | Both accepted and shown exactly |
| C1-AS-a-28 | Boundary | SA18 | Form open | Credit hours INT overflow | 2147483648; 99999999999 | FAIL(value too large); no row; no SQL text |
| C1-AS-a-29 | Boundary | SA18 | Form open | Standard duration of 50 and 51 characters | TXT_50 / TXT_51 | 50 accepted; 51 FAIL(duration too long, max 50) |
| C1-AS-a-30 | Boundary | SA18 | Form open | Description of 1000 and 1001 characters | TXT_1000 / TXT_1001 | 1000 accepted; 1001 FAIL(description too long, max 1000) |
| C1-AS-a-31 | Boundary | SA18 | Form open | Quotes and Latin punctuation | Name `Dr. O'Neil's "Honours" & Co (A/B) 50%`; Description `Part 1: intro; part 2 - labs?!` | Saved and displayed unchanged on the list (no double encoding, no truncation); non-Latin text not supported (VARCHAR) and not tested |
| C1-AS-a-32 | Authorization | INS4, INS5, INS14, INS16, TA8, TA17, REV13, DEAN1, UM11 (one each) | Logged in | Look for "Academic structure", "Add program" and Programs in the sidebar and on Home | - | None of these links or cards is shown to any of these roles (member 14 and 16 hold several academic roles but not System Admin) |
| C1-AS-a-33 | Authorization | same roles as -32 | Logged in | Type the Add-program URL and the Programs-list URL | - | Access denied page for each; nothing shown from the admin pages |
| C1-AS-a-34 | Authorization | same roles as -32 | Logged in | Force a POST to Add program with valid data | Name `QA Program 34`, Faculty 1 | Access denied; no Program row; UNCH |
| C1-AS-a-35 | Authorization | ANON | Not logged in | Type the Add-program URL; force a POST | - | Redirect to Login; after login as SA18 returned to the form; no row created while ANON |
| C1-AS-a-36 | Authorization | SA18 | Logged in | Check that the SA sees the group and Home card | - | Sidebar group "Academic structure" with Programs, Add program, Courses, Add course, Offerings, Create offering; Home quick-action cards for the same; SA18 sees no "My course offerings" or "Supported offerings" link (no academic role) |
| C1-AS-a-37 | State | SA18 | Form open; in another session SA suspended meanwhile (S-SUSP-18 by a second admin) | Submit valid data | `QA Program 37`, Faculty 1 | Signed out on this request with a STATUS_OUT_MSG style message; no program created |
| C1-AS-a-38 | State | SA18 | Form filled | Double-click Submit; then Back and submit again | `QA Program 38`, Faculty 1 | Exactly one row for the double-click; the deliberate second submission FAIL(duplicate); one row in total |
| C1-AS-a-39 | State | SA18 (two tabs) | Two Add-program tabs open | Submit the same name in both tabs | `QA Program 39`, Faculty 3 | First succeeds; second FAIL(duplicate) with typed values kept; exactly one row |
| C1-AS-a-40 | State | SA18 | Form open; the session ended (logout in another tab) | Submit | valid data | Redirect to Login, no row; after login the form can be used again |
| C1-AS-a-41 | State | new SA (registered by SA18 with a generated password) | New admin has MustChangePassword = 1 | Try to open Add program | - | Redirected to Change password; the form opens only after the change |
| C1-AS-a-42 | Integration | SA18 | BASELINE | Sidebar > Programs | - | List shows the 5 baseline programs grouped by faculty: Faculty 1: BSc Computer Science, MSc Artificial Intelligence, BSc Data Science; Faculty 2: BSc Mechatronics Engineering; Faculty 3: BSc Business Informatics; Faculty 4: empty group or "no programs" message; each row shows degree level, credit hours and duration |
| C1-AS-a-43 | Integration | SA18 | After C1-AS-a-01, -03 | Filter the Programs list by Faculty 4, then Faculty 1, then "all" | - | Faculty 4 filter shows only `QA Program 03d`; Faculty 1 filter shows its programs only; "all" restores everything; filter keeps the success banner unaffected |
| C1-AS-a-44 | Integration | SA18 | After C1-AS-a-01 | Open Add course (C1-AS-b) and the Core program dropdown | - | `QA Program 01` appears in "Required for program" (see C1-AS-b-53) |
| C1-AS-a-45 | Integration | SA18, INS4, INS6 | After C1-AS-a-01 (Faculty 1) and `QA Program 03b` (Faculty 2) | INS4 opens Submit a proposal (Component 3); INS6 likewise | - | INS4's program dropdown contains `QA Program 01` (own faculty, no other-faculty ones); INS6's contains `QA Program 03b` and not `QA Program 01`; choosing `QA Program 01` shows "no versions for this program" and the submit is refused (C3-P-a-37 behaviour) |
| C1-AS-a-46 | Integration | SA18 | Home page | Reach the form via sidebar, Home card and the Programs list | - | All entries work without typing URLs (R-c); success lands on the Programs list with the banner (R-g) |
| C1-AS-a-47 | Data integrity | SA18 | After C1-AS-a-01 | Check Program and related tables | - | One new Program row with the typed values (trimmed); other programs unchanged; no PLO, Curriculum_Version or Accreditation_Review row created; Audit_Log unchanged (D11) |
| C1-AS-a-48 | Data integrity | SA18 | After every failed case -11..-24, -25 (151), -28, -34, -35, -37, -40 | Check row counts | - | UNCH |
| C1-AS-a-49 | Data integrity | SA18 | After C1-AS-a-05 | Check duplicates | - | Exactly two rows with ProgramName `BSc Computer Science` with FacultyID 1 and 2; neither modified |

---

### C1-AS-b - System Admins can add a new course as a core or an elective course.
Rules (D3, D4): code trimmed and uppercased, 2-10 letters + 3-4 digits; unique regardless of case; Title and Credit hours required; Type Core or Elective. Core: Required for program (dropdown of existing program names, required, D14), Default study semester optional (positive whole number). Elective: Elective pool (free text, existing pools suggested, required, D14), Min selection rule optional. Description and Level are optional (A7).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C1-AS-b-01 | Positive | SA18 | BASELINE | Sidebar > Academic structure > Add course; fill a Core course completely | Code `QA101`, Title `QA Core Course 01`, Description `QA description`, Credit hours 6, Level `Level 2`, Type Core, Required for program `BSc Computer Science`, Default study semester 4 | Success banner naming `QA101`; lands on Courses list showing QA101 as Core with its program; DB: Course row, Core_Course row (DefaultStudySemester 4, RequiredForProgram `BSc Computer Science`), NO Elective_Course row |
| C1-AS-b-02 | Positive | SA18 | BASELINE | Elective course, pool picked from the suggestions | Code `QA102`, Title `QA Elective 02`, Credit hours 3, Type Elective, Pool `CS Electives`, Min rule `Choose at least 1 course from the pool` | Success; Course + Elective_Course row (ElectivePool `CS Electives`), NO Core_Course row; list shows it as Elective with the pool |
| C1-AS-b-03 | Positive | SA18 | BASELINE | Core course with only the required fields | `QA103`, Title `QA Core 03`, Credit hours 1, Type Core, Required for program `BSc Business Informatics`, Default study semester empty, Description and Level empty | Success; DefaultStudySemester NULL; Description and Level NULL; list shows "-" |
| C1-AS-b-04 | Positive | SA18 | BASELINE | Elective with a brand-new pool and no min rule | `QA104`, Credit hours 2, Elective, Pool `QA Pool 04` (typed), Min rule empty | Success; ElectivePool `QA Pool 04`, MinSelectionRule NULL |
| C1-AS-b-05 | Positive | SA18 | After C1-AS-b-04 | Open Add course again, Elective | - | The pool suggestions now include `QA Pool 04` besides `CS Electives` and `Business Electives` (each listed once) |
| C1-AS-b-06 | Positive | SA18 | BASELINE | Code with lowercase and padding | ` qa105 `, Title `QA 05`, Credit 6, Core, program `BSc Computer Science` | Success; stored code `QA105` (trimmed, uppercased) and shown as `QA105` everywhere |
| C1-AS-b-07 | Positive | SA18 | BASELINE | Code shapes at the accepted edges | `AB123` (2 letters, 3 digits); `AB1234` (2, 4); `ABCDEFGHIJ123` (10 letters, 3 digits); `ABCDEFGHIJ1234` (10 letters, 4 digits); `MiXeD456` | All accepted (each with Credit 6, Core, program `BSc Computer Science`); `MiXeD456` stored as `MIXED456` |
| C1-AS-b-08 | Positive | SA18 | Form open | Inspect dropdowns and field visibility | - | Type offers Core and Elective (plus empty choice). "Required for program" lists exactly the 5 baseline program names (A4: distinct names); the pool field is a text input with the suggestions 'CS Electives', 'Business Electives'. Choosing Core shows only Core fields (Required for program, Default study semester); choosing Elective shows only Elective fields (Pool, Min rule); no type chosen shows neither |
| C1-AS-b-09 | Positive | SA18 | Form open | Switch type after typing | Choose Elective, type Pool `QA Pool 09`, switch to Core, choose program `BSc Computer Science`, fill the rest `QA109`, Credit 6, submit | Success as Core; NO Elective_Course row and the typed pool is not stored (D3: Core fields only for Core) |
| C1-AS-b-10 | Positive | SA18 | BASELINE | Core course for each other baseline program | `QA110` req. `BSc Mechatronics Engineering`; `QA111` req. `MSc Artificial Intelligence`; `QA112` req. `BSc Data Science` | All accepted; RequiredForProgram stores the program name exactly |
| C1-AS-b-11 | Positive | SA18 | Form open | Level and Description optional separately | `QA113` with Level only; `QA114` with Description only | Both accepted (A7); the other column NULL |
| C1-AS-b-12 | Positive | SA18 | Form open | Core with Default study semester at several values | `QA115` sem 1; `QA116` sem 8; `QA117` sem 12 | All accepted (positive whole number, no upper bound stated; A14) |
| C1-AS-b-13 | Positive | SA18 | Form open | Credit hours 1 and a large valid value | `QA118` credit 1; `QA119` credit 99 | Both accepted and shown unchanged |
| C1-AS-b-14 | Negative | SA18 | Form open | Code empty / whitespace | blank; `     ` | FAIL(course code required) |
| C1-AS-b-15 | Negative | SA18 | Form open | Code too few letters or digits | `A123`; `AB12`; `AB`; `123`; `A1` | FAIL(code must be 2-10 letters followed by 3-4 digits, e.g. CSEN330); no row |
| C1-AS-b-16 | Negative | SA18 | Form open | Code too many letters or digits | `ABCDEFGHIJK123` (11 letters); `AB12345` (5 digits) | FAIL(format) each; no row |
| C1-AS-b-17 | Negative | SA18 | Form open | Code with wrong characters or order | `AB 123`; `AB-123`; `AB_123`; `AB123C`; `1AB123`; `AB12.3`; `AB123 4`; `AB١٢٣` | FAIL(format) each; no row (internal spaces and symbols refused; A21) |
| C1-AS-b-18 | Negative | SA18 | BASELINE | Duplicate code, exact and different case | `CSEN101`; `csen101`; ` CsEn101 ` (Core, valid other fields) | FAIL(a course with this code already exists) each; no row; the existing CSEN101 unchanged |
| C1-AS-b-19 | Negative | SA18 | BASELINE | Duplicate code across types | `CSEN310` created as Core; `CSEN201` created as Elective | FAIL(duplicate) each; existing rows and their Core/Elective rows unchanged |
| C1-AS-b-20 | Negative | SA18 | After C1-AS-b-01 | Submit the same course again | `QA101` again | FAIL(duplicate); exactly one QA101 |
| C1-AS-b-21 | Negative | SA18 | Form open | Title empty / whitespace | blank; `   ` | FAIL(title required) |
| C1-AS-b-22 | Negative | SA18 | Form open | Credit hours missing | blank | FAIL(credit hours required) |
| C1-AS-b-23 | Negative | SA18 | Form open | Credit hours zero, negative | 0; -1; -6 | FAIL(credit hours must be greater than 0) |
| C1-AS-b-24 | Negative | SA18 | Form open | Credit hours not a whole number | `abc`; `3.5`; `1e1`; `6 6`; `0x6` | FAIL(enter whole credit hours) |
| C1-AS-b-25 | Negative | SA18 | Form open | Type missing, then tampered | blank; `Optional`; `core`; `Core ` (trailing space); `Core,Elective` | Blank: FAIL(choose Core or Elective); tampered: FAIL(allowed types Core, Elective); no row |
| C1-AS-b-26 | Negative | SA18 | Form open | Core: required program missing (D14) | Core, Required for program empty | FAIL(choose the program this core course is required for); no row |
| C1-AS-b-27 | Negative | SA18 | Form open | Core: tampered program name (D3) | `Not A Program`; `bsc computer science` (case differs); ` BSc Computer Science ` (padded); `99999`; TXT_151 | `Not A Program`, `99999`, TXT_151: FAIL(choose an existing program); case/padding variants refused or matched to the stored name consistently (record which, A1); no row with a name that is not an existing program |
| C1-AS-b-28 | Negative | SA18 | Form open | Core: default study semester invalid | 0; -1; `abc`; `2.5`; 2147483648 | FAIL(must be a positive whole number or empty); no row |
| C1-AS-b-29 | Negative | SA18 | Form open | Elective: pool missing (D14) | Elective, Pool empty / `   ` | FAIL(enter or choose an elective pool); no row |
| C1-AS-b-30 | Negative | SA18 | Form open | Elective fields posted with type Core (tamper) | Type Core + Required program `BSc Computer Science` + hidden Pool `X` + Min rule `Y`, code `QA130` | Course created as Core only: no Elective_Course row, pool/rule not stored (or the request is refused with FAIL); never both Core and Elective rows |
| C1-AS-b-31 | Negative | SA18 | Form open | Core fields posted with type Elective (tamper) | Type Elective + Pool `CS Electives` + hidden Required program `BSc Computer Science` + Default semester 3, code `QA131` | Course created as Elective only: no Core_Course row (or FAIL); never both |
| C1-AS-b-32 | Negative | SA18 | Form open | Script and SQL text | Title `'; DROP TABLE Course;--`; Description `<script>alert(1)</script>`; code `QA132` | Stored as plain text and HTML-encoded on the Courses list (no script, tables intact) or rejected with FAIL; never a SQL error |
| C1-AS-b-33 | Negative | SA18 | After a failure | Look at the form after a failed submit (e.g. duplicate code with all fields filled, Type Elective) | - | All typed values, the chosen type and the visible elective fields are still filled (D8); fixing only the code succeeds |
| C1-AS-b-34 | Boundary | SA18 | Form open | Title of 150 and 151 characters | TXT_150 / TXT_151 | 150 accepted; 151 FAIL(title too long, max 150); no row |
| C1-AS-b-35 | Boundary | SA18 | Form open | Description 1000 / 1001 | TXT_1000 / TXT_1001 | 1000 accepted; 1001 FAIL(max 1000) |
| C1-AS-b-36 | Boundary | SA18 | Form open | Level 50 / 51 characters | TXT_50 / TXT_51 | 50 accepted; 51 FAIL(max 50) |
| C1-AS-b-37 | Boundary | SA18 | Form open | Elective pool 150 / 151 characters | TXT_150 / TXT_151 | 150 accepted; 151 FAIL(max 150) |
| C1-AS-b-38 | Boundary | SA18 | Form open | Min selection rule 150 / 151 characters | TXT_150 / TXT_151 | 150 accepted; 151 FAIL(max 150) |
| C1-AS-b-39 | Boundary | SA18 | Form open | Credit hours smallest and INT limits | 1; 2147483647; 2147483648 | 1 and 2147483647 accepted; 2147483648 FAIL(too large); no SQL text |
| C1-AS-b-40 | Boundary | SA18 | Form open | Default study semester smallest and INT limits | 1; 2147483647; 2147483648 | 1 and 2147483647 accepted; 2147483648 FAIL(too large) |
| C1-AS-b-41 | Boundary | SA18 | Form open | Code length edges | Shortest valid `AB123`; longest valid `ABCDEFGHIJ1234` (already -07); one over in letters (11) and digits (5) (already -16) | Accepted at the edges, refused one beyond; trimmed spaces do not count towards the limit |
| C1-AS-b-42 | Boundary | SA18 | Form open | Quotes and Latin punctuation | Title `Intro to "C" & C++ (Part 1/2): O'Brien's 50%; ok?!` | Saved and displayed unchanged on the Courses list; non-Latin text not supported and not tested |
| C1-AS-b-43 | Authorization | INS4, INS5, INS14, INS16, TA8, TA17, REV13, DEAN1, UM11 (one each) | Logged in | Look for Add course and Courses in sidebar/Home | - | Absent for every one of these roles |
| C1-AS-b-44 | Authorization | same roles as -43 | Logged in | Type the Add-course and Courses-list URLs; force a POST with valid data | `QA144`, Core, program `BSc Computer Science`, Credit 6 | Access denied; no Course row; UNCH |
| C1-AS-b-45 | Authorization | ANON | Not logged in | Type the Add-course URL; force a POST | - | Redirect to Login; after login as SA18 returned to the form; nothing created while ANON |
| C1-AS-b-46 | State | SA18 | Form open; SA suspended by a second admin | Submit valid data | `QA146` Core | Signed out (STATUS_OUT_MSG style); no course created |
| C1-AS-b-47 | State | SA18 | Form filled | Double-click Submit; Back then submit again | `QA147` | One row for the double-click; the second deliberate submit FAIL(duplicate) |
| C1-AS-b-48 | State | SA18 (two tabs) | Two Add-course tabs open | Submit code `QA148` in both | same data | First succeeds; second FAIL(duplicate) with values kept; one Course row and one Core/Elective row |
| C1-AS-b-49 | State | SA18 | Form open with Core type chosen; in another tab a new program was added (C1-AS-a) | Reload the form | - | New program appears in "Required for program" after reload; stale form with the old list still submits a valid old program |
| C1-AS-b-50 | State | SA18 | Form open; session ended | Submit | valid data | Redirect to Login; no row |
| C1-AS-b-51 | Integration | SA18 | BASELINE | Sidebar > Courses | - | List shows 14 courses with code, title, credit hours, level and type: 11 Core (with required program) and 3 Elective (with pool); CSEN330 shown Core / BSc Computer Science; CSEN310 and CSEN320 show pool `CS Electives`; BINF301 `Business Electives` |
| C1-AS-b-52 | Integration | SA18 | After C1-AS-b-01 and -02 | Courses list | - | `QA101` shown Core (BSc Computer Science, semester 4); `QA102` shown Elective (CS Electives); the baseline rows unchanged; total 16 |
| C1-AS-b-53 | Integration | SA18 | After C1-AS-a-01 | Add a Core course for `QA Program 01` | `QA153`, Core, Required for program `QA Program 01` | Program name is offered in the dropdown and the course is created with it; Courses list shows it |
| C1-AS-b-54 | Integration | SA18 | Two programs named `BSc Computer Science` (after C1-AS-a-05) | Open "Required for program" | - | The name is offered once (A4) or each entry is distinguishable by faculty; choosing it stores the name |
| C1-AS-b-55 | Integration | SA18 | After C1-AS-b-01 | Open Create offering (C1-CO-a) | - | `QA101` is in the Course dropdown and an offering can be created for it; QA101 is NOT in any curriculum version (Component 3 proposal course lists stay unchanged: version courses come only from the versions) |
| C1-AS-b-56 | Integration | SA18 | After C1-AS-b-02 | Reach the form through the sidebar, the Home card and the Courses list button | - | All entries work without typing URLs; success lands on the Courses list with the banner (R-g) |
| C1-AS-b-57 | Data integrity | SA18 | After C1-AS-b-01 | Check Course, Core_Course, Elective_Course | - | Exactly one new row in Course and one in Core_Course with the typed values (code uppercase, trimmed text); no Elective_Course row; no Version_Course, ILO or Course_Requisite row; Audit_Log unchanged (D11) |
| C1-AS-b-58 | Data integrity | SA18 | After C1-AS-b-02 | Check tables | - | One new Course row and one Elective_Course row; no Core_Course row |
| C1-AS-b-59 | Data integrity | SA18 | After every failed case -14..-33, -34 (151), -35 (1001), -36 (51), -37 (151), -38 (151), -39 (overflow), -40 (overflow), -44, -45, -46, -50 | Check counts | - | UNCH; no orphan Course row without Core/Elective row (a failure after the Course part leaves nothing behind) |
| C1-AS-b-60 | Data integrity | SA18 | After C1-AS-b-18 | Check CSEN101 | - | Title, credit hours, Core row and RequiredForProgram of CSEN101 unchanged by the refused duplicates |

---

### C1-CO-a - System Admins can create a course offering in a semester and assign its instructor.
Rules (D5, D6): semester = current or future (BASELINE: Winter 2026/2027 and Spring 2026/2027); instructor = Active Academic Instructor; section required (max 20, trimmed); duplicate (course, semester, section) refused; mode In-person / Online / Hybrid (required, D15); enrolled count prefilled 0, whole number >= 0 (blank saved as 0, D15); status Open.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C1-CO-a-01 | Positive | SA18 | BASELINE | Sidebar > Academic structure > Create offering; fill all fields | Course CSEN201, Semester Spring 2026/2027 (6), Section `A1`, Instructor Rania Mostafa (5), Mode Hybrid, Enrolled 25 | Success banner naming the offering; lands on the Offerings list (semester 6) showing it with instructor Rania Mostafa and no TA (R-g); DB: Course_Offering (CSEN201, 6, `A1`, Hybrid, 25, Open, 5) |
| C1-CO-a-02 | Positive | SA18 | BASELINE | Current semester, leave enrolled count at its default | MATH101, Winter 2026/2027 (5), `S1`, Tarek Salem (6), In-person | Success; EnrolledCount 0 (field was pre-filled with 0); OfferingStatus Open |
| C1-CO-a-03 | Positive | SA18 | BASELINE | Same course and semester, different section | CSEN330, semester 5, `S2`, Youssef Adel (4), Online, 20 | Success (baseline has S1 only); two CSEN330 offerings in semester 5 |
| C1-CO-a-04 | Positive | SA18 | BASELINE | Same course and section in a different semester | CSEN330, semester 6, `S1`, Youssef Adel, In-person, 0 | Success (key includes the semester) |
| C1-CO-a-05 | Positive | SA18 | BASELINE | Same section id for a different course in the same semester | BINF301 (Elective), semester 5, `S1`, Dina Wahba (7), Hybrid, 10 | Success; electives can be offered too |
| C1-CO-a-06 | Positive | SA18 | BASELINE | One offering per delivery mode | `QA1` In-person, `QA2` Online, `QA3` Hybrid (MATH101, semester 6, instructor 6) | All three accepted; DeliveryMode stored exactly as chosen |
| C1-CO-a-07 | Positive | SA18 | BASELINE | Create one offering for each instructor, including the one without any | Instructors 4, 5, 6, 7, 14, 16 (course CSEN101, semester 6, sections `I4`, `I5`, `I6`, `I7`, `I14`, `I16`) | All six accepted (INS16 Heba Lotfy has the role and no offering before); InstructorID equals the chosen one |
| C1-CO-a-08 | Positive | SA18 | Form open | Inspect all dropdowns | - | Semester: exactly Winter 2026/2027 and Spring 2026/2027 (semesters 1-4 absent); Course: all 14 courses with code and title; Instructor: exactly the 6 Active instructors by name (SA18, DEAN1..3, DEAN15, REV13, UM11, UM12, TA8..TA10, TA17 are absent); Mode: In-person, Online, Hybrid; Enrolled count pre-filled with 0 |
| C1-CO-a-09 | Positive | SA18 | BASELINE | Two offerings for one instructor in the same semester | Youssef Adel (4) already has two in semester 5; add a third `QA9` MATH101 sem 5 | Accepted (no workload check) |
| C1-CO-a-10 | Positive | SA18 | Form open | Section with padding | `   QA10   ` | Stored and shown as `QA10` |
| C1-CO-a-11 | Positive | SA18 | Form open | Enrolled count various valid values | 0; 1; 250 (each a separate section id `E0`, `E1`, `E250`) | All accepted and shown exactly |
| C1-CO-a-12 | Positive | SA18 | BASELINE | Create an offering for an elective or core course just created by C1-AS-b-01 | `QA101`, semester 6, `S1`, instructor 4 | Accepted; the course dropdown includes new courses |
| C1-CO-a-13 | Negative | SA18 | Form open | Course not chosen | blank | FAIL(choose the course) |
| C1-CO-a-14 | Negative | SA18 | Form open | Course tampered | `ZZZ999`; `99999`; `csen101` lowercase (valid after normalising or refused clearly); TXT_21 | Nonexistent: FAIL(choose an existing course); lowercase matched or refused with a clear message, never a SQL error; no row |
| C1-CO-a-15 | Negative | SA18 | Form open | Semester not chosen | blank | FAIL(choose the semester) |
| C1-CO-a-16 | Negative | SA18 | Form open | Ended semesters tampered (D5) | Semester 1, 2, 3, 4 | FAIL(this semester has ended; offerings can only be created in the current or a future semester, choose a listed semester); no row |
| C1-CO-a-17 | Negative | SA18 | Form open | Nonexistent / invalid semester | 99999; 0; -1; `abc`; 2.5 | FAIL(choose a valid semester); no row; no SQL text |
| C1-CO-a-18 | Negative | SA18 | Form open | Section empty / whitespace | blank; `     ` | FAIL(section required) |
| C1-CO-a-19 | Negative | SA18 | BASELINE | Duplicate offering exact | CSEN330, semester 5, `S1`, any instructor | FAIL(this course already has this section in this semester; choose another section or semester); no row; original unchanged (instructor still Youssef Adel) |
| C1-CO-a-20 | Negative | SA18 | BASELINE | Duplicate with padding and case | CSEN330, semester 5, ` S1 `; CSEN330, semester 5, `s1` | FAIL(duplicate) for both (trim; case-insensitive per A1) |
| C1-CO-a-21 | Negative | SA18 | After C1-CO-a-01 | Submit the identical form again | same | FAIL(duplicate); exactly one row |
| C1-CO-a-22 | Negative | SA18 | Form open | Instructor not chosen | blank | FAIL(choose the instructor) |
| C1-CO-a-23 | Negative | SA18 | Form open | Instructor tampered to non-instructors (D6) | TA8 (8), TA17 (17), DEAN1 (1), REV13 (13), UM11 (11), SA18 (18), 99999, `abc`, -1 | FAIL(choose an active instructor) for each; no row |
| C1-CO-a-24 | Negative | SA18 | S-SUSP-5 done | Open the form; then tamper to member 5 | Instructor 5 | Dropdown lists 5 instructors (not Rania Mostafa); tampered 5 refused: FAIL(this instructor's account is not active); no row |
| C1-CO-a-25 | Negative | SA18 | S-DEACT-7 done | Same with Deactivated member 7 | Instructor 7 | Not listed; tampered 7 refused with FAIL; no row |
| C1-CO-a-26 | Negative | SA18 | Form open | Delivery mode missing, then tampered | blank (D15); `Remote`; `online` (lowercase); `Hybrid ` (trailing space); TXT_51 | Blank: FAIL(choose a delivery mode); tampered: FAIL(allowed In-person, Online, Hybrid); no row |
| C1-CO-a-27 | Negative | SA18 | Form open | Enrolled count negative or not a whole number | -1; -100; `abc`; `2.5`; `1e2`; `3 0` | FAIL(enrolled count must be a whole number of 0 or more); no row |
| C1-CO-a-28 | Negative | SA18 | Form open | Clear the prefilled Enrolled count (D15); other fields valid; submit | blank | Accepted: success banner; the new row has EnrolledCount = 0; never a SQL error |
| C1-CO-a-29 | Negative | SA18 | Form open | Script and SQL text in Section | `'; DROP TABLE Course_Offering;--`; `<b>x</b>` | Stored as plain text/encoded or rejected; tables intact; no SQL error |
| C1-CO-a-30 | Negative | SA18 | Failed attempt shown | After FAIL (e.g. duplicate -19 with all fields filled) look at the form | - | All typed values and dropdown choices are kept (D8); changing the section and resubmitting succeeds |
| C1-CO-a-31 | Boundary | SA18 | Form open | Section of 1, 20 and 21 characters | `Q`; TXT_20; TXT_21 | 1 and 20 accepted; 21 FAIL(section too long, max 20); no row |
| C1-CO-a-32 | Boundary | SA18 | Form open | Enrolled count 0 / 1 / 2147483647 / 2147483648 | 0; 1; 2147483647; 2147483648 | First three accepted; 2147483648 FAIL(too large); no SQL text |
| C1-CO-a-33 | Boundary | SA18 | S-END(2026-12-10) (end date = TODAY) | Open the form | - | Semester 5 (ends TODAY, "end date has not passed", D16) is still offered and an offering can be created in it |
| C1-CO-a-34 | Boundary | SA18 | S-END(2026-12-09) (ended yesterday) | Open the form; then tamper to semester 5 | semester 5 | Semester 5 no longer offered (only semester 6 listed); tampered 5: FAIL(this semester has ended) ; no row |
| C1-CO-a-35 | Boundary | SA18 | Semester 6 starts in the future | Create in semester 6 | `QA35` | Accepted (future semester, not yet started) |
| C1-CO-a-36 | Boundary | SA18 | Form open | Section id letters/digits/punctuation mix, and quotes | `S-1/A`, `O'Brien`, `A&B` | Saved and shown unchanged on the Offerings list and in the instructor and TA pages |
| C1-CO-a-37 | Authorization | INS4, INS5, INS14, INS16, TA8, TA17, REV13, DEAN1, UM11 (one each) | Logged in | Look for Create offering and Offerings in sidebar/Home | - | Absent for every one of these roles |
| C1-CO-a-38 | Authorization | same roles | Logged in | Type the Create-offering and Offerings URLs; force a POST with valid data | CSEN201, semester 6, `QA38`, instructor 5, In-person, 0 | Access denied; no Course_Offering row; UNCH |
| C1-CO-a-39 | Authorization | INS4 | Logged in | Force a POST that makes INS4 the instructor of a new offering | instructor 4 | Access denied (instructors cannot create offerings, even their own); UNCH |
| C1-CO-a-40 | Authorization | ANON | Not logged in | Type the Create-offering URL; force a POST | - | Redirect to Login; after login as SA18 returned to the form; nothing created while ANON |
| C1-CO-a-41 | State | SA18 | Form open with instructor 5 chosen; then S-SUSP-5 by a second admin | Submit | instructor 5 | FAIL(this instructor's account is not active; choose another instructor); typed values kept; no row |
| C1-CO-a-42 | State | SA18 | Form open with semester 5 chosen; S-END(2026-12-09) applied meanwhile | Submit | semester 5 | FAIL(this semester has ended); no row |
| C1-CO-a-43 | State | SA18 | Form filled | Double-click Submit; Back and submit again | `QA43` | One row for the double-click; deliberate second submit FAIL(duplicate) |
| C1-CO-a-44 | State | SA18 (two tabs) | Two forms open | Submit the same (course, semester, section) with different instructors in both tabs | CSEN201, 6, `QA44`, instructors 4 and 5 | First succeeds; second FAIL(duplicate); one row with the FIRST instructor |
| C1-CO-a-45 | State | SA18 | S-NEWINS done | Open the form | - | New instructor `QA Instructor` (member 19) now appears in the instructor dropdown (7 entries) and can be chosen |
| C1-CO-a-46 | State | SA18 | S-NEWINS done; S-SUSP-19 | Open the form | - | Member 19 not listed while Suspended; after S-REACT-19 listed again |
| C1-CO-a-47 | State | SA18 | Instructor 5 Suspended (S-SUSP-5) | Open the Offerings list for semester 5 | - | Existing offering CSEN401 S1 still listed with instructor Rania Mostafa (offerings of a suspended instructor stay); nothing in DB changes |
| C1-CO-a-48 | State | SA18 | SA suspended mid-session by second admin | Submit valid data | valid | Signed out; no row |
| C1-CO-a-49 | State | SA18 | Form open; session ended | Submit | valid | Redirect to Login; no row |
| C1-CO-a-50 | State | SA18 | Semester dropdown computed on the run date | Run the suite on a date after 2027-01-31 (or S-END(2027-01-31) plus date shift as per C1-X-14) | - | Only the semesters not ended on that date are offered; no stale list |
| C1-CO-a-51 | Integration | SA18 | BASELINE | Sidebar > Offerings; pick semesters 3, 4, 5, 6 | - | The list per semester matches the BASELINE offering table: instructor and TAs per row; semester 6 shows an empty-state message; each row of semesters 5/6 has an Assign TA button (C1-CO-b) |
| C1-CO-a-52 | Integration | SA18, INS16 | After C1-CO-a-07 (INS16 offering `CSEN101` semester 6 section `I16`) | INS16 logs in, opens My course offerings, picks Spring 2026/2027 | - | The new offering appears with CSEN101, Introduction to Computer Programming, `I16`, the chosen mode, the enrolled count (C1-CO-c) |
| C1-CO-a-53 | Integration | SA18, TA17 | After C1-CO-a-01 | Assign TA17 to the new offering (C1-CO-b-01) | - | The new offering can be chosen for assignment from the Offerings list |
| C1-CO-a-54 | Integration | SA18 | Home page | Reach the form via sidebar, Home card and the Offerings list (create button) | - | All entries work without typing URLs; success lands on the Offerings list for the offering's semester with the banner (R-g) |
| C1-CO-a-55 | Integration | SA18 | After C1-CO-a-01 | Look at the Offerings list of semester 6 and the instructor Rania Mostafa's page for semester 5 | - | The offering is only in semester 6; semester 5 and other instructors' lists unchanged |
| C1-CO-a-56 | Data integrity | SA18 | After C1-CO-a-01 | Check Course_Offering and Offering_TA | - | One new Course_Offering row with the typed values, OfferingStatus 'Open', InstructorID 5; no Offering_TA row; other offerings unchanged (e.g. CSEN101 sem 4 still 42 enrolled); Audit_Log unchanged (D11) |
| C1-CO-a-57 | Data integrity | SA18 | After every failed case -13..-30, -31 (21), -32 (overflow), -34, -38, -39, -40, -41, -42 | Check counts | - | UNCH |
| C1-CO-a-58 | Data integrity | SA18 | After C1-CO-a-19 | Check CSEN330 S1 semester 5 | - | Row unchanged: instructor 4, 30 enrolled, status Open, TA8 still assigned |

---

### C1-CO-b - System Admins can assign a teaching assistant to a course offering.
Rules (D7): Active TAs listed with supervisor; only semesters not ended; same TA twice refused; several TAs allowed; no un-assign. The flow starts from the Offerings list ("Assign TA" button per row).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C1-CO-b-01 | Positive | SA18 | BASELINE | Sidebar > Offerings > Winter 2026/2027; press Assign TA on CSEN330 S1; choose Nadia Hamed | TA17 | Success banner naming TA and offering; lands on the Offerings list (semester 5): CSEN330 S1 shows instructor Youssef Adel and TAs Omar Fathy and Nadia Hamed; DB: new Offering_TA (CSEN330, 5, S1, 17) |
| C1-CO-b-02 | Positive | SA18 | BASELINE | Assign a TA to an offering without a TA | BINF201 S1 sem 5, TA10 Nour Hesham | Success; row shows TA Nour Hesham; DB row added |
| C1-CO-b-03 | Positive | SA18 | After C1-CO-a-01 (CSEN201, semester 6, `A1`) | Assign TA9 | TA9 | Success in a future semester |
| C1-CO-b-04 | Positive | SA18 | BASELINE | TA whose supervisor is not the offering's instructor | CSEN330 S1 (instructor 4) + TA10 (supervisor Tarek Salem, Faculty 2) | Success (D7: any Active TA); no supervisor restriction |
| C1-CO-b-05 | Positive | SA18 | BASELINE | Several TAs on the same offering | MECH201 S1 sem 5 (has TA10): add TA8, TA9, TA17 one after the other | Three successes; the row lists four TAs; four Offering_TA rows for the offering |
| C1-CO-b-06 | Positive | SA18 | BASELINE | One TA on several offerings | TA17 on BINF201 S1, CSEN401 S1 and CSEN310 S1 (semester 5) | Three successes; TA17 on three rows |
| C1-CO-b-07 | Positive | SA18 | Assign form open for BINF201 S1 sem 5 (no TA) | Inspect the TA dropdown | - | Lists exactly the 4 Active TAs with their supervisors: Omar Fathy (Youssef Adel), Salma Ibrahim (Rania Mostafa), Nour Hesham (Tarek Salem), Nadia Hamed (Youssef Adel); non-TA members (instructors, deans, SA18) are absent; the offering (course, title, section, semester, instructor) is shown fixed on the form |
| C1-CO-b-08 | Positive | SA18 | Offerings list of semester 5 | Check the Assign TA button | - | Every row of semester 5 and semester 6 shows an Assign TA button; instructor and TAs columns are visible |
| C1-CO-b-09 | Positive | SA18 | S-NEWTA done (member 20, supervisor 4) | Open the TA dropdown | - | `QA Assistant` appears with supervisor Youssef Adel; can be assigned |
| C1-CO-b-10 | Positive | SA18 | Instructor of the offering is Suspended (S-SUSP-5, offering CSEN401 S1 sem 5) | Assign TA17 to that offering | TA17 | Allowed (D7 restricts only TA status and semester, A10); success; row updated |
| C1-CO-b-11 | Negative | SA18 | BASELINE | Same TA twice on the same offering | CSEN330 S1 sem 5 + TA8 (already assigned) | FAIL(this TA is already assigned to this offering; choose another TA) (or TA8 absent from the list, A8); no new row |
| C1-CO-b-12 | Negative | SA18 | After C1-CO-b-01 | Assign TA17 again | TA17 | FAIL(already assigned); exactly one TA17 row for that offering |
| C1-CO-b-13 | Negative | SA18 | Assign form open | TA not chosen | blank | FAIL(choose a teaching assistant) |
| C1-CO-b-14 | Negative | SA18 | Assign form open | TA tampered to non-TA members | 4, 5, 1 (dean), 13 (reviewer), 11 (UM), 18 (SA18), 99999, `abc`, -1, 0 | FAIL(choose an active teaching assistant) each; no row |
| C1-CO-b-15 | Negative | SA18 | S-SUSP-9 done | Open the form for BINF201 S1 sem 5; tamper to TA9 | TA9 | Dropdown lacks Salma Ibrahim; tampered 9 FAIL(this TA's account is not active); no row |
| C1-CO-b-16 | Negative | SA18 | S-DEACT-10 done | Same with Deactivated TA10 | TA10 | Not listed; tampered FAIL; no row |
| C1-CO-b-17 | Negative | SA18 | Offerings list of semester 4 (ended) | Look for Assign TA on rows of semesters 3 and 4 | - | Button absent/disabled with a short explanation (A9); no way to open the form from the list |
| C1-CO-b-18 | Negative | SA18 | Forced request | Assign a TA to an offering of an ended semester | CSEN101 S1 sem 4 + TA17; CSEN201 S1 sem 3 + TA17 | FAIL(this semester has ended; TAs can only be assigned to offerings of the current or a future semester); no row |
| C1-CO-b-19 | Negative | SA18 | Forced request | Offering key tampered | CSEN101 S9 sem 5; ZZZ999 S1 sem 5; CSEN101 S1 sem 99999; CSEN330 S1 sem 6 (offering exists only in 5); empty section | FAIL(this offering does not exist; open it from the Offerings list); no row; no SQL text |
| C1-CO-b-20 | Negative | SA18 | Assign form open | Tampered offering parameters using lowercase / padded keys | ` csen330 `, ` s1 `, sem 5, TA17 | Matched after normalising and processed, or refused as not found; never a SQL error; if it matches an existing assignment, duplicate refused |
| C1-CO-b-21 | Negative | SA18 | After a failure | Look at the assign form after FAIL | - | Form shown again for the same offering with the TA choice kept (D8) |
| C1-CO-b-22 | Boundary | SA18 | S-END(2026-12-10) (end = TODAY) | Assign TA17 to BINF201 S1 sem 5 | TA17 | Allowed: the semester has not ended yet (D16) |
| C1-CO-b-23 | Boundary | SA18 | S-END(2026-12-09) | Open the list and try to assign | - | Semester 5 offerings show no usable Assign TA button; forced POST FAIL(semester ended); no row |
| C1-CO-b-24 | Boundary | SA18 | Offering in semester 6 (future) after C1-CO-a-01 | Assign TA | TA9 | Allowed |
| C1-CO-b-25 | Authorization | INS4, INS5, INS14, INS16, TA8, TA17, REV13, DEAN1, UM11 (one each) | Logged in | Look for Assign TA / Offerings in the sidebar and Home | - | No Offerings page, no Assign TA button anywhere for these roles |
| C1-CO-b-26 | Authorization | same roles | Logged in | Type the Assign-TA URL for CSEN330 S1 sem 5; force a POST | TA17 | Access denied; no Offering_TA row; UNCH |
| C1-CO-b-27 | Authorization | INS4 (instructor of the offering), TA17 (the assignee) | Logged in | Force a POST that assigns TA17 to INS4's own offering, once by INS4 and once by TA17 | CSEN330 S1 sem 5 | Access denied for both; UNCH |
| C1-CO-b-28 | Authorization | ANON | Not logged in | Type the Assign-TA URL; force a POST | - | Redirect to Login; after login as SA18 returned there; nothing created |
| C1-CO-b-29 | State | SA18 | Assign form open with TA9 chosen; S-SUSP-9 meanwhile | Submit | TA9 | FAIL(this TA's account is not active); no row |
| C1-CO-b-30 | State | SA18 | Assign form open; S-END(2026-12-09) meanwhile | Submit | any TA | FAIL(semester ended); no row |
| C1-CO-b-31 | State | SA18 | Form filled | Double-click Submit; then Back and submit again | TA17 on BINF201 S1 | One row; second deliberate submit FAIL(duplicate) |
| C1-CO-b-32 | State | SA18 (two tabs) | Same offering open in two tabs | Assign TA17 in both | - | First succeeds; second FAIL(duplicate); one row |
| C1-CO-b-33 | State | SA18 | TA8 Suspended after being assigned (S-SUSP-8) | Open the Offerings list for semester 5 and the TA dropdown for another offering | - | Offering rows of TA8 (CSEN301 S1, CSEN310 S1, CSEN330 S1) still list Omar Fathy; his Offering_TA rows are untouched; TA8 is not in the dropdown; after S-REACT-8 he is listed again |
| C1-CO-b-34 | State | SA18 | A TA's supervisor (instructor 4) Suspended | Open the TA dropdown | - | TAs of that supervisor are still listed with the supervisor's name (D7 restricts TA status only) |
| C1-CO-b-35 | State | SA18 | S-NEWTA done | Assign `QA Assistant` then open the TA's page after the forced password change (C1-CO-d) | member 20 | Appears on the TA's page (see C1-CO-d-22) |
| C1-CO-b-36 | State | SA18 | Session ended | Submit | - | Redirect to Login; no row |
| C1-CO-b-37 | Integration | SA18, TA17 | After C1-CO-b-01 | TA17 logs in (Welcome2026 -> forced change) > Supported offerings | - | CSEN330 S1 in Winter 2026/2027 appears with Computer Networks, In-person, Open, instructor Youssef Adel (C1-CO-d-24) |
| C1-CO-b-38 | Integration | SA18, INS4 | After C1-CO-b-01 | INS4 opens My course offerings, semester 5 | - | INS4's page unchanged (TAs are not shown there, D9) |
| C1-CO-b-39 | Integration | SA18 | After C1-CO-b-05 | Offerings list for semester 5 | - | MECH201 S1 row shows all four TAs; other rows unchanged |
| C1-CO-b-40 | Integration | SA18 | Home page | Reach Assign TA through the Offerings list only (R-c) | - | The button leads to the assign form for the right offering; success lands on the Offerings list of that semester (R-g) |
| C1-CO-b-41 | Data integrity | SA18 | After C1-CO-b-01 | Check Offering_TA | - | One new row (CSEN330, 5, S1, 17); existing 7 rows and TA8 on that offering unchanged; Course_Offering unchanged; Audit_Log unchanged (D11) |
| C1-CO-b-42 | Data integrity | SA18 | After every failed case -11..-21, -23, -26, -27, -28, -29, -30, -36 | Check counts | - | UNCH |

---

### C1-CO-c - Instructors can view the course offerings they teach in a semester.
Rules (D9): sidebar "My course offerings" + Home card; semester picker with all semesters defaulting to the current one (Winter 2026/2027); columns: course code, course title, section, delivery mode, enrolled count; friendly empty state. Read-only.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C1-CO-c-01 | Positive | INS4 | BASELINE | Sidebar > My course offerings | - | Picker preselects Winter 2026/2027; two rows: CSEN301 Database Systems S1 In-person 44; CSEN330 Computer Networks S1 In-person 30; nothing of other instructors |
| C1-CO-c-02 | Positive | INS4 | BASELINE | Pick Winter 2025/2026, then Spring 2025/2026 | semesters 3, 4 | Semester 3: CSEN101 Introduction to Computer Programming S1 In-person 45. Semester 4: CSEN101 S1 In-person 42 (the value after executions 3.5) |
| C1-CO-c-03 | Positive | INS5 | BASELINE | Look at semesters 5, 4, 3 | - | 5: CSEN401 Software Engineering S1 Hybrid 30; 4: CSEN201 Data Structures and Algorithms S2 Hybrid 35; 3: CSEN201 S1 In-person 38 |
| C1-CO-c-04 | Positive | INS6 | BASELINE | Look at semesters 3, 4, 5 | - | 3: MATH101 Calculus I S1 In-person 60; 4: MECH201 Control Systems S1 In-person 25; 5: MECH201 S1 In-person 27 |
| C1-CO-c-05 | Positive | INS7 | BASELINE | Look at semesters 4, 5 | - | 4: BINF201 Enterprise Systems S1 Hybrid 33; 5: BINF201 S1 Hybrid 36 |
| C1-CO-c-06 | Positive | INS14 | BASELINE (member 14 is Instructor + Reviewer) | Look at semesters 4, 5 | - | 4: CSEN301 Database Systems S1 In-person 42 and CSEN310 Machine Learning S1 Online 28 (both listed); 5: CSEN310 S1 Online 31; INS14's page shows no offering of INS4 although INS4's TA8 is shared on CSEN310 |
| C1-CO-c-07 | Positive | INS4 | BASELINE | Inspect the semester picker | - | Offers all six semesters (Winter/Spring 2024/2025 .. Spring 2026/2027) with name and academic year; Winter 2026/2027 selected by default (D9) |
| C1-CO-c-08 | Positive | INS5 | BASELINE | Pick Spring 2026/2027 (future, no offering) and Winter 2024/2025 (earliest, no offering) | semesters 6, 1 | Friendly empty state in both ("no offerings you teach in this semester"), no error; picker keeps the chosen semester |
| C1-CO-c-09 | Positive | INS16 | BASELINE | Open My course offerings and step through all semesters | - | Empty state for every semester including the default; Heba Lotfy sees the link because she holds the Instructor role (scope revoked does not matter, A20) |
| C1-CO-c-10 | Positive | INS4 | BASELINE | Compare with the M2 function | - | For every semester the rows equal `ViewMyCourseOfferings(4, semester)` (same offerings, same enrolled counts) |
| C1-CO-c-11 | Positive | INS4 | BASELINE | Reach the page from the Home card as well as from the sidebar | - | Both open the same page (R-c) |
| C1-CO-c-12 | Positive | INS5 | Semester 5 offering CSEN401 S1 has TA9 | Look at columns | - | Only the five specified columns appear; no TA, status or other instructors (D9); no editing controls |
| C1-CO-c-13 | Negative | INS4 | Forced request | Semester id tampered in the request | 99999; 0; -1; `abc`; empty | Friendly message or empty state ("choose a semester from the list"), no SQL text, no crash; no data of other instructors |
| C1-CO-c-14 | Negative | INS4 | Forced request | Tamper an instructor id parameter (if the page has one) | instructorId=5, 14 | Ignored: the page shows only the logged-in instructor's offerings; INS5's rows never appear |
| C1-CO-c-15 | Negative | INS4 | Forced request | POST/PUT/DELETE to the page | - | Refused/ignored: the page is read-only; no row changes (UNCH) |
| C1-CO-c-16 | Authorization | TA8, TA9, TA17, REV13, DEAN1, UM11, SA18 (one each) | Logged in | Look for My course offerings in the sidebar and Home | - | Link and card absent for every role without the Instructor role (including SA18) |
| C1-CO-c-17 | Authorization | same roles | Logged in | Type the instructor-page URL | - | Access denied for each; no data shown |
| C1-CO-c-18 | Authorization | ANON | Not logged in | Type the instructor-page URL | - | Redirect to Login; after login as INS4 returned to the page |
| C1-CO-c-19 | Authorization | INS4, INS14, INS16 | Logged in | Compare sidebars | - | INS4: My course offerings, no admin or TA links; INS14: Instructor links + Reviewer links, no admin/TA/Dean/UM links; INS16: Instructor + Reviewer + University links, no admin/TA link |
| C1-CO-c-20 | Authorization | INS4 | Logged in | Type the admin URLs (Programs, Add course, Offerings, Create offering) and the TA page URL | - | Access denied for each |
| C1-CO-c-21 | State | INS4 | Page open; SA suspends member 4 (S-SUSP-4) | Pick another semester | - | Signed out with a STATUS_OUT_MSG style message; no data shown; after S-REACT-4 login works again and the page unchanged |
| C1-CO-c-22 | State | INS5 | Page open; DBA changes CSEN401 S1 enrolled count with UpdateEnrolledCount | Reload | enrolled 33 | Page shows the new value 33 (no stale cache) |
| C1-CO-c-23 | State | SA18, INS16 | After C1-CO-a-07 | INS16's page, semester 6 | - | The new offering `I16` for CSEN101 appears; after a second offering is created it appears too |
| C1-CO-c-24 | State | INS14 | S-SUSP-14 | Login attempt | - | Refused with a status message; after S-REACT-14 offerings unchanged; admin Offerings list during suspension still shows the offerings of Sara Eid |
| C1-CO-c-25 | State | INS4 | S-END(2026-12-09): no semester is current (semester 5 ended, semester 6 not started) | Open the page | - | Page opens with a friendly default (A11: for example the most recent or next semester) and the picker still lists all six; no error |
| C1-CO-c-26 | State | S-NEWINS member 19 | First login done | Open the page | - | Empty state for every semester; after an admin creates an offering for member 19 it shows |
| C1-CO-c-27 | State | INS4 | Two tabs, different semesters | Switch tabs | - | Each tab keeps its own selection; no cross-contamination |
| C1-CO-c-28 | State | INS5 | First login of a seeded member (MustChangePassword = 1) | Try to open the page | - | Redirected to Change password; the page opens only after the change |
| C1-CO-c-29 | Integration | SA18, INS4 | After C1-CO-a-03 (CSEN330 S2 sem 5 for INS4) | INS4 reloads semester 5 | - | Three rows: CSEN301 S1, CSEN330 S1, CSEN330 S2 Online 20 |
| C1-CO-c-30 | Integration | SA18, INS4 | After C1-CO-b-01 (TA added) | INS4 reloads semester 5 | - | Page unchanged (TAs are not part of D9) |
| C1-CO-c-31 | Integration | SA18, INS4 | Compare against the admin Offerings list | Filter the admin list by instructor (or read rows) | - | For each instructor and semester the instructor page equals the admin list rows with that instructor; no offering is missing or extra |
| C1-CO-c-32 | Data integrity | INS4 | Before/after visiting every semester | Check counts | - | UNCH; Audit_Log unchanged (viewing writes nothing, D11) |

---

### C1-CO-d - Teaching Assistants can view the course offerings they support.
Rules (D10): sidebar "Supported offerings" + Home card; grouped by semester, newest first; each row shows course code, course title, semester name AND academic year, section, delivery mode, offering status, instructor name; friendly empty state.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C1-CO-d-01 | Positive | TA8 | BASELINE | Sidebar > Supported offerings | - | Two groups, newest first: Winter 2026/2027: CSEN301 Database Systems S1 In-person Open (Youssef Adel); CSEN310 Machine Learning S1 Online Open (Sara Eid); CSEN330 Computer Networks S1 In-person Open (Youssef Adel). Then Winter 2025/2026: CSEN101 Introduction to Computer Programming S1 In-person Closed (Youssef Adel). Each row shows the semester name and the academic year |
| C1-CO-d-02 | Positive | TA9 | BASELINE | Same | - | Three groups newest first: Winter 2026/2027: CSEN401 Software Engineering S1 Hybrid Open (Rania Mostafa); Spring 2025/2026: CSEN201 Data Structures and Algorithms S2 Hybrid Closed (Rania Mostafa); Winter 2025/2026: CSEN201 S1 In-person Closed (Rania Mostafa) |
| C1-CO-d-03 | Positive | TA10 | BASELINE | Same | - | One group, Winter 2026/2027: MECH201 Control Systems S1 In-person Open (Tarek Salem); nothing of TA8/TA9 |
| C1-CO-d-04 | Positive | TA17 | BASELINE (first login done) | Same | - | Friendly empty state ("you do not support any offering yet"), no error and no empty table headers that look broken |
| C1-CO-d-05 | Positive | TA8 | BASELINE | Order of groups | - | Winter 2026/2027 appears above Winter 2025/2026 (newest first by semester date); a semester with no supported offering (Spring 2025/2026 for TA8) has no group |
| C1-CO-d-06 | Positive | TA9 | BASELINE | Compare with the M2 function | - | Rows equal `ViewSupportedOfferings(9)` (same three offerings); instructor names are the offering instructors, not the TA supervisors (check with TA8: supervisor Youssef Adel, but CSEN310 shows Sara Eid) |
| C1-CO-d-07 | Positive | TA8 | BASELINE | Reach the page from the Home card and the sidebar | - | Both open the same page (R-c) |
| C1-CO-d-08 | Positive | TA8 | BASELINE | Check that an offering with several TAs shows once | After C1-CO-b-05 (TA8 is one of four TAs on MECH201 S1) | The offering is listed once for TA8, not once per TA |
| C1-CO-d-09 | Positive | TA9 | BASELINE | Closed vs Open status | - | Offering status is shown for each row: Closed for the two past offerings, Open for the current one |
| C1-CO-d-10 | Negative | TA8 | Forced request | Tamper a TA id parameter (if present) | taId=9, 10 | Ignored; only TA8's own offerings show |
| C1-CO-d-11 | Negative | TA8 | Forced request | POST/PUT/DELETE to the page | - | Refused/ignored; read-only; UNCH |
| C1-CO-d-12 | Negative | TA8 | Forced request | Garbage query values (e.g. page/filter parameters if any) | `abc`, -1, 99999 | Friendly handling or ignored; no SQL text; no foreign data |
| C1-CO-d-13 | Authorization | INS4, INS5, INS14, INS16, REV13, DEAN1, UM11, SA18 (one each) | Logged in | Look for Supported offerings in sidebar and Home | - | Absent for every role that has no TA role (even INS4 whose TAs are TA8 and TA17) |
| C1-CO-d-14 | Authorization | same roles | Logged in | Type the TA-page URL | - | Access denied; no data shown |
| C1-CO-d-15 | Authorization | ANON | Not logged in | Type the TA-page URL | - | Redirect to Login; after login as TA8 returned to the page |
| C1-CO-d-16 | Authorization | TA8 | Logged in | Compare sidebar and type the instructor and admin URLs | - | Sidebar only has Supported offerings (plus general links); instructor page, Programs, Add course, Offerings, Create offering, Assign TA: Access denied |
| C1-CO-d-17 | State | TA8 | Page open; S-SUSP-8 | Reload | - | Signed out with a STATUS_OUT_MSG style message; his Offering_TA rows still exist; after S-REACT-8 the same list returns |
| C1-CO-d-18 | State | TA8 | S-DEACT-8 | Login attempt | - | Cannot log in (ACCT_BLOCK); admin Offerings list still shows Omar Fathy on his offerings |
| C1-CO-d-19 | State | TA9 | A supported offering's instructor Suspended (S-SUSP-5) | Open page | - | The offerings still list Rania Mostafa as instructor (A12); no error |
| C1-CO-d-20 | State | TA17 | First login (Welcome2026, MustChangePassword = 1) | Try to open the page | - | Redirected to Change password; opens only after the change |
| C1-CO-d-21 | State | TA9 | After a DBA changes enrolled count / offering status | Reload | - | Status and data re-read, no stale cache |
| C1-CO-d-22 | State | TA (S-NEWTA member 20) | After assignment to CSEN330 S1 sem 5 | Login (forced change), open the page | - | One group Winter 2026/2027 with the offering; before the assignment the empty state |
| C1-CO-d-23 | State | TA17 | After assignment to a future-semester offering (after C1-CO-a-01 + C1-CO-b-03 style with TA17) and to a current one | Open the page | - | Groups: Spring 2026/2027 first, then Winter 2026/2027 (newest first), each with the semester name and academic year |
| C1-CO-d-24 | Integration | SA18, TA17 | After C1-CO-b-01 | TA17 opens the page | - | Group Winter 2026/2027: CSEN330 Computer Networks S1 In-person Open Youssef Adel |
| C1-CO-d-25 | Integration | SA18, TA8 | After C1-CO-a-03 and assigning TA8 | TA8 reloads | - | New offering appears in the correct group |
| C1-CO-d-26 | Integration | SA18, TA9 | Compare TA page with the admin Offerings list | Read all semesters' admin lists | - | For each TA the TA page equals the admin rows that list that TA; no offering is missing or extra |
| C1-CO-d-27 | Data integrity | TA8 | Before/after visiting the page | Check counts | - | UNCH; Audit_Log unchanged (D11) |

---

### C1-X - Cross-cutting cases

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C1-X-01 | Authorization | each of SA18, INS4, INS14, INS16, TA8, REV13, DEAN1, UM11 | BASELINE; logged in | Compare sidebar and Home after login | - | SA18: Academic structure group (6 links) + Home cards; INS4: My course offerings; INS14 and INS16: My course offerings (+ their other role links); TA8: Supported offerings; REV13, DEAN1, UM11: no Component 1 link at all; no role shows a link it cannot open (R-d) |
| C1-X-02 | Integration | SA18, SA ByAdmin, INS16, TA17 | BASELINE | Full path: SA18 adds program `QA Program X1` (Faculty 1) -> adds Core course `QAX101` (Required for `QA Program X1`) -> creates offering `QAX101`, semester 6, section `X1`, instructor 16 (Heba Lotfy), In-person, 20 -> assigns TA17 -> INS16 opens My course offerings (semester 6) -> TA17 opens Supported offerings | - | Every step reachable by links (R-c); each step succeeds and lands on the right list; INS16 sees `QAX101`, its title, `X1`, In-person, 20; TA17 sees the same offering in Spring 2026/2027 with Open and instructor Heba Lotfy |
| C1-X-03 | Negative | SA18 | Several forms | Every FAIL case checked for message quality | - | Each failure message states what is wrong and how to fix it (field, limit/format, allowed values); none contains SQL text, table or constraint names (such as FK_, CK_, Msg 547), stack traces or "an error occurred" without a step |
| C1-X-04 | Data integrity | SA18 | After running all positive cases | Check Audit_Log and the sidebar/Home of every role | - | Audit_Log row count unchanged across all Component 1 actions; no audit page or link for any role (D11) |
| C1-X-05 | Authorization | SA18 | Forms open | Submit each Component 1 form with the anti-forgery token removed or altered | - | Request refused (error page or FAIL); nothing created (A15) |
| C1-X-06 | State | SA18 | Success page of Add program | Browser Back, resubmit; then browser Refresh on the success landing page | - | No duplicate record is created by refresh; resubmission is refused (duplicate) rather than creating a second row |
| C1-X-07 | State | SA18, SA ByAdmin | Two admins | Both create the same offering (CSEN201, 6, `X7`) at the same moment | - | One succeeds, the other FAIL(duplicate); one row |
| C1-X-08 | Authorization | INS14, INS16 | Multi-role members | Open every admin page by URL and the TA page by URL | - | Access denied for all (holding Instructor, Reviewer or University roles never grants admin or TA pages) |
| C1-X-09 | Integration | SA18 | After C1-AS-a-01 and C1-AS-b-01 and C1-CO-a-01 | Lists in order: Programs, Courses, Offerings | - | Each new record appears in its own list with the right grouping/type; baseline rows unchanged |
| C1-X-10 | Boundary | SA18 | All lists | Quotes and ampersand in names/titles/sections created earlier | - | Shown unchanged and HTML-encoded on Programs, Courses, Offerings, instructor and TA pages; no script executes |
| C1-X-11 | Negative | SA18 | Forms | Leading/trailing whitespace only in every free-text field | - | Treated as empty for required fields (FAIL) and as empty/NULL for optional fields |
| C1-X-12 | State | all roles | Member Deactivated | Deactivated member opens any Component 1 URL with an old session | - | Signed out; Component 1 data shown to no one; admin lists still show their offerings |
| C1-X-13 | Integration | SA18 | S-NEWINS, S-NEWTA | Create offering for member 19 with TA member 20; both log in | - | Member 19's page shows the offering; member 20's page shows it with instructor `QA Instructor` |
| C1-X-14 | State | SA18 | Run date different from 2026-12-10 | Re-run the date-dependent cases (C1-CO-a-08, -33, -34, -50; C1-CO-b-17, -18, -22, -23; C1-CO-c-01, -07, -25) with the actual current semester as the reference | - | The semester dropdown offers exactly the semesters whose end date has not passed; the instructor default is the semester containing the run date; results consistent with D5/D7/D9 |
| C1-X-15 | Integration | SA18 | After many creations | Verify list rendering performance sanity | 50 programs/courses/offerings added by script | Lists still open, group/filter correctly; no truncation without paging controls |

---

## Assumptions / questions

- A1: Duplicate checks (program name per faculty, course code, section) are case-insensitive and trim whitespace (matches the database collation); D1/D4 only state the trim and, for courses, "regardless of case".
- A2: Confirmed as D14 (Core requires "Required for program").
- A3: Confirmed as D14 (Elective requires a pool).
- A4: The "Required for program" dropdown lists distinct names; with two programs of the same name in different faculties (D1) the name is listed once (or distinguishable by faculty).
- A5: Confirmed as D15 (Delivery mode required).
- A6: Replaced by D15: a blank enrolled count is saved as 0 (C1-CO-a-28).
- A7: Course Description (max 1000) and Level (max 50) are optional; the decisions do not mention them.
- A8: When a TA is already on an offering, the assign form either hides that TA or refuses the repeat with a message; both accepted.
- A9: On offerings of ended semesters the Assign TA button is hidden or disabled with an explanation (a forced request is refused either way).
- A10: A TA can be assigned to an offering whose instructor is Suspended (D7 restricts only the TA's status and the semester).
- A11: When no semester is current (between terms, or S-END made it ended), the instructor page default is not specified: assumed to be a friendly default (for example the latest or next semester), never an error.
- A12: The Offerings list has a semester selector (all semesters) defaulting to the current semester; trimming happens before length checks (a 150-character name with padding is accepted).
- A13: Menu labels in D12 are working names.
- A14: There is no upper bound on Default study semester or total credit hours other than INT range.
- A15: Anti-forgery protection is expected on every POST form.
- A16: Confirmed as D16 (EndDate >= TODAY counts as current).
- A17: Faculty 4 (Applied Arts) comes from executions.sql; there is no Add-faculty page in Component 1.
- A18: No Notification rows are expected for Component 1 actions (the decisions mention none).
- A19: List ordering other than "newest semester first" for the TA page is not specified.
- A20: Access to Instructor pages is decided by the role (member 16's revoked 'Submit Proposals' scope does not matter), as in C3-P-a-05.
- A21: Course codes with internal spaces or symbols are refused; only outer whitespace is trimmed.
- Resolved (D17): the admin Offerings list has no instructor/TA filter; C1-CO-c-31 and C1-CO-d-26 read the rows manually.
- Resolved (D18): the instructor page shows no offering status.

## Coverage checklist

| Spec | Positive | Negative | Boundary | Authorization | State | Integration | Data integrity | Total |
|---|---|---|---|---|---|---|---|---|
| C1-AS-a | 10 | 14 | 7 | 5 | 5 | 5 | 3 | 49 |
| C1-AS-b | 13 | 20 | 9 | 3 | 5 | 6 | 4 | 60 |
| C1-CO-a | 12 | 18 | 6 | 4 | 10 | 5 | 3 | 58 |
| C1-CO-b | 10 | 11 | 3 | 4 | 8 | 4 | 2 | 42 |
| C1-CO-c | 12 | 3 | 0 | 5 | 8 | 3 | 1 | 32 |
| C1-CO-d | 9 | 3 | 0 | 4 | 7 | 3 | 1 | 27 |
| C1-X | 0 | 2 | 1 | 3 | 4 | 4 | 1 | 15 |
| Total | 66 | 71 | 26 | 28 | 47 | 30 | 15 | 283 |
