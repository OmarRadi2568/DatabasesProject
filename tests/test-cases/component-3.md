# GCAIMP Milestone 3 - Component 3 (Curriculum Modification & Approval Workflow) Test Cases

Black-box, derived from the Milestone 3 text (Component 3 specs, notes a-e), the Milestone 2 user stories behind each action (SubmitModificationProposal, ViewProposalStatus, ReviseModificationProposal, ViewPendingProposals, ReviewModificationProposal, ViewFacultyPendingApprovals, DecideOnProposal, ApproveCurriculumVersion, ViewEscalatedItems, MakeUniversityDecision), the confirmed decisions D1-D19 (table at the top of `C3 plan.md`) and the user's later corrections, `tables.sql` limits and the seed data (`Insertions.sql`, `executions.sql`). No implementation code was read.

Spec IDs: the Component 3 text has two groups that both use letters a-e, so IDs are `C3-P-<letter>-<nn>` for "Modification Proposals" (P-a .. P-e) and `C3-A-<letter>-<nn>` for "Approvals" (A-a .. A-d). `C3-X-nn` are cross-cutting cases that belong to no single spec.

Specs covered:
- C3-P-a Instructors can submit a modification proposal.
- C3-P-b Instructors can view the approval history of their proposals.
- C3-P-c Instructors can revise a proposal that was returned for revision.
- C3-P-d Curriculum Reviewers can view the pending proposals of a program.
- C3-P-e Curriculum Reviewers can record their review decision on a proposal.
- C3-A-a Deans can view the proposals and initiatives of their faculty awaiting their decision.
- C3-A-b Deans can approve, reject or return a proposal for revision.
- C3-A-c Deans can approve a curriculum version, making it the active version.
- C3-A-d University Management members can view escalated items and record a university-level decision.

Limits from tables.sql used below: Modification_Proposal Title 150 (required), Rationale 1000, ModificationType 50, CurrentStateSummary 1000, ProposedStateSummary 1000, ProposerID must be an Academic_Instructor, CourseCode (<= 20, must exist), Program + VersionLabel (<= 20) + AcademicYear (<= 50) form a composite FK to Curriculum_Version, AssessmentID must exist, new column RevisedForApprovalID (nullable, FK to Approval_Record). Approval_Record: Decision (<= 50, required), DecisionLevel in Reviewer/Dean/University, Comments <= 1000, exactly one of ProposalID/InitiativeID. Curriculum_Version: VersionStatus in Draft/Active/Archived, ApprovalDate. Faculty has one dean (Faculty.DeanID).

## Decisions applied (replace the old assumptions)

| Decision | Replaces | Effect on this file |
|---|---|---|
| D2 notifications inside the decision transaction | A11 | Every Reviewer, Dean and University decision adds exactly one Notification and one Notification_Recipient (to the proposer, or to the initiative submitter) in the same transaction; if notifying fails the decision is rolled back (rollback rows use fault injection, see "Environment"). |
| D3 comments | A14 | Required for Rejected and Returned for Revision at Reviewer, Dean and University level; optional for Approved. |
| D4 / D5 required fields and type | A3 | Required: Title, Modification type, Program, Curriculum version. Optional: Rationale, both summaries, Course, Assessment. Type is one of Content Update, Semester Change, Course Addition, Prerequisite Change; anything else refused. |
| D6 links | A6 | Course must be in the chosen version; assessment must be the instructor's own, with a missed target, and belong to the chosen course; no assessment without a course. |
| D7 program | - | Only programs of the instructor's own faculty. |
| D8 version | A5 | Only Active or Draft versions; Archived refused with a clear message. |
| D9 My proposals | - | Owner-checked list/history; foreign proposal looks "not found". |
| D10 revise (+ user correction) | A4, A8, A10 | Only the owner revises; repeated edits allowed until a reviewer decides again. At least one of Rationale and Proposed state must be non-blank (both blank refused); a blank field keeps its stored value; a save where neither field changes is refused ("Nothing changed"). |
| D11 routing | - | After any revision the proposal returns to the reviewers, also when the Dean returned it. |
| D12/D13 revised flag, pending | A8, A12 | Awaiting reviewer = no Approval_Record, OR latest record is Returned for Revision AND RevisedForApprovalID = that record's id. Status shown: New or Revised. Returned-but-not-revised is NOT pending. |
| D14 picker | A13 | Reviewer picker lists only programs of the reviewer's faculty. |
| D15 review rule | A13, A15 | Review allowed only while awaiting a reviewer AND program in the reviewer's faculty; self-review block stays. |
| D16 dean list (+ user correction) | A16, A17 | The Dean's pending list AND the Dean's decision use the PROPOSER's faculty (Academic_Member.FacultyID of the proposer; the dean is the member whose Faculty.DeanID matches), not the faculty of the proposal's program. The dean sees proposals whose proposer belongs to that faculty after a reviewer approval. Initiative rows (Pending Approval, same faculty rule) are listed only, as plain rows without a decision link. |
| D17 versions | A20 | Dean must be the dean of the program's faculty; the page lists only Draft versions of the dean's programs. |
| D18 University | A21, A18 | Escalated initiatives only; decisions Approved, Rejected, Returned for Revision; no proposal escalation. |
| D19 navigation | - | Sidebar group per role plus role-based cards on Home. |
| D20 audit log out of scope (user decision) | - | Component 3 actions do not write Audit_Log rows and the site has no audit-trail page. No case expects an Audit_Log entry or an audit-trail view. Count checks that list Audit_Log among the unchanged tables stay (Audit_Log simply stays unchanged). C3-P-a-43, C3-P-e-35 and C3-A-d-29 are now "no Audit_Log row written" checks; the "Audit_Log +1" expectation was removed from C3-P-e-36, C3-A-b-31, C3-A-d-32 and C3-X-08; the audit-trail wording was also removed from C3-P-b-20 and C3-P-c-03. |
| D21 text columns VARCHAR, Latin text only (user decision) | - | Text columns stay VARCHAR. Quotes and Latin punctuation are saved and shown unchanged (C3-P-a-28). Non-Latin text (for example Arabic) is not supported and has no test case. |

## Baseline (read this first)

Database built with all four scripts in the CLAUDE.md order: tables.sql, procedures.sql, Insertions.sql, executions.sql. The cases start from the POST-executions state (called BASELINE). Restore BASELINE before every group of cases that changes data (rows say "BASELINE" or "continues from C3-..-nn" when they depend on an earlier row). TODAY = the day executions.sql was run (default of SubmissionDate/DecisionDate for the seeded steps 4.9 and 5.2 and for proposal 6).

Member 1 is Active in BASELINE. Member 15 is Active in BASELINE: executions.sql step 8.3 suspends him for the login-refusal demo and then re-activates him (last statement of 8.3), and he is also re-activated in 1.4. Dean 15 rows keep precondition P15 as a safety check: the SA checks member 15's AccountStatus on the Members page and re-activates him if it is not Active. C3-A-a-14 covers the Suspended refusal explicitly, with the SA suspending him first.

State of the Component 3 data in BASELINE:

| Proposal | Proposer | Program (faculty) / version | State in BASELINE |
|---|---|---|---|
| 1 "Add debugging labs to CSEN101" | 4 Youssef Adel | P1 (F1) / V2 2025/2026 (Archived now) | Reviewer 13 Approved 2026-10-12; Dean 1 Approved (5.2, TODAY). Final. |
| 2 "Move Data Structures to semester 3" | 5 Rania Mostafa | P1 (F1) / V2 | Reviewer, Dean, University all Approved (2026). Final. |
| 3 "Add Cybersecurity Fundamentals elective" | 14 Sara Eid | P1 (F1) / V3 2026/2027 | Reviewer 13 Returned for Revision 2026-10-28 (Approval_Record 5, "Explain how this fits PLO4"); revised in 2.9; RevisedForApprovalID = 5. Latest record is the return AND flag = 5, so it is AWAITING REVIEWER, status Revised. |
| 4 "Revise Business Analytics prerequisites" | 7 Dina Wahba | P3 (F3) / V1 2024/2025 | No decision at all: awaiting reviewer, status New. |
| 5 "Redesign the Control Systems lab" | 6 Tarek Salem | P2 (F2) / V1 | Reviewer 14 Approved 2026-09-28; Dean 2 Rejected 2026-10-05 "No budget this year". Final. |
| 6 "Add a networking lab" (CSEN330, assessment 14) | 4 Youssef Adel | P1 (F1) / V3 2026/2027 | Reviewer 13 Approved (4.9, TODAY); awaiting Dean 1. NOT awaiting reviewer. |

Proposer faculties (used by the Dean rules): members 4, 5, 14 = F1; member 6 and 16 = F2; member 7 = F3; no instructor belongs to F4.

Curriculum versions in BASELINE: P1 V1 2023/2024 Archived; P1 V2 2025/2026 Archived (archived by 5.8); P1 V3 2026/2027 Draft (courses CSEN101, MATH101, CSEN201 and CSEN330 placed in 2.8a); P1 V4 2027/2028 Active (created 5.6 from V2: CSEN101, MATH101, CSEN201, CSEN301, CSEN310, CSEN401, CSEN320, plus CSEN330); P2 V1 2024/2025 Active (MATH101, MECH101, MECH201); P3 V1 2024/2025 Active (BINF101, MATH101, BINF201, BINF301); P4 V1 2025/2026 Draft (CSEN310); P5 (BSc Data Science, F1) has no version. Programs by faculty: F1 = P1, P4, P5; F2 = P2; F3 = P3; F4 (Applied Arts, dean member 15) = none.

Assessments that missed their target (the only ones linkable, D6) with the owning instructor and course: 2 (CSEN101, INS4), 14 (CSEN330, INS4), 4 (CSEN201, INS5), 7 (CSEN301, INS14), 10 (BINF201, INS7), 12 (MATH101, INS6). Met-target examples: 1 and 3 (CSEN101, INS4), 8 (CSEN301, INS4 offering), 9 (MECH201, INS6).

Escalated items in BASELINE: Initiative 8 "Auto-Graded Programming Labs" (Faculty 1, submitter 5; escalated by Dean 1, 5.4). Initiative 4 was escalated but decided by member 11 in 6.2. Initiative 3 is Dean-approved (5.3). Initiative 6 is Returned for Revision. Initiative 5 is Draft (faculty 3).

Awaiting a reviewer in BASELINE: proposal 3 (Revised, P1) and proposal 4 (New, P3). Awaiting a Dean in BASELINE: proposal 6 (Dean 1). Dean 2, Dean 3 and Dean 15: nothing.

Notifications in BASELINE already exist for members 4 (decisions from 4.9, 5.2, 7.12) and 6 (6.2), and 7.4 marked one read. Rows therefore assert DELTAS ("N+1" below), never absolute counts.

