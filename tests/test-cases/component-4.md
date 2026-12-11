# GCAIMP Milestone 3 - Component 4 (Innovation Initiatives & Training) Test Cases

Black-box, derived from the Milestone 3 specs for Component 4, the confirmed decisions C4-2 to C4-12 (`plan.md`, section "Component 4 plan"), `tables.sql` limits and the seed data (`Insertions.sql`, `executions.sql`, `GCAIMP test members.txt`). No implementation code was read. Passwords are never written here: every login uses "the member's password from GCAIMP test members.txt".

Spec IDs used in case IDs: `C4-Ia..If` (Innovation), `C4-Ta..Tc` (Training), `C4-X-nn` (cross-cutting, navigation and extras).

Specs covered:
- I-a Instructors can register an innovation initiative for a course offering.
- I-b Instructors can add milestones to an initiative and mark them as completed.
- I-c Instructors can upload evidence for an initiative.
- I-d Instructors can request the approval of an initiative from their dean.
- I-e Instructors can track the progress of an initiative's milestones.
- I-f Deans can approve, reject or return an initiative for revision, or escalate it to University Management.
- T-a Deans can schedule a training session for a tool.
- T-b Academic members can view the upcoming training sessions of a tool.
- T-c Academic members can register for a training session.

## Baseline (read this first)

