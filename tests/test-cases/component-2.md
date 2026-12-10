# GCAIMP Milestone 3 - Component 2 (Learning Outcomes & Assessment) Test Cases

Black-box, derived from the Milestone 3 text (Component 2 specs LO-a to LO-e and AS-a to AS-c, general notes a-e), the Milestone 2 user stories behind each action (AddILO, UpdateILO, MapILOToPLO, ReviewOutcomeMapping, ViewProgramCurriculumMap, GetUncoveredPLOs, GetPLOCoverageSummary, RecordOutcomeAssessment, ViewOfferingAssessments, ViewUnmetAssessments, AddCorrectiveAction, TrackCorrectiveActionEffect, GetPLOAttainment), the confirmed decisions C2-1 to C2-18 (table in `plan.md`, repeated below), `tables.sql` limits and the seed data (`Insertions.sql`, `executions.sql`, `GCAIMP test members.txt`). No implementation code was read.

Spec IDs: `C2-LO-a` .. `C2-LO-e` (Learning Outcomes) and `C2-AS-a` .. `C2-AS-c` (Assessment). The extras of C2-13 are tested inside the related spec: edit ILO (C2-LO-a-41 to 52), assessment list per offering (C2-AS-a-60 to 69), corrective-action trend (C2-AS-b-12 to 17), coverage summary (C2-LO-d-10 to 12). `C2-X-nn` are cross-cutting cases that belong to no single spec.

Specs covered:
- C2-LO-a Instructors can add intended learning outcomes (ILOs) to their courses.
- C2-LO-b Instructors can map an ILO of their course to a program learning outcome (PLO).
- C2-LO-c Curriculum Reviewers can approve or reject outcome mappings.
- C2-LO-d Curriculum Reviewers can view the curriculum map of a program.
- C2-LO-e Curriculum Reviewers can view the PLOs that are not covered by any approved mapping.
- C2-AS-a Instructors can record the result of assessing an ILO in one of their offerings.
- C2-AS-b Instructors can view the assessments that did not meet their target and add a corrective action to them.
- C2-AS-c Curriculum Reviewers can view the attainment rate of a PLO in a semester.

Limits from tables.sql used below: ILO.ILOCode <= 20 (part of the key with CourseCode), ILOStatement <= 1000 and required, CognitiveLevel <= 50 (the site restricts it to six values). Outcome_Mapping: CoverageLevel in Introduced / Reinforced / Mastered, IsAssessmentPoint bit, MappingStatus in Pending / Approved / Rejected (default Pending), unique (CourseCode, ILOCode, ProgramID, PLOCode). Outcome_Assessment: Instrument <= 150 required, AssessmentDescription <= 1000, TargetThreshold and AttainedValue DECIMAL(10,2) required (the site limits them to 0-100), SampleSize INT null or >= 0, TargetMet computed (attained >= target), AnalysisNotes <= 1000, CorrectiveAction <= 1000, the offering (course, semester, section) must exist, the ILO must exist and the MappingID must exist. PLO.PLOCode <= 20, PLOStatement <= 1000.

## Decisions applied

| Decision | Effect on this file |
|---|---|
| C2-1 | Instructor "courses" = courses they teach (Course_Offering.InstructorID) in a semester with EndDate >= TODAY (2026-12-10). Used for Add ILO, Edit ILO, Map ILO and the My courses / My mappings pages. |
| C2-2 | Ownership and business rules are enforced by the site: a tampered request (another instructor's course, offering or assessment; another faculty's mapping or program) is refused with a message and nothing changes. Every Authorization row has a tamper step. |
| C2-3 | ILO code prefilled with the next free ILOn, editable; cognitive level a required dropdown (Remember, Understand, Apply, Analyze, Evaluate, Create); statement required; duplicate (course, code) refused. |
| C2-4 | PLO dropdown: core course = PLOs of the program whose name equals Core_Course.RequiredForProgram; elective course = PLOs of every program of the instructor's faculty. |
| C2-5 | A pair (course, ILO, program, PLO) that exists in any status is refused; Rejected pair: message says rejected and to choose a different PLO. Coverage level and assessment point required. New mappings Pending. Instructor sees a list of their mappings with status. |
| C2-6 | Reviewers see only Pending mappings of programs of their own faculty; Approve or Reject; decisions final (a decided mapping is refused). |
| C2-7 / C2-14 | Curriculum map shows Approved mappings only (never Pending or Rejected); matrix (courses x PLOs, I/R/M plus assessment-point marker) and grouped table on one page with a toggle. |
| C2-8 | Uncovered PLOs: own page and own sidebar link, program picker; uncovered = no Approved mapping (Pending-only or Rejected-only PLOs are uncovered). |
| C2-9 | Assessment recording: any offering the instructor teaches in ANY semester; ILO first, then mapping; only Approved or Pending mappings (Rejected not offered, refused when tampered). |
| C2-10 | Target and attained required, 0-100, max 2 decimals; sample size optional whole number >= 0; instrument required (<= 150); success message says whether the target was met (attained >= target). |
| C2-11 | Unmet list = the instructor's own assessments (offering taught by them) with attained < target, any semester; corrective action addable and editable at any time (form prefilled); blank refused; met assessments cannot get one. |
| C2-12 / C2-18 | Attainment page: program + semester; table of every PLO of the program with the % of its assessments (via mappings of any status) in that semester whose target was met; no assessments shows "No assessments". Semester picker lists every semester, default current. |
| C2-13 | Extras tested: edit ILO, coverage summary (approved only, per PLO and level: courses, assessment points), corrective-action trend (ordered by semester start), assessment list per offering. |
| C2-15 | No Audit_Log rows written by any Component 2 action (count unchanged). Sidebar group "Learning outcomes" (Instructors) and "Outcomes review" (Curriculum Reviewers) plus Home cards with counts. Labels are working names. |
| C2-17 | Map, uncovered PLOs and attainment pages list only programs of the reviewer's own faculty; a tampered other-faculty program is refused. |

## Baseline (read this first)

Database built with tables.sql, procedures.sql, Insertions.sql, executions.sql in that order. All cases start from the POST-executions state (called BASELINE) and TODAY = 2026-12-10. Restore BASELINE before every group of cases that changes data (rows say "BASELINE" or "continues from C2-..-nn" when they depend on an earlier row). Note: `executions.sql` as read does not suspend member 1 (only member 15, who is re-activated in the same step), so every seeded account is Active in BASELINE (see assumption A1). Members 4, 18 use NewPass2026 / Admin2026; all other accounts have done the forced change from Welcome2026 to a tester password PW_OK.

### Accounts

| Short name | Member | Roles | Faculty | Use |
|---|---|---|---|---|
| INS4 | 4 Youssef Adel | Instructor | F1 Informatics | CSEN301, CSEN330 (current) |
| INS5 | 5 Rania Mostafa | Instructor | F1 | CSEN401 (current) |
| INS6 | 6 Tarek Salem | Instructor | F2 Engineering | MECH201 (current) |
| INS7 | 7 Dina Wahba | Instructor | F3 Business Informatics | BINF201 (current) |
| INS14 / REV14 | 14 Sara Eid | Instructor + Curriculum Reviewer | F1 | CSEN310 (current); reviews P1, P4, P5 |
| INS16 / REV16 | 16 Heba Lotfy | Instructor + University Management + Reviewer | F2 | No offerings at all; reviews P2 |
| REV13 | 13 Hassan Ragab | Curriculum Reviewer | F1 | reviews P1, P4, P5 |
| REV-F3 | new member 19 | Curriculum Reviewer | F3 | setup S-REV3: SA18 adds a member in Faculty 3 and assigns the Reviewer role (becomes member 19), member changes the first password; needed for every P3 case |
| TA8 | 8 Omar Fathy | Teaching Assistant | F1 | wrong role |
| DEAN1, DEAN2 | 1 Mona Farouk, 2 Karim Nabil | Dean | F1, F2 | wrong role |
| UM11 | 11 Ahmed Zaki | University Management | F1 | wrong role |
| SA18 | 18 Amr Shawky | System Admin | F1 | setup and wrong role |
| ANON | - | not logged in | - | - |

### Semesters (classification as of TODAY 2026-12-10)

| Semester | Name | Dates | Class |
|---|---|---|---|
| 1 | Winter 2024/2025 | 2024-09-15 to 2025-01-31 | ended |
| 2 | Spring 2024/2025 | 2025-02-15 to 2025-06-30 | ended |
| 3 | Winter 2025/2026 | 2025-09-15 to 2026-01-31 | ended |
| 4 | Spring 2025/2026 | 2026-02-15 to 2026-06-30 | ended |
| 5 | Winter 2026/2027 | 2026-09-15 to 2027-01-31 | CURRENT |
| 6 | Spring 2026/2027 | 2027-02-15 to 2027-06-30 | future (added in executions 1.16) |

### Programs, PLOs, faculties

| Program | Name | Faculty | PLOs |
|---|---|---|---|
| P1 | BSc Computer Science | F1 | PLO1 Apply computing knowledge..., PLO2 Design and evaluate software systems, PLO3 Communicate and work effectively in teams, PLO4 Apply ethical and professional principles in computing, PLO5 Use modern tools to analyze and manage data (added by executions 5.5) |
| P2 | BSc Mechatronics Engineering | F2 | PLO1 Apply mathematics and mechanics..., PLO2 Model and analyze dynamic systems |
| P3 | BSc Business Informatics | F3 | PLO1 Explain how information systems support business processes, PLO2 Analyze business data to support decisions |
| P4 | MSc Artificial Intelligence | F1 | PLO1 Explain and apply core machine learning methods |
| P5 | BSc Data Science (executions 1.13) | F1 | none |

Reviewer program pickers: REV13, REV14 = P1, P4, P5. REV16 = P2. REV-F3 = P3.

### Courses (core program / elective pool)

CSEN101, CSEN201, CSEN290, CSEN301, CSEN401, MATH101, CSEN330 (added by 1.14): core for BSc Computer Science. MECH101, MECH201: core for BSc Mechatronics Engineering. BINF101, BINF201: core for BSc Business Informatics. Electives: CSEN310 and CSEN320 (pool CS Electives), BINF301 (pool Business Electives).

### Offerings with instructor and semester (offering key = course / semester / section)

| Offering | Instructor | Semester class | In "my courses" (C2-1) |
|---|---|---|---|
| CSEN101 / 3 / S1 | INS4 | ended | no |
| CSEN101 / 4 / S1 | INS4 | ended | no |
| CSEN201 / 3 / S1 | INS5 | ended | no |
| CSEN201 / 4 / S2 | INS5 | ended | no |
| CSEN301 / 4 / S1 | INS14 | ended | no |
| CSEN301 / 5 / S1 | INS4 | current | INS4: yes |
| CSEN401 / 5 / S1 | INS5 | current | INS5: yes |
| CSEN310 / 4 / S1 | INS14 | ended | no |
| CSEN310 / 5 / S1 | INS14 | current | INS14: yes |
| MATH101 / 3 / S1 | INS6 | ended | no |
| MECH201 / 4 / S1 | INS6 | ended | no |
| MECH201 / 5 / S1 | INS6 | current | INS6: yes |
| BINF201 / 4 / S1 | INS7 | ended | no |
| BINF201 / 5 / S1 | INS7 | current | INS7: yes |
| CSEN330 / 5 / S1 (executions 1.18) | INS4 | current | INS4: yes |

So "My courses" in BASELINE: INS4 = CSEN301, CSEN330; INS5 = CSEN401; INS6 = MECH201; INS7 = BINF201; INS14 = CSEN310; INS16 = none (empty state). CSEN101, CSEN201, MATH101 belong to nobody for ILO work (only ended semesters); INS14 does not own CSEN301 (only taught in ended semester 4). Offerings usable for assessment recording (C2-9, any semester): INS4 = CSEN101/3/S1, CSEN101/4/S1, CSEN301/5/S1, CSEN330/5/S1; INS5 = CSEN201/3/S1, CSEN201/4/S2, CSEN401/5/S1; INS6 = MATH101/3/S1, MECH201/4/S1, MECH201/5/S1; INS7 = BINF201/4/S1, BINF201/5/S1; INS14 = CSEN301/4/S1, CSEN310/4/S1, CSEN310/5/S1; INS16 none.