Environment and accounts (every account has done the forced Welcome2026 -> PW_OK change; member 4 logs in with NewPass2026, 8.4):
- INS4 Youssef Adel (Instructor, F1; programs P1, P4, P5); INS5 Rania Mostafa (F1); INS6 Tarek Salem (F2); INS7 Dina Wahba (F3); INS14 Sara Eid (Instructor + Reviewer, F1); INS16 Heba Lotfy (member 16, F2; Instructor + Reviewer + University Management; scope 'Submit Proposals' granted then revoked in 1.10/1.11).
- REV13 Hassan Ragab (Reviewer, F1); REV14 = member 14 (F1); REV16 = member 16 (F2; picker shows P2 only).
- REV-F3: no seeded reviewer belongs to Faculty 3, so setup S-REV3: SA18 adds a new member in Faculty 3 (becomes member 19) and assigns the Curriculum Reviewer role (C0 flows); the member changes the first password. Used for every P3 / proposal 4 case.
- DEAN1 Mona Farouk (Faculty 1), DEAN2 Karim Nabil (Faculty 2), DEAN3 Hala Samir (Faculty 3), DEAN15 Mahmoud Gaber (dean of Faculty 4 Applied Arts, no programs and no proposers; his own FacultyID is 3; precondition P15).
- UM11 Ahmed Zaki, UM12 Laila Kamal, UM16 = member 16.
- TA8 Omar Fathy, TA9 Salma Ibrahim, SA18 Amr Shawky (System Admin, Admin2026).
- ANON = not logged in.
- Fault injection (FI): rows marked FI need a DBA to make inserts into Notification or Notification_Recipient fail temporarily (for example a temporary trigger that raises an error), then remove it. Tester-only setup; not a site feature.

Common rules (R-a .. R-s, as in general-component.md):
- R-a: every action shows a success banner, or an error banner stating the reason and the step to correct it; nothing changes in the DB on failure (row counts of Modification_Proposal, Approval_Record, Audit_Log, Notification and Notification_Recipient and the Curriculum_Version statuses are unchanged; RevisedForApprovalID is unchanged).
- R-c: pages are reached through sidebar/menu links, Home cards or page links, never by typing a URL (direct URLs only in authorization cases).
- R-d: a user sees only pages and actions of their own role(s); wrong roles get the Access denied page; ANON is redirected to Login and returned after login.
- R-e: the site uses the Milestone 2 procedures/functions (checked by behaviour and DB effect).
- R-s: a Suspended or Deactivated member cannot use any page (see C0-c-09, C0-c-10, C0-c-24); SQL Server text is never shown, only a friendly or generic message (C0-S-19).
- N+1: exactly one new Notification row and one new Notification_Recipient row, addressed to the proposer (proposal decisions) or the submitter (initiative decisions), created together with the decision.

Working names: menu labels are not specified, so rows use working names such as "Proposals > Submit a proposal", "My proposals", "Review > Pending proposals", "Approvals > Pending decisions", "Curriculum versions", "Escalated items". Use the real labels once known. Messages and status labels are asserted by content (reason + correction step; meaning of the status), never by exact text.

Test data conventions: new proposal title `QA Proposal 01`; TXT_N = a text of exactly N characters; 99999 = nonexistent id; type values are exactly Content Update, Semester Change, Course Addition, Prerequisite Change. "RX" = RETURNED-X: INS5 submits `QA Proposal RX` (P1 V4, Rationale "Original rationale", Proposed "Original proposal", no links), REV13 returns it with comment "Add evidence" (it is returned and not yet revised).

---