Database built with the four scripts in the CLAUDE.md order (tables, procedures, Insertions, executions). Cases start from the post-executions state (BASELINE). Restore BASELINE before each group of cases that changes data (rows say "BASELINE" or "continues from ..."). TODAY = 2026-12-11. Current semester = Winter 2026/2027 (Semester 5, ends 2027-01-31); Semester 6 = Spring 2026/2027 (future). The site runs on that database (`dotnet run`, http://localhost:5080).

Members (from GCAIMP test members.txt): Deans 1 Mona Farouk (Informatics), 2 Karim Nabil (Engineering), 3 Hala Samir (Business Informatics), 15 Mahmoud Gaber (Dean of Applied Arts, no programs). Instructors 4 Youssef Adel, 5 Rania Mostafa, 6 Tarek Salem, 7 Dina Wahba, 14 Sara Eid, 16 Heba Lotfy (no offerings). TAs 8, 9, 10, 17. Management 11, 12, 16. Reviewer 13. System Admin 18 Amr Shawky.

Initiative state after executions.sql (BASELINE):

| Init | Title (short) | Submitter | Faculty | Status | Notes |
|---|---|---|---|---|---|
| 1 | AI Tutor for Programming Labs | 4 | Informatics | In Progress | deadline 2027-01-15, registered 2026-09-10; members 4 Lead, 5 Contributor, 8 Supporting TA; milestones 1 Completed, 2 Delayed (overdue, due 2026-10-31), 3 In Progress (due 2027-01-15); 2 evidence items |
| 2 | Flipped Classroom for Algorithms | 5 | Informatics | Approved | deadline 2027-01-20; milestone 1 and 2 Completed, 3 Pending (due 2027-01-10); member 9 TA |
| 3 | Oral Exams Instead of Written Quizzes | 4 | Informatics | Approved (Dean 1 approved in 5.3) | deadline 2027-02-01, registered 2026-10-15; milestone 1 Pending, overdue (due 2026-12-01); 1 evidence item (Presentation, no milestone); member 8 TA |
| 4 | Simulation Software for Control Labs | 6 | Engineering | Approved (University 11 approved in 6.2) | milestone 1 overdue, milestone 2 due 2026-12-15 |
| 5 | Case-Based Learning in Enterprise Systems | 7 | Business Informatics | Draft | deadline 2027-02-10 |
| 6 | Notebook Assistant for Machine Learning | 14 | Informatics | Returned for Revision | Dean 1 comment "Add a clear evaluation plan"; milestone 1 overdue; member 8 Contributor |
| 7 | Peer Review Rubrics for Databases | 14 | Informatics | Completed | all milestones Completed; member 9 |
| 8 | Auto-Graded Programming Labs | 5 | Informatics | Escalated (Dean 1, 5.4) | deadline 2027-03-01; milestone 1 Pending (due 2027-01-31); member 8 TA; waits in Management's Escalated items |

Training state (BASELINE): Tools 1-7 (1, 4, 5, 6 Approved; 2, 3, 7 Under Review). Session 1 (Tool 1, 2026-12-02, past, capacity 3, attendees 4, 5, 9: full), 2 (Tool 2, Completed, past), 3 (Tool 4, 2026-12-09, Scheduled but past), 4 (Tool 6, Completed, past), 5 (Tool 3, 2026-12-15, capacity 10, Online, attendee 14), 6 (Tool 5, 2026-12-20, capacity 12, In Person Room B1.305, no attendees), 7 (Tool 7, 2027-02-20, capacity 20, Online Zoom, no attendees). Instructor 4 teaches CSEN301 S1 and CSEN330 S1 in Semester 5 (past offerings: CSEN101 S1 in Semesters 3 and 4). Instructor 14 teaches CSEN310 S1 in Semester 5. Unmet assessments: Instructor 4 has 2 (CSEN101, Semester 3) and 14 (CSEN330, Semester 5).

Working names used below (created by earlier cases in the same group): NEW-A = initiative created by C4-Ia-01 (Instructor 4, CSEN330 S1 Semester 5, type AI tool integration, deadline 2027-01-31, Draft, becomes Initiative 9).

Prepared-data helpers (done once through the System Admin pages or SQL before the case, never by the tester through the site under test): H1 = give Dean 1 the Instructor role and an offering in Semester 5 (to test "dean is also the submitter"); H2 = a tool whose status is neither Approved nor Under Review (use a status value allowed by `tables.sql`) for the tool dropdown; H3 = an initiative Rejected by its dean (can also be created through C4-If cases).

Messages: success messages are shown as green alerts and contain "successfully"; failure messages are red alerts that state the reason and the step to fix it. "Failure rule" in a row means: red alert with reason + fix step, the form keeps the typed values where possible, and the database is unchanged (verify by reloading the page or querying the table).

---

### I-a - Instructors can register an innovation initiative for a course offering

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-Ia-01 | Positive | Instructor 4 | BASELINE; logged in | Sidebar Innovation > Register initiative. Pick offering CSEN330 S1 (Semester 5). Fill the form, choose type "AI tool integration" and fill its fields. Submit. | Title "Lab Packet Tracer Assistant"; description "AI hints for packet tracing labs"; motivation "Unmet midterm assessment"; deadline 2027-01-31; objective "Give hints without full solutions"; tool category "Generative AI"; privacy "No identifiers stored"; integrity "Hints only" | Green success message with "successfully". NEW-A exists with status Draft, submitter 4, Informatics faculty (not typed by the user), registration date 2026-12-11. It appears under My initiatives. |
| C4-Ia-02 | Positive | Instructor 4 | BASELINE | Register for CSEN301 S1 (Semester 5), type "Methodology change". | Title "Studio-Based Database Design"; description/motivation any text; deadline 2027-01-25; approach "Studio learning"; delivery change "Weekly design studio"; framework "Experiential Learning" | Success; new initiative Draft with a Methodology change record; My initiatives shows it with the type. |
| C4-Ia-03 | Positive | Instructor 4 | BASELINE | Register type "Assessment redesign" for CSEN330 S1. | Assessment type "Quiz"; rubric "Quiz 10% replaced by lab check 10%"; safeguards "Two markers" | Success; Draft initiative with Assessment redesign record. |
| C4-Ia-04 | Positive | Instructor 4 | BASELINE | Register with the optional target start semester = Semester 6 and optional unmet assessment 14 (CSEN330). | Deadline 2027-03-15 | Success; the initiative page shows target start Spring 2026/2027 and the linked assessment. |
| C4-Ia-05 | Positive | Instructor 14 | BASELINE | Register for CSEN310 S1 (Semester 5), no optional fields, type AI tool integration. | Valid text, deadline 2027-01-31 | Success; faculty is Informatics (Instructor 14's own). |
| C4-Ia-06 | Positive | Instructor 4 | BASELINE | Open the Register page and check the offering dropdown. | - | Lists only CSEN301 S1 and CSEN330 S1 (Semester 5). Past offerings (CSEN101 S1 in Semesters 3 and 4) and other instructors' offerings (CSEN401, CSEN310, MECH201, BINF201) are not listed. |
| C4-Ia-07 | Positive | Instructor 4 | Admin 18 added an offering in Semester 6 for Instructor 4 (future semester) | Open the Register page. | - | The future-semester offering is also listed and can be chosen. |
| C4-Ia-08 | Negative | Instructor 4 | BASELINE | Submit with an empty title. | Title blank, rest valid | Failure rule: message names the title as required and says to enter it. No row added. |
| C4-Ia-09 | Negative | Instructor 4 | BASELINE | Submit with title of only spaces. | Title "   " | Failure rule (title required). |
| C4-Ia-10 | Negative | Instructor 4 | BASELINE | Submit with an empty description. | Description blank | Failure rule (description required). |
| C4-Ia-11 | Negative | Instructor 4 | BASELINE | Submit with an empty motivation. | Motivation blank | Failure rule (motivation required). |
| C4-Ia-12 | Negative | Instructor 4 | BASELINE | Submit with no implementation deadline. | Deadline blank | Failure rule (deadline required). |
| C4-Ia-13 | Negative | Instructor 4 | BASELINE | Submit with a deadline equal to today. | 2026-12-11 | Failure rule: deadline must be after today; pick a later date. |
| C4-Ia-14 | Negative | Instructor 4 | BASELINE | Submit with a past deadline. | 2026-12-10 | Failure rule (deadline must be after today). |
| C4-Ia-15 | Negative | Instructor 4 | BASELINE | Submit without choosing an initiative type. | Type none | Failure rule: one type is required; choose AI tool integration, Methodology change or Assessment redesign. |
| C4-Ia-16 | Negative | Instructor 4 | BASELINE | Type AI tool integration with empty objective (then empty category, privacy notes, integrity notes, one at a time). | Each required type field blank in turn | Failure rule naming the missing field each time; no initiative row and no type row created. |
| C4-Ia-17 | Negative | Instructor 4 | BASELINE | Type Methodology change with empty approach / delivery change / framework in turn. | blank field | Failure rule naming the field. |
| C4-Ia-18 | Negative | Instructor 4 | BASELINE | Type Assessment redesign with empty assessment type / rubric changes / fairness safeguards in turn. | blank field | Failure rule naming the field. |
| C4-Ia-19 | Negative | Instructor 4 | BASELINE | Target start semester in the past. | Semester 3 (Winter 2025/2026) | Failure rule: target start must be the current or a future semester. (Also check the dropdown lists only Semesters 5 and 6.) |
| C4-Ia-20 | Negative | Instructor 4 | BASELINE | Choose an assessment that is not unmet / not the instructor's / from another course. | Assessment 1 (met), assessment 7 (other instructor), assessment 2 (course CSEN101 while offering is CSEN330) | The dropdown offers only the instructor's unmet assessments for the chosen course; if a forged value is sent the site shows a failure rule and creates nothing. |
| C4-Ia-21 | Negative | Instructor 4 | BASELINE | Forge the offering value of another instructor's offering (CSEN401 S1) or a past offering (CSEN101 S1 Semester 3) in the form post. | - | Failure rule (offering not yours or not current/future); nothing created. |
| C4-Ia-22 | Negative | Instructor 16 | BASELINE; Instructor 16 teaches nothing | Open Register initiative. | - | Page loads with a clear "no offerings available" message and how to proceed (ask the System Admin to assign an offering); the form cannot be submitted. |
| C4-Ia-23 | Boundary | Instructor 4 | BASELINE | Title of exactly 150 characters. | 150 chars | Success. |
| C4-Ia-24 | Boundary | Instructor 4 | BASELINE | Title of 151 characters. | 151 chars | Failure rule (title max 150, shorten it). Nothing created. |
| C4-Ia-25 | Boundary | Instructor 4 | BASELINE | Description, motivation of exactly 1000 characters each. | 1000 chars | Success. |
| C4-Ia-26 | Boundary | Instructor 4 | BASELINE | Description or motivation of 1001 characters (one at a time). | 1001 chars | Failure rule naming the field and the 1000 limit. |
| C4-Ia-27 | Boundary | Instructor 4 | BASELINE | Deadline = tomorrow (2026-12-12). | 2026-12-12 | Success (first valid date). |
| C4-Ia-28 | Boundary | Instructor 4 | BASELINE | Methodology change: approach and framework of 150 characters, then 151. | 150 / 151 chars | 150 succeeds; 151 fails with a message naming the field (max 150). |
| C4-Ia-29 | Boundary | Instructor 4 | BASELINE | Assessment redesign: assessment type affected of 50 characters, then 51. | 50 / 51 chars | 50 succeeds; 51 fails (max 50). |
| C4-Ia-30 | Boundary | Instructor 4 | BASELINE | Target start semester = current (Semester 5) and = future (Semester 6). | - | Both accepted. |
| C4-Ia-31 | Negative | Instructor 4 | BASELINE | Enter HTML/script text in title and description. | `<script>alert(1)</script>` | Saved as plain text and shown escaped everywhere (My initiatives, page); no script runs. |
| C4-Ia-32 | Authorization | Dean 1, TA 8, Management 11, Reviewer 13, Admin 18 | Logged in as each | Look for Innovation > Register initiative in the sidebar. Then open the Register URL directly. | /Innovation register URL | No link in the sidebar for these roles. Direct URL gives Access denied (Admin 18 too). |
| C4-Ia-33 | Authorization | Signed out | - | Open the Register URL. | - | Redirected to Login. After login as Instructor 4 the user lands on a valid page. |
| C4-Ia-34 | Authorization | Instructor 14 (Instructor + Reviewer) | BASELINE | Check sidebar. | - | Sees Innovation (Instructor) and Outcomes review (Reviewer) groups, not Approvals. |
| C4-Ia-35 | State / workflow | Instructor 4 | After C4-Ia-01 | Double-click Submit (or press Back and resubmit the same form). | Same data | Only one initiative is created, or the second attempt is refused with a failure message; no unexpected duplicate row. |
| C4-Ia-36 | Data integrity | Instructor 4 | After C4-Ia-01 | Check Innovation_Initiative and the type table. | - | One row: status Draft, FacultyID 1, SubmitterID 4, course CSEN330, semester 5, section S1; exactly one AI_Tool_Integration row for the new ID; the submitter also appears as the initiative's member (Lead) and under My initiatives as manageable. |
| C4-Ia-37 | Data integrity | Instructor 4 | After a failing case such as C4-Ia-13 | Compare row counts before and after. | - | No new initiative and no partial type row exists. |
| C4-Ia-38 | Integration | Instructor 4 | After C4-Ia-01 | Click the sidebar Innovation > My initiatives. | - | NEW-A is listed as Draft, manageable (action buttons visible). |
| C4-Ia-39 | Integration | Instructor 4 | Page reached via sidebar | Check the sidebar group name and link texts. | - | "Innovation" group with "Register initiative" and "My initiatives"; the Register page is reachable by the link, not only by URL. |

### I-b - Instructors can add milestones to an initiative and mark them as completed

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-Ib-01 | Positive | Instructor 4 | NEW-A (Draft) exists | My initiatives > open NEW-A > Add milestone. | Title "Select pilot labs"; description "Pick two groups"; due 2026-12-20 | Success. Milestone appears with sequence number 1, status Pending. |
| C4-Ib-02 | Positive | Instructor 4 | Continues from C4-Ib-01 | Add a second milestone. | Title "Run the pilot", due 2027-01-15 | Success; sequence number 2 (assigned automatically, no field to type it). |
| C4-Ib-03 | Positive | Instructor 4 | BASELINE | Add milestone to Initiative 1 (In Progress, deadline 2027-01-15). | Title "Final report", due 2027-01-15 | Success; sequence number 4 (after 1, 2, 3). |
| C4-Ib-04 | Positive | Instructor 4 | BASELINE | Add milestone to Initiative 3 (Approved). | Title "Run oral exams", due 2027-01-20 | Success (Approved is allowed). |
| C4-Ib-05 | Positive | Instructor 14 | BASELINE | Add milestone to Initiative 6 (Returned for Revision, deadline 2027-01-25). | Title "Evaluation plan", due 2027-01-10 | Success (Returned for Revision is allowed). |
| C4-Ib-06 | Positive | Instructor 5 | BASELINE | Add milestone to Initiative 8 (Escalated, deadline 2027-03-01). | Title "Pilot lab grading", due 2027-02-15 | Success (Escalated is allowed). |
| C4-Ib-07 | Positive | Instructor 4 | Initiative 1 milestone 2 (Delayed) | Mark milestone 2 completed with the default date (today). | Completion date 2026-12-11 (default) | Success; milestone 2 status Completed with the completion date; progress bar rises from 33% to 67%. |
| C4-Ib-08 | Positive | Instructor 4 | BASELINE | Mark Initiative 1 milestone 3 completed with date equal to the registration date. | 2026-09-10 | Success (equal to registration date is allowed). |
| C4-Ib-09 | Positive | Instructor 4 | Initiative 1 milestone 3 | Change the status to Pending, In Progress, then Delayed. | each status | Each change shows success and the new status in the list. |
| C4-Ib-10 | Positive | Instructor 4 | Add milestone form open | Check the completion form default. | - | Completion date field is pre-filled with today (2026-12-11). |
| C4-Ib-11 | Negative | Instructor 4 | NEW-A | Add milestone with empty title. | Title blank | Failure rule (title required). |
| C4-Ib-12 | Negative | Instructor 4 | NEW-A | Add milestone with no due date. | Due blank | Failure rule (due date required). |
| C4-Ib-13 | Negative | Instructor 4 | NEW-A | Due date in the past. | 2026-12-10 | Failure rule: due date must be today or later. |
| C4-Ib-14 | Negative | Instructor 4 | NEW-A (deadline 2027-01-31) | Due date after the initiative deadline. | 2027-02-01 | Failure rule: due date must not be after the implementation deadline (2027-01-31). |
| C4-Ib-15 | Negative | Instructor 4 | BASELINE | Mark Initiative 1 milestone 1 (already Completed) completed again. | Date 2026-12-11 | Failure rule: already completed, status is final. No change to the stored completion date (2026-09-28). The complete action is not offered or is refused. |
| C4-Ib-16 | Negative | Instructor 4 | BASELINE | Set the status of Completed milestone 1 of Initiative 1 to Pending. | Pending | Refused with message: a completed milestone is final. Status stays Completed. |
| C4-Ib-17 | Negative | Instructor 4 | Initiative 1 milestone 3 | Completion date in the future. | 2026-12-12 | Failure rule: completion date cannot be in the future. |
| C4-Ib-18 | Negative | Instructor 4 | Initiative 1 milestone 3 | Completion date before the registration date. | 2026-09-09 | Failure rule: not before the registration date (2026-09-10). |
| C4-Ib-19 | Negative | Instructor 4 | Initiative 1 milestone 3 | Completion date left blank (clear the default). | blank | Either defaults to today with success, or failure rule asking for a date; no invalid data stored. Record the observed behaviour. |
| C4-Ib-20 | Negative | Instructor 14 | BASELINE | Add a milestone to Initiative 7 (Completed). | Title "Late", due 2026-12-20 | Refused: initiative is Completed; message states no milestones can be added. The Add button is hidden. |
| C4-Ib-21 | Negative | Instructor 4 | H3 (a Rejected initiative of Instructor 4) | Try to add a milestone, complete one or change status. | - | Refused with reason (initiative Rejected); buttons hidden. |
| C4-Ib-22 | Negative | Instructor 5 | BASELINE | Forge a post to complete a milestone of Initiative 1 (Instructor 5 is a Contributor, not submitter). | Initiative 1, seq 3 | Access denied or failure rule: only the submitter can change milestones; no change in DB. |
| C4-Ib-23 | Negative | Instructor 4 | NEW-A | Forge a nonexistent milestone number. | Seq 99 | Failure message (milestone not found); no change. |
| C4-Ib-24 | Boundary | Instructor 4 | NEW-A | Title of 150 then 151 characters. | 150 / 151 | 150 succeeds; 151 fails (max 150). |
| C4-Ib-25 | Boundary | Instructor 4 | NEW-A | Due date = today (2026-12-11) and = deadline (2027-01-31). | - | Both succeed. |
| C4-Ib-26 | Boundary | Instructor 4 | BASELINE | Complete milestone with date = today. | 2026-12-11 | Success (today is allowed). |
| C4-Ib-27 | Authorization | TA 8 (member of Initiative 1) | BASELINE | Open Initiative 1 from any link available to a TA; try milestone URLs directly. | - | TAs have no Innovation group. Direct URL gives Access denied. |
| C4-Ib-28 | Authorization | Dean 1, Management 11, Reviewer 13, Admin 18 | Logged in | Open the add-milestone and complete-milestone URLs directly. | Initiative 1 | Access denied. |
| C4-Ib-29 | Authorization | Instructor 5 (only a member of Initiative 1) | BASELINE | My initiatives > Initiative 1. | - | Page is read-only: no Add milestone, Complete or status buttons. Direct milestone URL gives Access denied or failure rule. |
| C4-Ib-30 | State / workflow | Instructor 4 | Initiative 1 milestone 2 completed in C4-Ib-07 | Complete it a second time via Back and resubmit. | - | Failure rule (already completed). |
| C4-Ib-31 | State / workflow | Instructor 4 | NEW-A (Draft) with two milestones | Request approval (C4-Id-01), then dean approves; add another milestone. | - | Allowed in each non-final status; sequence continues 3, 4. |
| C4-Ib-32 | Data integrity | Instructor 4 | After C4-Ib-01..02 | Inspect Milestone rows. | - | Sequence numbers 1 and 2 per initiative; no gaps; status Pending; CompletionDate null. After completion, CompletionDate = chosen date and status Completed. |
| C4-Ib-33 | Data integrity | Instructor 4 | After failed cases C4-Ib-13..18 | Re-read Milestone rows. | - | Unchanged from before the attempt. |
| C4-Ib-34 | Integration | Instructor 4 | After C4-Ib-07 | Open Initiative 1 page and My initiatives list. | - | Progress bar and counts reflect the completed milestone; Overdue badge on milestone 2 is gone because it is completed. |

### I-c - Instructors can upload evidence for an initiative

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-Ic-01 | Positive | Instructor 4 | BASELINE | Initiative 1 page > Upload evidence. Choose a PDF file. | Title "Pilot report"; type Report; description "Results"; milestone 2; file `pilot.pdf` (valid, 200 KB) | Success. Evidence appears in the evidence list with an open link; upload date 2026-12-11. |
| C4-Ic-02 | Positive | Instructor 4 | BASELINE | Upload valid .docx. | `notes.docx` | Success. |
| C4-Ic-03 | Positive | Instructor 4 | BASELINE | Upload valid .xlsx. | `data.xlsx`, type Dataset | Success. |
| C4-Ic-04 | Positive | Instructor 4 | BASELINE | Upload valid .pptx. | `slides.pptx`, type Presentation | Success. |
| C4-Ic-05 | Positive | Instructor 4 | BASELINE | Upload valid JPEG, PNG and ZIP (one at a time). | `photo.jpg`, `shot.png`, `bundle.zip` | Each succeeds. |
| C4-Ic-06 | Positive | Instructor 4 | BASELINE | Add evidence as a link. | Title "Survey", type Survey, link `https://example.edu/survey` | Success; the list shows an open link to that URL. |
| C4-Ic-07 | Positive | Instructor 4 | BASELINE | Add evidence with `http://example.edu/page` link, no description, no milestone. | optional fields blank | Success (http allowed). |
| C4-Ic-08 | Positive | Instructor 4 | BASELINE | Check the artifact type dropdown. | - | Exactly: Report, Survey, Video, Notes, Document, Presentation, Dataset, Other. The milestone dropdown lists only milestones of this initiative (for Initiative 1: 1, 2, 3). |
| C4-Ic-09 | Positive | Instructor 4 | BASELINE | Click the "open" link of an uploaded file. | - | File opens or downloads with its original content. |
| C4-Ic-10 | Positive | Instructor 4 | NEW-A Draft | Upload evidence to a Draft initiative. | valid link | Success (Draft is allowed). |
| C4-Ic-11 | Positive | Instructor 5 | BASELINE | Upload evidence to Initiative 8 (Escalated, own) and Initiative 2 (Approved, own). | valid link | Both succeed. |
| C4-Ic-12 | Negative | Instructor 4 | BASELINE | Submit with neither file nor link. | both blank | Failure rule: provide exactly one of file or link. |
| C4-Ic-13 | Negative | Instructor 4 | BASELINE | Submit with both a file and a link. | `a.pdf` and `https://example.edu/x` | Failure rule: choose either a file or a link, not both. Nothing stored. |
| C4-Ic-14 | Negative | Instructor 4 | BASELINE | Empty title. | blank | Failure rule (title required). |
| C4-Ic-15 | Negative | Instructor 4 | BASELINE | No artifact type chosen. | none | Failure rule (artifact type required). |
| C4-Ic-16 | Negative | Instructor 4 | BASELINE | Link with another scheme. | `ftp://example.edu/a`, `javascript:alert(1)`, `example.edu/a`, `www.example.edu` | Each refused: only http/https links; correct the link. |
| C4-Ic-17 | Negative | Instructor 4 | BASELINE | A .exe file. | `setup.exe` | Refused with the list of allowed formats. |
| C4-Ic-18 | Negative | Instructor 4 | BASELINE | A .exe renamed to .pdf (content signature mismatch). | `fake.pdf` that is really an executable | Refused: file content does not match an allowed type. |
| C4-Ic-19 | Negative | Instructor 4 | BASELINE | A text file renamed to .png/.docx/.zip. | `fake.png`, `fake.docx` | Refused (content check). |
| C4-Ic-20 | Negative | Instructor 4 | BASELINE | Empty (0 byte) file. | `empty.pdf` 0 bytes | Refused: file is empty. |
| C4-Ic-21 | Negative | Instructor 4 | BASELINE | Disallowed formats with valid content. | `.txt`, `.gif`, `.mp4`, `.doc` (old Word), `.xls`, `.ppt`, `.html`, `.svg` | Each refused; message lists allowed formats. |
| C4-Ic-22 | Negative | Instructor 4 | BASELINE | Milestone from another initiative forged in the post. | Initiative 1 form with seq of Initiative 2 (2) when it does not exist for Initiative 1 (e.g. seq 9) | Failure rule; nothing stored. |
| C4-Ic-23 | Negative | Instructor 14 | BASELINE | Upload to Initiative 7 (Completed). | valid link | Refused: initiative Completed; button hidden. |
| C4-Ic-24 | Negative | Instructor 4 | H3 | Upload to a Rejected initiative. | valid link | Refused with reason. |
| C4-Ic-25 | Negative | Instructor 5 | BASELINE | Forge an upload to Initiative 1 (member, not submitter). | valid link | Access denied or failure rule; nothing stored. |
| C4-Ic-26 | Boundary | Instructor 4 | BASELINE | File of exactly 10 MB (10,485,760 bytes) valid PDF. | `ten.pdf` | Success. |
| C4-Ic-27 | Boundary | Instructor 4 | BASELINE | File of 10 MB + 1 byte. | `big.pdf` 10,485,761 bytes | Refused: larger than 10 MB, upload a smaller file. Page does not crash (no raw server error page). |
| C4-Ic-28 | Boundary | Instructor 4 | BASELINE | File of 1 byte with valid signature impossible; use the smallest valid PNG (about 70 bytes). | `tiny.png` | Success. |
| C4-Ic-29 | Boundary | Instructor 4 | BASELINE | Title 150 and 151 characters. | - | 150 succeeds; 151 fails (max 150). |
| C4-Ic-30 | Boundary | Instructor 4 | BASELINE | Very long file name (200 chars) and a name with spaces/Unicode. | `my file Ü.pdf` | Upload works; the name is stored safely (no path traversal such as `..\x.pdf`; such names are sanitized or refused). |
| C4-Ic-31 | Authorization | TA 8, Dean 1, Management 11, Admin 18 | Logged in | Try the upload URL directly for Initiative 1. | - | Access denied. |
| C4-Ic-32 | Authorization | Signed out | - | Open an uploaded file's direct link / upload URL. | - | Redirected to Login (or the file is not served to anonymous visitors; record behaviour). |
| C4-Ic-33 | State / workflow | Instructor 4 | Initiative 3 Approved, then later completed | Upload evidence in Pending Approval, Returned for Revision and Escalated statuses. | - | Allowed in every status except Rejected and Completed. |
| C4-Ic-34 | Data integrity | Instructor 4 | After C4-Ic-01 | Check Evidence table and upload folder. | - | One new Evidence row (initiative 1, milestone 2, type Report, upload date today); the stored path/URL opens the same file; a failed upload leaves no file or row. |
| C4-Ic-35 | Data integrity | Instructor 4 | After C4-Ic-13 / 17 / 18 / 27 | Check Evidence table and folder. | - | No new row; no orphan file. |
| C4-Ic-36 | Integration | Instructor 4 | After C4-Ic-01 | Open Initiative 1 page and the TA's view. | - | Evidence listed with title, type, date, milestone and open link. TA 8 (Component 1/other pages that list initiative evidence, if reachable) sees the same item. |

### I-d - Instructors can request the approval of an initiative from their dean

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-Id-01 | Positive | Instructor 4 | NEW-A Draft | NEW-A page > Request approval. | - | Success. Status becomes Pending Approval. NEW-A appears in Dean 1's Faculty initiatives list (Pending Approval filter). |
| C4-Id-02 | Positive | Instructor 14 | BASELINE; Initiative 6 Returned for Revision | Open Initiative 6: dean's comment "Add a clear evaluation plan" is shown. Click Request approval. | - | Comment shown before acting. Success; status Pending Approval; appears for Dean 1. |
| C4-Id-03 | Positive | Instructor 7 | BASELINE; Initiative 5 Draft | Request approval. | - | Success; appears for Dean 3 (Business Informatics), not Dean 1. |
| C4-Id-04 | Negative | Instructor 4 | BASELINE | Initiative 1 (In Progress) and Initiative 3 (Approved): look for and attempt Request approval (forge post too). | - | Button hidden; forged request refused with reason "only Draft or Returned for Revision". Status unchanged. |
| C4-Id-05 | Negative | Instructor 5 | BASELINE | Initiative 8 (Escalated) and Initiative 2 (Approved). | - | Refused as above. |
| C4-Id-06 | Negative | Instructor 14 | BASELINE | Initiative 7 (Completed). | - | Refused. |
| C4-Id-07 | Negative | Instructor 4 | NEW-A already Pending Approval | Request approval again (Back and resubmit, or forged post). | - | Refused: already pending; no second approval request or duplicate history row. |
| C4-Id-08 | Negative | Instructor 5 | NEW-A Draft | Forge request approval for NEW-A (not the submitter). | - | Access denied or failure rule; status stays Draft. |
| C4-Id-09 | Negative | Instructor 4 | NEW-A Pending Approval | Try to edit fields / add the type / change the title. | - | No edit control is offered; forged edit refused: fields cannot be edited. (Milestones and evidence can still be added.) |
| C4-Id-10 | Negative | Instructor 4 | Nonexistent initiative | Open request URL for initiative 9999. | 9999 | Friendly not-found / failure message, no server error page. |
| C4-Id-11 | Authorization | Dean 1, TA 8, Management 11, Reviewer 13, Admin 18 | Logged in | Request approval URL for a Draft initiative. | - | Access denied. |
| C4-Id-12 | State / workflow | Instructor 4 | Full loop | NEW-A: Request -> Dean returns -> Instructor sees comments -> Request again. | - | Draft -> Pending Approval -> Returned for Revision -> Pending Approval; each request shows success; approval history lists all decisions in order. |
| C4-Id-13 | State / workflow | Instructor 4 | Dean 1 rejected NEW-A | Try Request approval. | - | Refused: Rejected is final. |
| C4-Id-14 | Data integrity | Instructor 4 | After C4-Id-01 | Check Innovation_Initiative status. | - | Status Pending Approval, other columns unchanged. On refusal (C4-Id-04) status unchanged. |
| C4-Id-15 | Integration | Dean 1 | After C4-Id-01 | Sidebar Approvals > Faculty initiatives. | - | NEW-A appears under the default filter Pending Approval. |
| C4-Id-16 | Integration | Dean 1 | After C4-Id-01 | Open the "Awaiting my decision" page. | - | NEW-A is listed with a Decide link that opens the initiative decision page. |

### I-e - Instructors can track the progress of an initiative's milestones

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-Ie-01 | Positive | Instructor 4 | BASELINE | Sidebar Innovation > My initiatives. | - | Lists Initiatives 1 and 3 as manageable (with action buttons) and Initiative 1... plus any where 4 is only a member (none at baseline). Initiatives 2, 5-8 not listed. Each row shows title, status and progress. |
| C4-Ie-02 | Positive | Instructor 4 | BASELINE | Open Initiative 1. | - | Shows title, description, motivation, deadline, status In Progress, type details, course and semester. Progress bar 33% (1 of 3 completed). Milestone list: 1 Completed (2026-09-28), 2 Delayed with Overdue badge, 3 In Progress (due 2027-01-15; no badge). Evidence list with 2 items and open links. Approval history: Dean 1, Approved, 2026-09-20, "Good link to the assessment result". |
| C4-Ie-03 | Positive | Instructor 4 | BASELINE | Open Initiative 3. | - | Status Approved; milestone 1 (due 2026-12-01, Pending) has the Overdue badge; progress 0%; evidence 1 item (Presentation); history has Dean 1 Approved "Good plan" dated 2026-12-11. |
| C4-Ie-04 | Positive | Instructor 5 | BASELINE | My initiatives. | - | Initiative 2 and 8 (own, manageable) and Initiative 1 (member only, read-only, no action buttons, labelled as member). |
| C4-Ie-05 | Positive | Instructor 14 | BASELINE | My initiatives, then Initiative 6. | - | Initiatives 6 and 7 manageable. Initiative 6 shows milestone 1 with Overdue badge, Dean 1's return comment in the history. Initiative 7 shows 100%. |
| C4-Ie-06 | Positive | Instructor 4 | After completing milestone 2 and adding milestone | Reload Initiative 1. | Complete milestone 2 then add milestone 4 | Progress bar recalculated (2 of 4 = 50%). |
| C4-Ie-07 | Positive | Instructor 4 | NEW-A with no milestones | Open NEW-A. | - | Progress bar 0% (no division by zero or error) and an empty-state message for milestones, evidence and history. |
| C4-Ie-08 | Boundary | Instructor 4 | Milestone due today | Add a milestone due 2026-12-11 and view. | - | No Overdue badge (due date has not passed). On 2026-12-12 it would show the badge (note for next-day retest). |
| C4-Ie-09 | Boundary | Instructor 14 | BASELINE | Initiative 7 progress. | - | 100% and no Overdue badges (all completed). |
| C4-Ie-10 | Negative | Instructor 4 | BASELINE | Open the initiative page of Initiative 6 (another instructor's, not a member) by URL typing. | Initiative 6 | Access denied (or not found); no data leaked. |
| C4-Ie-11 | Negative | Instructor 4 | BASELINE | Open a nonexistent initiative id. | 9999 | Friendly not-found message. |
| C4-Ie-12 | Authorization | Dean 1 | BASELINE | Open Initiative 1 through the dean's list. | - | Dean sees the details page for own-faculty initiatives (read plus decide). Dean 2 opening Initiative 1 by URL gets Access denied. |
| C4-Ie-13 | Authorization | TA 8, Management 11, Admin 18, Reviewer 13 | Logged in | Look for "My initiatives" and open its URL. | - | No link; Access denied on direct URL. |
| C4-Ie-14 | Authorization | Signed out | - | My initiatives URL. | - | Redirected to Login. |
| C4-Ie-15 | State / workflow | Instructor 4 | Initiative 3 (Approved) | Verify action buttons per status for the submitter. | - | Draft/Returned: Request approval; any status except Rejected/Completed: Add milestone/Upload evidence; Rejected/Completed: view only. |
| C4-Ie-16 | Integration | Instructor 4 | After C4-Ib-07 and C4-Ic-01 | Compare My initiatives list and Initiative 1 page. | - | List progress equals page progress; new evidence is in the evidence list; dean notification (after a dean decision) appears under My notifications. |
| C4-Ie-17 | Data integrity | Instructor 4 | BASELINE | Compare the progress shown with data. | - | Progress % = completed milestones / all milestones (Initiative 1: 1/3 = 33%). Overdue badge only where status is not Completed and due date < today. |

### I-f - Deans can approve, reject or return an initiative for revision, or escalate it to University Management

Preconditions in this group: initiatives are in Pending Approval through C4-Id cases (use NEW-A and others requested by Instructors 14 (Initiative 6) and 7 (Initiative 5)). "Restore BASELINE" between rows that decide the same initiative.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-If-01 | Positive | Dean 1 | NEW-A Pending Approval | Sidebar Approvals > Faculty initiatives, open NEW-A, choose Approve, no comment. | comment blank | Success. NEW-A status Approved; no longer under Pending Approval filter; shows in Approved filter. |
| C4-If-02 | Positive | Dean 1 | NEW-A Pending Approval | Approve with comment. | "Good plan" | Success; comment stored and shown in approval history. |
| C4-If-03 | Positive | Dean 1 | NEW-A Pending Approval | Reject with comment. | "No budget this term" | Success; status Rejected; history shows Rejected, Dean 1, today, comment. |
| C4-If-04 | Positive | Dean 1 | Initiative 6 Pending Approval (after C4-Id-02) | Return for revision with comment. | "Add timeline and evaluation criteria" | Success; status Returned for Revision; Instructor 14 sees the comment. |
| C4-If-05 | Positive | Dean 1 | NEW-A Pending Approval | Escalate to University Management with comment. | "Needs a university budget decision" | Success; status Escalated; appears in Management's Escalated items for Management 11, 12, 16 (sidebar University). |
| C4-If-06 | Positive | Dean 3 | Initiative 5 Pending Approval | Approve. | - | Success; Dean 3 sees only Business Informatics initiatives. |
| C4-If-07 | Positive | Dean 1 | BASELINE | Open Faculty initiatives with no filter change. | - | Default filter is Pending Approval (empty at baseline: empty-state message). Changing the filter to Approved lists 2, 3; In Progress lists 1; Escalated lists 8; Returned for Revision lists 6; Completed lists 7; Draft none. Initiatives 4 and 5 (other faculties) are never listed. |
| C4-If-08 | Positive | Dean 1 | After C4-If-01 | Log in as submitter Instructor 4, open My notifications. | - | Exactly one new "Approval Decision" notification for this decision; unread; Mark as read works. |
| C4-If-09 | Positive | Management 11 | After C4-If-05 | Sidebar University > Escalated items. | - | NEW-A listed with its escalation comment together with Initiative 8. Management can decide on them (Component 3 page). |
| C4-If-10 | Negative | Dean 1 | NEW-A Pending Approval | Reject with empty comment. | blank | Failure rule: comments are required for Reject; enter a reason. Status stays Pending Approval, no notification. |
| C4-If-11 | Negative | Dean 1 | NEW-A Pending Approval | Return for revision with empty comment. | blank | Failure rule (comment required). |
| C4-If-12 | Negative | Dean 1 | NEW-A Pending Approval | Escalate with empty comment. | blank | Failure rule (comment required). |
| C4-If-13 | Negative | Dean 1 | NEW-A Pending Approval | Reject / Return / Escalate with a comment of spaces only. | "   " | Failure rule (comment required). |
| C4-If-14 | Negative | Dean 1 | BASELINE | Decide on Initiative 1 (In Progress), 3 (Approved), 7 (Completed), 8 (Escalated) via forged URL/post. | each | Refused with reason: only Pending Approval initiatives can be decided. Status unchanged, no notification. |
| C4-If-15 | Negative | Dean 2 | NEW-A Pending Approval (Informatics) | Dean 2 (Engineering) opens decide URL for NEW-A and posts Approve. | - | Refused: the initiative belongs to another faculty (Access denied or failure rule); status unchanged. |
| C4-If-16 | Negative | Dean 15 | NEW-A Pending Approval | Open Faculty initiatives. | - | Own faculty (Applied Arts) has no initiatives: empty page; forged decision on NEW-A refused. |
| C4-If-17 | Negative | Dean 1 | H1 (Dean 1 also an Instructor with own initiative in Pending Approval) | Try Approve, Reject, Return and Escalate on own initiative. | - | All refused: a dean cannot decide on or escalate their own initiative. Status unchanged. Request goes to another authority as per the project rule (record observed message). |
| C4-If-18 | Negative | Dean 1 | NEW-A already Approved | Decide again (Back and resubmit). | Reject | Refused (already decided); no second history row or notification. |
| C4-If-19 | Negative | Dean 1 | Nonexistent initiative | Decide on 9999. | - | Not-found failure message. |
| C4-If-20 | Negative | Dean 1 | NEW-A Pending Approval | Tamper with the decision value. | Decision "Maybe" | Failure rule; status unchanged. |
| C4-If-21 | Boundary | Dean 1 | NEW-A Pending Approval | Comment of exactly 1000 characters (Reject). | 1000 chars | Success. |
| C4-If-22 | Boundary | Dean 1 | NEW-A Pending Approval | Comment of 1001 characters. | 1001 chars | Failure rule: max 1000, shorten. Status unchanged. |
| C4-If-23 | Boundary | Dean 1 | NEW-A Pending Approval | Comment of one character with Reject. | "x" | Success. |
| C4-If-24 | Authorization | Instructor 4, TA 8, Management 11, Reviewer 13, Admin 18 | Logged in | Look for Approvals > Faculty initiatives. Open the Faculty initiatives and decide URLs. | - | No link in sidebar; Access denied on direct URL. |
| C4-If-25 | Authorization | Signed out | - | Faculty initiatives URL. | - | Redirected to Login. |
| C4-If-26 | Authorization | Dean 1 | Logged in | Check the sidebar. | - | Approvals group has Faculty initiatives and Schedule training (plus existing dean pages); Dean sees no Innovation > Register link. |
| C4-If-27 | State / workflow | Dean 1 | NEW-A Draft | Open NEW-A via URL and try to decide. | - | Refused: not Pending Approval. |
| C4-If-28 | State / workflow | Dean 1 + Instructor 14 | Initiative 6 | Return -> Instructor requests again -> Dean approves. | - | Returned for Revision -> Pending Approval -> Approved. Approval history on both sides lists both decisions with comments. |
| C4-If-29 | State / workflow | Dean 1 | NEW-A Escalated | Try to decide again. | Approve | Refused (status Escalated). Only University Management can decide now. |
| C4-If-30 | State / workflow | Instructor 4 | After dean Reject (NEW-A) | Try milestone, evidence, request approval. | - | All refused (Rejected). |
| C4-If-31 | Data integrity | Dean 1 | After C4-If-01 | Check Approval_Record and Notification tables. | - | One new Approval_Record (decision Approved, level Dean, decider 1, date today, initiative NEW-A, proposal null). One Notification for submitter 4 with category Approval; one Notification_Recipient row (unread). |
| C4-If-32 | Data integrity | Dean 1 | After refused cases (C4-If-10..20) | Check the same tables. | - | No new Approval_Record, no notification, status unchanged. |
| C4-If-33 | Data integrity | Dean 1 | After Escalate | Check status and record. | - | Status Escalated and an Approval_Record with decision Escalated; exactly one notification to the submitter. |
| C4-If-34 | Integration | Dean 1 | Via "Awaiting my decision" | Open the page, click Decide for an initiative. | - | Link opens the same initiative decision page; after deciding, the item disappears from "Awaiting my decision". |
| C4-If-35 | Integration | Dean 1 | Via Faculty initiatives | Filter by each status and open an initiative from the list. | - | Filter results match the table above; the detail page shows milestones, progress bar, evidence and history for the dean. |

### T-a - Deans can schedule a training session for a tool

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-Ta-01 | Positive | Dean 1 | BASELINE | Sidebar Approvals > Schedule training. Pick Tool 1, mode Online, fill form, submit. | Title "LLM Tutor Refresher"; topic "AI tools"; description "Second run"; date 2026-12-18; duration 60; trainer "Dr. Mona Farouk"; capacity 20; platform "Teams"; link `https://example.edu/meet/refresher`; recording Yes | Success. New session status Scheduled; listed under Upcoming sessions for Tool 1 (visible to every member) with 20 seats. |
| C4-Ta-02 | Positive | Dean 2 | BASELINE | Schedule In Person for Tool 5. | Date 2026-12-22; capacity 15; venue "Room E2.101"; campus "Main Campus"; equipment "Laptops" | Success; shows venue in details page. |
| C4-Ta-03 | Positive | Dean 3 | BASELINE | In Person with only the required venue (no campus, no equipment, no duration, no platform). | venue "Hall A" | Success. |
| C4-Ta-04 | Positive | Dean 1 | BASELINE | Online with only the required link; platform blank; recording No. | link `http://example.edu/meet/x` | Success (http allowed). |
| C4-Ta-05 | Positive | Dean 1 | BASELINE | Session date today. | 2026-12-11 | Success (today allowed); appears in upcoming list. |
| C4-Ta-06 | Positive | Dean 1 | BASELINE | Tool dropdown. | - | Lists the tools that are Approved or Under Review (1-7 at baseline); with H2 the tool of another status is missing from the list. |
| C4-Ta-07 | Positive | Dean 1 | BASELINE | Switch the mode between Online and In Person. | - | Online fields (link, platform, recording) and In Person fields (venue, campus, equipment) show or hide accordingly; only the chosen mode's fields are required. |
| C4-Ta-08 | Negative | Dean 1 | BASELINE | Empty title. | blank | Failure rule (title required). Nothing created. |
| C4-Ta-09 | Negative | Dean 1 | BASELINE | Past date. | 2026-12-10 | Failure rule: date must be today or later. |
| C4-Ta-10 | Negative | Dean 1 | BASELINE | No date. | blank | Failure rule (date required). |
| C4-Ta-11 | Negative | Dean 1 | BASELINE | Capacity blank, 0, -5, 2.5, "abc". | each | Failure rule: whole number greater than 0. |
| C4-Ta-12 | Negative | Dean 1 | BASELINE | Duration 0, -30, "abc", 1.5. | each | Failure rule (duration must be a positive whole number if given). |
| C4-Ta-13 | Negative | Dean 1 | BASELINE | Online with empty meeting link. | blank | Failure rule (meeting link required for Online). |
| C4-Ta-14 | Negative | Dean 1 | BASELINE | Online with invalid link. | `ftp://x`, `meet.example.edu`, `javascript:alert(1)` | Each refused (http/https only). |
| C4-Ta-15 | Negative | Dean 1 | BASELINE | In Person with empty venue. | blank | Failure rule (venue required). |
| C4-Ta-16 | Negative | Dean 1 | BASELINE | No mode chosen. | none | Failure rule: choose Online or In Person. |
| C4-Ta-17 | Negative | Dean 1 | BASELINE | Forge a tool whose status is not Approved/Under Review (H2) or nonexistent tool 99. | tool 99 | Failure rule; nothing created. |
| C4-Ta-18 | Negative | Dean 1 | BASELINE | Forge mode "Hybrid". | - | Failure rule (Online or In Person only). |
| C4-Ta-19 | Boundary | Dean 1 | BASELINE | Title of 150 / 151 characters. | - | 150 succeeds; 151 fails (max 150). |
| C4-Ta-20 | Boundary | Dean 1 | BASELINE | Capacity 1 and a very large value (2147483647 and 2147483648). | - | 1 succeeds; max int succeeds or gives a clear limit message; overflow value fails with a message, not a server error. |
| C4-Ta-21 | Boundary | Dean 1 | BASELINE | Duration 1 minute; 0 minutes. | - | 1 succeeds; 0 fails. |
| C4-Ta-22 | Boundary | Dean 1 | BASELINE | Date tomorrow and far future (2030-01-01). | - | Both succeed. |
| C4-Ta-23 | Authorization | Instructor 4, TA 8, Management 11, Reviewer 13, Admin 18 | Logged in | Look for Schedule training; open its URL directly. | - | No link; Access denied (Admin 18 too). |
| C4-Ta-24 | Authorization | Signed out | - | Schedule URL. | - | Redirected to Login. |
| C4-Ta-25 | Authorization | Dean 15 (Dean of Applied Arts) | BASELINE | Schedule training. | - | Allowed (any dean); the tool list is the same. |
| C4-Ta-26 | State / workflow | Dean 1 | After C4-Ta-01 | Submit the same form twice (double-click or Back and resubmit). | - | Either one session is created, or both are allowed as separate sessions without error; no server error. Record the behaviour (see assumptions). |
| C4-Ta-27 | Data integrity | Dean 1 | After C4-Ta-01 | Check Training_Session and Online_Training. | - | One Training_Session row (status Scheduled, tool 1, capacity 20, duration 60, trainer text) and one Online_Training row (platform Teams, link, recording 1); no In_Person_Training row. |
| C4-Ta-28 | Data integrity | Dean 1 | After a failing case | Check the tables. | - | No new rows. |
| C4-Ta-29 | Integration | Dean 1 | After C4-Ta-01 | As Instructor 4, Training > Upcoming sessions > Tool 1. | - | The new session is listed with 20 seats left. |

### T-b - Academic members can view the upcoming training sessions of a tool

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-Tb-01 | Positive | Instructor 4 | BASELINE | Sidebar Training > Upcoming sessions. Pick Tool 3. | - | Lists Session 5 "Notebook AI Assistant Introduction": date 2026-12-15, mode Online, trainer Dr. Sara Eid, 9 seats left (capacity 10, 1 registered). |
| C4-Tb-02 | Positive | Instructor 4 | BASELINE | Pick Tool 5 then Tool 7. | - | Tool 5: Session 6 (2026-12-20, In Person, Dr. Dina Wahba, 12 seats). Tool 7: Session 7 (2027-02-20, Online, Dr. Rania Mostafa, 20 seats). |
| C4-Tb-03 | Positive | Instructor 4 | BASELINE | Pick Tool 1 (only session 1: past and full). | - | Empty-state message "no upcoming sessions". Session 1 is not listed because its date has passed. |
| C4-Tb-04 | Positive | Instructor 4 | BASELINE | Pick Tool 4 (Session 3, 2026-12-09, Scheduled but past), Tool 2, Tool 6 (Completed sessions in the past). | - | Empty-state for each; past and Completed sessions are not shown. |
| C4-Tb-05 | Positive | Each of Dean 1, Instructor 5, TA 8, TA 17, Management 11, Reviewer 13, Admin 18 | BASELINE | Training > Upcoming sessions > Tool 3. | - | Every signed-in member, including System Admin 18, sees the sidebar link and the same session list. |
| C4-Tb-06 | Positive | Instructor 4 | Session full (prep: register enough members to fill Session 5, capacity 10; or schedule a session with capacity 1 and register one member) | Open the upcoming list. | - | The full session shows "Full" and no Register button; remaining seats 0. |
| C4-Tb-07 | Positive | Instructor 4 | BASELINE | Open the details page of Session 5. | - | Shows title, topic, description ("Setting up the assistant in notebooks"), trainer, date, duration, mode, meeting link `https://example.edu/meet/notebook-ai` (Online), platform Zoom, remaining seats. No attendee list for non-deans. |
| C4-Tb-08 | Positive | Instructor 4 | BASELINE | Open the details page of Session 6. | - | Shows venue Room B1.305, campus Main Campus, equipment (In Person), no meeting link. |
| C4-Tb-09 | Positive | Dean 1 | BASELINE | Open the details page of Session 5. | - | Deans also see the attendee list: Sara Eid (14). Instructor 4, TA 8 and Admin 18 do not see it. |
| C4-Tb-10 | Positive | Instructor 4 | BASELINE | Check the tool selector. | - | Lists all tools (1-7); selection persists after choosing. |
| C4-Tb-11 | Negative | Instructor 4 | BASELINE | Request the sessions page with a nonexistent tool id. | 99 | Friendly "tool not found" / empty message, no server error. |
| C4-Tb-12 | Negative | Instructor 4 | BASELINE | Open the details page of a nonexistent session. | 999 | Not-found message. |
| C4-Tb-13 | Negative | Instructor 4 | BASELINE | Open details of past Session 1 by URL. | Session 1 | Details page opens (or a clear "past session" message); no Register button. Attendee list not shown. |
| C4-Tb-14 | Negative | Dean 1 | BASELINE | Dean opens Session 1 details. | - | Attendee list shows 4 Youssef Adel, 5 Rania Mostafa, 9 Salma Ibrahim. |
| C4-Tb-15 | Boundary | Instructor 4 | A session dated today (from C4-Ta-05) | View the list. | - | A session dated today is shown. A session dated yesterday is not. |
| C4-Tb-16 | Boundary | Instructor 4 | Session with exactly 1 seat left | View list. | - | Remaining seats 1 with Register button; after one registration shows "Full". |
| C4-Tb-17 | Authorization | Signed out | - | Open the Upcoming sessions URL. | - | Redirected to Login. |
| C4-Tb-18 | Authorization | Instructor 4 | Logged in | Open the attendee list or schedule URL directly. | - | Access denied for the attendee list data if routed separately; details page itself loads without attendees. |
| C4-Tb-19 | Authorization | Suspended member (System Admin suspends one) | Member logged in before suspension | Reload the page. | - | Signed out with a message. |
| C4-Tb-20 | State / workflow | Instructor 4 | A Scheduled session whose status is later set to Completed or Cancelled (SQL) | Reload the list. | - | The session disappears from upcoming (only Scheduled and date today or later). |
| C4-Tb-21 | Data integrity | Instructor 4 | After registrations | Compare remaining seats with data. | - | Remaining seats = capacity minus Session_Attendance rows for the session (Session 5: 10 - 1 = 9). |
| C4-Tb-22 | Integration | Instructor 4 | Via sidebar | Open Training group. | - | Group "Training" with "Upcoming sessions" and "My trainings" for every role. |

### T-c - Academic members can register for a training session

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-Tc-01 | Positive | Instructor 4 | BASELINE | Training > Upcoming sessions > Tool 3 > Register for Session 5. | - | Success. Remaining seats become 8; the session is shown as registered (Register button replaced by Cancel registration). Appears in My trainings upcoming. |
| C4-Tc-02 | Positive | TA 8 | BASELINE | Register for Session 6. | - | Success; seats 11. |
| C4-Tc-03 | Positive | Dean 1 | BASELINE | Register for Session 7. | - | Success (deans are academic members). |
| C4-Tc-04 | Positive | Management 11, Reviewer 13, Admin 18 | BASELINE | Register for Session 6. | - | Each succeeds (every signed-in member). Seats decrease by 1 each. |
| C4-Tc-05 | Positive | Instructor 4 | BASELINE | Register for the last seat of a session (capacity-1 session with 0 seats left after). | - | Success; the session then shows Full. |
| C4-Tc-06 | Negative | Instructor 14 | BASELINE | Register for Session 5 (already registered, seed attendee 14). | - | The list shows "Registered" instead of the button; forged post refused: already registered. No duplicate row. |
| C4-Tc-07 | Negative | Instructor 4 | After C4-Tc-01 | Register again (Back and resubmit). | - | Refused: already registered; seats unchanged. |
| C4-Tc-08 | Negative | Instructor 8 (TA 8) | BASELINE | Forge a registration for Session 1 (past, full, seed attendees 4, 5, 9). | Session 1 | Refused with reason (session is in the past / full). No change. |
| C4-Tc-09 | Negative | TA 8 | BASELINE | Forge a registration for Session 3 (status Scheduled, date 2026-12-09, past). | Session 3 | Refused: session date has passed. |
| C4-Tc-10 | Negative | TA 8 | BASELINE | Forge registration for Session 2 or 4 (Completed). | - | Refused: session is not Scheduled. |
| C4-Tc-11 | Negative | Member 17 | Session full (see C4-Tb-06) | Forge registration for the full session. | - | Refused: no seats left; try another session. No row created. |
| C4-Tc-12 | Negative | Instructor 4 | BASELINE | Forge registration for session 999. | - | Failure message (session not found). |
| C4-Tc-13 | Negative | Instructor 4 | Full session | Check that the Register button is hidden. | - | Shows "Full" and no Register button. |
| C4-Tc-14 | Boundary | TA 8, then member 17 | Capacity-1 session | TA 8 registers; then member 17 tries. | - | First succeeds, second refused (full). |
| C4-Tc-15 | Boundary | Instructor 4 | Session dated today | Register for a session dated today. | - | Success (not in the past). |
| C4-Tc-16 | Concurrency / boundary | Two members | Capacity-1 session | Both click Register at the same time (two browsers). | - | Exactly one succeeds; the other gets the "Full" failure; Session_Attendance count never exceeds capacity. |
| C4-Tc-17 | Authorization | Signed out | - | POST/GET register URL. | - | Redirected to Login; no registration. |
| C4-Tc-18 | Authorization | Member registering for another member | Instructor 4 | Forge the member id in the post (register member 8). | member 8 | The site registers the logged-in user only (ignores the forged id) or refuses; member 8 is not registered. |
| C4-Tc-19 | State / workflow | Instructor 4 | Registered for Session 5 (C4-Tc-01) | Cancel the registration (Session 5 is 2026-12-15, a future day). | - | Success; seats back to 9; Register button returns; removed from My trainings. |
| C4-Tc-20 | State / workflow | Instructor 4 | After cancelling | Register again. | - | Success (re-registration allowed). |
| C4-Tc-21 | State / workflow | Instructor 4 | Session dated today (registered) | Try to cancel. | - | Refused: cannot cancel on the day of the session; Cancel hidden. |
| C4-Tc-22 | State / workflow | Instructor 4 | Registered for a past session (Session 1, seed) | Try to cancel via forged post. | - | Refused: session already took place; attendance stays. |
| C4-Tc-23 | State / workflow | Instructor 4 | Not registered | Cancel via forged post for Session 6. | - | Failure message (not registered); nothing changes. |
| C4-Tc-24 | State / workflow | Instructor 4 | BASELINE | Register for Session 6 then for Session 5 (same time not relevant). | - | Both allowed (different sessions); My trainings lists both ordered by date. |
| C4-Tc-25 | Data integrity | Instructor 4 | After C4-Tc-01 | Check Session_Attendance. | - | One new row (session 5, member 4); no duplicates (PK). |
| C4-Tc-26 | Data integrity | TA 8 | After a refused case | Check Session_Attendance. | - | No new row. |
| C4-Tc-27 | Data integrity | Instructor 4 | After cancel | Row removed; seats = capacity minus rows. | - | As stated. |
| C4-Tc-28 | Integration | Instructor 4 | After C4-Tc-01 | Training > My trainings. | - | Upcoming registrations lists Session 5 (2026-12-15). Attended past sessions list shows Session 1 and Session 2 (seed attendance). |
| C4-Tc-29 | Integration | Dean 1 | After C4-Tc-01 | Dean opens Session 5 details. | - | Attendee list contains Sara Eid (14) and Youssef Adel (4). |
| C4-Tc-30 | Integration | Instructor 4 | Via sidebar | Reach register through Training > Upcoming sessions > select a tool, not by URL typing. | - | Reachable via the sidebar and tool selector. |

### Cross-cutting and extras

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C4-X-01 | Navigation | Instructor 4 | Logged in | Inspect the sidebar. | - | Groups: Innovation (Register initiative, My initiatives), Training (Upcoming sessions, My trainings), plus existing Instructor groups. No Approvals group. |
| C4-X-02 | Navigation | Dean 1 | Logged in | Inspect the sidebar. | - | Approvals contains Faculty initiatives and Schedule training; Training group visible; no Innovation group. |
| C4-X-03 | Navigation | TA 8, Management 11, Reviewer 13, Admin 18 | Logged in | Inspect the sidebar. | - | Each sees the Training group only for this component (Upcoming sessions, My trainings); no Innovation, no Faculty initiatives/Schedule training. |
| C4-X-04 | Navigation | Instructor 4 | Logged in | Follow every Component 4 link from the sidebar and use the browser back button. | - | Each page loads, has an h1 title, no broken link; messages shown once (no duplicate alert). |
| C4-X-05 | Extra | Instructor 4 | BASELINE | Training > My trainings. | - | Upcoming registrations: none at baseline; attended past sessions: Session 1 (2026-12-02) and Session 2 (2026-10-20); mandatory training still needed for initiatives 4 is a member of: Initiative 1 requirements (LLM tutor training Tool 1, due 2026-12-05; code assistant orientation Tool 2, due 2026-11-30) are shown as satisfied or still needed according to attendance (record result against seed: member 4 attended Sessions 1 and 2, so both appear satisfied), and Initiative 3 has none. |
| C4-X-06 | Extra | TA 8 | BASELINE | My trainings. | - | Attended: Session 2. Mandatory still needed: for Initiative 1 (member 8), the LLM tutor training (Tool 1) is still needed since 8 did not attend Session 1; Initiative 8 requirement (Tool 1, due 2027-01-15) also listed once; non-mandatory requirements are not listed as mandatory. Each needed item links to the Tool's upcoming sessions. |
| C4-X-07 | Extra | Admin 18 | BASELINE | My trainings. | - | Empty states for all three sections; no error. |
| C4-X-08 | Extra | Instructor 14 | BASELINE | My trainings. | - | Attended Session 4 (Completed, past); upcoming registration Session 5 (2026-12-15). |
| C4-X-09 | Extra | Any | Messages | After each success/failure above, check wording. | - | Success contains "successfully"; failures state the reason and the next step; no SQL error text or stack trace is ever shown. |
| C4-X-10 | Security | Any | - | Try posting without the anti-forgery token (all forms in this component). | - | Request is rejected; no state change. |
| C4-X-11 | Security | Any | - | Session expiry: restart the site, reuse an old page and submit. | - | Redirected to Login; no action performed. |
| C4-X-12 | Notification | Instructor 4 | After dean decision on Initiative 1-style flow | My notifications. | - | Exactly one "Approval Decision" notification per decision; opening Home shows the unread count. |

---

## Assumptions / questions

1. Initiative 3 and 8 statuses: this file follows the state after `executions.sql` (3 Approved by Dean 1 in step 5.3; 8 Escalated in 5.4; 4 Approved by Management in 6.2; 2 has milestone 2 Completed). The task text said initiative 3 was Approved and 8 Escalated; `Insertions.sql` alone has 3 as Pending Approval. If only `Insertions.sql` is loaded, adjust the expected values.
2. The "pending list" for deans is empty at baseline, so all dean decision cases first create Pending Approval initiatives through the Instructor cases. Group order matters (I-a, I-d, then I-f).
3. Unmet assessments: "the instructor's unmet assessments for that course". For Instructor 4 and CSEN330 that is assessment 14. For CSEN301 the seed has unmet assessment 7 taught by Instructor 14, so it is assumed not offered to Instructor 4. Assessment 2 belongs to a past offering of CSEN101 and is not offered for the chosen offering.
4. The "cannot decide on own initiative" rule needs a dean who is also an instructor with an offering; the seed has none, so helper H1 is used. The expected message after the refusal ("another authority decides") is recorded as observed behaviour.
5. Empty completion date (C4-Ib-19) and double submission of a scheduled session (C4-Ta-26) are not specified; the expected result is recorded as "either/or, no server error".
6. "10 MB" is taken as 10,485,760 bytes. Link validation accepts only `http://` and `https://` prefixes.
7. Sessions with dates in the past but still status Scheduled (Session 3) are treated as not upcoming and not registerable, per C4-9 and C4-10.
8. "Cancel registration" is refused on the session day and later; a registration for a session on a future day can be cancelled; the day-of boundary uses today's date 2026-12-11.
9. Mandatory training needed (My trainings) is derived from Training_Requirement rows (IsMandatory = 1) of initiatives the member belongs to, minus sessions of that requirement's tool the member attended. Exact wording and satisfaction rules for C4-X-05/06 should be confirmed with the team; the seed results above are inferred (Sessions 1 and 2 are the tools 1 and 2 sessions).
10. Whether the System Admin is considered an "academic member" for training: the specs state every signed-in member including System Admin (C4-9); registration for Admin 18 is therefore expected to succeed.
11. Tool statuses other than Approved/Under Review are not in the seed; helper H2 needs a value allowed by the `tables.sql` check constraint (not verified here).
12. Evidence download visibility for signed-out visitors (C4-Ic-32) is not stated; result is recorded.
13. Dean 15's Faculty initiatives list is assumed empty (Applied Arts has no programs or initiatives).

## Coverage checklist

Types: P positive, N negative/validation, B boundary, A authorization, S state/workflow, I integration, D data integrity. "-" means not applicable.

| Spec | P | N | B | A | S | I | D | Notes |
|---|---|---|---|---|---|---|---|---|
| I-a | Ia-01..07 | Ia-08..22, 31 | Ia-23..30 | Ia-32..34 | Ia-35 | Ia-38, 39 | Ia-36, 37 | |
| I-b | Ib-01..10 | Ib-11..23 | Ib-24..26 | Ib-27..29 | Ib-30, 31 | Ib-34 | Ib-32, 33 | |
| I-c | Ic-01..11 | Ic-12..25 | Ic-26..30 | Ic-31, 32 | Ic-33 | Ic-36 | Ic-34, 35 | |
| I-d | Id-01..03 | Id-04..10 | - (no numeric fields; status thresholds covered in Id-04..06) | Id-11 | Id-12, 13 | Id-15, 16 | Id-14 | |
| I-e | Ie-01..07 | Ie-10, 11 | Ie-08, 09 | Ie-12..14 | Ie-15 | Ie-16 | Ie-17 | |
| I-f | If-01..09 | If-10..20 | If-21..23 | If-24..26 | If-27..30 | If-34, 35 | If-31..33 | |
| T-a | Ta-01..07 | Ta-08..18 | Ta-19..22 | Ta-23..25 | Ta-26 | Ta-29 | Ta-27, 28 | |
| T-b | Tb-01..10 | Tb-11..14 | Tb-15, 16 | Tb-17..19 | Tb-20 | Tb-22 | Tb-21 | |
| T-c | Tc-01..05 | Tc-06..13 | Tc-14..16 | Tc-17, 18 | Tc-19..24 | Tc-28..30 | Tc-25..27 | |
| Cross | X-01..12 (navigation, extras, security) | | | | | | | |