### ILOs (13 in BASELINE)

CSEN101: ILO1 Apply (Write programs using variables, loops and functions), ILO2 Analyze (Trace and debug simple programs). CSEN201: ILO1 Apply (Implement fundamental data structures), ILO2 Analyze (Analyze the time complexity of algorithms). CSEN301: ILO1 Create (Design a relational schema from requirements), ILO2 Apply (Write SQL queries over a relational database). CSEN401: ILO1 Apply, ILO2 Apply. CSEN310: ILO1 Understand. MATH101: ILO1 Apply. MECH201: ILO1 Apply. BINF201: ILO1 Understand. CSEN330: ILO1 Analyze (Explain and compare the layers of the network protocol stack; added 2.2, edited 2.3). Prefilled next codes: CSEN301 ILO3, CSEN330 ILO2, CSEN401 ILO3, CSEN310 ILO2, MECH201 ILO2, BINF201 ILO2, CSEN101 ILO3.

### Mappings (15 in BASELINE; mapping 8 was approved by executions 4.4)

| Map | Course / ILO | Program / PLO | Level | Assessment point | Status |
|---|---|---|---|---|---|
| 1 | CSEN101 ILO1 | P1 PLO1 | Introduced | no | Approved |
| 2 | CSEN101 ILO2 | P1 PLO1 | Introduced | yes | Approved |
| 3 | CSEN201 ILO1 | P1 PLO1 | Reinforced | no | Approved |
| 4 | CSEN201 ILO2 | P1 PLO2 | Reinforced | yes | Approved |
| 5 | CSEN301 ILO1 | P1 PLO2 | Mastered | yes | Approved |
| 6 | CSEN301 ILO2 | P1 PLO1 | Reinforced | no | Approved |
| 7 | CSEN401 ILO1 | P1 PLO2 | Mastered | yes | Approved |
| 8 | CSEN401 ILO2 | P1 PLO3 | Reinforced | yes | Approved |
| 9 | CSEN310 ILO1 | P1 PLO3 | Introduced | no | Rejected |
| 10 | MECH201 ILO1 | P2 PLO2 | Introduced | yes | Approved |
| 11 | MATH101 ILO1 | P2 PLO1 | Reinforced | yes | Approved |
| 12 | BINF201 ILO1 | P3 PLO1 | Introduced | yes | Approved |
| 13 | BINF201 ILO1 | P3 PLO2 | Mastered | yes | Pending |
| 14 | CSEN310 ILO1 | P4 PLO1 | Introduced | no | Approved |
| 15 | CSEN330 ILO1 | P1 PLO1 | Introduced | yes | Pending |