### C3-P-a - Instructors can submit a modification proposal.
Required (D4): Title, Modification type, Program, Curriculum version. Optional: Rationale, current and proposed summaries, Course, Assessment. The proposer is always the logged-in instructor.
Note (D21, user decision): text columns are VARCHAR, so only Latin text is supported; non-Latin text (for example Arabic) is not supported and is not tested.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-P-a-01 | Positive | INS4 | BASELINE; logged in | Sidebar > Proposals > Submit a proposal; fill every field; submit | Title `QA Proposal 01`, Rationale "Students need more debugging practice", Type Content Update, Current "No debugging lab", Proposed "Weekly debugging lab", Program P1, Version V3/2026/2027, Course CSEN101, Assessment 2 | Success banner naming the new proposal (ID 7) and its title; lands on the proposal history or My proposals; listed with TODAY as submission date and status awaiting reviewer; DB row ProposalID 7, ProposerID 4, AssessmentID 2, RevisedForApprovalID NULL |
| C3-P-a-02 | Positive | INS4 | BASELINE | Submit against the Active version with the missed-target assessment of CSEN330 | `QA Proposal 02`, Content Update, P1, V4/2027/2028, Course CSEN330, Assessment 14 | Success; AssessmentID = 14; the proposal page shows the linked course and assessment |
| C3-P-a-03 | Positive | INS5 | BASELINE | Submit with only the four required fields | `QA Proposal 03`, Semester Change, P1, V4/2027/2028; Rationale, summaries, course, assessment left empty | Success; the optional columns are NULL/empty in DB; pages show them empty or "-" without error |
| C3-P-a-04 | Positive | INS5, INS6, INS7, INS14 (one each) | BASELINE | Each submits one valid proposal with links | INS5: P1 V3, CSEN201, assessment 4; INS6: P2 V1/2024/2025, MATH101, assessment 12; INS7: P3 V1/2024/2025, BINF201, assessment 10; INS14: P1 V4, CSEN301, assessment 7 | Each succeeds with its own new ProposalID; ProposerID equals the logged-in member; each sees only their own proposals in My proposals |
| C3-P-a-05 | Positive | INS16 | BASELINE; member 16 has the Instructor role but the scope 'Submit Proposals' was revoked | Submit a valid proposal for the only program of Faculty 2 | `QA Proposal 05`, Content Update, P2, V1/2024/2025 | Per A2 (access is decided by role): success. If the team decides scopes gate the action, Access denied with an explanation instead (record the decision) |
| C3-P-a-06 | Positive | INS4 | Submit form open | Inspect each dropdown and change selections | - | Program dropdown lists only P1, P4, P5 (own faculty, D7). Version dropdown for P1 lists V3 (Draft) and V4 (Active) with label, year and status; V1 and V2 (Archived) are not offered (D8). Course list shows only the chosen version's courses (V3: CSEN101, MATH101, CSEN201, CSEN330). Assessment list shows only INS4's missed-target assessments of the chosen course (CSEN101: 2; CSEN330: 14; CSEN201 or MATH101: empty); it is empty/disabled while no course is chosen (D6) |
| C3-P-a-07 | Positive | INS4 | BASELINE | Submit against a Draft version (P1 V3) and against Draft P4 V1 with its course; and against Active P1 V4 | `QA 07a` P1 V3; `QA 07b` P4 V1/2025/2026 + CSEN310; `QA 07c` P1 V4 | All three accepted |
| C3-P-a-08 | Positive | INS4 | BASELINE | Open the type dropdown; submit one proposal per type | Content Update, Semester Change, Course Addition, Prerequisite Change | The dropdown offers exactly these four values; all four are accepted and shown as saved |
| C3-P-a-09 | Negative | INS4 | Form open | Leave Title empty; submit | blank | Error: title required, enter a title; no row; other entered values kept |
| C3-P-a-10 | Negative | INS4 | Form open | Whitespace-only Title | `   ` | Treated as empty: error naming the field and the fix; no row |
| C3-P-a-11 | Negative | INS4 | Form open | Modification type missing (placeholder); then tamper to other values | blank; `Other`; `content update`; `Content Update ` (trailing space); TXT_51 | Blank: error choose a type. Tampered values: refused with the list of allowed types (D5); no row |
| C3-P-a-12 | Negative | INS4 | Form open | Program not chosen | blank | Error: choose the program; no row |
| C3-P-a-13 | Negative | INS4 | Form open | Program chosen but version label or academic year missing; version without program (tamper) | P1 + `V3` + year blank; P1 + blank + `2026/2027` | Error: the version must be given completely; no row |
| C3-P-a-14 | Negative | INS4 | Form open | Label/year pair that does not exist for the program (tamper) | P1 + `V2` + `2026/2027`; P1 + `V9` + `2030/2031` | Error: this curriculum version does not exist for the program; choose a listed version; no row |
| C3-P-a-15 | Negative | INS4 | Form open | Tamper to an Archived version (D8) | P1 + V2 + 2025/2026; P1 + V1 + 2023/2024 | Refused: archived versions cannot take proposals, choose an Active or Draft version; no row; no SQL text |
| C3-P-a-16 | Negative | INS4, INS7 | Form open | Tamper to a program of another faculty (D7) | INS4: P2, P3; INS7: P1, P4 | Refused: you can only submit for programs of your own faculty; no row |
| C3-P-a-17 | Negative | INS4 | Form open | Course not in the chosen version (D6) or nonexistent | CSEN301 on P1 V3; CSEN101 on P4 V1; `ZZZ999`; ` csen101 ` | First three refused: the course is not part of this version, choose a listed course; no row. The padded/lower-case code is trimmed and matched or refused clearly; never a SQL error |
| C3-P-a-18 | Negative | INS4 | Form open | Assessment without a course (D6) | P1 V3, Course empty, Assessment 2 | Refused: choose the assessment's course first or remove the assessment; no row |
| C3-P-a-19 | Negative | INS4 | Form open | Assessment that belongs to another course (D6) | P1 V3, Course CSEN101 + Assessment 14 (CSEN330) | Refused: the assessment must belong to the chosen course; no row |
| C3-P-a-20 | Negative | INS4 | Form open | Assessment of another instructor (D6) | P1 V3, Course CSEN201 + Assessment 4 (INS5's) | Refused: you can only link your own assessments; no row |
| C3-P-a-21 | Negative | INS4 | Form open | Own assessment that met its target (D6) | P1 V3, Course CSEN101 + Assessment 3; also Assessment 1 | Refused: only assessments that missed their target can be linked; no row |
| C3-P-a-22 | Negative | INS4 | Form open | Tamper ids | Program 99999, `abc`, -1; Assessment 99999, `abc`, 2.5; Course `ZZZ999` | Error each time: select a valid program/assessment/course or leave the optional field empty; no row; no SQL text |
| C3-P-a-23 | Positive | INS4 | Form open | Leave each optional field empty one at a time (others valid) | Rationale / Current summary / Proposed summary / Course empty (each separately) | Each accepted (D4); empty columns NULL/empty |
| C3-P-a-24 | Boundary | INS4 | Form open | Title exactly 150 and 151 characters (rest valid) | TXT_150 / TXT_151 | 150 accepted and shown completely; 151 rejected naming Title and the limit; no row, no SQL text |
| C3-P-a-25 | Boundary | INS4 | Form open | Rationale, Current summary, Proposed summary at 1000 and 1001 characters (one field per attempt) | TXT_1000 / TXT_1001 | 1000 accepted; 1001 rejected naming the field and limit; no row |
| C3-P-a-26 | Boundary | INS4 | Form open | Title of 1 character; leading/trailing spaces around Title | `A`; `  QA Proposal 26  ` | Both accepted; the padded title is trimmed or stored consistently and shown the same in all lists; no ghost record |
| C3-P-a-27 | Negative | INS4 | Form open | Script/SQL-like text in Title and Rationale | `'; DROP TABLE Modification_Proposal;--`, `<script>alert(1)</script>` | Stored as plain text (HTML-encoded on My proposals, history, reviewer and dean pages) or rejected; no script runs; tables intact |
| C3-P-a-28 | Boundary | INS4 | Form open | Quotes and Latin punctuation in Title, Rationale and Proposed summary | `Students' "rubric"`; `Review: part 1 & 2 (draft) - 50% ok; see "A/B", it's fine!?` | Saved and displayed unchanged (quotes, apostrophes, ampersand, percent, colon, semicolon, slash, brackets, question and exclamation marks) on My proposals, history, reviewer and dean pages; no error, no truncation, no double encoding. Non-Latin text (for example Arabic) is not supported because the columns are VARCHAR (D21, user decision) and is not tested |
| C3-P-a-29 | Authorization | TA8, REV13, DEAN1, UM11, SA18 (one each) | Logged in | Look for "Submit a proposal" in the sidebar and Home cards | - | Link/card absent for every one of these roles (none holds the Instructor role) |
| C3-P-a-30 | Authorization | TA8, REV13, DEAN1, UM11, SA18 | Logged in | Type the Submit-a-proposal URL; force a POST with valid data | valid payload | Access denied page; no row in Modification_Proposal |
| C3-P-a-31 | Authorization | ANON | Not logged in | Type the submit URL; POST directly | - | Redirect to Login; after login as INS4 returned to the form; no row created while ANON |
| C3-P-a-32 | Authorization | INS4 | Logged in | POST the form with a tampered proposer id | ProposerID = 5 | Ignored or refused: the saved ProposerID is 4; INS5's list unchanged |
| C3-P-a-33 | Authorization | INS14, INS16 | Logged in | Compare the sidebar and Home cards | - | INS14: Instructor links (submit, my proposals) AND Reviewer links; no Dean/University/Members links. INS16: Instructor, Reviewer and University links only |
| C3-P-a-34 | State | INS4 | Logged in, form open; SA suspends member 4 meanwhile | Submit the form | valid data | Signed out on this request with a STATUS_OUT_MSG style message; no proposal created. A Deactivated member 4 cannot log in at all (ACCT_BLOCK) |
| C3-P-a-35 | State | INS5 | INS5's first login (MustChangePassword = 1, e.g. freshly seeded) | Try to open the submit page | - | Redirected to Change password; the form only opens after the change |
| C3-P-a-36 | State | INS4 | Form filled | Double-click Submit; then Back and submit again | same data | Exactly one proposal for the double-click. A deliberate second submission with identical data creates a separate proposal (A3: titles are not unique); both appear in My proposals |
| C3-P-a-37 | State | INS4 | Program P5 has no curriculum version | Choose P5 | P5 | Version dropdown shows "no versions for this program" and submit is refused with a message to choose another program or ask a Dean to create a version; no row |
| C3-P-a-38 | State | INS4 | Form open, version chosen for P1 | Change the program to P4 and submit without re-choosing the version (or tamper P1's V3 under P4) | P4 + V3/2026/2027 | Version/course/assessment choices reset or the submit is refused (version does not belong to the program); no row |
| C3-P-a-39 | State | INS4, DEAN1 | Form open with P1 V4 selected; in another session DEAN1 approves P1 V3 (V4 becomes Archived) | Submit the stale form against V4 | V4 | Refused: V4 is archived, choose an Active or Draft version (D8); no row |
| C3-P-a-40 | Integration | INS4 | Logged in | Reach the form only through the sidebar "Proposals > Submit a proposal" and the Home Instructor card (D19); after success follow the link to the history | - | Links work without typing URLs; success page links to the new proposal's history |
| C3-P-a-41 | Integration | INS4, REV13, REV16 | C3-P-a-01 done | REV13: Review > Pending proposals > P1; then REV16 opens her picker | P1 | REV13 sees the new proposal 7 with proposer Youssef Adel, submission date TODAY and status New; REV16 (Faculty 2) has no P1 in her picker and does not see it |
| C3-P-a-42 | Integration | SA18, new member | BASELINE | SA adds a member (C0-b) and registers them as Instructor (C0-e); member logs in (after forced change) | new member in Faculty 1 | The Submit-a-proposal link appears; the program dropdown lists P1, P4, P5; the proposal shows them as proposer |
| C3-P-a-43 | Integration | INS4 | After C3-P-a-01; Audit_Log row count noted before the submission (D20, audit trail out of scope) | Compare the Audit_Log row count before and after the submission; look through the sidebar and Home cards for an audit-trail page | proposal 7 | Audit_Log row count unchanged (the submission writes no Audit_Log row); the site offers no audit-trail page or link to any role |
| C3-P-a-44 | Data integrity | INS4 | After C3-P-a-01 | Check Modification_Proposal | - | One new row: Title, Rationale, type, summaries as typed (trimmed), SubmissionDate TODAY, ProposerID 4, program/version/course/assessment as chosen, RevisedForApprovalID NULL; no Approval_Record for the proposal; other proposals unchanged |
| C3-P-a-45 | Data integrity | INS4 | After every failed case C3-P-a-09..22, 24..25 (151/1001), 30, 31, 39 | Check row counts of Modification_Proposal, Audit_Log, Notification, Notification_Recipient | - | All unchanged; no partial rows |

### C3-P-b - Instructors can view the approval history of their proposals.
Status of a proposal in My proposals is computed from its decisions (D9): awaiting reviewer (New), returned for revision, revised and awaiting reviewer, awaiting dean, approved/final, rejected.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-P-b-01 | Positive | INS4 | BASELINE | Sidebar > Proposals > My proposals | - | Lists exactly proposals 1 and 6 (title, type, course/program, submission date, status); proposal 1 status approved by the Dean (final); proposal 6 status awaiting the Dean; no proposal of another instructor |
| C3-P-b-02 | Positive | INS4 | BASELINE | Open the history of proposal 1 | proposal 1 | Rows in order: Approved / Reviewer / Hassan Ragab / 2026-10-12 / "Fits the program outcomes"; Approved / Dean / Mona Farouk / TODAY / "Approved for the next version" |
| C3-P-b-03 | Positive | INS5 | BASELINE | Open the history of proposal 2 | proposal 2 | Three rows: Reviewer Approved 2026-05-20 (Hassan Ragab), Dean Approved 2026-05-27 (Mona Farouk), University Approved 2026-06-05 (Ahmed Zaki) with comments; status final/approved |
| C3-P-b-04 | Positive | INS6 | BASELINE | Open the history of proposal 5 | proposal 5 | Reviewer Approved 2026-09-28 by Sara Eid "Lab update is justified"; Dean Rejected 2026-10-05 by Karim Nabil "No budget this year"; status rejected |
| C3-P-b-05 | Positive | INS14 | BASELINE | Open My proposals and the history of proposal 3 | proposal 3 | One decision row: Reviewer Returned for Revision 2026-10-28 by Hassan Ragab "Explain how this fits PLO4". Status says the proposal was revised and is awaiting a reviewer again (D12/D13), not "returned"; a Revise action is still offered (D10) |
| C3-P-b-06 | Positive | INS7 | BASELINE | Open the history of proposal 4 | proposal 4 | Friendly empty state ("no decisions yet, waiting for review"), not an error; status awaiting reviewer |
| C3-P-b-07 | Positive | INS4 | A reviewer then the dean decide a new proposal (continues from C3-P-e-02 / C3-A-b-01) | Reload the history | - | New rows appear in decision order (ordered by approval id); each shows level, approver name (not ID only), date, comments |
| C3-P-b-08 | Positive | INS5 | RX returned (not revised); then INS5 revises it (C3-P-c-01) | Open My proposals before and after the revision | RX | Before: status "returned for revision". After: status "revised, awaiting reviewer". The history keeps the single Returned row in both |
| C3-P-b-09 | Positive | INS4 | A reviewer recorded the comment `<b>x</b>` on one of INS4's proposals | Open its history | - | The comment is shown HTML-encoded as text, no markup effect |
| C3-P-b-10 | Negative | INS4 | Logged in | Tamper the proposal id in the history request to another instructor's proposal (owner check, D9) | proposal 2 | "Proposal not found" (identical to a nonexistent id); no data of proposal 2 leaked |
| C3-P-b-11 | Negative | INS4 | Logged in | Tamper the id to nonexistent / non-numeric / empty | 99999, `abc`, blank | Error banner "proposal not found" (or invalid id) and return to My proposals; no crash, no SQL text |
| C3-P-b-12 | Boundary | INS4 | Logged in | Ids 0, -1, 2147483648 | values | Error each time (not found or invalid), no crash |
| C3-P-b-13 | Boundary | INS16 | BASELINE; member 16 has no proposals | Open My proposals | - | Empty-state text with a link to Submit a proposal; no error |
| C3-P-b-14 | Authorization | TA8, REV13, DEAN1, UM11, SA18 | Logged in | Look for My proposals; type the My proposals and history URLs (proposal 1) | proposal 1 | No link; Access denied; no history data shown |
| C3-P-b-15 | Authorization | ANON | - | Type the URLs | - | Redirect to Login; returned after login as an instructor |
| C3-P-b-16 | Authorization | INS14 | BASELINE | Open My proposals as a member who is also a Reviewer | - | Only proposals proposed by member 14 (proposal 3), not the proposals awaiting review |
| C3-P-b-17 | State | INS4 | Member suspended meanwhile | Click a history link | - | Signed out with a STATUS_OUT_MSG style message; no history shown |
| C3-P-b-18 | State | INS4 | Two tabs | Reload history after a decision recorded by someone else | - | New decision appears after reload; no stale error |
| C3-P-b-19 | Integration | INS4 | Logged in | Reach the history from My proposals, the success page of a submission and the Home Instructor card; use the back link | - | Links work; each list row opens that proposal's history |
| C3-P-b-20 | Integration | INS4, REV13, DEAN1 | A new proposal decided by REV13 and DEAN1 | Compare the history with the reviewer's and dean's screens | - | Same decision/comment/date shown to instructor, reviewer and dean |
| C3-P-b-21 | Data integrity | INS4 | After viewing | Compare Approval_Record rows of the proposal with the table | proposal 1 | Same number of rows, order, decider names, dates; opening history and My proposals changes nothing (row counts unchanged) |

### C3-P-c - Instructors can revise a proposal that was returned for revision.
Revisable fields: Rationale and Proposed state summary. Rule (D10 + user correction): at least one of the two must be non-blank (both blank refused); a blank field keeps its stored value; a save where neither field changes is refused ("Nothing changed"). Positive path precondition RX (see conventions). Proposal 3 is already revised in BASELINE (RevisedForApprovalID = 5) but no reviewer has decided again, so INS14 may revise it again (D10).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-P-c-01 | Positive | INS5 | RX returned, not revised | My proposals > the "Revise" action on RX; change Rationale and Proposed state; submit | Rationale "Added the evidence requested", Proposed "Lab 1 and Lab 2" | Success banner naming the proposal; history keeps the Returned decision; stored Rationale/ProposedState updated; RevisedForApprovalID = id of the Returned record |
| C3-P-c-02 | Positive | INS5 | RX returned | Open the Revise form | - | Form shows the current Rationale and Proposed summary (prefilled) and the returning reviewer's comment ("Add evidence") and decision date |
| C3-P-c-03 | Positive | INS5 | After C3-P-c-01 | Check other columns | - | Title, type, current summary, course, program, version, assessment, proposer and SubmissionDate unchanged; Approval_Record count unchanged by the revision; Audit_Log row count unchanged (D20) |
| C3-P-c-04 | Positive | INS4 | Proposal Z reviewer-approved then returned by DEAN1 (continues from C3-A-b-03) | Revise Z | new rationale/proposed text | Success (D11): Z does NOT return to the dean list; it appears in the reviewer pending list for P1 with status Revised |
| C3-P-c-05 | Positive | INS5 | RX returned | Change only Rationale and clear the Proposed field (blank); in another run change only Proposed and clear Rationale | Rationale "New rationale" + Proposed blank; then Rationale blank + Proposed "New proposed" | Accepted; the blank field keeps its stored value ("Original proposal" / "Original rationale"); the changed field is saved |
| C3-P-c-06 | Positive | INS5, REV13 | After C3-P-c-01 | REV13: Review > Pending proposals > P1 | P1 | RX is pending again with its updated data and status Revised; the Returned decision remains in history |
| C3-P-c-07 | Positive | INS5 | Two returned proposals (one not yet revised, one revised and not re-decided) | Open My proposals | - | The "Revise" action appears on both returned proposals (revised-but-not-re-decided included, D10) and on no other proposal |
| C3-P-c-08 | Positive | INS14 | BASELINE (proposal 3 revised, no new decision) | Revise proposal 3 a second time with different text | Rationale "Second revision" | Accepted (D10); values replaced; RevisedForApprovalID still 5; proposal 3 still awaits a reviewer with status Revised; Approval_Record count unchanged |
| C3-P-c-09 | Positive | INS5, REV13 | RX revised (C3-P-c-01), REV13 returns it again with comment "Still thin" | INS5 revises again | new text | Accepted; between the second return and this revision RX is not pending (D13); afterwards RevisedForApprovalID = the second Returned record's id and RX is pending again |
| C3-P-c-10 | Negative | INS5, INS14 | RX returned; proposal 3 in BASELINE | Submit with nothing changed: identical values in both fields; one field identical and the other blank; the exact stored text resubmitted | prefilled values; Rationale = stored + Proposed blank | Refused with "Nothing changed": change the rationale or the proposed state; no change; RevisedForApprovalID unchanged |
| C3-P-c-11 | Negative | INS5 | RX returned | Clear both Rationale and Proposed state; submit | both blank | Refused: fill in at least one of Rationale and Proposed state; no change |
| C3-P-c-12 | Negative | INS5 | RX returned | Whitespace-only values in both fields; whitespace in one field with a changed value in the other | `   ` + `   `; `   ` + "Changed proposed" | Both whitespace: treated as blank, refused as in C3-P-c-11. One whitespace field: treated as blank, the stored value is kept and the other change is saved |
| C3-P-c-13 | Boundary | INS5 | RX returned | Rationale and Proposed state 1000 vs 1001 characters | TXT_1000 / TXT_1001 | 1000 accepted; 1001 rejected naming the field; no change |
| C3-P-c-14 | Negative | INS5 | RX returned | Script/SQL-like text in rationale | `<script>alert(1)</script>` | Stored as text, shown encoded |
| C3-P-c-15 | State | INS4, INS5, INS6, INS7 | BASELINE | Each owner forces Revise for proposals that are not returned: INS4 proposals 1 and 6; INS5 proposal 2; INS6 proposal 5; INS7 proposal 4 | proposals 1, 6, 2, 5, 4 | Refused with a message stating the current state and that only returned proposals can be revised; no change |
| C3-P-c-16 | State | INS14, REV13 | BASELINE; REV13 approves proposal 3 (C3-P-e-01) | INS14 forces Revise on proposal 3 | proposal 3 | Refused: a reviewer has decided again, the proposal is no longer returned; no change |
| C3-P-c-17 | State | INS5 | RX returned, two tabs | Submit different texts in tab 1 and then tab 2; double-click once in tab 1 | different texts | Both accepted in order if the values differ (D10; second overwrites the first, flag unchanged); double-click gives one change; a submission identical to the stored text is refused as "Nothing changed" |
| C3-P-c-18 | State | INS5 | After C3-P-c-01 | Force the revise POST again with the same values | same values | Refused: "Nothing changed"; stored values untouched |
| C3-P-c-19 | Negative | INS5 | Logged in | Tamper proposal id to nonexistent / non-numeric / blank | 99999, `abc`, blank | Error "proposal not found"/invalid; no change |
| C3-P-c-20 | Authorization | INS4, INS14 | RX belongs to INS5 | INS4 and INS14 request or post a revision of RX | RX id | Refused or not found (only the owner can revise, D10); RX unchanged |
| C3-P-c-21 | Authorization | TA8, REV13, DEAN1, UM11, SA18 | Logged in | Look for the Revise link; type the URL; force POST | RX id | No link; Access denied; no change |
| C3-P-c-22 | Authorization | ANON | - | Type the revise URL | - | Redirect to Login |
| C3-P-c-23 | State | INS5 | Member suspended after opening the form | Submit | - | Signed out; no change |
| C3-P-c-24 | Integration | INS5 | RX returned | Reach Revise from My proposals and from the proposal's history page; after success land on the history page | - | Links work without typing URLs; banner shown |
| C3-P-c-25 | Integration | INS5 | REV13 just returned RX | Check the notification list of INS5 (Component 5-a) | - | A decision notification for the return was created together with the decision (D2, N+1); it names the decision |
| C3-P-c-26 | Data integrity | INS5 | After C3-P-c-01 and after failed cases | Check Modification_Proposal, Approval_Record, Audit_Log, Notification | - | Only Rationale, ProposedStateSummary and RevisedForApprovalID of RX changed; Approval_Record and Notification counts unchanged by the revision; failures change nothing |

### C3-P-d - Curriculum Reviewers can view the pending proposals of a program.
Pending = awaiting a reviewer (D13): no Approval_Record, or the latest record is Returned for Revision and RevisedForApprovalID equals that record's id. Status column: New or Revised. The picker lists only programs of the reviewer's faculty (D14): REV13/REV14/INS14 = P1, P4, P5; REV16 = P2; REV-F3 = P3. BASELINE: REV13 P1 = proposal 3 (Revised) only; P4, P5 empty; REV-F3 P3 = proposal 4 (New); REV16 P2 empty.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-P-d-01 | Positive | REV13 | BASELINE | Sidebar > Review > Pending proposals; choose P1 BSc Computer Science | P1 | Exactly one row: proposal 3 (Sara Eid, 2026-10-20, "Add Cybersecurity Fundamentals elective") with status Revised. Proposal 6 (reviewer-approved), 1, 2 are NOT listed |
| C3-P-d-02 | Positive | REV-F3 | BASELINE + S-REV3 | Choose P3 | P3 | Exactly one row: proposal 4 (Dina Wahba, 2026-11-02, "Revise Business Analytics prerequisites") with status New |
| C3-P-d-03 | Positive | REV13, REV16 | BASELINE | REV13 chooses P4 and P5; REV16 chooses P2 | P4, P5 / P2 | Each shows a friendly "no pending proposals for this program" message, no error (proposal 5 is final) |
| C3-P-d-04 | Positive | REV13, REV14, REV16, REV-F3 | BASELINE | Open the program picker of each | - | REV13 and REV14: P1, P4, P5. REV16: P2 only. REV-F3: P3 only. No program of another faculty appears; selection is kept after the table loads |
| C3-P-d-05 | Positive | REV14 | BASELINE | Choose P1 | P1 | Same single row as REV13 (proposal 3, Revised); the proposer's own proposal is listed (self-review is refused only when deciding, C3-P-e-17) |
| C3-P-d-06 | State | REV13 | INS4 submits `QA Proposal 01` for P1 | Reload P1 | P1 | The new proposal appears with proposer Youssef Adel, submission date TODAY and status New, next to proposal 3 (Revised) |
| C3-P-d-07 | State | REV13, INS5 | RX submitted (listed as New), then returned by REV13, then revised | Reload P1 after each step | P1 | After the return: RX disappears (returned but not revised is not pending). After INS5's revision: RX reappears with status Revised. Old return stays in history |
| C3-P-d-08 | State | REV13, DEAN1, INS4 | Proposal Z reviewer-approved (not pending), then DEAN1 returns it, then INS4 revises | Reload P1 | P1 | Z is not listed before the revision; after it Z is listed with status Revised (D11: Dean returns go back to the reviewers) |
| C3-P-d-09 | State | REV13 | After REV13 approves proposal 3 (C3-P-e-01) | Reload P1 | P1 | Proposal 3 is gone; nothing else changes |
| C3-P-d-10 | State | REV13, DEAN1 | continues from C3-A-b-01 | After DEAN1 approves proposal 6, reload P1 | P1 | Proposal 6 never appears (it is not awaiting a reviewer before or after the dean's decision) |
| C3-P-d-11 | Negative | REV13 | Page open | Submit without choosing a program | blank | Error: choose a program; no table |
| C3-P-d-12 | Negative | REV13 | Page open | Tamper the program id to another faculty's program, nonexistent, non-numeric | P3, P2, 99999, `abc` | P3/P2: refused ("not a program of your faculty"), no proposal data shown; others: error "program not found"/invalid; no crash, no SQL text |
| C3-P-d-13 | Boundary | REV13 | Page open | Program ids 0, -1, 2147483648 | values | Error each time; no crash |
| C3-P-d-14 | Authorization | INS4, TA8, DEAN1, UM11, SA18 | Logged in | Look for the pending-proposals link; type the URL | - | No link; Access denied page |
| C3-P-d-15 | Authorization | ANON | - | Type the URL | - | Redirect to Login |
| C3-P-d-16 | Authorization | INS14, INS16 | BASELINE | Open the page | - | Allowed through the Reviewer role; INS14 picker P1, P4, P5 and sees proposal 3; INS16 picker P2 only |
| C3-P-d-17 | State | REV13 | Suspended meanwhile (SA) | Click a link | - | Signed out; no data |
| C3-P-d-18 | State | INS14, REV13 | BASELINE | INS14 revises proposal 3 twice (C3-P-c-08), then reload P1 | P1 | Proposal 3 is still listed once with status Revised |
| C3-P-d-19 | Integration | REV13 | Logged in | Row action "Review" (or the row title) on proposal 3; reach the page also from the Home Reviewer card (D19) | - | Opens the review form of that proposal (C3-P-e); no URL typing |
| C3-P-d-20 | Integration | REV13, INS14 | - | Compare proposer names/dates with INS14's My proposals | proposal 3 | Same title, proposer and date |
| C3-P-d-21 | Data integrity | REV13 | - | Compare with DB (proposals of the program with the D13 rule) | P1, P4, P5 | Table content equals the DB set; viewing changes no row |

### C3-P-e - Curriculum Reviewers can record their review decision on a proposal.
Allowed only while the proposal is awaiting a reviewer (D13) and its program is in the reviewer's faculty (D15); a reviewer cannot review their own proposal. Comments required for Rejected and Returned for Revision (D3).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-P-e-01 | Positive | REV13 | BASELINE | Review > Pending proposals > P1 > Review on proposal 3; choose Approved; comment; submit | Approved, "Now explains PLO4" | Success banner naming proposal 3 and the decision; Approval_Record (Approved, Reviewer, Decider 13, Proposal 3, comment, TODAY); N+1 for member 14; proposal 3 leaves the reviewer list and appears for DEAN1 |
| C3-P-e-02 | Positive | REV14 | New proposal `QA Proposal 02e` by INS4 (P1) | Choose Rejected with a comment | Rejected, "Out of scope for the program" | Success; Approval_Record Rejected/Reviewer/14; N+1 for member 4; proposal does not go to the dean; INS4's history shows the rejection |
| C3-P-e-03 | Positive | REV13 | RX submitted by INS5 | Choose Returned for Revision with a comment | Returned for Revision, "Add evidence" | Success; N+1 for member 5; RX is returned for INS5 with the comment shown; it leaves the reviewer list until revised |
| C3-P-e-04 | Positive | REV13 | New P1 proposal | Approve with an empty comment | blank | Accepted (comment optional for Approved, D3); Comments NULL/empty; N+1 |
| C3-P-e-05 | Positive | REV16 | INS6 submitted a P2 proposal (C3-P-a-04) | REV16: picker P2 > Review; Approved | Approved | Success; decider 16 recorded; proposal moves to DEAN2 |
| C3-P-e-06 | Positive | REV-F3 | S-REV3; proposal 4 has no decision | Pending proposals > P3 > Review on proposal 4; Approved with a comment | Approved, "Meets the PLO needs" | Success; Approval_Record (Reviewer, decider 19, proposal 4); N+1 for member 7; proposal 4 now appears for DEAN3 (C3-A-a-04) |
| C3-P-e-07 | Positive | REV13 | C3-P-c-09 done (RX revised after a second return) | Review RX again | Approved | Allowed; a second Reviewer row exists for RX; history shows both cycles |
| C3-P-e-08 | Positive | REV13 | Review form open | Inspect | - | Shows title, proposer, rationale, current/proposed state, linked assessment/course/program/version (read-only), the history so far, and the three decision options only |
| C3-P-e-09 | Negative | REV13 | Form open | Submit without choosing a decision | none | Error: choose a decision; no row |
| C3-P-e-10 | Negative | REV13 | Form open | Tamper decision value | `Maybe`, blank, `approved`, `Dean Approved`, `Escalated` | Error: decision must be Approved, Rejected or Returned for Revision; no row |
| C3-P-e-11 | Negative | REV13 | Form open | Rejected and Returned for Revision with empty / whitespace comment | blank, `   ` | Error: give the reason so the instructor can act (D3); no row, no notification |
| C3-P-e-12 | Negative | REV13 | - | Tamper proposal id: nonexistent / non-numeric / blank | 99999, `abc`, blank | Error "proposal not found"; no row |
| C3-P-e-13 | Boundary | REV13 | Form open | Comments 1000 vs 1001 characters | TXT_1000 / TXT_1001 | 1000 accepted; 1001 rejected naming the limit; no row |
| C3-P-e-14 | Boundary | REV13 | - | Proposal ids 0, -1, 2147483648 | values | Error each time; no crash |
| C3-P-e-15 | Negative | REV13 | - | Script/SQL text in comments | `<script>alert(1)</script>`, `'; --` | Stored as text; shown encoded on all pages |
| C3-P-e-16 | Authorization | REV13 | Tamper the form | Submit another reviewer's id | ReviewerID 14 | Ignored: decider recorded is 13 (session); or request refused |
| C3-P-e-17 | State | REV14 | BASELINE | Review proposal 3 (REV14 is its proposer) | Approved | Refused: a reviewer cannot review their own proposal; no row |
| C3-P-e-18 | State | REV16 | REV16 submitted a P2 proposal as instructor | Review it | Approved | Refused for the same reason as C3-P-e-17 |
| C3-P-e-19 | State | REV14 | BASELINE | Review proposal 6 (already reviewer-approved by REV13) | Approved | Refused: not awaiting a reviewer (state named, waiting for the dean); no second reviewer row |
| C3-P-e-20 | State | REV13 | BASELINE | Review proposals 1 (Dean approved), 2 (all approved), 5 (Dean rejected) via tamper | proposals 1, 2, 5 | Refused with the state named; no row |
| C3-P-e-21 | State | REV13 | RX returned and not yet revised | Review RX again | Approved | Refused: returned and waiting for the instructor's revision (D13); no row |
| C3-P-e-22 | State | REV13 | BASELINE | Review proposal 4 (P3, Faculty 3) | Approved | Refused (D15): the proposal's program is not in your faculty; no row; no notification |
| C3-P-e-23 | State | REV16, REV-F3 | BASELINE | REV16 reviews proposal 3 (P1); REV-F3 reviews proposal 3 | Approved | Both refused (D15, other faculty); no row |
| C3-P-e-24 | State | REV13 | INS6 submitted a P2 proposal; BASELINE proposal 5 is P2 | REV13 reviews the P2 proposal | Approved | Refused (D15): program not in your faculty. Seed proposal 5 (reviewed by member 14 in seed data) is also refused (final anyway) |
| C3-P-e-25 | State | REV13 | Review form open in two tabs | Submit in both tabs (and double-click once) | Approved twice | One Approval_Record row; the second submission refused with the state message; one notification only |
| C3-P-e-26 | State | REV13, REV14 | Both open the same new proposal | REV13 approves; REV14 then returns it | - | REV14's attempt refused (no longer awaiting a reviewer); one reviewer row |
| C3-P-e-27 | State | REV13 | Proposal Z returned by the Dean, not yet revised; then revised | Review Z before, then after the revision | Approved | Before: refused (not awaiting a reviewer). After INS4's revision: accepted (D11/D13) and a new Reviewer row follows the Dean's return |
| C3-P-e-28 | State | REV13 | Suspended after opening the form | Submit | - | Signed out; no row |
| C3-P-e-29 | Authorization | INS4, TA8, DEAN1, UM11, SA18 | Logged in | Look for the review link; type the review URL; force POST with valid data | proposal 3 | No link; Access denied; no Approval_Record row |
| C3-P-e-30 | Authorization | ANON | - | Type the URL / POST | - | Redirect to Login; no row |
| C3-P-e-31 | Integration | REV13, INS14 | After C3-P-e-01 | Check the proposer's notifications | proposal 3 | Notification exists for member 14 naming the Approved decision (D2); created in the same transaction as the decision; it can be marked read (Component 5) |
| C3-P-e-32 | Integration | REV13, INS5 | After C3-P-e-03 | Check the proposer's notification for Rejected / Returned decisions | - | N+1 for the proposer each time; the text names the decision and the reviewer's comment where shown |
| C3-P-e-33 | Integration | REV13 | FI: inserts into Notification_Recipient fail | Review a new proposal; submit Approved | Approved | Failure banner (generic, no SQL text, with a step to try again); NO Approval_Record row, NO Notification row; the proposal is still awaiting a reviewer (decision rolled back, D2). After removing the fault the same action succeeds |
| C3-P-e-34 | Integration | REV13, DEAN1 | After C3-P-e-01 | DEAN1 opens pending decisions | - | Proposal 3 listed with proposer Sara Eid (proposer's faculty F1; see C3-A-a-03) |
| C3-P-e-35 | Integration | REV13 | After a decision (for example C3-P-e-01); Audit_Log row count noted before the decision (D20, audit trail out of scope) | Open the pending list; compare the Audit_Log row count before and after the decision | - | The proposal's state changes in the list; Audit_Log row count unchanged (the decision writes no Audit_Log row); the site offers no audit-trail page |
| C3-P-e-36 | Data integrity | REV13 | After C3-P-e-01 | Check DB | - | Exactly one new Approval_Record (Level Reviewer, ProposalID 3, InitiativeID NULL); one Notification and one Notification_Recipient (member 14); RevisedForApprovalID of proposal 3 still 5; no other proposal changed |
| C3-P-e-37 | Data integrity | REV13 | After the failed cases C3-P-e-09..12, 17..24, 33 | Compare counts | - | Approval_Record, Audit_Log, Notification, Notification_Recipient row counts unchanged |

### C3-A-a - Deans can view the proposals and initiatives of their faculty awaiting their decision.
Items awaiting the Dean (D16, as corrected): proposals whose PROPOSER belongs to the dean's faculty (Academic_Member.FacultyID of the proposer; the dean is the member whose Faculty.DeanID matches) that have a Reviewer Approved and no Dean decision after it, plus initiatives of the faculty with status Pending Approval. The faculty of the proposal's program is not used. Initiative rows are listed only (plain rows, no decision link; no dead link). Dean 15 = dean of Faculty 4 (no members who propose), not his own FacultyID 3.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-A-a-01 | Positive | DEAN1 | BASELINE | Sidebar > Approvals > Pending decisions | - | Table with item type, item ID, title, submitter, submission date; exactly one row: Proposal 6 "Add a networking lab", Youssef Adel (proposer in Faculty 1), TODAY. Initiatives 3 (approved), 8 (escalated), 6 (returned) and proposals 3 (awaiting reviewer), 1, 2 not listed |
| C3-A-a-02 | Positive | DEAN2, DEAN3, DEAN15 | BASELINE, P15 | Open the page | - | Friendly "nothing awaits your decision" message for each; no error (proposal 4 has no reviewer decision) |
| C3-A-a-03 | Positive | DEAN1 | continues from C3-P-e-01 | Reload | - | Lists proposal 3 (Sara Eid, proposer in Faculty 1) and proposal 6; DEAN2/DEAN3 do not see them |
| C3-A-a-04 | Positive | DEAN3 | continues from C3-P-e-06 | Reload | - | Lists proposal 4 "Revise Business Analytics prerequisites", Dina Wahba (proposer in Faculty 3), 2026-11-02; DEAN1 and DEAN2 do not see it |
| C3-A-a-05 | Positive | DEAN3, INS7 | BASELINE | INS7 requests approval for draft Initiative 5 (Component 4-d); DEAN3 reloads | initiative 5 | List shows an Initiative row: Initiative 5 "Case-Based Learning in Enterprise Systems", Dina Wahba, date, with a type label; it is a plain row without a decision link, and no dead link or error appears |
| C3-A-a-06 | Positive | DEAN1 | A reviewer approves a new P1 proposal by an F1 instructor | Reload | - | The new proposal is listed with proposer and date (proposal and initiative rows sorted consistently) |
| C3-A-a-07 | State | DEAN1 | Proposal Z returned by DEAN1, then revised by INS4 | Reload the dean list before and after the revision, and after REV13 approves Z again | - | Z is not on the dean list after the return, nor after the revision (it is back with the reviewers, D11); it is listed again only after a new Reviewer approval |
| C3-A-a-08 | Authorization | DEAN2 | BASELINE | DEAN2 tampers a DeanID/faculty parameter to 1 | DeanID 1 | Ignored: DEAN2 sees only items whose proposer is in Faculty 2 (none); proposal 6 not shown |
| C3-A-a-09 | Authorization | DEAN15 | Proposal 4 reviewer-approved (proposer in Faculty 3), P15 | DEAN15 opens the page | - | Empty: the dean of Faculty 4 sees nothing; no proposer belongs to Faculty 4, and his own member FacultyID (3) is not used |
| C3-A-a-10 | Authorization | INS4, TA8, REV13, UM11, SA18 | Logged in | Look for the link and the Home card; type the URL | - | No link/card; Access denied |
| C3-A-a-11 | Authorization | ANON | - | Type the URL | - | Redirect to Login; return after dean login |
| C3-A-a-12 | State | DEAN1 | SA suspends member 1; DEAN1 has an active session | Click any link | - | Signed out with STATUS_OUT_MSG; then login refused with ACCT_BLOCK until re-activated |
| C3-A-a-13 | State | DEAN1 | Deactivated member 1 | Login | - | Refused with ACCT_BLOCK (Deactivated) |
| C3-A-a-14 | State | DEAN15 | SA suspends member 15 first (BASELINE has him Active) | Login as mahmoud.gaber@giu-demo.edu with the right password | - | Refused with ACCT_BLOCK (Suspended); no page shown. After the SA re-activates him, login works and the Dean links appear |
| C3-A-a-15 | State | DEAN1 | After DEAN1 decides proposal 6 | Reload | - | Row disappears; empty message shown |
| C3-A-a-16 | State | DEAN1 | Reviewer returns/rejects a proposal instead of approving | Reload | - | Item never appears for the dean |
| C3-A-a-17 | Negative | DEAN1 | List open in two tabs; proposal decided in the other tab | Open the row in the stale tab | - | Message: "already decided"; return to list; no error page |
| C3-A-a-18 | Integration | DEAN1 | Logged in | Click the Proposal row; reach the page also from the Home Dean card (D19) | proposal 6 | Opens the decision form for proposal 6 (C3-A-b) |
| C3-A-a-19 | Integration | DEAN3 | Initiative row (C3-A-a-05) | Inspect the Initiative row | initiative 5 | Shown as a listed item only: no decision link, nothing clickable that leads to an error page |
| C3-A-a-20 | Integration | DEAN1 | - | Compare submitter name/date with INS4's My proposals and the reviewer's history | proposal 6 | Identical data |
| C3-A-a-21 | Data integrity | DEAN1 | - | Compare list with DB (reviewer-approved, dean-undecided proposals whose proposer's FacultyID is 1 + Pending Approval initiatives of Faculty 1) | - | Same set; viewing changes nothing |

### C3-A-b - Deans can approve, reject or return a proposal for revision.
Comments required for Rejected and Returned for Revision (D3). A Dean's Return goes back to the reviewers after revision (D11). The dean may decide only proposals whose proposer belongs to the dean's faculty (Faculty.DeanID = dean; faculty = the proposer's Academic_Member.FacultyID). Every decision notifies the proposer in the same transaction (D2).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-A-b-01 | Positive | DEAN1 | BASELINE | Pending decisions > Proposal 6; choose Approved; comment; submit | Approved, "Approved for version V3" | Success banner naming the proposal and decision; Approval_Record (Approved, Dean, Decider 1, Proposal 6, comment, TODAY); N+1 for member 4; row leaves the pending list; INS4's history shows it |
| C3-A-b-02 | Positive | DEAN3 | continues from C3-P-e-06 | Reject with a comment | Rejected, "Needs a statistics prerequisite proposal first" | Success; Approval_Record Rejected/Dean/3 on proposal 4; N+1 for member 7; INS7's history shows Reviewer Approved then Dean Rejected |
| C3-A-b-03 | Positive | DEAN1 | A reviewer-approved new proposal Z (by INS4) | Return for Revision with a comment | Returned for Revision, "Please add cost estimate" | Success; N+1 for member 4; Z appears as returned for INS4 with the dean's comment (C3-P-c-04); Z is not on the reviewer list until revised |
| C3-A-b-04 | Positive | DEAN1 | A reviewer-approved proposal | Approve with an empty comment | blank | Accepted (D3); Comments empty/NULL; N+1 |
| C3-A-b-05 | Positive | DEAN2 | INS6 (Faculty 2) submits a new P2 proposal, REV16 approves it | Approve | - | Success for the dean of the proposer's faculty |
| C3-A-b-06 | Positive | DEAN1 | Decision form open | Inspect | - | Shows proposal details, the reviewer's decision and comment, and exactly the options Approved, Rejected, Returned for Revision |
| C3-A-b-07 | Negative | DEAN1 | Form open | Submit without a decision | none | Error: choose a decision; no row |
| C3-A-b-08 | Negative | DEAN1 | Form open | Tamper the decision | `Maybe`, `Escalated`, blank, `approved` | Error: only Approved, Rejected or Returned for Revision; no row |
| C3-A-b-09 | Negative | DEAN1 | Form open | Rejected / Returned for Revision with empty or whitespace comments | blank, `   ` | Error: give the reason so the instructor can act (D3); no row, no notification |
| C3-A-b-10 | Boundary | DEAN1 | Form open | Comments 1000 vs 1001 characters | TXT_1000 / TXT_1001 | 1000 accepted; 1001 rejected naming the limit; no row |
| C3-A-b-11 | Negative | DEAN1 | - | Tamper the proposal id: nonexistent / non-numeric / blank / 0 / -1 / 2147483648 | 99999, `abc`, blank, 0, -1 | Error "proposal not found"; no row, no crash |
| C3-A-b-12 | Negative | DEAN1 | - | Script/SQL text in comments | `<script>x</script>` | Stored as text; shown encoded to instructor/reviewer |
| C3-A-b-13 | Authorization | DEAN2 | BASELINE | DEAN2 forces a decision on proposal 6 (proposer Youssef Adel, Faculty 1) | proposal 6 | Refused: the proposer belongs to another faculty; no row |
| C3-A-b-14 | Authorization | DEAN1 | After C3-P-e-06 | DEAN1 forces a decision on proposal 4 (proposer in Faculty 3, reviewer-approved) and proposal 5 (proposer in Faculty 2) | proposals 4, 5 | Refused (proposer in another faculty); no row |
| C3-A-b-15 | Authorization | DEAN15 | P15; a reviewer-approved proposal exists | DEAN15 forces a decision on proposal 6 or 4 | - | Refused (no proposer belongs to Faculty 4); no row |
| C3-A-b-16 | Authorization | DEAN1 | - | Tamper a DeanID in the request | DeanID 2 | Ignored; decider recorded is 1 (session) |
| C3-A-b-17 | Authorization | INS4, TA8, REV13, UM11, SA18 | Logged in | Look for the decision link; type URL; force POST | proposal 6 | No link; Access denied; no row |
| C3-A-b-18 | Authorization | ANON | - | Type URL / POST | - | Redirect to Login; no row |
| C3-A-b-19 | State | DEAN3 | BASELINE; proposal 4 has no reviewer decision | Force a Dean decision on proposal 4 | Approved | Refused: the reviewer must decide first; no row |
| C3-A-b-20 | State | DEAN1 | BASELINE | Force a decision on proposal 3 (revised, awaiting a reviewer) | Approved | Refused: not yet approved by a reviewer; no row |
| C3-A-b-21 | State | DEAN1, DEAN2 | BASELINE | Force a decision on proposal 1 (already Dean approved), 5 (already Dean rejected), 2 (all approved) by the right dean | proposals 1, 5, 2 | Refused: already decided; state named; no extra row |
| C3-A-b-22 | State | DEAN1 | Proposal 6 decided in tab 1 | Submit the same decision again in tab 2, and a double click | - | One Approval_Record row and one notification; the second attempt refused with "already decided" |
| C3-A-b-23 | State | DEAN1 | Proposal returned by the dean (C3-A-b-03) | Decide it again before the instructor revises | Approved | Refused: waiting for the instructor's revision |
| C3-A-b-24 | State | DEAN1, INS4, REV13 | Z returned by DEAN1 and revised by INS4 | DEAN1 tries to decide Z; then REV13 approves Z; then DEAN1 decides | Approved | First attempt refused (back with the reviewers, D11). After REV13's approval the Dean decision is accepted and a second Dean row exists; history shows both cycles |
| C3-A-b-25 | State | DEAN1 | Suspended after opening the form | Submit | - | Signed out; no row |
| C3-A-b-26 | Integration | DEAN1, INS4 | After C3-A-b-01 | Check INS4's notifications and history | - | Notification for the Approved decision exists for member 4 (D2, N+1), recipient is the proposer only |
| C3-A-b-27 | Integration | DEAN1, INS4 | After C3-A-b-02 / C3-A-b-03 | Check the proposers' notifications | - | Rejected and Returned for Revision decisions each created N+1 naming the decision |
| C3-A-b-28 | Integration | DEAN1 | FI: inserts into Notification_Recipient fail | Decide a reviewer-approved proposal Approved | Approved | Failure banner (generic, with a next step); NO Dean Approval_Record, no Notification; the proposal stays on the dean list; after removing the fault the action succeeds |
| C3-A-b-29 | Integration | DEAN1, UM11 | Proposal approved by the Dean | Check reviewer list, INS4's history, and Escalated items | - | Proposal 6 never appears in reviewer pending; INS4's history shows the Dean row; not in UM Escalated items (proposals are not escalated, D18) |
| C3-A-b-30 | Integration | DEAN1 | Logged in | Reach the form only from the pending list; after success return to the list with a banner | - | Links work; no URL typing |
| C3-A-b-31 | Data integrity | DEAN1 | After C3-A-b-01 | Check DB | - | Exactly one new Approval_Record (Level Dean, ProposalID 6, InitiativeID NULL); one Notification + one Notification_Recipient; proposal row otherwise unchanged; other proposals unchanged |
| C3-A-b-32 | Data integrity | DEAN1 | After the failed cases and C3-A-b-28 | Compare counts | - | Approval_Record, Audit_Log, Notification, Notification_Recipient counts unchanged |

### C3-A-c - Deans can approve a curriculum version, making it the active version.
BASELINE: DEAN1 is dean of Faculty 1 (P1, P4, P5). Drafts in Faculty 1: P1 V3 2026/2027 (4 courses) and P4 V1 2025/2026. Active: P1 V4 2027/2028. Archived: P1 V1, P1 V2. The page lists only Draft versions of the dean's programs (D17); the faculty here is the program's faculty.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-A-c-01 | Positive | DEAN1 | BASELINE | Sidebar > Curriculum versions | - | Lists exactly the Draft versions of Faculty 1: P1 V3 2026/2027 and P4 V1 2025/2026 (label, year, program, status); no Active or Archived version (V4, V2, V1) is offered for approval; no version of P2/P3 |
| C3-A-c-02 | Positive | DEAN1 | BASELINE | Select P1 V3 2026/2027 > Approve version; confirm | P1, V3, 2026/2027 | Success banner; V3 = Active with ApprovalDate TODAY; previous Active V4 = Archived (exactly one Active version for P1); V1, V2 stay Archived; P4's draft unchanged |
| C3-A-c-03 | Positive | DEAN1 | BASELINE | Approve P4 V1 2025/2026 (Draft, no previous Active) | P4, V1, 2025/2026 | Success; Active, ApprovalDate TODAY; no other version of P4 changes |
| C3-A-c-04 | Positive | DEAN1, INS4 | After C3-A-c-02 | Check the Active version across pages | - | The Curriculum versions page no longer lists V3; INS4's submit form offers only V3 (Active); V4 no longer offered (D8) |
| C3-A-c-05 | Positive | DEAN1 | BASELINE (V3 has 4 courses) | Approve V3 | - | Allowed (a draft is approved regardless of size, A5) |
| C3-A-c-06 | Positive | DEAN2, DEAN3 | BASELINE | Open Curriculum versions | - | Only own programs' drafts (none: P2 V1 / P3 V1 are Active); friendly "no draft versions to approve" |
| C3-A-c-07 | Positive | DEAN15 | BASELINE, P15 | Open Curriculum versions | - | Friendly "your faculty has no programs/versions" message; no error |
| C3-A-c-08 | Negative | DEAN1 | Page open | Submit the approve action without selecting a version | blank | Error: select a draft version; no change |
| C3-A-c-09 | Negative | DEAN1 | - | Tamper to a nonexistent version | P1, `V9`, `2030/2031` | Error "version not found"; no change |
| C3-A-c-10 | Negative | DEAN1 | - | Tamper label/year pairs that do not exist together; blank label or year | `V3` + `2025/2026`; `V3` + blank | Error: the version must be fully identified; no change |
| C3-A-c-11 | Negative | DEAN1 | - | Tamper program to nonexistent / non-numeric / blank / 0 / -1 | 99999, `abc`, blank | Error "program not found"; no change |
| C3-A-c-12 | Boundary | DEAN1 | - | Label of 21 characters; year of 51 characters; whitespace-padded values | TXT_21 / TXT_51 / ` V3 ` | Rejected as not found (or trimmed and accepted for the padded value); no SQL error text; no change |
| C3-A-c-13 | Negative | DEAN1 | - | SQL/script text in label | `V3'; DROP TABLE Curriculum_Version;--` | Error "version not found"; tables intact |
| C3-A-c-14 | State | DEAN1 | BASELINE | Tamper to approve an already Active version (P1 V4) | P1, V4, 2027/2028 | Refused: already active; nothing changes (A5: not in the draft list, refusal expected) |
| C3-A-c-15 | State | DEAN1 | BASELINE | Tamper to approve an Archived version (P1 V1, then V2) | P1, V1 / V2 | Refused: archived versions cannot be re-activated; status unchanged |
| C3-A-c-16 | State | DEAN1 | After C3-A-c-02 | Approve V3 again (second tab / double click / Back and resubmit) | V3 | Second attempt refused as already active; V4 not touched again; DB identical to after the first |
| C3-A-c-17 | State | DEAN1 | After C3-A-c-02 | Approve the now-Archived V4 | V4 | Refused (archived) |
| C3-A-c-18 | State | DEAN1 | P1 has two drafts (create another version through the site or DB setup) | Approve each in turn | - | The second approval archives the first one's Active result; exactly one Active remains |
| C3-A-c-19 | State | DEAN1 | Dean suspended meanwhile | Submit | - | Signed out; no change |
| C3-A-c-20 | Authorization | DEAN2 | BASELINE | Tamper to approve P1 V3 (Faculty 1) | P1, V3 | Refused (D17): you are not the dean of this program's faculty; no change |
| C3-A-c-21 | Authorization | DEAN1 | BASELINE | Tamper to approve a version of P2 / P3 | P2 V1 | Refused (other faculty, also already Active); no change |
| C3-A-c-22 | Authorization | DEAN15 | P15 | Tamper to approve P1 V3 | P1 V3 | Refused: not your faculty; no change |
| C3-A-c-23 | Authorization | DEAN2 | BASELINE | Post P1 V3 with a tampered DeanID of 1 | DeanID 1 | Ignored: the session's dean (2) is used; refused as in C3-A-c-20; no change |
| C3-A-c-24 | Authorization | INS4, TA8, REV13, UM11, SA18 | Logged in | Look for Curriculum versions; type URL; force POST | P1 V3 | No link; Access denied; status unchanged |
| C3-A-c-25 | Authorization | ANON | - | Type URL / POST | - | Redirect to Login; no change |
| C3-A-c-26 | Integration | DEAN1 | Logged in | Reach the page from the sidebar and the Home Dean card; after approving, return to the list with the banner | - | Links work; the approved draft leaves the list |
| C3-A-c-27 | Integration | INS4 | After C3-A-c-02 | Submit a proposal against V3, then against V4 | V3; V4 | V3 (Active) accepted; V4 (Archived) refused with the D8 message; earlier proposals still linked to V4/V3 unchanged |
| C3-A-c-28 | Data integrity | DEAN1 | After C3-A-c-02 | Check Curriculum_Version | - | P1 has exactly one Active (V3), ApprovalDate TODAY for V3; V4 Archived (ApprovalDate unchanged); other programs unchanged; no version rows added/deleted; Version_Course unchanged |
| C3-A-c-29 | Data integrity | DEAN1 | After failed cases | Compare all Curriculum_Version rows | - | Identical to before (statuses, dates) |

### C3-A-d - University Management members can view escalated items and record a university-level decision.
BASELINE: the only item awaiting a university decision is Initiative 8 (escalated by Dean 1, 5.4; initiative 4 was decided in 6.2). Per D18 only escalated initiatives are handled; no proposal is escalated. Decisions: Approved, Rejected, Returned for Revision; comments required for the last two (D3). Each decision notifies the submitter in the same transaction (D2).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-A-d-01 | Positive | UM11 | BASELINE | Sidebar > Escalated items | - | Table: item type, item ID, title, faculty, escalation date; exactly one row: Initiative 8 "Auto-Graded Programming Labs", Faculty of Informatics and Computer Science. Initiative 4 not shown; no proposal row |
| C3-A-d-02 | Positive | UM12, UM16 | BASELINE | Open the page | - | Same list for every University Management member |
| C3-A-d-03 | Positive | UM11 | BASELINE | Select Initiative 8; choose Approved; comment; submit | Approved, "Budget approved" | Success banner naming the item and decision; Approval_Record (Approved, University, Decider 11, InitiativeID 8, ProposalID NULL); N+1 for member 5; the item leaves the list; initiative status follows the decision (A6) |
| C3-A-d-04 | Positive | UM12 | Another escalated initiative (DEAN2 escalates one, Component 4-f) | Choose Rejected with a comment | Rejected, "No budget this year" | Success; Approval_Record Rejected/University/12; status Rejected; N+1 for the submitter |
| C3-A-d-05 | Positive | UM11 | An escalated initiative | Choose Returned for Revision with a comment | Returned for Revision, "Add a cost plan" | Success (D18); Approval_Record Returned for Revision/University/11; N+1 for the submitter; initiative shows as returned for the submitter |
| C3-A-d-06 | Positive | UM11 | Decision form open | Inspect the options | - | Exactly Approved, Rejected, Returned for Revision are offered; each succeeds with valid input |
| C3-A-d-07 | Positive | UM11 | After C3-A-d-03 | Reload the list | - | Friendly empty message; no error |
| C3-A-d-08 | Positive | UM16 | BASELINE | UM16 (also Instructor and Reviewer) decides | - | Allowed through the Management role; menu shows Instructor, Reviewer and University links |
| C3-A-d-09 | Negative | UM11 | Decision form open | Submit without a decision | none | Error: choose a decision; no row |
| C3-A-d-10 | Negative | UM11 | - | Tamper decision | `Maybe`, blank, `approved`, `Escalated` | Error: not an allowed decision; no row |
| C3-A-d-11 | Negative | UM11 | - | Rejected and Returned for Revision with empty / whitespace comment | blank, `   ` | Error: give the reason (D3); no row, no notification |
| C3-A-d-12 | Boundary | UM11 | - | Comments 1000 vs 1001 characters | TXT_1000 / TXT_1001 | 1000 accepted; 1001 rejected naming the limit; no row |
| C3-A-d-13 | Negative | UM11 | - | Tamper item id: nonexistent / non-numeric / blank / 0 / -1 / 2147483648 | 99999, `abc`, blank | Error "item not found"; no row, no crash |
| C3-A-d-14 | Negative | UM11 | - | Tamper item type | `Course`, blank, `proposal ` | Error: not a decidable item type; no row |
| C3-A-d-15 | Negative | UM11 | - | Item type does not match the id | type Initiative + id 99999; type Proposal + id 8 | Error: item not found for that type (or not escalated); no row |
| C3-A-d-16 | Negative | UM11 | - | Script/SQL text in comments | `<script>x</script>` | Stored as text, displayed encoded |
| C3-A-d-17 | Authorization | UM11 | - | Tamper the manager id | ManagerID 12 | Ignored: decider is 11 (session) |
| C3-A-d-18 | State | UM11 | BASELINE | Force a decision on an initiative that is not escalated: 3 (Approved), 5 (Draft), 6 (Returned), 1 (In Progress) | initiatives 3, 5, 6, 1 | Refused: item has not been escalated; state named; no row |
| C3-A-d-19 | State | UM11 | BASELINE | Force a decision on Initiative 4 (already decided in 6.2) | initiative 4 | Refused: already decided; no extra row |
| C3-A-d-20 | State | UM11 | BASELINE | Force a decision with type Proposal on proposals 6 (Dean pending), 4 (no decision) and 2 (University approved in seed) | proposals 6, 4, 2 | Refused: proposals are not escalated to the University (D18); no row, no notification |
| C3-A-d-21 | State | UM11, UM12 | Both open Initiative 8 | UM11 approves; then UM12 rejects (and a double click) | - | One Approval_Record and one notification; UM12's attempt refused ("already decided") |
| C3-A-d-22 | State | UM11 | Suspended after opening the form | Submit | - | Signed out; no row |
| C3-A-d-23 | Authorization | INS4, TA8, REV13, DEAN1, SA18 | Logged in | Look for Escalated items; type URL; force POST | initiative 8 | No link; Access denied page; no row. A dean may escalate (C4-f) but cannot decide |
| C3-A-d-24 | Authorization | ANON | - | Type URL / POST | - | Redirect to Login; no row |
| C3-A-d-25 | Authorization | UM16 | BASELINE | Compare the menu of member 16 | - | Links of Instructor, Reviewer and University roles only; no Dean/Members links |
| C3-A-d-26 | Integration | DEAN1, UM11 | A new initiative that DEAN1 escalates (C4-f) | UM11 reloads Escalated items | - | The new item appears with correct faculty and escalation date |
| C3-A-d-27 | Integration | UM11, INS5 | After C3-A-d-03 | INS5 opens My initiatives (C4) and notifications | initiative 8 | New status shown; the decision notification (D2) exists for member 5 only |
| C3-A-d-28 | Integration | UM11 | FI: inserts into Notification_Recipient fail | Decide Initiative 8 Approved | Approved | Failure banner (generic, with a next step); NO University Approval_Record, no Notification; initiative 8 stays escalated; after removing the fault the action succeeds |
| C3-A-d-29 | Integration | UM11 | After C3-A-d-03; Audit_Log row count noted before the decision (D20, audit trail out of scope) | Compare the Audit_Log row count before and after the University decision; look for an audit-trail page | initiative 8 | Audit_Log row count unchanged (the decision writes no Audit_Log row); the site offers no audit-trail page |
| C3-A-d-30 | Integration | UM11 | - | Reach the page and the decision form through sidebar/list links and the Home University card | - | No URL typing needed; banner after success |
| C3-A-d-31 | Integration | UM11, REV13 | After a Dean-approved proposal | Check that proposals never show up for University Management | - | Escalated items lists no proposal in any state |
| C3-A-d-32 | Data integrity | UM11 | After C3-A-d-03 | Check DB | - | One new Approval_Record (Level University, InitiativeID 8, ProposalID NULL, DecisionDate TODAY); one Notification + one Notification_Recipient (member 5); initiative 8 status updated; other items unchanged |
| C3-A-d-33 | Data integrity | UM11 | After failed cases and C3-A-d-28 | Compare counts | - | Approval_Record, Audit_Log, Notification, Notification_Recipient counts and all initiative statuses unchanged |

### C3-X - Cross-cutting cases (all Component 3 pages)
| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C3-X-01 | Authorization | INS4, REV13, DEAN1, UM11, TA8, SA18 | Logged in each | Compare the sidebar with the matrix (D19) | - | INS4: Proposals group (Submit, My proposals). REV13: Review group (Pending proposals). DEAN1: Approvals group (Pending decisions, Curriculum versions). UM11: University group (Escalated items). TA8 and SA18: none of the Component 3 links. No role shows another role's links |
| C3-X-02 | Authorization | all roles | Logged in each | Type the URL of every Component 3 page for every wrong role | URL matrix | Access denied each time; ANON redirected to Login; no data shown; no state change |
| C3-X-03 | State | INS5 | Forced Change password pending (MustChangePassword = 1) | Open any Component 3 URL | - | Redirected to Change password; no Component 3 page shown; sidebar group hidden |
| C3-X-04 | State | Member 4 | SA suspends / deactivates member 4 and in a second run changes the password | Member 4 clicks a link in an open session | - | Signed out with the matching message (STATUS_OUT_MSG / PWCHG_OUT_MSG); no Component 3 data shown |
| C3-X-05 | Negative | any role | Force a database error (see C0-S-19) while submitting a proposal and a decision | Submit | - | Generic database message with a next step; no SQL Server text; no partial rows |
| C3-X-06 | Integration | INS7, REV-F3, DEAN3 | BASELINE + S-REV3 | End to end: INS7 submits `QA Flow` for P3 V1 (course BINF201, assessment 10); REV-F3 approves it; DEAN3 approves it; INS7 opens the history and the notifications | P3 | Proposal moves submit -> reviewer pending (New) -> dean pending -> final; the history shows 2 rows (Reviewer Approved, Dean Approved); it is absent from every pending list at the end; every step via links; two decision notifications for INS7 (N+1 each) |
| C3-X-07 | Integration | INS4, REV13, DEAN1 | BASELINE | Return/revise loop: INS4 submits `QA Loop` (P1 V4); REV13 returns it; INS4 revises; REV13 approves; DEAN1 returns it; INS4 revises; REV13 approves again; DEAN1 approves | P1 | Each step succeeds in order; after each return the proposal is off the pending lists; after each revision it is back on the REVIEWER list with status Revised (never directly on the dean list); history lists all decisions with levels; final only after the last Dean approval; wrong-order attempts refused with state messages; each decision created N+1 |
| C3-X-08 | Data integrity | tester | After C3-X-06 and C3-X-07 | Check Approval_Record, Audit_Log, Notification, Notification_Recipient | - | One Approval_Record row per decision with correct levels/deciders; Audit_Log row count unchanged (D20); Notification and Notification_Recipient counts grew by exactly the number of decisions; no orphan rows; no row with both ProposalID and InitiativeID; RevisedForApprovalID of each revised proposal equals the Returned record it answered |
| C3-X-09 | Negative | any decider | Text-based fields | Enter extremely long input (100,000 characters) in a comment/rationale | long text | Rejected with a length message or request-size message; no crash; nothing stored |
| C3-X-10 | Integration | SA18 | BASELINE | SA registers an existing member as Instructor / Dean / Reviewer / Management (where the site offers it) and the member logs in again | - | The matching Component 3 links appear only after the role exists (role claims rebuilt at login) |
| C3-X-11 | Integration | INS4, REV13, DEAN1, UM11, TA8, SA18, INS16 | Logged in each | Open Home and compare the role cards (D19) | - | INS4: Instructor card; REV13: Reviewer card; DEAN1: Dean card; UM11: University card; INS16: Instructor, Reviewer and University cards; TA8 and SA18: no Component 3 card. Each card opens its role's main page; a count shown on a card equals that page's list size |
| C3-X-12 | Data integrity | REV13, DEAN1, UM11 | FI active for one run per level | Attempt one Reviewer, one Dean and one University decision while notifying fails | - | After the three failed attempts Approval_Record, Notification and Notification_Recipient counts are unchanged (all-or-nothing, D2); after removing the fault each decision succeeds exactly once |

---

## Assumptions / questions (remaining after the decisions)
A1. Decision values for Reviewer and Dean are Approved / Rejected / Returned for Revision (the values in seed Approval_Record). University values are fixed by D18.
A2. Access to Component 3 is decided by the member's role (Instructor, Reviewer, Dean, University Management), not by the access scopes in Member_Access_Scope (test: member 16, C3-P-a-05). Please confirm.
A3. Titles are not unique (no UQ in tables.sql); a double-click must still create only one proposal.
A4. (Closed.) The revise rule is now fixed: at least one of Rationale and Proposed state non-blank, a blank field keeps its stored value, no change at all is refused ("Nothing changed"). See C3-P-c-05, 10, 11, 12.
A5. Approving a Draft version needs no minimum number of courses. D17 only states that the page lists Draft versions; the refusal of Active/Archived versions on tampered requests (C3-A-c-14/15) is an expectation, not a stated decision.
A6. Initiative statuses after a University decision mirror the decision (Approved, Rejected, Returned for Revision).
A7. "Reviewer's faculty" (D14/D15) is taken from Academic_Member.FacultyID of the reviewer; "program's faculty" from Program.FacultyID. Test data: REV13/REV14 = F1, REV16 = F2, REV-F3 = F3.
A8. (Closed.) The Dean's pending list and the Dean's decision both use the proposer's faculty (Academic_Member.FacultyID of the proposer; dean = Faculty.DeanID). In the seed and in all rows D7 makes the proposer's faculty equal to the program's faculty, so no row can separate them; the rows state the proposer's faculty. Curriculum version approval (C3-A-c) still uses the program's faculty (D17).
A9. One decision creates exactly one Notification row with one Notification_Recipient row (the proposer or submitter); the notification text is not specified and is asserted only by naming the decision.
A10. Fault-injection rows (FI) assume the tester can make Notification_Recipient inserts fail temporarily; if not possible, rows C3-P-e-33, C3-A-b-28, C3-A-d-28, C3-X-12 cannot be run.
A11. (Closed.) Member 15 is Active in BASELINE (executions.sql 8.3 re-activates him). Dean 15 rows keep precondition P15 as a safety check only.
A12. Status wording (New / Revised, My proposals statuses), menu labels, banner texts: asserted by meaning only.
A13. Cases that need a state which BASELINE no longer has (a returned proposal, a reviewer-approved proposal in each faculty, a second escalated initiative, REV-F3) create it first through the site with the roles named in the row; restore BASELINE afterwards.
A14. SubmissionDate/DecisionDate use the database date; TODAY means the day executions.sql was run for seeded steps (4.9, 5.2, proposal 6) and the real current date for new actions.
A15. (Closed, user decision D20.) Audit log is out of scope for Component 3: no Audit_Log rows are written by Component 3 actions and there is no audit-trail page. C3-P-a-43, C3-P-e-35 and C3-A-d-29 check exactly that.
A16. (Closed, user decision D21.) Text columns stay VARCHAR; only Latin text is supported. Non-Latin text is not tested (see C3-P-a-28).

## Coverage checklist
Total cases: 277 (C3-P-a 45, C3-P-b 21, C3-P-c 26, C3-P-d 21, C3-P-e 37, C3-A-a 21, C3-A-b 32, C3-A-c 29, C3-A-d 33, C3-X 12).

| Spec | Positive | Negative | Boundary | Authorization | State | Integration | Data integrity |
|---|---|---|---|---|---|---|---|
| C3-P-a | 01-08, 23 | 09-22, 27 | 24-26, 28 | 29-33 | 34-39 | 40-43 | 44, 45 |
| C3-P-b | 01-09 | 10, 11 | 12, 13 | 14-16 | 17, 18 | 19, 20 | 21 |
| C3-P-c | 01-09 | 10-12, 14, 19 | 13 | 20-22 | 15-18, 23 | 24, 25 | 26 |
| C3-P-d | 01-05 | 11, 12 | 13 | 14-16 | 06-10, 17, 18 | 19, 20 | 21 |
| C3-P-e | 01-08 | 09-12, 15 | 13, 14 | 16, 29, 30 | 17-28 | 31-35 | 36, 37 |
| C3-A-a | 01-06 | 17 | n/a (empty states covered in 02) | 08-11 | 07, 12-16 | 18-20 | 21 |
| C3-A-b | 01-06 | 07-09, 11, 12 | 10 | 13-18 | 19-25 | 26-30 | 31, 32 |
| C3-A-c | 01-07 | 08-11, 13 | 12 | 20-25 | 14-19 | 26, 27 | 28, 29 |
| C3-A-d | 01-08 | 09-11, 13-16 | 12 | 17, 23-25 | 18-22 | 26-31 | 32, 33 |
| C3-X | - | 05, 09 | - | 01, 02 | 03, 04 | 06, 07, 10, 11 | 08, 12 |

Every spec has at least one case of each applicable type; Boundary is n/a for C3-A-a (no free input).