Pending mappings by faculty: mapping 15 (P1, F1: REV13, REV14), mapping 13 (P3, F3: REV-F3 only), none for F2. "My mappings" in BASELINE (mappings of the instructor's current courses): INS4 = 5, 6, 15; INS5 = 7, 8; INS6 = 10; INS7 = 12, 13; INS14 = 9 (Rejected), 14 (Approved); INS16 = none. Next new IDs: MappingID 16, AssessmentID 15.

### Assessments (14 in BASELINE)

| Id | Offering (course / sem / sec) | ILO | Map | Instrument | Target | Attained | Sample | Met | Corrective action |
|---|---|---|---|---|---|---|---|---|---|
| 1 | CSEN101 / 3 / S1 | ILO1 | 1 | Final Exam Q3 | 70 | 78.5 | 45 | yes | - |
| 2 | CSEN101 / 3 / S1 | ILO2 | 2 | Final Exam Q5 | 70 | 62 | 45 | NO | Add two guided debugging labs |
| 3 | CSEN101 / 4 / S1 | ILO2 | 2 | Final Exam Q5 | 70 | 71 | 40 | yes | - |
| 4 | CSEN201 / 3 / S1 | ILO2 | 4 | Midterm Q2 | 65 | 58 | 38 | NO | Weekly complexity quizzes |
| 5 | CSEN201 / 4 / S2 | ILO2 | 4 | Midterm Q2 | 65 | 69 | 35 | yes | - |
| 6 | CSEN201 / 3 / S1 | ILO1 | 3 | Lab Practical 1 | 70 | 74 | 38 | yes | - |
| 7 | CSEN301 / 4 / S1 (INS14) | ILO1 | 5 | Project Phase 1 | 75 | 68 | 42 | NO | - |
| 8 | CSEN301 / 5 / S1 (INS4) | ILO1 | 5 | Project Phase 1 | 75 | 79 | 44 | yes | - |
| 9 | MECH201 / 4 / S1 | ILO1 | 10 | Lab Exam | 60 | 66 | 25 | yes | - |
| 10 | BINF201 / 4 / S1 | ILO1 | 12 | Case Study Report | 70 | 55 | 33 | NO | Run a case study workshop |
| 11 | BINF201 / 5 / S1 | ILO1 | 12 | Case Study Report | 70 | 73 | 36 | yes | - |
| 12 | MATH101 / 3 / S1 | ILO1 | 11 | Final Exam Q1 | 65 | 64 | 60 | NO | - |
| 13 | CSEN310 / 4 / S1 | ILO1 | 14 | Term Paper | 70 | 82 | 28 | yes | - |
| 14 | CSEN330 / 5 / S1 (INS4) | ILO1 | 15 | Midterm Q1 | 70 | 60 | 30 | NO | Add a weekly packet-tracing lab |

Unmet assessments per instructor (own offerings, any semester, attained < target): INS4 = 2 (CSEN101 ILO2, Winter 2025/2026) and 14 (CSEN330 ILO1, Winter 2026/2027); INS5 = 4; INS6 = 12; INS7 = 10; INS14 = 7; INS16 = none. Assessment 7 belongs to INS14's offering, not INS4's.

### Derived expected results used below

Curriculum map (Approved only) per program: P1 = mappings 1-8 (8 rows; 9 Rejected and 15 Pending never shown). P2 = 10, 11. P3 = 12 only (13 Pending hidden). P4 = 14. P5 = empty.

Matrix P1 (rows = courses, columns PLO1..PLO5; I/R/M, `*` = assessment point on at least one of the mapped ILOs): CSEN101: PLO1 I*; CSEN201: PLO1 R, PLO2 R*; CSEN301: PLO1 R, PLO2 M*; CSEN401: PLO2 M*, PLO3 R*. PLO4 and PLO5 columns are empty.

Coverage summary P1 (approved only; courses = distinct courses, assessment points = approved mappings flagged assessment point): PLO1 Introduced 1 course / 1 point (maps 1, 2), PLO1 Reinforced 2 courses / 0 points (3, 6); PLO2 Reinforced 1 / 1 (4), PLO2 Mastered 2 / 2 (5, 7); PLO3 Reinforced 1 / 1 (8); PLO4 and PLO5 no rows. P2: PLO1 Reinforced 1 / 1, PLO2 Introduced 1 / 1. P3: PLO1 Introduced 1 / 1. P4: PLO1 Introduced 1 / 0.

Uncovered PLOs (no Approved mapping): P1 = PLO4, PLO5. P2 = none. P3 = PLO2 (Pending only). P4 = none. P5 = none (no PLOs at all).

Attainment (% of assessments linked through mappings of the PLO, any mapping status, in that semester, whose target was met; "NA" = No assessments). PLO1 of P1 = mappings 1, 2, 3, 6, 15; PLO2 of P1 = 4, 5, 7; PLO3 of P1 = 8, 9 (no assessments ever).

| Program / PLO | Sem 3 | Sem 4 | Sem 5 | Sem 1, 2, 6 |
|---|---|---|---|---|
| P1 PLO1 | 66.67% (assessments 1 met, 2 unmet, 6 met = 2 of 3) | 100% (3) | 0% (14 unmet, via Pending mapping 15) | NA |
| P1 PLO2 | 0% (4) | 50% (5 met, 7 unmet) | 100% (8) | NA |
| P1 PLO3, PLO4, PLO5 | NA | NA | NA | NA |
| P2 PLO1 | 0% (12) | NA | NA | NA |
| P2 PLO2 | NA | 100% (9) | NA | NA |
| P3 PLO1 | NA | 0% (10) | 100% (11) | NA |
| P3 PLO2 | NA | NA | NA | NA |
| P4 PLO1 | NA | 100% (13) | NA | NA |

Row counts at BASELINE: ILO 13, Outcome_Mapping 15, Outcome_Assessment 14, Audit_Log = N0 (read it before the first case; every Component 2 action must leave it at N0).

### Common rules

- R-a: every action shows a success banner, or an error banner stating the reason and the step to correct it; nothing changes in the database on failure (ILO, Outcome_Mapping, Outcome_Assessment row counts, the changed columns and Audit_Log stay as before); typed values are kept in the form.
- R-c: pages are reached through sidebar links, Home cards or page links, never by typing a URL (direct URLs only in Authorization rows).
- R-d: a user sees only pages and actions of their own roles; wrong roles get the Access denied page; ANON is redirected to Login.
- R-e: the site uses the Milestone 2 procedures/functions (checked by behaviour and DB effect).
- R-n: no Audit_Log row is written by any Component 2 action (count stays N0).
- SQL Server text is never shown, only friendly messages.
- Working names: menu labels are not specified: "Learning outcomes > My courses / My mappings / My offerings / Unmet assessments" for instructors and "Outcomes review > Pending mappings / Curriculum map / Uncovered PLOs / PLO attainment" for reviewers. Messages and labels are asserted by meaning (reason + correction step), never by exact text.

Test data conventions: TXT_N = text of exactly N characters; 99999 = nonexistent id; "tamper" = the tester edits the posted form values or the link parameters with browser developer tools.

---

### C2-LO-a - Instructors can add intended learning outcomes (ILOs) to their courses.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-LO-a-01 | Positive | INS4 | BASELINE | Sidebar > Learning outcomes > My courses | - | Lists exactly CSEN301 Database Systems and CSEN330 Computer Networks (taught in Winter 2026/2027). CSEN101 is not listed (only taught in ended semesters) |
| C2-LO-a-02 | Positive | INS4 | BASELINE | My courses > CSEN330 > its ILO list > Add ILO | Statement `Configure a small network with routers and switches`, level Apply, code left as prefilled | List first shows ILO1 (statement "Explain and compare the layers...", level Analyze). The form opens with code prefilled ILO2 and an empty statement. Success banner naming ILO2; ILO2 appears in the list; DB row (CSEN330, ILO2, statement, Apply); ILO count 14 |
| C2-LO-a-03 | Positive | INS4 | BASELINE | Add ILO on CSEN301 | Prefilled code ILO3, statement `Normalize a schema to third normal form`, level Evaluate | Success; row (CSEN301, ILO3, Evaluate); ILO1 and ILO2 of CSEN301 unchanged |
| C2-LO-a-04 | Positive | INS4 | BASELINE | Open the level dropdown; add ILOs on CSEN301 with each level | Remember, Understand, Apply, Analyze, Evaluate, Create (codes ILO3 to ILO8, statement `QA level n`) | The dropdown offers exactly these six values (plus an empty placeholder); all six ILOs are saved with the chosen level and shown as saved |
| C2-LO-a-05 | Positive | INS5, INS6, INS7, INS14 (one each) | BASELINE | Each adds an ILO to their own course | INS5 CSEN401 (prefill ILO3), INS6 MECH201 (ILO2), INS7 BINF201 (ILO2), INS14 CSEN310 (ILO2); statement `QA ILO`, level Understand | Each succeeds; each sees only their own course on My courses (one course each) |
| C2-LO-a-06 | Positive | INS5 | BASELINE | Overwrite the prefilled code with a free code | CSEN401, code `ILO5`, statement `QA custom code`, level Apply | Accepted although ILO3 and ILO4 do not exist; row (CSEN401, ILO5) |
| C2-LO-a-07 | Positive | INS4 | BASELINE | Add an ILO whose statement has quotes and HTML characters | `Use "if/else" & loops; explain 50% <b>why</b>` | Saved unchanged; shown as literal text (tags not interpreted); no error |
| C2-LO-a-08 | Positive | INS16 | BASELINE | Open My courses | - | Empty state saying no courses are taught in the current or a future semester and who to ask (System Admin); no Add ILO button |
| C2-LO-a-09 | Negative | INS4 | Add ILO form open (CSEN330) | Statement left empty | blank | Error: statement is required, enter a statement; no row; other values kept |
| C2-LO-a-10 | Negative | INS4 | Form open | Whitespace-only statement | `     ` | Treated as empty: error naming the field and the fix; no row |
| C2-LO-a-11 | Negative | INS4 | Form open | Code field emptied | blank | Error: ILO code required (the prefilled pattern ILOn is suggested); no row |
| C2-LO-a-12 | Negative | INS4 | Form open | Whitespace-only code | `   ` | Same error as C2-LO-a-11; no row |
| C2-LO-a-13 | Negative | INS4 | Form open | Cognitive level left on the placeholder | blank | Error: choose a cognitive level; no row |
| C2-LO-a-14 | Negative | INS4 | Form open | Tamper the level to a value outside the list | `Expert`; `apply `; `Remembering`; TXT_51 | Refused with the list of allowed levels; no row |
| C2-LO-a-15 | Negative | INS4 | Form open (CSEN330) | Use an existing code | `ILO1` | Error: this course already has ILO1, use the next free code (ILO2) ; no row; existing ILO1 unchanged |
| C2-LO-a-16 | Negative | INS4 | Form open (CSEN330) | Duplicate with different case and padding | `ilo1`; ` ILO1 ` | Refused as duplicate (code trimmed, compared case-insensitively, A2); never a SQL error |
| C2-LO-a-17 | Negative | INS4 | Form open | Code too long | TXT_21 | Error: code at most 20 characters; no row |
| C2-LO-a-18 | Negative | INS4 | Form open | Statement too long | TXT_1001 | Error: statement at most 1000 characters; no row; typed text kept |
| C2-LO-a-19 | Negative | INS4 | Form open | Several errors at once | blank statement, blank level, code `ILO1` | One message (or one per field) names every problem and its fix; nothing saved |
| C2-LO-a-20 | Boundary | INS4 | Form open | Statement of exactly 1000 characters | TXT_1000 (code ILO2, level Apply) | Accepted and saved in full |
| C2-LO-a-21 | Boundary | INS4 | Form open | Code of exactly 20 characters | `ILO` + 17 letters (20 characters) | Accepted |
| C2-LO-a-22 | Boundary | INS4 | Form open | One-character statement | `A` | Accepted |
| C2-LO-a-23 | Boundary | INS4 | Form open | Statement with leading and trailing spaces | `  Padded statement  ` | Saved trimmed (or exactly as typed, but consistently shown); no error |
| C2-LO-a-24 | Authorization | INS4 | Logged in | Tamper the course code in the Add ILO request to INS5's current course | CSEN401 | Refused: you can only add ILOs to the courses you teach; no row |
| C2-LO-a-25 | Authorization | INS4 | Logged in | Tamper to a course INS4 taught only in ended semesters (C2-1) | CSEN101 | Refused with the same kind of message (course not taught in the current or a future semester); no row |
| C2-LO-a-26 | Authorization | INS14 | Logged in; INS14 taught CSEN301 only in Spring 2025/2026 | Tamper to CSEN301 and to CSEN401 | CSEN301; CSEN401 | Both refused; no row. INS14 also holds the Reviewer role, which gives no ownership |
| C2-LO-a-27 | Authorization | INS16 | Logged in | Tamper any course | CSEN330; CSEN401; MECH201 | Refused; no row (INS16 teaches nothing) |
| C2-LO-a-28 | Authorization | INS4 | Logged in | Tamper a nonexistent, empty or padded course code | `ZZZ999`; empty; ` csen330 ` | First two refused with a clear message, no SQL text; the padded code is trimmed and matched (accepted for own course) or refused clearly |
| C2-LO-a-29 | Authorization | TA8, DEAN2, UM11, SA18, REV13 (reviewer only), ANON | Logged in each | Type the URLs of My courses, ILO list and Add ILO | URL typing | Access denied each time; ANON redirected to Login; no data shown |
| C2-LO-a-30 | Authorization | INS4, REV13, TA8 | Logged in each | Compare the sidebar | - | INS4 sees the group "Learning outcomes" (My courses and the other instructor links); REV13 and TA8 do not see it |
| C2-LO-a-31 | State | INS4 | Continues from C2-LO-a-02 | Use browser Back and submit the same form again (same code) | ILO2 | Refused as duplicate; still exactly one ILO2 row |
| C2-LO-a-32 | State | INS4 | Form open | Double-click the Save button | new code ILO9 | Exactly one row created; one success banner |
| C2-LO-a-33 | State | INS4, SA18 | BASELINE | SA18 creates an offering of CSEN101 in Spring 2026/2027 (semester 6, future) taught by INS4; INS4 reopens My courses | CSEN101 / 6 / S1 | CSEN101 now listed (future semester counts, C2-1); Add ILO with prefilled ILO3 succeeds. Before the offering existed the tamper in C2-LO-a-25 was refused |
| C2-LO-a-34 | State | INS4 | BASELINE | A course with no ILOs yet: SA18 gives INS4 a future offering of CSEN290 (core, no ILOs) | CSEN290 / 6 / S1 | CSEN290 listed with an empty ILO list and an empty-state text; Add ILO prefill is ILO1 |
| C2-LO-a-35 | Integration | INS4 | BASELINE | Home card "Learning outcomes" then My courses | - | The card shows the course count 2 and leads to My courses; every step through links |
| C2-LO-a-36 | Integration | INS4 | Continues from C2-LO-a-02 | Open the Map ILO form of CSEN330 and the Record assessment form of the CSEN330 offering | - | The new ILO2 is offered in both ILO dropdowns |
| C2-LO-a-37 | Integration | INS4 | Continues from C2-LO-a-02 | Open each course page again after logout and login | - | ILO2 is still listed (persisted) |
| C2-LO-a-38 | Data integrity | tester | After C2-LO-a-02 | Inspect the ILO table | - | Exactly one new row with the typed statement and level; all 13 other ILOs unchanged; Audit_Log still N0 |
| C2-LO-a-39 | Data integrity | tester | After C2-LO-a-09 to 19 and 24 to 28 | Inspect the ILO table | - | ILO count unchanged by every failed request |
| C2-LO-a-40 | Data integrity | tester | After C2-LO-a-33 | Inspect the new ILO3 of CSEN101 | - | Row (CSEN101, ILO3) exists; ILO1 and ILO2 of CSEN101 unchanged; CSEN101 history of assessments unchanged |

#### C2-LO-a (extra, C2-13) - Edit an ILO (statement and cognitive level)

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-LO-a-41 | Positive | INS4 | BASELINE | My courses > CSEN301 > ILO1 > Edit | Form shows the stored statement and level Create (prefilled); the code is shown but not editable | Form prefilled correctly; code field read-only or absent |
| C2-LO-a-42 | Positive | INS4 | Edit form open | Change the statement | `Design and justify a relational schema from requirements` | Success banner; list shows the new statement; level still Create; DB updated |
| C2-LO-a-43 | Positive | INS4 | Edit form open | Change only the level to each of the six values in turn | Remember ... Create | Each saved; statement unchanged |
| C2-LO-a-44 | Positive | INS4 | BASELINE | Edit CSEN330 ILO1 (level Analyze to Evaluate) | Evaluate | Success; mapping 15 and assessment 14 of that ILO untouched |
| C2-LO-a-45 | Negative | INS4 | Edit form open | Empty or whitespace statement | blank; `   ` | Error: statement required; DB unchanged |
| C2-LO-a-46 | Negative | INS4 | Edit form open | Level placeholder, tampered level, statement TXT_1001 | blank; `Expert`; TXT_1001 | Each refused with the reason and the fix; DB unchanged |
| C2-LO-a-47 | Boundary | INS4 | Edit form open | Statement of exactly 1000 and of 1 character | TXT_1000; `A` | Both accepted |
| C2-LO-a-48 | State | INS4 | Edit form open | Save without changing anything | unchanged values | A message appears (saved or "nothing changed", A3) and the data is identical |
| C2-LO-a-49 | Authorization | INS4 | Logged in | Tamper the edit request to ILOs of INS5's course, of CSEN101 (own, ended only) and of a nonexistent ILO | CSEN401 ILO1; CSEN101 ILO1; CSEN330 ILO9 | All refused; DB unchanged |
| C2-LO-a-50 | Authorization | INS14 | Logged in | Tamper the edit request to CSEN301 ILO1 | CSEN301 ILO1 | Refused (course not theirs); DB unchanged |
| C2-LO-a-51 | Authorization | TA8, DEAN2, UM11, SA18, REV13, ANON | Logged in each | Type the Edit ILO URL | URL typing | Access denied / Login; no data shown |
| C2-LO-a-52 | Integration | INS4, REV13 | After C2-LO-a-42 | REV13 opens the P1 curriculum map (table view) | - | The edited statement of CSEN301 ILO1 appears there; the ILO code and mapping unchanged |

---

### C2-LO-b - Instructors can map an ILO of their course to a program learning outcome (PLO).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-LO-b-01 | Positive | INS4 | BASELINE | My courses > CSEN330 > ILO1 row > Map to PLO; choose PLO, level and assessment point | P1 PLO2, Reinforced, assessment point yes | Dropdown lists only P1 PLO1 to PLO5 (code and statement). Success banner; new Mapping 16 with status Pending; appears in My mappings as Pending; DB row (CSEN330, ILO1, 1, PLO2, Reinforced, 1, Pending) |
| C2-LO-b-02 | Positive | INS4, INS5, INS6, INS7 | BASELINE | Open the Map form for a core course of each | INS4 CSEN301; INS5 CSEN401; INS6 MECH201; INS7 BINF201 | PLO options: INS4 and INS5 = P1 PLO1 to PLO5 (5 options); INS6 = P2 PLO1, PLO2 (2); INS7 = P3 PLO1, PLO2 (2). No option from another program, even of the same faculty (P4, P5 not shown to INS4) |
| C2-LO-b-03 | Positive | INS14 | BASELINE | Open the Map form for the ELECTIVE CSEN310 ILO1 | - | Options are PLOs of every program of F1: P1 PLO1 to PLO5 and P4 PLO1 (6 options, program named in each); none from P2 or P3; P5 contributes none (no PLOs) |
| C2-LO-b-04 | Positive | INS14 | Continues BASELINE | Map CSEN310 ILO1 to a PLO of the elective rule | P1 PLO1, Introduced, assessment point no | Success; Mapping 16 Pending; (pair not existing before; existing pairs are P1 PLO3 Rejected and P4 PLO1 Approved) |
| C2-LO-b-05 | Positive | INS4 | BASELINE | Map CSEN301 ILO2 to three PLOs, one level each | PLO3 Introduced no; PLO4 Reinforced yes; PLO5 Mastered no | All three accepted (new IDs 16 to 18, Pending); levels and flags saved as chosen; one ILO may map to several PLOs |
| C2-LO-b-06 | Positive | INS4 | BASELINE | Map PLO5 (added after the original seed) | CSEN330 ILO1 to P1 PLO5, Mastered, yes | Accepted |
| C2-LO-b-07 | Positive | INS6 | BASELINE | Map MECH201 ILO1 to the other PLO of P2 | P2 PLO1, Reinforced, no | Accepted (existing pair is PLO2) |
| C2-LO-b-08 | Positive | INS4, INS5, INS6, INS7, INS14, INS16 | BASELINE | Open My mappings for each | - | INS4: mappings 5 Approved, 6 Approved, 15 Pending (course, ILO, program, PLO, level, assessment point, status). INS5: 7 Approved, 8 Approved. INS6: 10 Approved. INS7: 12 Approved, 13 Pending. INS14: 9 Rejected, 14 Approved. INS16: empty state. Mappings of courses no longer theirs (CSEN101, CSEN201, MATH101) are not listed |
| C2-LO-b-09 | Negative | INS4 | Map form open | PLO not chosen | blank | Error: choose a PLO; no row |
| C2-LO-b-10 | Negative | INS4 | Map form open | Coverage level not chosen | blank | Error: choose Introduced, Reinforced or Mastered; no row |
| C2-LO-b-11 | Negative | INS4 | Map form open | Assessment point not answered | neither yes nor no | Error: say whether this is an assessment point; no row |
| C2-LO-b-12 | Negative | INS4 | Map form open | Tamper coverage level | `Expert`; `introduced `; `Mastered,Introduced`; TXT_51 | Refused with the list of allowed levels; no row |
| C2-LO-b-13 | Negative | INS4 | Map form open | Tamper assessment point | `2`; `maybe`; `-1` | Refused: choose yes or no; no row |
| C2-LO-b-14 | Negative | INS4 | Logged in | Tamper the PLO to a program of the same faculty that the core course is not core for | CSEN330 with P4 PLO1 | Refused: this course is core for BSc Computer Science, choose one of its PLOs; no row |
| C2-LO-b-15 | Negative | INS4 | Logged in | Tamper the PLO to a program of another faculty | CSEN330 with P2 PLO1; P3 PLO2 | Refused; no row |
| C2-LO-b-16 | Negative | INS14 | Logged in | Elective: tamper the PLO to a program of another faculty | CSEN310 ILO1 with P2 PLO1; P3 PLO1 | Refused: electives can map only to programs of your faculty; no row |
| C2-LO-b-17 | Negative | INS4 | Logged in | Tamper to nonexistent PLO or program | P1 PLO9; program 99999; empty program | Refused with a clear message; no SQL text; no row |
| C2-LO-b-18 | Negative | INS4 | Logged in | Pair that already exists APPROVED | CSEN301 ILO1 with P1 PLO2 (mapping 5) | Refused: this ILO is already mapped to this PLO and approved; choose a different PLO; no row |
| C2-LO-b-19 | Negative | INS4 | Logged in | Pair that already exists PENDING | CSEN330 ILO1 with P1 PLO1 (mapping 15) | Refused: the same mapping is already waiting for review; no row |
| C2-LO-b-20 | Negative | INS14 | Logged in | Pair that exists REJECTED (C2-5) | CSEN310 ILO1 with P1 PLO3 (mapping 9) | Refused: this mapping was rejected by a reviewer, choose a different PLO; no row; mapping 9 stays Rejected |
| C2-LO-b-21 | Negative | INS14 | Logged in | Elective pair that exists Approved in another program | CSEN310 ILO1 with P4 PLO1 (mapping 14) | Refused as already mapped and approved; no row |
| C2-LO-b-22 | Negative | INS7 | Logged in | Pair that is Pending (mapping 13) and pair that is Approved (mapping 12) | BINF201 ILO1 with P3 PLO2; with P3 PLO1 | Both refused (one says pending, one says approved); no rows |
| C2-LO-b-23 | Negative | INS4 | Logged in | Tamper to a nonexistent ILO and to the ILO of another course | CSEN330 ILO9; course CSEN330 with ILO code of CSEN301 that CSEN330 lacks (ILO3 before C2-LO-a-03) | Refused: ILO not found for this course; no row |
| C2-LO-b-24 | Boundary | INS4 | BASELINE | Count the PLO options for CSEN330 | - | Exactly 5 (PLO1 to PLO5); no sixth option; empty-program P5 contributes nothing |
| C2-LO-b-25 | Boundary | INS14 | BASELINE | Count the PLO options for CSEN310 | - | Exactly 6 (5 of P1, 1 of P4) |
| C2-LO-b-26 | Boundary | INS4 | BASELINE | All three coverage levels and both assessment-point values saved | see C2-LO-b-05 | Introduced / Reinforced / Mastered and 0 / 1 each stored exactly |
| C2-LO-b-27 | Authorization | INS4 | Logged in | Tamper to an ILO of INS5's course | CSEN401 ILO1 to P1 PLO1 | Refused: you can only map ILOs of your own courses; no row |
| C2-LO-b-28 | Authorization | INS4 | Logged in | Tamper to an ILO of own course taught only in ended semesters | CSEN101 ILO2 to P1 PLO3 | Refused (C2-1); no row |
| C2-LO-b-29 | Authorization | INS14 | Logged in | Tamper to CSEN301 ILO2 | CSEN301 ILO2 to P1 PLO3 | Refused; no row (INS14 is also Reviewer, no effect) |
| C2-LO-b-30 | Authorization | INS16 | Logged in | Tamper any ILO | CSEN330 ILO1 to P1 PLO2 | Refused; no row |
| C2-LO-b-31 | Authorization | TA8, DEAN2, UM11, SA18, REV13, ANON | Logged in each | Type the Map ILO and My mappings URLs | URL typing | Access denied / Login; no data shown |
| C2-LO-b-32 | State | INS4 | Continues from C2-LO-b-01 | Submit the same form again (Back and resubmit) | same pair | Refused as already pending; still one row |
| C2-LO-b-33 | State | INS4, REV13 | Continues from C2-LO-b-01 | REV13 approves Mapping 16; INS4 tries the same pair again | same pair | First: status Approved. Second: refused as approved |
| C2-LO-b-34 | State | INS4, REV13 | Continues from C2-LO-b-01 | REV13 rejects Mapping 16; INS4 tries the same pair again | same pair | Refused with the rejected message (choose a different PLO); then a different PLO is accepted |
| C2-LO-b-35 | State | INS4 | Map form open | Double-click Save | CSEN330 ILO1 to P1 PLO3 | Exactly one mapping created |
| C2-LO-b-36 | State | INS4, SA18 | BASELINE | SA18 gives INS4 a future offering of CSEN101; INS4 maps CSEN101 ILO1 | CSEN101 ILO1 to P1 PLO2, Introduced, no | The course now counts as theirs (C2-1): mapping created (Pending); its row shows in My mappings |
| C2-LO-b-37 | Integration | INS4 | BASELINE | Reach the Map form by links: sidebar > My courses > course > ILO row | - | No URL typing needed at any step |
| C2-LO-b-38 | Integration | INS4, REV13 | Continues from C2-LO-b-01 | REV13 opens Pending mappings | - | Shows mapping 15 and the new Mapping 16 (CSEN330 ILO1 to P1 PLO2); REV13 Home card count goes from 1 to 2 |
| C2-LO-b-39 | Integration | INS4 | Continues from C2-LO-b-01 | Open the Record assessment form for CSEN330 ILO1 | - | Both mappings of the ILO (15 and 16, both Pending) are offered |
| C2-LO-b-40 | Data integrity | tester | After C2-LO-b-01 | Inspect Outcome_Mapping | - | One new row, status Pending, MappingID 16; 15 other rows unchanged; Audit_Log N0 |
| C2-LO-b-41 | Data integrity | tester | After C2-LO-b-09 to 23 and 27 to 31 | Inspect Outcome_Mapping | - | Row count unchanged by every failed request; statuses of mappings 9, 13, 15 unchanged |

---

### C2-LO-c - Curriculum Reviewers can approve or reject outcome mappings.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-LO-c-01 | Positive | REV13 | BASELINE | Sidebar > Outcomes review > Pending mappings | - | Exactly one row: mapping 15 (CSEN330 ILO1 "Explain and compare...", P1 BSc Computer Science PLO1, Introduced, assessment point yes, Pending) with Approve and Reject. Mapping 13 (P3, other faculty) not listed |
| C2-LO-c-02 | Positive | REV13 | BASELINE | Approve mapping 15 | - | Success banner naming the mapping; status Approved; list now shows the empty state; DB MappingStatus = Approved |
| C2-LO-c-03 | Positive | REV13 | BASELINE | Reject mapping 15 | - | Success banner; status Rejected; leaves the list; DB MappingStatus = Rejected |
| C2-LO-c-04 | Positive | REV14 | BASELINE | Same list as REV13 (F1) and approve mapping 15 | - | Mapping 15 listed; approve succeeds (Instructor+Reviewer works as reviewer) |
| C2-LO-c-05 | Positive | REV-F3 | BASELINE + S-REV3 | Open Pending mappings; approve mapping 13 | - | Only mapping 13 (BINF201 ILO1 to P3 PLO2, Mastered, yes) is listed; after approval status Approved and P3 PLO2 becomes covered (see C2-LO-e-04) |
| C2-LO-c-06 | Positive | REV16, INS6 | BASELINE | REV16 opens the list; INS6 maps MECH201 ILO1 to P2 PLO1; REV16 reopens | - | First empty state; then the one new mapping (F2 program) appears and can be approved |
| C2-LO-c-07 | Negative | REV13 | Pending list open | Tamper the mapping id | 99999; empty; `abc` | Refused with a clear message; no change |
| C2-LO-c-08 | Negative | REV13 | Pending list open | Tamper the decision value | `Pending`; `Maybe`; blank; `approved `; `Rejected,Approved` | Only Approve or Reject accepted; others refused; no change |
| C2-LO-c-09 | Negative | REV13 | Logged in | Tamper to a mapping of another faculty | mapping 13 (P3, F3) approve and reject | Refused: this mapping belongs to a program outside your faculty; status stays Pending |
| C2-LO-c-10 | Negative | REV16 | Logged in | Tamper to a P1 mapping | mapping 15 approve | Refused (F1 program); status stays Pending |
| C2-LO-c-11 | Negative | REV13 | Logged in | Tamper to a mapping that is not Pending | mapping 1 reject; mapping 9 approve | Refused: this mapping was already decided and decisions are final; statuses stay Approved and Rejected |
| C2-LO-c-12 | Boundary | REV13 | BASELINE | Decide a list with exactly one, then several pending | INS4 creates three pending mappings first (CSEN330 ILO1 to P1 PLO2, PLO3, PLO4) | List shows 4 rows (15 + 3 new); after each decision one row disappears; the last decision leaves the empty state |
| C2-LO-c-13 | Authorization | INS4, TA8, DEAN2, UM11, SA18, ANON | Logged in each | Type the URL of Pending mappings and of the decision action | URL typing | Access denied / Login; no data; statuses unchanged |
| C2-LO-c-14 | Authorization | INS16 | BASELINE | Log in as member 16 | - | Sees the "Outcomes review" group (Reviewer role); Pending mappings restricted to F2 programs (empty); mapping 15 tamper refused |
| C2-LO-c-15 | Authorization | INS14 | BASELINE | Log in as member 14 | - | Sees both "Learning outcomes" and "Outcomes review" groups; Pending mappings shows mapping 15 |
| C2-LO-c-16 | Authorization | INS4, REV13 | Compare sidebars | - | - | INS4 does not see "Outcomes review"; REV13 does not see "Learning outcomes" |
| C2-LO-c-17 | State | REV13 | Continues from C2-LO-c-02 | Approve mapping 15 again (stale second tab) | mapping 15 | Refused: already decided; status stays Approved |
| C2-LO-c-18 | State | REV13 | Continues from C2-LO-c-02 | Reject mapping 15 after approving it | mapping 15 | Refused: decisions are final; status stays Approved |
| C2-LO-c-19 | State | REV13 | Continues from C2-LO-c-03 | Approve mapping 15 after rejecting it | mapping 15 | Refused; status stays Rejected |
| C2-LO-c-20 | State | REV13, REV14 | Both open the pending list showing mapping 15 | REV13 approves; REV14 then clicks Reject | - | REV14 refused (already decided); mapping stays Approved; exactly one decision effect |
| C2-LO-c-21 | State | REV13 | Pending list open | Double-click Approve | mapping 15 | One decision; success once; later click refused or unavailable |
| C2-LO-c-22 | State | REV14, INS14 | BASELINE | INS14 maps CSEN310 ILO1 to P1 PLO1 (mapping 16); REV14 (same person) approves it | - | Allowed (no self-review rule in C2-6, A6); status Approved. If the team decides otherwise, record it |
| C2-LO-c-23 | Integration | REV13, INS4 | BASELINE | REV13 approves mapping 15; INS4 opens My mappings | - | INS4 sees mapping 15 as Approved (before: Pending) |
| C2-LO-c-24 | Integration | REV13 | Continues from C2-LO-c-02 | Open the P1 curriculum map and coverage summary | - | Row CSEN330 ILO1 to PLO1 Introduced with assessment point appears (the P1 map now has 9 rows); summary PLO1 Introduced now 2 courses / 2 points |
| C2-LO-c-25 | Integration | REV13 | Continues from C2-LO-c-03 (rejected) | Open the P1 map and My mappings of INS4 | - | The rejected mapping is absent from the map; INS4 sees it as Rejected |
| C2-LO-c-26 | Integration | REV13 | BASELINE | Compare the Home card with the list | - | The count on the card equals the number of rows in Pending mappings (1), and drops to 0 after the decision |
| C2-LO-c-27 | Data integrity | tester | After C2-LO-c-02 | Inspect Outcome_Mapping | - | Only MappingStatus of row 15 changed (Approved); all other columns and rows unchanged; Audit_Log N0 |
| C2-LO-c-28 | Data integrity | tester | After C2-LO-c-07 to 11, 17 to 19 | Inspect Outcome_Mapping | - | No status changed by any failed request |

---

### C2-LO-d - Curriculum Reviewers can view the curriculum map of a program.

Includes the coverage summary (C2-13), rows 10 to 12.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-LO-d-01 | Positive | REV13 | BASELINE | Sidebar > Outcomes review > Curriculum map | - | Program picker lists exactly BSc Computer Science (P1), MSc Artificial Intelligence (P4), BSc Data Science (P5); no program of F2 or F3 |
| C2-LO-d-02 | Positive | REV13 | BASELINE | Choose P1; view the matrix | - | Rows CSEN101, CSEN201, CSEN301, CSEN401; columns PLO1 to PLO5; cells exactly as the baseline matrix (CSEN101 PLO1 I*; CSEN201 PLO1 R, PLO2 R*; CSEN301 PLO1 R, PLO2 M*; CSEN401 PLO2 M*, PLO3 R*); PLO4 and PLO5 columns empty; CSEN310 and CSEN330 absent |
| C2-LO-d-03 | Positive | REV13 | BASELINE | Toggle to the grouped table view | - | 8 mapping rows grouped by PLO: PLO1 (CSEN101 ILO1 Introduced no point; CSEN101 ILO2 Introduced point; CSEN201 ILO1 Reinforced; CSEN301 ILO2 Reinforced), PLO2 (CSEN201 ILO2 Reinforced point; CSEN301 ILO1 Mastered point; CSEN401 ILO1 Mastered point), PLO3 (CSEN401 ILO2 Reinforced point). No row for PLO4 or PLO5 mappings |
| C2-LO-d-04 | Positive | REV13 | BASELINE | Toggle matrix to table and back | - | Both views are on the same page; program selection stays; no navigation to another page |
| C2-LO-d-05 | Positive | REV13 | BASELINE | P1 map content check (C2-7) | - | The Pending mapping 15 (CSEN330) and the Rejected mapping 9 (CSEN310) appear in neither view |
| C2-LO-d-06 | Positive | REV13 | BASELINE | Choose P4 | - | One row: CSEN310 ILO1 to PLO1 Introduced, no point; matrix has one cell |
| C2-LO-d-07 | Positive | REV13 | BASELINE | Choose P5 | - | Empty state: the program has no PLOs / no approved mappings; no error |
| C2-LO-d-08 | Positive | REV16 | BASELINE | Open Curriculum map | - | Picker lists only BSc Mechatronics Engineering (P2); map rows MECH201 ILO1 to PLO2 Introduced point, and MATH101 ILO1 to PLO1 Reinforced point |
| C2-LO-d-09 | Positive | REV-F3 | BASELINE + S-REV3 | Choose P3 | - | Only BINF201 ILO1 to PLO1 Introduced with point; PLO2 empty (mapping 13 Pending is hidden) |
| C2-LO-d-10 | Positive | REV13 | BASELINE | Coverage summary of P1 | - | Exactly the baseline summary: PLO1 Introduced 1 course / 1 point, PLO1 Reinforced 2 / 0, PLO2 Reinforced 1 / 1, PLO2 Mastered 2 / 2, PLO3 Reinforced 1 / 1; PLO4, PLO5 no rows; only Approved mappings counted |
| C2-LO-d-11 | Positive | REV13, REV16, REV-F3 | BASELINE | Coverage summary of P4, P2, P3 | - | P4: PLO1 Introduced 1 / 0. P2: PLO1 Reinforced 1 / 1 and PLO2 Introduced 1 / 1. P3: PLO1 Introduced 1 / 1 (no PLO2 row) |
| C2-LO-d-12 | Positive | REV13 | After C2-LO-c-02 | Coverage summary of P1 | - | PLO1 Introduced is now 2 courses / 2 assessment points; other lines unchanged |
| C2-LO-d-13 | Negative | REV13 | Logged in | Tamper the program id to another faculty | P2; P3 | Refused: the program is outside your faculty; no data shown |
| C2-LO-d-14 | Negative | REV13 | Logged in | Tamper the program id | 99999; `abc`; empty | Refused with a clear message or the picker prompt; no SQL text |
| C2-LO-d-15 | Negative | REV13 | Page just opened | No program chosen | - | Page asks to choose a program; no table |
| C2-LO-d-16 | Boundary | REV13 | After C2-X-08 (or any flow giving a course two levels on one PLO) | Look at the matrix cell | e.g. CSEN201 PLO1 with ILO1 Reinforced and ILO2 Mastered | Cell lists both R and M (A9) |
| C2-LO-d-17 | Boundary | REV13 | BASELINE | Smallest map (P4: one mapping) and empty map (P5) | - | Rendered without error in both views |
| C2-LO-d-18 | Authorization | INS4, TA8, DEAN2, UM11, SA18, ANON | Logged in each | Type the Curriculum map URL | URL typing | Access denied / Login; no data |
| C2-LO-d-19 | Authorization | INS16 | Logged in | Open Curriculum map and tamper to P1 | P1 | Picker shows P2 only; P1 refused |
| C2-LO-d-20 | Authorization | INS14 | Logged in | Same page as REV14 | - | Picker P1, P4, P5; view works |
| C2-LO-d-21 | Integration | REV13 | BASELINE | Reach the page through the sidebar group "Outcomes review" and from the Home card | - | No URL typing |
| C2-LO-d-22 | Integration | INS4, REV13 | Continues from C2-LO-b-01 and C2-LO-c-02 (approve a mapping) | Open the map after approval | - | The newly approved mapping appears in both views and in the summary; a Pending one does not |
| C2-LO-d-23 | Integration | INS4, REV13 | After C2-LO-a-42 | Open the table view | - | Edited ILO statement is shown |
| C2-LO-d-24 | Data integrity | tester | After viewing every program | Compare with the DB | - | Number of rows shown for P1 = number of Approved Outcome_Mapping rows of P1 (8); page changes nothing; Audit_Log N0 |

---

### C2-LO-e - Curriculum Reviewers can view the PLOs that are not covered by any approved mapping.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-LO-e-01 | Positive | REV13 | BASELINE | Sidebar > Outcomes review > Uncovered PLOs; choose P1 | - | Own sidebar link and page; picker lists P1, P4, P5; P1 shows exactly PLO4 and PLO5 with statement and category; PLO1, PLO2, PLO3 not listed |
| C2-LO-e-02 | Positive | REV13 | BASELINE | Choose P4 and P5 | - | P4: message that every PLO is covered. P5: message that the program has no PLOs. No error |
| C2-LO-e-03 | Positive | REV16 | BASELINE | Open the page | - | Picker lists P2 only; P2: all PLOs covered |
| C2-LO-e-04 | Positive | REV-F3 | BASELINE + S-REV3 | Choose P3 | - | PLO2 listed (it only has Pending mapping 13); PLO1 not listed. After approving mapping 13 (C2-LO-c-05) the page shows all covered |
| C2-LO-e-05 | State | REV13, INS4 | BASELINE | INS4 maps CSEN330 ILO1 to P1 PLO4 (Pending); REV13 opens the page | - | PLO4 still listed (Pending does not cover) |
| C2-LO-e-06 | State | REV13 | Continues from C2-LO-e-05 | REV13 rejects the PLO4 mapping | - | PLO4 still listed once (Rejected does not cover); PLO5 still listed |
| C2-LO-e-07 | State | REV13 | BASELINE, new Pending mapping on PLO4 | REV13 approves it | - | PLO4 disappears; only PLO5 remains |
| C2-LO-e-08 | State | REV13 | BASELINE | Check PLO3 of P1 (mapping 9 Rejected, mapping 8 Approved) and PLO1 (mapping 15 Pending, others Approved) | - | Neither listed (an approved mapping exists) |
| C2-LO-e-09 | Negative | REV13 | Logged in | Tamper the program id to another faculty | P2; P3 | Refused: outside your faculty; no data |
| C2-LO-e-10 | Negative | REV13 | Logged in | Tamper to nonexistent or malformed program | 99999; `abc`; empty | Refused with a clear message; no SQL text |
| C2-LO-e-11 | Negative | REV13 | Page just opened | No program chosen | - | Page asks to choose a program |
| C2-LO-e-12 | Boundary | REV13 | BASELINE | Program with zero uncovered PLOs (P4), exactly two (P1), program with no PLOs (P5) | - | Each rendered correctly as above |
| C2-LO-e-13 | Authorization | INS4, TA8, DEAN2, UM11, SA18, ANON | Logged in each | Type the Uncovered PLOs URL | URL typing | Access denied / Login |
| C2-LO-e-14 | Authorization | INS16, INS14 | Logged in each | Open the page | - | INS16: P2 only (tamper to P1 refused). INS14: P1, P4, P5 |
| C2-LO-e-15 | Integration | REV13 | BASELINE | Compare with the P1 curriculum map | - | PLO4 and PLO5 are exactly the empty columns of the P1 matrix |
| C2-LO-e-16 | Integration | REV13 | BASELINE | Reach the page from the sidebar link (not from the map page) | - | Own sidebar entry works; every step via links |
| C2-LO-e-17 | Data integrity | tester | After viewing | Compare with the DB | - | Read-only: Outcome_Mapping unchanged; list equals PLOs without an Approved Outcome_Mapping row; Audit_Log N0 |

---

### C2-AS-a - Instructors can record the result of assessing an ILO in one of their offerings.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-AS-a-01 | Positive | INS4 | BASELINE | Sidebar > Learning outcomes > My offerings; row CSEN330 Winter 2026/2027 S1 > Record assessment; pick ILO1, then the mapping | Mapping 15 (P1 PLO1, Pending); instrument `Final Exam Q2`, target 70, attained 75, sample 30 | The offering list shows INS4's four offerings (CSEN101 W2025/26, CSEN101 S2025/26, CSEN301 and CSEN330 W2026/27). ILO dropdown lists ILO1; mapping dropdown then lists mapping 15. Success banner says recorded and TARGET MET; AssessmentID 15; TargetMet = 1 |
| C2-AS-a-02 | Positive | INS4 | BASELINE | Same form, result below target | Instrument `Quiz 1`, target 70, attained 60 | Success banner says recorded and TARGET NOT MET (with the hint that a corrective action can be added); TargetMet = 0; row appears in Unmet assessments |
| C2-AS-a-03 | Positive | INS4 | BASELINE | Result exactly on target | target 70, attained 70 | Success: target met (attained >= target); TargetMet = 1 |
| C2-AS-a-04 | Positive | INS4 | BASELINE | Record for an offering in an ENDED semester (C2-9) | CSEN101 Winter 2025/2026 S1, ILO1, mapping 1 (Approved), `Quiz 2`, 70 / 82 | Success; row attached to semester 3 offering |
| C2-AS-a-05 | Positive | INS4 | BASELINE | Record for the current offering through an APPROVED mapping | CSEN301 W2026/27 S1, ILO2, mapping 6, `Lab 1`, 60 / 66 | Success; met |
| C2-AS-a-06 | Positive | INS5, INS6, INS7, INS14 | BASELINE | Each records one assessment | INS5 CSEN401 S1 ILO2 mapping 8; INS6 MECH201 W2026/27 ILO1 mapping 10; INS7 BINF201 W2026/27 ILO1 (mappings 12 and 13 both offered, pick 13 Pending); INS14 CSEN310 W2026/27 ILO1 (only mapping 14 offered) | All succeed; each instructor sees only their own offerings |
| C2-AS-a-07 | Positive | INS14 | BASELINE | Dropdown content for CSEN310 ILO1 | - | Mapping 9 (Rejected) is not offered; mapping 14 (Approved, P4 PLO1) is |
| C2-AS-a-08 | Positive | INS14 | BASELINE | Offering in an ended semester taught by INS14 | CSEN301 Spring 2025/2026 S1, ILO1, mapping 5, `Retake`, 75 / 80 | Success (any semester); INS14 cannot add ILOs to CSEN301 (C2-LO-a-26) yet can assess it |
| C2-AS-a-09 | Positive | INS4 | BASELINE | Optional fields left empty | sample size, description, notes blank | Success; SampleSize, AssessmentDescription, AnalysisNotes NULL; pages show them empty or "-" |
| C2-AS-a-10 | Positive | INS4 | BASELINE | Optional fields filled | description `Lab questions`, notes `Weak on routing`, sample 0 | Success; saved as typed; sample 0 accepted |
| C2-AS-a-11 | Positive | INS4 | BASELINE | Target 70.5 and attained 70.25 (decimals) | 70.5 / 70.25 | Success; stored as 70.50 and 70.25; not met |
| C2-AS-a-12 | Positive | INS16 | BASELINE | Open My offerings | - | Empty state: you teach no offerings; no record form |
| C2-AS-a-13 | Positive | INS4 | After C2-LO-a-02 | Pick the new ILO2 of CSEN330 in the ILO dropdown | - | The mapping dropdown shows no mapping and a hint to map the ILO first (link to Map form); Save disabled or refused |
| C2-AS-a-14 | Negative | INS4 | Form open | Instrument empty / whitespace | blank; `   ` | Error: instrument required; no row; other values kept |
| C2-AS-a-15 | Negative | INS4 | Form open | Target empty / attained empty | blank | Error naming the missing number; no row |
| C2-AS-a-16 | Negative | INS4 | Form open | ILO not chosen / mapping not chosen | blank | Error: choose the ILO and mapping first; no row |
| C2-AS-a-17 | Negative | INS4 | Form open | Target above 100 / below 0 | 100.01; 101; -1; -0.01 | Error: value must be between 0 and 100; no row |
| C2-AS-a-18 | Negative | INS4 | Form open | Attained above 100 / below 0 | 100.01; -0.01 | Same error; no row |
| C2-AS-a-19 | Negative | INS4 | Form open | More than two decimals | target 70.123; attained 60.005 | Error: at most 2 decimals; no row |
| C2-AS-a-20 | Negative | INS4 | Form open | Non-numeric | `abc`; `7O`; `1e2`; `70%` | Error: enter a number; no row |
| C2-AS-a-21 | Negative | INS4 | Form open | Decimal comma | `70,5` | Error: use a decimal point (or accepted as 70.5; A13); never a SQL error; no partial data |
| C2-AS-a-22 | Negative | INS4 | Form open | Sample size negative / fractional / non-numeric / too large | -1; 1.5; `abc`; 2147483648 | Error: whole number 0 or more; no row |
| C2-AS-a-23 | Negative | INS4 | Form open | Too long texts | instrument TXT_151; description TXT_1001; notes TXT_1001 | Error naming the field and its limit (150 / 1000 / 1000); no row |
| C2-AS-a-24 | Negative | INS14 | Logged in | Tamper to the Rejected mapping | CSEN310 ILO1 with mapping 9 | Refused: rejected mappings cannot be used; choose an approved or pending mapping; no row |
| C2-AS-a-25 | Negative | INS4 | Logged in | Tamper to a mapping of another ILO of the same course | CSEN301 ILO1 with mapping 6 (ILO2) | Refused: the mapping does not belong to this ILO; no row |
| C2-AS-a-26 | Negative | INS4 | Logged in | Tamper to a mapping of another course, and to a nonexistent mapping and ILO | CSEN330 ILO1 with mapping 5; mapping 99999; ILO9 | Refused each time with a clear message; no row |
| C2-AS-a-27 | Boundary | INS4 | Form open | Zero values | target 0, attained 0 | Accepted; met (0 >= 0) |
| C2-AS-a-28 | Boundary | INS4 | Form open | Top values | target 100, attained 100; and 100 / 99.99 | First met; second recorded as NOT met |
| C2-AS-a-29 | Boundary | INS4 | Form open | One hundredth under / over target | 70.00 vs 69.99; 70.00 vs 70.01 | Not met; met |
| C2-AS-a-30 | Boundary | INS4 | Form open | Two decimals | 70.05 / 70.15; 70 / 70.5 | Accepted and stored with 2 decimals |
| C2-AS-a-31 | Boundary | INS4 | Form open | Sample size limits | 0; 2147483647 | Both accepted |
| C2-AS-a-32 | Boundary | INS4 | Form open | Instrument 150 characters; description 1000; notes 1000 | TXT_150, TXT_1000, TXT_1000 | Accepted in full |
| C2-AS-a-33 | Boundary | INS4 | Form open | Extremes of attained | target 100, attained 0 | Accepted; not met |
| C2-AS-a-34 | Authorization | INS4 | Logged in | Tamper the offering to INS5's | CSEN401 / 5 / S1 | Refused: you do not teach this offering; no row |
| C2-AS-a-35 | Authorization | INS4 | Logged in | Tamper to INS14's offering | CSEN301 / 4 / S1 | Refused; no row |
| C2-AS-a-36 | Authorization | INS14 | Logged in | Tamper to INS4's offering of the same course | CSEN301 / 5 / S1 | Refused; no row |
| C2-AS-a-37 | Authorization | INS4 | Logged in | Tamper to nonexistent offering key | CSEN330 / 6 / S1; CSEN330 / 5 / S9; ZZZ999 | Refused clearly; no row |
| C2-AS-a-38 | Authorization | INS16 | Logged in | Tamper to any offering | CSEN330 / 5 / S1 | Refused; no row |
| C2-AS-a-39 | Authorization | TA8, DEAN2, UM11, SA18, REV13, ANON | Logged in each | Type My offerings and Record assessment URLs | URL typing | Access denied / Login (TA8 is assigned to CSEN330/5/S1 and CSEN301/5/S1 yet still has no access) |
| C2-AS-a-40 | Authorization | INS4, REV13 | Compare sidebars | - | - | INS4 sees the recording links; REV13 does not |
| C2-AS-a-41 | State | INS4 | Continues from C2-AS-a-01 | Double-click Save | - | Exactly one new row |
| C2-AS-a-42 | State | INS4 | Continues from C2-AS-a-01 | Use Back and submit the identical form again deliberately | same values | A second row is created with the next id (no uniqueness rule in the schema, A12) and is shown as a separate assessment |
| C2-AS-a-43 | State | REV13, INS4 | BASELINE | REV13 rejects Pending mapping 15 (which already has assessment 14); INS4 opens the Record form for CSEN330 ILO1 | - | Mapping 15 no longer offered; no mapping available; existing assessment 14 stays in the lists and in attainment |
| C2-AS-a-44 | State | INS4 | BASELINE | ILO with two mappings (INS7: mappings 12 and 13) | BINF201 ILO1 | Both usable, each recording linked to the chosen mapping |
| C2-AS-a-45 | State | INS4, SA18 | BASELINE | Assess an ended-semester offering although the course is not "theirs" for ILO work (CSEN101) | CSEN101 / 3 / S1 | Allowed (C2-9) while Add ILO for CSEN101 stays refused (C2-1) |
| C2-AS-a-46 | Integration | INS4 | BASELINE | Reach the form by links: My offerings > row > Record assessment | - | No URL typing |
| C2-AS-a-47 | Integration | INS4 | Continues from C2-AS-a-02 | Open Unmet assessments | - | New unmet assessment 15 listed; the met ones from C2-AS-a-01, 03 are not |
| C2-AS-a-48 | Integration | INS4 | Continues from C2-AS-a-01 | Open the assessment list of the CSEN330 offering | - | Assessment 14 and the new assessment 15 listed (extra, see rows 60 to 69) |
| C2-AS-a-49 | Integration | REV13 | After C2-AS-a-01 | PLO attainment P1, Winter 2026/2027 | - | PLO1 = 50% (assessment 14 unmet and 15 met via mapping 15 Pending) |
| C2-AS-a-50 | Integration | INS4 | After C2-AS-a-01 | Home card values | - | Unmet count on the card unchanged (2) for a met result and 3 after C2-AS-a-02 |
| C2-AS-a-51 | Data integrity | tester | After C2-AS-a-01 | Inspect Outcome_Assessment | - | One new row: Instrument, 70.00, 75.00, 30, TargetMet 1, CorrectiveAction NULL, CourseCode CSEN330, ILOCode ILO1, SemesterID 5, SectionID S1, MappingID 15; Audit_Log N0 |
| C2-AS-a-52 | Data integrity | tester | After the negative and authorization rows | Inspect Outcome_Assessment | - | Row count unchanged by every refused request |

#### C2-AS-a (extra, C2-13) - Assessment list per offering

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-AS-a-60 | Positive | INS4 | BASELINE | My offerings > CSEN101 Winter 2025/2026 S1 > Assessments | - | Two rows: AssessmentID 1 ILO1 Final Exam Q3 target 70 attained 78.5 Met; AssessmentID 2 ILO2 Final Exam Q5 70 / 62 Not met |
| C2-AS-a-61 | Positive | INS4 | BASELINE | CSEN101 Spring 2025/2026 S1 | - | One row: 3, ILO2, 70 / 71, Met |
| C2-AS-a-62 | Positive | INS4 | BASELINE | CSEN301 Winter 2026/2027 S1 | - | One row: 8, ILO1, Project Phase 1, 75 / 79, Met (assessment 7 is INS14's offering and is not here) |
| C2-AS-a-63 | Positive | INS4 | BASELINE | CSEN330 Winter 2026/2027 S1 | - | One row: 14, ILO1, Midterm Q1, 70 / 60, Not met |
| C2-AS-a-64 | Positive | INS5 | BASELINE | CSEN201 Winter 2025/2026 S1 | - | Rows 4 (ILO2, 65 / 58, Not met) and 6 (ILO1, 70 / 74, Met) |
| C2-AS-a-65 | Positive | INS5, INS6, INS14 | BASELINE | CSEN401 W2026/27, MECH201 W2026/27, CSEN310 W2026/27 | - | Each shows the empty state "no assessments recorded yet" with a link to record one |
| C2-AS-a-66 | Authorization | INS4 | Logged in | Tamper the list request to INS5's offering | CSEN401 / 5 / S1; CSEN201 / 3 / S1 | Refused; no data of the other instructor shown |
| C2-AS-a-67 | Authorization | TA8, DEAN2, UM11, SA18, REV13, ANON | Logged in each | Type the list URL | URL typing | Access denied / Login |
| C2-AS-a-68 | Integration | INS4 | After C2-AS-a-03 | Reopen the CSEN330 list | - | New row shows its AssessmentID, ILO code, instrument, target, attained and met |
| C2-AS-a-69 | Data integrity | tester | After viewing the lists | Compare with the DB | - | Row counts equal the Outcome_Assessment rows of each offering; page read-only |

---

### C2-AS-b - Instructors can view the assessments that did not meet their target and add a corrective action to them.

Includes the corrective-action trend (C2-13), rows 12 to 17.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-AS-b-01 | Positive | INS4 | BASELINE | Sidebar > Learning outcomes > Unmet assessments | - | Two rows: assessment 2 (CSEN101 ILO2, Winter 2025/2026, Final Exam Q5, target 70, attained 62, corrective action "Add two guided debugging labs") and 14 (CSEN330 ILO1, Winter 2026/2027, Midterm Q1, 70 / 60, "Add a weekly packet-tracing lab"). Semester name and academic year shown. Assessment 7 (INS14) and all met assessments absent |
| C2-AS-b-02 | Positive | INS5 | BASELINE | Open the page | - | One row: assessment 4 (CSEN201 ILO2, Winter 2025/2026, Midterm Q2, 65 / 58, "Weekly complexity quizzes") |
| C2-AS-b-03 | Positive | INS6 | BASELINE | Open the page | - | One row: assessment 12 (MATH101 ILO1, Winter 2025/2026, Final Exam Q1, 65 / 64, no corrective action) |
| C2-AS-b-04 | Positive | INS7 | BASELINE | Open the page | - | One row: assessment 10 (BINF201 ILO1, Spring 2025/2026, Case Study Report, 70 / 55, "Run a case study workshop") |
| C2-AS-b-05 | Positive | INS14 | BASELINE | Open the page | - | One row: assessment 7 (CSEN301 ILO1, Spring 2025/2026, Project Phase 1, 75 / 68, no corrective action) |
| C2-AS-b-06 | Positive | INS16 | BASELINE | Open the page | - | Empty state: no unmet assessments (INS16 teaches nothing) |
| C2-AS-b-07 | Positive | INS14 | BASELINE | Add a corrective action to assessment 7 | `Weekly schema design clinics` | Form is empty; success banner; row shows the text; DB CorrectiveAction updated; TargetMet still 0 |
| C2-AS-b-08 | Positive | INS6 | BASELINE | Add to assessment 12 | `Extra practice sessions` | Success; saved |
| C2-AS-b-09 | Positive | INS4 | BASELINE | Edit the existing action of assessment 2 | form prefilled with "Add two guided debugging labs"; new text `Add two guided debugging labs and a quiz` | Success; text replaced |
| C2-AS-b-10 | Positive | INS4 | BASELINE | Open the edit form of assessment 14 | - | Prefilled with "Add a weekly packet-tracing lab" |
| C2-AS-b-11 | Positive | INS4 | After C2-AS-b-09 | Edit again | `Final text` | Success again (edit allowed any number of times, C2-11); one row only |
| C2-AS-b-12 | Positive | INS4 | BASELINE | From assessment 2 follow the trend link (CSEN101 ILO2) | - | Two rows ordered by semester start: Winter 2025/2026 (target 70, attained 62, Not met, "Add two guided debugging labs") then Spring 2025/2026 (70, 71, Met, no action) |
| C2-AS-b-13 | Positive | INS4 | BASELINE | Trend of assessment 14 (CSEN330 ILO1) | - | One row: Winter 2026/2027, 70 / 60, Not met, "Add a weekly packet-tracing lab" |
| C2-AS-b-14 | Positive | INS5 | BASELINE | Trend of assessment 4 (CSEN201 ILO2) | - | Winter 2025/2026 65 / 58 Not met "Weekly complexity quizzes"; Spring 2025/2026 65 / 69 Met |
| C2-AS-b-15 | Positive | INS7 | BASELINE | Trend of assessment 10 (BINF201 ILO1) | - | Spring 2025/2026 70 / 55 Not met "Run a case study workshop"; Winter 2026/2027 70 / 73 Met |
| C2-AS-b-16 | Positive | INS14 | BASELINE | Trend of assessment 7 (CSEN301 ILO1) | - | Spring 2025/2026 75 / 68 Not met; Winter 2026/2027 75 / 79 Met (includes the other instructor's assessment 8, A11) |
| C2-AS-b-17 | Positive | INS6 | BASELINE | Trend of assessment 12 (MATH101 ILO1) | - | One row: Winter 2025/2026 65 / 64 Not met, no action |
| C2-AS-b-18 | Negative | INS4 | Edit form open (assessment 2) | Clear the text and save | blank | Error: corrective action cannot be empty; DB keeps the old text |
| C2-AS-b-19 | Negative | INS14 | Form open (assessment 7) | Whitespace only | `    ` | Same error; no change |
| C2-AS-b-20 | Negative | INS4 | Form open | Text too long | TXT_1001 | Error: at most 1000 characters; typed text kept; DB unchanged |
| C2-AS-b-21 | Negative | INS4 | Logged in | Tamper to a MET assessment of own offering | assessment 1; 3; 8 | Refused: the target was met, a corrective action only applies to unmet assessments; no change |
| C2-AS-b-22 | Negative | INS4 | Logged in | Tamper to nonexistent assessment | 99999; `abc`; empty | Refused clearly; no SQL text |
| C2-AS-b-23 | Boundary | INS14 | Form open | Text of exactly 1000 characters and of 1 character | TXT_1000; `A` | Both accepted |
| C2-AS-b-24 | Boundary | INS4 | After C2-AS-a-29 (69.99 vs 70.00 recorded; 70.00 vs 70.00) | Open the unmet list | - | 69.99 vs 70.00 listed; the equal case is not |
| C2-AS-b-25 | Boundary | INS4 | Form open | Quotes and punctuation | `Add "labs" & quizzes (50%) - weekly` | Saved unchanged and shown as text |
| C2-AS-b-26 | Authorization | INS4 | Logged in | Tamper to another instructor's unmet assessments | 4 (INS5); 7 (INS14); 10 (INS7); 12 (INS6) | All refused: not your assessment; no change |
| C2-AS-b-27 | Authorization | INS14 | Logged in | Tamper to INS4's unmet assessment and to INS4's offering | 14; 2 | Refused; no change |
| C2-AS-b-28 | Authorization | INS16 | Logged in | Tamper to any unmet assessment | 2; 7 | Refused |
| C2-AS-b-29 | Authorization | TA8, DEAN2, UM11, SA18, REV13, ANON | Logged in each | Type the Unmet assessments, edit and trend URLs | URL typing | Access denied / Login; no data |
| C2-AS-b-30 | Authorization | INS4 | Logged in | Tamper the trend request to a course/ILO with no assessment of the instructor | CSEN401 ILO1 | Refused or an empty trend; no data of other instructors' unrelated courses disclosed beyond the rule in A11 |
| C2-AS-b-31 | State | INS4 | BASELINE | Unmet assessments from ended semesters | - | Assessment 2 (Winter 2025/2026, ended) is listed (any semester, C2-11) |
| C2-AS-b-32 | State | INS4 | After C2-AS-b-07 style add | Add, then try to save an empty value afterwards | blank | The saved text cannot be removed (blank refused) |
| C2-AS-b-33 | State | INS4 | Form open | Double-click Save | - | One update; one success banner |
| C2-AS-b-34 | State | INS4 | BASELINE | The attained value cannot change through this page | - | After adding or editing an action, TargetMet stays 0 and the row stays in the list |
| C2-AS-b-35 | Integration | INS4 | BASELINE | Reach the list through the sidebar and the Home card | - | Card count equals the number of rows (2) |
| C2-AS-b-36 | Integration | INS4 | After C2-AS-a-02 | List and card | - | New unmet assessment listed; card count 3 |
| C2-AS-b-37 | Integration | INS4 | After C2-AS-b-09 | Open the trend of CSEN101 ILO2 | - | The Winter 2025/2026 row shows the new text |
| C2-AS-b-38 | Integration | REV13 | After the recording in C2-AS-a-02 | Attainment P1 Winter 2026/2027 | - | The new unmet assessment lowers the PLO1 rate (see C2-AS-c-13) |
| C2-AS-b-39 | Data integrity | tester | After C2-AS-b-07 | Inspect Outcome_Assessment | - | Only CorrectiveAction of assessment 7 changed; AttainedValue, TargetThreshold, TargetMet unchanged; Audit_Log N0 |
| C2-AS-b-40 | Data integrity | tester | After the negative rows | Inspect Outcome_Assessment | - | No CorrectiveAction changed by any refused request |

---

### C2-AS-c - Curriculum Reviewers can view the attainment rate of a PLO in a semester.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-AS-c-01 | Positive | REV13 | BASELINE | Sidebar > Outcomes review > PLO attainment | - | Program picker: P1, P4, P5. Semester picker lists all six (Winter 2024/2025, Spring 2024/2025, Winter 2025/2026, Spring 2025/2026, Winter 2026/2027, Spring 2026/2027) and starts on Winter 2026/2027 (C2-18) |
| C2-AS-c-02 | Positive | REV13 | BASELINE | P1 + Winter 2026/2027 | - | Table of all five PLOs: PLO1 0%, PLO2 100%, PLO3 / PLO4 / PLO5 "No assessments" |
| C2-AS-c-03 | Positive | REV13 | BASELINE | P1 + Winter 2025/2026 | - | PLO1 66.67% (2 of 3), PLO2 0%, rest "No assessments" |
| C2-AS-c-04 | Positive | REV13 | BASELINE | P1 + Spring 2025/2026 | - | PLO1 100%, PLO2 50%, rest "No assessments" |
| C2-AS-c-05 | Positive | REV13 | BASELINE | P1 + Winter 2024/2025, Spring 2024/2025, Spring 2026/2027 (future) | - | All five PLOs "No assessments" each time; no error |
| C2-AS-c-06 | Positive | REV13 | BASELINE | P4 + Spring 2025/2026; P4 + Winter 2026/2027 | - | PLO1 100%; then "No assessments" |
| C2-AS-c-07 | Positive | REV13 | BASELINE | P5 + any semester | - | Empty state: no PLOs; no error |
| C2-AS-c-08 | Positive | REV16 | BASELINE | P2 (only option) + Winter 2025/2026; + Spring 2025/2026 | - | PLO1 0%, PLO2 "No assessments"; then PLO1 "No assessments", PLO2 100% |
| C2-AS-c-09 | Positive | REV-F3 | BASELINE + S-REV3 | P3 + Spring 2025/2026; + Winter 2026/2027 | - | PLO1 0%, PLO2 No assessments; then PLO1 100%, PLO2 No assessments |
| C2-AS-c-10 | Positive | REV13 | BASELINE | Mapping status does not matter (C2-12) | P1 + Winter 2026/2027 | PLO1 = 0% (assessment 14 linked through Pending mapping 15 is counted, not "No assessments") |
| C2-AS-c-11 | Positive | REV13 | After REV13 rejects mapping 15 | Same view | - | PLO1 still 0% (Rejected mapping's assessment still counted) |
| C2-AS-c-12 | Positive | REV14 | BASELINE | Same as C2-AS-c-02 | - | Same values (dual-role member) |
| C2-AS-c-13 | State | INS4, REV13 | After C2-AS-a-01 (met) | P1 Winter 2026/2027 | - | PLO1 = 50% (1 of 2); after also C2-AS-a-02 (unmet) = 33.33% (1 of 3) |
| C2-AS-c-14 | State | INS4, REV13 | BASELINE | INS4 records an UNMET assessment in an ENDED offering: CSEN101 / 3 / S1 ILO1 mapping 1, 70 / 60; REV13 views P1 Winter 2025/2026 | - | PLO1 = 50% (2 of 4: assessments 1 and 6 met; 2 and the new one unmet) |
| C2-AS-c-15 | State | INS4, REV13 | BASELINE | Add or edit a corrective action; view again | - | Rates unchanged (a corrective action does not change target met) |
| C2-AS-c-16 | Negative | REV13 | Logged in | Tamper the program to another faculty | P2; P3 | Refused: outside your faculty; no data |
| C2-AS-c-17 | Negative | REV13 | Logged in | Tamper program / semester | program 99999; semester 99; semester `abc` | Refused clearly; no SQL text |
| C2-AS-c-18 | Negative | REV13 | Page just opened | No program chosen | - | Page asks to choose a program; the semester stays on the current one |
| C2-AS-c-19 | Boundary | REV13 | BASELINE | Smallest and extreme rates | P1 Winter 2025/2026 PLO2 (0%), P1 Spring 2025/2026 PLO1 (100%), P1 Spring 2025/2026 PLO2 (exactly 50%) | Displayed as 0%, 100%, 50% |
| C2-AS-c-20 | Boundary | REV13 | BASELINE | Rounding | P1 Winter 2025/2026 PLO1 | 66.67% (two decimals, A8) |
| C2-AS-c-21 | Boundary | REV13 | BASELINE | Program with PLOs but no assessments at all | P1 PLO3, PLO4, PLO5 every semester | "No assessments", never 0% |
| C2-AS-c-22 | Authorization | INS4, TA8, DEAN2, UM11, SA18, ANON | Logged in each | Type the PLO attainment URL | URL typing | Access denied / Login |
| C2-AS-c-23 | Authorization | INS16 | Logged in | Open the page; tamper to P1 | P1 | Picker lists P2 only; P1 refused |
| C2-AS-c-24 | Authorization | INS14 | Logged in | Open the page | - | Picker P1, P4, P5; values as REV13 |
| C2-AS-c-25 | Integration | REV13 | BASELINE | Reach the page through the sidebar group and Home card | - | No URL typing; changing the program keeps the chosen semester and vice versa |
| C2-AS-c-26 | Integration | REV13 | BASELINE | Compare with the unmet lists | - | P1 Winter 2026/2027 PLO1 0% agrees with the only unmet assessment (14) of that semester for P1 |
| C2-AS-c-27 | Data integrity | tester | After viewing | Recompute from the DB | - | Every rate equals met assessments / all assessments of the PLO's mappings in that semester; page read-only; Audit_Log N0 |

---

### C2-X - Cross-cutting cases (all Component 2 pages)

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C2-X-01 | Authorization | INS4, REV13, INS14, INS16, DEAN1, UM11, TA8, SA18 | Logged in each | Compare the sidebar | - | INS4: "Learning outcomes" only (My courses, My mappings, My offerings, Unmet assessments). REV13: "Outcomes review" only (Pending mappings, Curriculum map, Uncovered PLOs, PLO attainment). INS14 and INS16: both groups. DEAN1, UM11, TA8, SA18: neither group. No role shows another role's links |
| C2-X-02 | Authorization | all roles | Logged in each | Type the URL of every Component 2 page for every wrong role | URL matrix | Access denied each time; ANON redirected to Login and returned after login; no data shown; no state change |
| C2-X-03 | State | INS5 | Forced Change password pending | Open any Component 2 URL | - | Redirected to Change password; no page shown; sidebar group hidden |
| C2-X-04 | State | INS4 | SA18 suspends member 4; in a second run changes the password | Member 4 clicks a link in an open session | - | Signed out with the matching message; no Component 2 data shown |
| C2-X-05 | Negative | any role | Force a database error while saving an ILO, a mapping and an assessment | Submit | - | Generic friendly message with a next step; no SQL Server text; no partial rows |
| C2-X-06 | Negative | INS4, REV13 | Text fields | Enter 100,000 characters in statement, instrument, description, notes, corrective action | long text | Rejected with a length or request-size message; no crash; nothing stored |
| C2-X-07 | Integration | INS4, INS14, INS16, REV13, TA8 | Logged in each | Compare the Home cards | - | INS4: Learning outcomes card (courses 2, unmet 2). INS14: both cards. INS16: both cards (reviewer count 0). REV13: Outcomes review card (pending 1). TA8: none. Each count equals the size of its target page; each card opens its page |
| C2-X-08 | Integration | INS4, REV13 | BASELINE | End to end: INS4 adds CSEN330 ILO2 (Apply); maps it to P1 PLO4 (Reinforced, point yes; Mapping 16); REV13 approves it; INS4 records `Lab A` 70 / 80 (assessment 15, met) and `Lab B` 70 / 50 (assessment 16, unmet) through mapping 16 in CSEN330 W2026/27; INS4 adds the corrective action `Weekly drills` to 16; opens the trend | all via links | After approval the P1 map has CSEN330 PLO4 R*; Uncovered PLOs shows PLO5 only; attainment P1 Winter 2026/2027: PLO4 = 50%, PLO1 = 0%; INS4 unmet list has 3 rows (2, 14, 16); the trend of CSEN330 ILO2 shows two rows in order of semester start with the same semester; every step succeeded; Audit_Log N0 |
| C2-X-09 | Integration | INS14, REV13, REV14 | BASELINE | Rejected path: INS14 maps CSEN310 ILO1 to P1 PLO1 (mapping 16); REV13 rejects it; INS14 maps the same pair (refused: rejected, choose different PLO); INS14 maps P1 PLO4 (mapping 17, Pending); REV14 approves it; INS14 opens the Record form for CSEN310 W2026/27 ILO1 | - | Mapping 16 stays Rejected and is not offered for recording; mapping 17 (Approved) and 14 offered; Uncovered PLOs P1 = PLO5 only |
| C2-X-10 | Authorization | INS14, INS16 | BASELINE | Dual roles: member 14 adds an ILO to CSEN401 (refused) and approves INS4's mapping 15; member 16 (Instructor + Management + Reviewer) opens every Component 2 page | - | Ownership is checked per action regardless of the reviewer role; REV14 approves mapping 15; member 16 sees both groups, no courses, reviewer pages restricted to F2; the Management role adds no Component 2 access (UM11 is denied) |
| C2-X-11 | Data integrity | tester | After C2-X-08 and C2-X-09 | Inspect ILO, Outcome_Mapping, Outcome_Assessment, Audit_Log | - | Run each flow from BASELINE. After C2-X-08: ILO +1, Outcome_Mapping +1 (16), Outcome_Assessment +2 (15, 16). After C2-X-09: Outcome_Mapping +2 (16 Rejected, 17 Approved); every assessment's MappingID refers to a mapping with the same course and ILO; no mapping outside Pending, Approved, Rejected; Audit_Log N0 |
| C2-X-12 | State | INS4, REV13 | Two browser sessions | Same record concurrently: both sessions submit the same new ILO code; both reviewers decide the same mapping | - | One ILO row (second refused as duplicate); one decision (second refused) |
| C2-X-13 | Integration | INS6, SA18 | BASELINE | SA18 adds an offering in Spring 2026/2027 for MATH101 taught by INS6; INS6 reopens My courses | - | MATH101 listed (future semester counts); add ILO and map ILO allowed; before the offering both were refused |
| C2-X-14 | Negative | any role | Logged in | Look at every Component 2 error banner | - | Each states a reason and a correction step; none shows SQL or stack text |
| C2-X-15 | Integration | INS4 | BASELINE | Navigate only by links from Home through My courses, Map ILO, My mappings, My offerings, Unmet assessments, trend, back to Home | - | Every page reachable by links; no dead ends; no URL typing needed |

---

## Assumptions / questions

A1. `executions.sql` as read suspends only member 15 (re-activated in the same step); CLAUDE.md says it suspends member 1 but the file does not. Cases assume all accounts Active; confirm.
A2. ILO code is free text (<= 20 characters, trimmed) and duplicates are compared case-insensitively (database collation); is a required pattern ILOn expected?
A3. Editing an ILO with no change: assumed a message appears and nothing changes (either "nothing changed" or "saved").
A4. "Next free ILOn": lowest unused number or highest plus one? Rows assert the prefill only when there is no gap (C2-LO-a-06 creates a gap).
A5. My mappings is assumed to list only mappings of the instructor's current/future courses (C2-1).
A6. A reviewer who is also the instructor (member 14) may approve their own mapping; no self-review rule is stated for C2-6.
A7. Coverage summary: "courses" = distinct courses, "assessment points" = number of approved mappings flagged as an assessment point. Confirm.
A8. Attainment is shown with two decimals and a percent sign (66.67%).
A9. A matrix cell with several ILOs of one course shows every distinct level and a point marker if any is an assessment point; the grouped table omits PLOs with no mapping.
A10. Whether the PLO dropdown hides pairs that already exist (assumed not; refusal by message).
A11. The corrective-action trend of an ILO may include other instructors' assessments of the same ILO (INS14 sees INS4's assessment 8); confirm or restrict.
A12. Recording the same values twice is allowed (no uniqueness in Outcome_Assessment) but a double-click must create one row.
A13. Decimal comma ("70,5") is either refused with a clear message or read as 70.5; never a SQL error.
A14. No notifications are created by Component 2 actions; none asserted.
A15. Setup S-REV3 (a Reviewer in Faculty 3, member 19) is needed for every P3 / mapping 13 case.
A16. Unmet list ordering is unspecified; rows assert content only.
A17. Instructors may record assessments in ended-semester offerings (C2-9) although those courses are not "theirs" for ILO work (C2-1); both rules are tested together (C2-AS-a-45).
A18. Menu labels and exact messages are working names, asserted by meaning only.

## Coverage checklist

Total cases: 306 (C2-LO-a 52, C2-LO-b 41, C2-LO-c 28, C2-LO-d 24, C2-LO-e 17, C2-AS-a 62, C2-AS-b 40, C2-AS-c 27, C2-X 15).

| Spec | Positive | Negative | Boundary | Authorization | State | Integration | Data integrity |
|---|---|---|---|---|---|---|---|
| C2-LO-a (incl. edit ILO) | 01-08, 41-44 | 09-19, 45, 46 | 20-23, 47 | 24-30, 49-51 | 31-34, 48 | 35-37, 52 | 38-40 |
| C2-LO-b | 01-08 | 09-23 | 24-26 | 27-31 | 32-36 | 37-39 | 40, 41 |
| C2-LO-c | 01-06 | 07-11 | 12 | 13-16 | 17-22 | 23-26 | 27, 28 |
| C2-LO-d (incl. coverage summary) | 01-12 | 13-15 | 16, 17 | 18-20 | covered by 05 and 12 | 21-23 | 24 |
| C2-LO-e | 01-04 | 09-11 | 12 | 13, 14 | 05-08 | 15, 16 | 17 |
| C2-AS-a (incl. list per offering) | 01-13, 60-65 | 14-26 | 27-33 | 34-40, 66, 67 | 41-45 | 46-50, 68 | 51, 52, 69 |
| C2-AS-b (incl. trend) | 01-17 | 18-22 | 23-25 | 26-30 | 31-34 | 35-38 | 39, 40 |
| C2-AS-c | 01-12 | 16-18 | 19-21 | 22-24 | 13-15 | 25, 26 | 27 |
| C2-X | - | 05, 06, 14 | - | 01, 02, 10 | 03, 04, 12 | 07-09, 13, 15 | 11 |

Every spec has at least one case of every applicable type. C2-LO-d is read-only, so its State type is covered by the Pending/Rejected hiding and approval-dependent rows (05, 12).
