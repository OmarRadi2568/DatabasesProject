# GCAIMP Milestone 3 - Component 5 (Notifications, Accreditation & Dashboards) Test Cases

Black-box, derived from the Milestone 3 text (Component 5 specs and the general notes), the confirmed decisions C5-1 to C5-14 (`plan.md`, section "Component 5 plan"), `tables.sql` limits and the seed data (`Insertions.sql`, `executions.sql`, `GCAIMP test members.txt`). No implementation code was read.

Spec IDs: `C5-N-a..c` (Notifications), `C5-A-a..b` (Accreditation), `C5-D-a..c` (Dashboards and Reporting), `C5-X-nn` (cross-cutting).

Specs covered:
- C5-N-a Academic members receive a notification when a decision is made on their proposal or initiative.
- C5-N-b University Management members can broadcast an announcement to all members of a role.
- C5-N-c Academic members can view their notifications and mark a notification as read.
- C5-A-a Curriculum Reviewers can open an accreditation review for a program.
- C5-A-b Curriculum Reviewers can update the status and decision of an accreditation review.
- C5-D-a Deans can view the dashboard of their faculty for a semester.
- C5-D-b University Management members can view the university-wide dashboard for a semester.
- C5-D-c University Management members can view how widely each tool has been adopted.

Limits from tables.sql used below: Notification.MessageContent VARCHAR(1000) NOT NULL, Urgency VARCHAR(50), Category VARCHAR(50); Notification_Recipient PK (NotificationID, MemberID), ReadStatus BIT default 0; Accreditation_Review: AccreditingBody VARCHAR(150) NOT NULL, ReviewType 50, ReviewCycle 50, ReviewStatus 50 default 'Open', Decision 50 NULL, SubmissionDate DATE NULL, NextReviewDue DATE NULL, ProgramID FK NOT NULL; Review_Mapping PK (ReviewID, MappingID) (no duplicate attachment); Semester (6 rows after executions.sql 1.16); Faculty.DeanID unique per faculty.

## Decisions applied

| Decision | Spec | Effect on this file |
|---|---|---|
| C5-1 | N-a | Dean decisions on initiatives and the escalation notify the submitter inside the same transaction; failed notification rolls the decision back. Rows that need an initiative decision page are marked "needs Component 4 page (or direct procedure call)". |
| C5-2 | all | The success messages of broadcast, mark-as-read and notify contain the word "successfully"; the site shows them as green success alerts. |
| C5-3 | N-b | Management-only form: message required, max 1000 chars; Urgency Low/Normal/High; Category Announcement/Training/Accreditation/Deadline/General; Target role: 5 roles (Dean, Instructor, Teaching Assistant, University Management, Curriculum Reviewer). |
| C5-4 | N-c | Page for every signed-in member: newest first, All/Unread tabs, Mark as read per row, Mark all as read (reports how many), plain sidebar link (no badge), Home card "Notifications (N unread)". |
| C5-5 | A-a/b | Reviewers see, open and update reviews of programs of their own faculty only. |
| C5-6 | A-a/b | Fixed dropdowns: Status Open / Under Review / Submitted / Completed; Decision (none) / Accredited / Accredited with Conditions / Not Accredited / Deferred; Review type Program Accreditation / Interim Review; Cycle Annual / 5 years / 6 years. |
| C5-7 | A-b | Decision only with status Completed, and Completed requires a decision. Submitted, Under Review and Completed need a submission date that is not in the future. A Completed review is final. |
| C5-8 | A-a | Accrediting body required, max 150. Next review due must be after today. |
| C5-9 | extras | Review page: "Attach approved mappings" and a read-only accreditation pack. |
| C5-10 | D-a | Dean dashboard for the Dean's own faculty: faculty dashboard tiles plus average approval turnaround. |
| C5-11 | D-b/c | University dashboard: per-faculty rows with a totals row, accreditation overview, initiative stats by type. Tool adoption on its own page as a table with bars. |
| C5-12 | D-a/b | Semester picker lists every semester and starts on the current one. |
| C5-13 | all | Role-based sidebar groups, wrong role -> Access denied, signed out -> Login, success/failure messages with reason and fix. |

## Baseline (read this first)

Database built with the four scripts in the CLAUDE.md order (tables, procedures, Insertions, executions). Cases start from the post-executions state (BASELINE). Restore BASELINE before every group of cases that changes data (rows say "BASELINE" or "continues from ..."). TODAY = 2026-12-11. Current semester = Winter 2026/2027 (Semester 5, ends 2027-01-31). Semesters: 1 Winter 2024/2025, 2 Spring 2024/2025, 3 Winter 2025/2026, 4 Spring 2025/2026, 5 Winter 2026/2027, 6 Spring 2026/2027.

Counts of notifications are asserted as DELTAS ("U+1"), never absolute, because executions.sql creates notifications for several members (decisions 4.9, 5.2, 7.12; overdue alerts 5.11, 7.13; accreditation deadline 7.14; the instructor broadcast 6.11). Known seed notifications (Insertions.sql): member 4 has N1 (read in 7.4), N4 and N5 unread; member 5 has N2 (read), N4 (unread), N5 (read); member 8 has N1 unread; member 9 has N2, N4 read; member 13 has N3 and N5 unread; member 1 has N3 read, N5 unread.

Accreditation reviews in BASELINE:

| Review | Program (faculty) | Body | Type / Cycle | Status | Decision | Submitted | Next due | Attached (mappings / assessments / evidence) |
|---|---|---|---|---|---|---|---|---|
| 1 | P1 BSc Computer Science (F1) | ABET | Interim Review / Annual | Completed | Accredited | 2024-02-01 | 2025-12-01 | none |
| 2 | P1 (F1) | ABET | Program Accreditation / 6 years | Submitted | none | 2026-03-01 | 2026-12-15 | 7 / 4 / 4 |
| 3 | P2 BSc Mechatronics (F2) | ASIIN | Program Accreditation / 5 years | Under Review | none | 2026-10-01 | 2027-03-01 | 2 / 1 / 0 |
| 4 | P3 BSc Business Informatics (F3) | ACBSP | Program Accreditation / 6 years | Open | none | none | 2027-06-30 | none |
| 5 | P4 MSc Artificial Intelligence (F1) | ABET | Program Accreditation / 6 years | Submitted | none | 2026-11-20 | 2027-09-01 | 1 / 1 / 1 |

Programs by faculty: F1 = P1, P4, P5 (BSc Data Science, no review); F2 = P2; F3 = P3; F4 (Applied Arts, dean member 15) = none. Approved mappings of P3: mapping 12 (mapping 13 is Pending). Approved mappings of P5: none.

Proposal/initiative state in BASELINE (from Component 3): proposal 3 (proposer 14, F1) and proposal 4 (proposer 7, F3) await a reviewer; proposal 6 (proposer 4) awaits Dean 1; initiative 8 (submitter 5) is Escalated and awaits University Management; Initiative 5 (submitter 7) is Draft; Initiative 6 (submitter 14) is Returned for Revision.

Role membership in BASELINE (for broadcasts; all Active): Dean = 1, 2, 3, 15 (4); Instructor = 4, 5, 6, 7, 14, 16 (6); Teaching Assistant = 8, 9, 10, 17 (4); University Management = 11, 12, 16 (3); Curriculum Reviewer = 13, 14, 16 (3). Member 18 (System Admin) has no academic role.

Tools in BASELINE: 7 tools. Initiative-tool links: Tool 1 -> initiatives 1, 8; Tool 2 -> 1; Tool 3 -> 6; Tool 4 -> 2; Tool 5 -> 5; Tool 6 -> 4, 7; Tool 7 -> none.

## Accounts

All accounts have done the forced first-password change. Passwords: "PW_OK" = the new password chosen by the tester; member 4 uses NewPass2026; member 18 uses Admin2026.

| Short name | Member | Roles | Faculty |
|---|---|---|---|
| DEAN1 | 1 Mona Farouk | Dean | F1 Informatics |
| DEAN2 | 2 Karim Nabil | Dean | F2 Engineering |
| DEAN3 | 3 Hala Samir | Dean | F3 Business Informatics |
| DEAN15 | 15 Mahmoud Gaber | Dean of F4 Applied Arts (no programs) | own FacultyID is F3 |
| INS4 / INS5 / INS6 / INS7 | 4, 5, 6, 7 | Instructor | F1, F1, F2, F3 |
| INS14 | 14 Sara Eid | Instructor + Curriculum Reviewer | F1 |
| TA8 / TA9 / TA10 / TA17 | 8, 9, 10, 17 | Teaching Assistant | F1, F1, F2, F1 |
| UM11 / UM12 | 11 Ahmed Zaki, 12 Laila Kamal | University Management | F1, F2 |
| REV13 | 13 Hassan Ragab | Curriculum Reviewer | F1 |
| REV14 | member 14 | Curriculum Reviewer (also Instructor) | F1 |
| UM16 / REV16 | 16 Heba Lotfy | Instructor + University Management + Curriculum Reviewer | F2 |
| REV-F3 | new member added by SA18 in F3 with the Curriculum Reviewer role (becomes member 19) | Curriculum Reviewer | F3 |
| SA18 | 18 Amr Shawky | System Admin only | F1 |
| ANON | not logged in | - | - |

Other conventions: "FI" rows need a DBA to make inserts into Notification or Notification_Recipient (or Accreditation_Review) fail temporarily (for example a temporary trigger that raises an error), then remove it. Tester-only setup, not a site feature. "Directly" = run the Milestone 2 procedure in SSMS (used for items whose page may not exist yet). Navigation rows use sidebar/Home links only; URL typing is used only in rows marked "direct URL".

---

## C5-N-a - Academic members receive a notification when a decision is made on their proposal or initiative

Rows marked "needs Component 4 page (or direct procedure call)" involve initiative decisions made by a Dean (Component 4 pages); if the page is missing, run `DecideOnInitiative` / `EscalateToUniversity` directly and check the result through the Notifications page.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-N-a-01 | Positive | REV13 then INS14 | BASELINE; INS14 logged in once, unread count U noted (Notifications page); proposal 3 awaits a reviewer | 1. REV13 opens Curriculum review, proposal 3, records Approved. 2. INS14 signs in, opens Notifications | Decision Approved, comment empty | Review succeeds. INS14 unread count is U+1. Newest row (top) mentions the decision "Approved" and proposal 3 / its title, is shown as unread. DB: Notification +1, Notification_Recipient +1 (member 14, ReadStatus 0) |
| C5-N-a-02 | Positive | REV13 then INS14 | BASELINE; U noted | REV13 records Returned for Revision on proposal 3 with a comment | Comment "Clarify PLO4 link" | INS14 gets exactly 1 new unread notification naming "Returned for Revision" |
| C5-N-a-03 | Positive | REV13 then INS14 | BASELINE; U noted | REV13 records Rejected on proposal 3 with a comment | Comment "Out of scope" | INS14 gets exactly 1 new unread notification naming "Rejected" |
| C5-N-a-04 | Positive | REV-F3 then INS7 | REV-F3 set up (S-REV3); INS7 U noted | REV-F3 approves proposal 4 (P3) | Approved | INS7 (proposer of proposal 4) gets 1 new unread notification. Members 14, 4 unchanged |
| C5-N-a-05 | Positive | DEAN1 then INS4 | BASELINE; INS4 U noted; proposal 6 awaits Dean 1 | DEAN1 approves proposal 6 from "Pending approvals" | Approved | Success message. INS4 unread count U+1; newest row mentions Approved and the title "Add a networking lab" |
| C5-N-a-06 | Positive | DEAN1 then INS4 | BASELINE | DEAN1 rejects proposal 6 with comment | Rejected, "No budget" | INS4 gets 1 new unread notification naming Rejected |
| C5-N-a-07 | Positive | DEAN1 then INS4 | BASELINE | DEAN1 returns proposal 6 for revision with comment | Returned for Revision, "Add costs" | INS4 gets 1 new unread notification naming Returned for Revision |
| C5-N-a-08 | Positive | UM11 then INS5 | BASELINE; INS5 U noted; initiative 8 escalated | UM11 opens Escalated items, approves initiative 8 | Approved, comment "Budget ok" | Success. INS5 (submitter) unread U+1, message mentions Approved and the initiative (Auto-Graded Programming Labs) |
| C5-N-a-09 | Positive | UM12 then INS5 | BASELINE | UM12 rejects initiative 8 with comment | Rejected, "No funds" | INS5 gets 1 new unread notification naming Rejected |
| C5-N-a-10 | Positive | UM16 then INS5 | BASELINE | UM16 returns initiative 8 for revision with comment | Returned for Revision, "Add budget plan" | INS5 gets 1 new unread notification naming Returned for Revision |
| C5-N-a-11 | Positive | DEAN1 then INS4 | needs Component 4 page (or direct procedure call). Setup: INS4 registers a new initiative (course CSEN301 S1 Sem 5) and requests approval, status Pending Approval, becomes initiative 9; INS4 U noted | DEAN1 approves initiative 9 | Approved, "Good plan" | Success. INS4 unread U+1, message mentions Approved and initiative 9's title (C5-1) |
| C5-N-a-12 | Positive | DEAN1 then INS4 | needs Component 4 page (or direct procedure call). Same setup as -11 | DEAN1 rejects initiative 9 with comment | Rejected, "Not feasible" | INS4 gets 1 new notification naming Rejected |
| C5-N-a-13 | Positive | DEAN1 then INS4 | needs Component 4 page (or direct procedure call). Same setup as -11 | DEAN1 returns initiative 9 for revision with comment | Returned for Revision, "Add milestones" | INS4 gets 1 new notification naming Returned for Revision |
| C5-N-a-14 | Positive | DEAN1 then INS4 | needs Component 4 page (or direct procedure call). Same setup as -11 | DEAN1 escalates initiative 9 to University with comment | Escalate, "Needs university budget" | Success. INS4 (submitter) gets 1 new notification mentioning the escalation / Escalated (C5-1: `EscalateToUniversity` notifies); initiative status Escalated |
| C5-N-a-15 | Data integrity | DEAN1 | BASELINE; direct DB counts N0 (Notification), R0 (Notification_Recipient) | Complete -05 | Approved | Notification = N0+1 and Notification_Recipient = R0+1 (exactly one recipient: the proposer); Approval_Record +1; no other table with notification data changes |
| C5-N-a-16 | Data integrity | UM11 | BASELINE; counts N0, R0 | Complete -08 | Approved | Notification +1, Notification_Recipient +1 (recipient = submitter 5 only). Initiative members (member 9 and others on initiative 8, for example 8 supporting TA) receive nothing (their counts unchanged) |
| C5-N-a-17 | Negative | REV13 | BASELINE; counts N0, R0 | Try to review proposal 3 with Rejected and an empty comment | Comment blank | Failure message: a comment is required for Rejected, add a comment and submit again. Notification and Notification_Recipient counts unchanged; INS14 unread count unchanged |
| C5-N-a-18 | Negative | DEAN2 | BASELINE; counts N0, R0 | DEAN2 tries to decide proposal 6 (proposer in F1) via any listed link / direct procedure call | Proposal 6 | Refused (not in your faculty / not found). No Approval_Record, no notification, INS4 unread unchanged |
| C5-N-a-19 | State | DEAN1 | After -05 (proposal 6 decided) | DEAN1 tries to decide proposal 6 again | Rejected | Failure: already decided. INS4 has only 1 new notification from proposal 6 (no second one) |
| C5-N-a-20 | State | UM11 | After -08 (initiative 8 decided) | UM12 tries to decide initiative 8 again | Rejected | Failure: initiative is not escalated any more. INS5 unread unchanged since -08 |
| C5-N-a-21 | Boundary | DEAN1 then INS4 | BASELINE | DEAN1 approves proposal 6 with a 1000-character comment | Comment = 1000 "a" | Decision succeeds and notification is created (no truncation error, no rollback); INS4 sees a new notification. Message text stored is at most 1000 characters |
| C5-N-a-22 | Boundary | DEAN1 | BASELINE | DEAN1 approves proposal 6 with a 1001-character comment | Comment 1001 chars | Failure: comment too long (max 1000), shorten it. No decision, no notification |
| C5-N-a-23 | Data integrity | DEAN1 (FI) | BASELINE; FI: inserts into Notification_Recipient fail; counts N0, R0, Approval_Record count A0 | DEAN1 approves proposal 6 | Approved | Failure message (generic, no SQL text) saying the decision could not be saved and to try again later. Approval_Record = A0, Notification = N0, proposal 6 still awaits Dean 1 |
| C5-N-a-24 | Data integrity | UM11 (FI) | BASELINE; same FI | UM11 approves initiative 8 | Approved | Failure; initiative 8 stays Escalated; no Approval_Record, no notification (C5-1 rollback) |
| C5-N-a-25 | Data integrity | DEAN1 (FI) | needs Component 4 page (or direct procedure call). Initiative 9 Pending Approval; same FI | DEAN1 approves initiative 9 | Approved | Failure; initiative 9 stays Pending Approval; no Approval_Record, no notification |
| C5-N-a-26 | Integration | INS4 | After -05 | INS4 signs in, Home card "Notifications (N unread)", clicks it | - | Card number equals unread count on the Notifications page; the click opens the Notifications page; decision notification is listed |
| C5-N-a-27 | Integration | INS4 | BASELINE | INS4 opens Notifications | - | Seeded decision notifications from executions.sql steps 4.9, 5.2 and 7.12 (proposal 6 reviewer approval, proposal 1 Dean approval, proposal 1 notification) appear in the list |
| C5-N-a-28 | Authorization | TA8 | BASELINE; TA8 supports initiative 8 (not submitter) | UM11 approves initiative 8 | Approved | TA8 notification count unchanged (only the submitter is notified); TA8 can still open the Notifications page |
| C5-N-a-29 | Positive | REV14 then INS4 | BASELINE; proposal 3 has proposer 14, so REV14 cannot review it (self-review block). Use proposal 3 reviewed by REV13 elsewhere | REV14 reviews a proposal of another proposer (none other awaits in F1 in BASELINE, so first INS5 submits a new proposal on P1 V3 draft) and approves it | Approved | INS5 gets 1 new unread notification. Reviewer REV14 receives none |

### C5-N-a notes
Notification text format is not specified by the milestone; rows check that it names the decision and the item. See assumptions A1 and A2.

---

## C5-N-b - University Management members can broadcast an announcement to all members of a role

Reached by sidebar group for Management ("Broadcast announcement" or similar). Form fields: Message (required, max 1000), Urgency (Low/Normal/High), Category (Announcement/Training/Accreditation/Deadline/General), Target role (5 roles).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-N-b-01 | Positive | UM11 | BASELINE; counts N0, R0; unread counts of members 4, 5, 6, 7, 14, 16 noted | Sidebar > Broadcast. Fill and send | Message "Exam week starts Sunday", Urgency Normal, Category Announcement, Target Instructor | Green success message that includes the number of members notified (6: "Notification sent to 6 member(s)" style) and the word "successfully". Notification +1, Notification_Recipient +6 (members 4, 5, 6, 7, 14, 16, ReadStatus 0). Each of those six has unread +1 |
| C5-N-b-02 | Positive | UM12 | BASELINE | Broadcast to Dean | "Faculty board meeting Monday", High, Deadline | Success, 4 recipients (members 1, 2, 3, 15); each Dean sees it as unread with urgency High and category Deadline |
| C5-N-b-03 | Positive | UM16 | BASELINE | Broadcast to Teaching Assistant | "Lab schedule changed", Normal, General | Success with 4 recipients (8, 9, 10, 17). The procedure received "Teaching Assistant" (with space): recipients are not 0 |
| C5-N-b-04 | Positive | UM11 | BASELINE | Broadcast to Curriculum Reviewer | "Review pack due", Low, Accreditation | Success with 3 recipients (13, 14, 16) |
| C5-N-b-05 | Positive | UM11 | BASELINE | Broadcast to University Management | "Budget meeting", Normal, Announcement | Success with 3 recipients (11, 12, 16); sender 11 is among recipients (assumption A4) |
| C5-N-b-06 | Positive | UM11 | BASELINE | Send once for each Urgency (Low, Normal, High) and once for each Category (5 values) to Instructor | 8 sends, message "t<n>" | Each succeeds; DB rows show the exact Urgency and Category chosen; the recipients' pages show the matching urgency/category labels |
| C5-N-b-07 | Positive | UM16 | UM16 is also Instructor | Broadcast to Instructor | "Hello instructors", Normal, General | Success; member 16 is also a recipient and sees the notification under the Instructor audience (counts 6) |
| C5-N-b-08 | Boundary | UM11 | BASELINE | Send message of exactly 1000 characters | 1000 "x", Low, General, Instructor | Success; stored MessageContent length 1000 and shown in full on recipient page |
| C5-N-b-09 | Boundary | UM11 | BASELINE; counts N0, R0 | Send message of 1001 characters | 1001 "x" | Failure: message too long (max 1000), shorten it. Page keeps the typed text. Counts unchanged |
| C5-N-b-10 | Boundary | UM11 | BASELINE | Send message of 1 character | "A" | Success |
| C5-N-b-11 | Negative | UM11 | counts N0, R0 | Submit with empty message | "" | Failure: message is required, type the announcement text. Selected urgency/category/role remain selected. Counts unchanged |
| C5-N-b-12 | Negative | UM11 | counts N0, R0 | Submit message with only spaces | "     " | Same failure as -11; nothing stored |
| C5-N-b-13 | Negative | UM11 | counts N0, R0 | Tamper the request (browser dev tools) with Urgency "Critical" | Urgency "Critical" | Failure: choose Low, Normal or High. Nothing stored |
| C5-N-b-14 | Negative | UM11 | counts N0, R0 | Tamper Category "Gossip" | Category "Gossip" | Failure: choose one of the listed categories. Nothing stored |
| C5-N-b-15 | Negative | UM11 | counts N0, R0 | Tamper Target role "SystemAdmin" and "TeachingAssistant" (no space), and an empty role | role values | Each fails with a message to pick one of the 5 roles (the no-space spelling is mapped by the site, not accepted raw; if it is accepted it must still notify 4 TAs). Counts unchanged for the invalid ones |
| C5-N-b-16 | Negative | UM11 | counts N0, R0 | Submit with Target role left at placeholder / not selected | none | Failure: select a target role. Nothing stored |
| C5-N-b-17 | Negative | UM11 | A role with zero members: SA18 removes Teaching Assistant role is not possible; instead use a temporary state where no member has Curriculum Reviewer (DBA test) | Broadcast to that role | any | Failure or info message: "no members hold this role, nothing was sent"; no Notification row created (or, if the procedure creates it, 0 recipients and message says 0 members). Record behaviour (see A5) |
| C5-N-b-18 | Negative | UM11 | counts N0, R0 | Submit message "<script>alert(1)</script>" to Instructor | HTML tags | Success; the notification shows the literal text on recipient pages, no script runs |
| C5-N-b-19 | Boundary | UM11 | BASELINE | Message with quotes and punctuation | `He said "go" & it's 50% done; (ok)?` | Saved and displayed unchanged |
| C5-N-b-20 | State | UM11 | After -01 | Double-click the Send button / refresh the result page after sending | same form | Only one broadcast is stored (Notification +1); refresh after redirect does not resend |
| C5-N-b-21 | State | UM11 | SA18 sets member 7 to Suspended | Broadcast to Instructor | "Status check" | Success; count excludes or includes member 7 per assumption A6 (expected: 5 recipients; Active members only). Member 7 cannot sign in anyway |
| C5-N-b-22 | State | UM11 | SA18 removes nothing; a new Active member 19 is given the Instructor role | Broadcast to Instructor | any | Count is 7; member 19 receives it |
| C5-N-b-23 | Authorization | INS4 | signed in | Look at sidebar; direct URL of broadcast page | - | No broadcast link in sidebar or Home cards; the direct URL shows Access denied; nothing sent |
| C5-N-b-24 | Authorization | DEAN1, REV13, TA8, SA18 | each signed in | Check sidebar; open the broadcast URL directly | - | No link for any of them; direct URL shows Access denied (each) |
| C5-N-b-25 | Authorization | ANON | not logged in | Open the broadcast URL | - | Redirected to the Login page; after login as UM11 the user lands on an allowed page |
| C5-N-b-26 | Authorization | INS4 | signed in | POST the broadcast form directly (replay request) | valid form values | Access denied; Notification count unchanged |
| C5-N-b-27 | Authorization | UM16 | Member 16 has Instructor + Management + Reviewer | Sidebar | - | Broadcast link visible (union of roles); other roles' links also visible; no Dean links |
| C5-N-b-28 | Integration | UM11 | BASELINE | Reach the form only through the sidebar group for Management | - | Link navigates to the form with the three dropdowns pre-set (Normal / Announcement / no role selected or the first role); after sending, a success banner is shown and the form is empty or still usable |
| C5-N-b-29 | Integration | UM11 then INS4 | after -01 | INS4 opens Notifications | - | Broadcast appears at top (newest) with the exact text, urgency and category |
| C5-N-b-30 | Data integrity | UM11 | counts N0, R0 | Failed send of -11 | - | Notification = N0, Notification_Recipient = R0 |
| C5-N-b-31 | Data integrity | UM11 | After -01 | Query Notification_Recipient for the new NotificationID | - | Exactly one row per recipient, no duplicates (member 16 once even though it has several roles), no non-instructor rows |
| C5-N-b-32 | Data integrity | UM11 | Sent to "Instructor" then "Curriculum Reviewer" | Check member 14 (both roles) | - | Member 14 gets 2 separate notifications (one per broadcast), 1 per broadcast |
| C5-N-b-33 | Positive | UM11 | UM11 does not hold the target role (UM11 is not a Dean) | Broadcast to Dean | any | Management members can broadcast to any role, not only their own: success |

---

## C5-N-c - Academic members can view their notifications and mark a notification as read

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-N-c-01 | Positive | INS4 | BASELINE | Sidebar > Notifications | - | Page lists INS4's notifications only, newest first (by creation time, descending). Seeded N4 "New training session scheduled..." and N5 "Curriculum review week begins on the 25th" are shown unread; N1 (read in 7.4) is shown read. Each row shows message, date/time, urgency, category, read/unread indicator |
| C5-N-c-02 | Positive | INS4 | BASELINE | Click the "Unread" tab | - | Only unread notifications are listed; N1 is absent; count in tab equals the Home card number |
| C5-N-c-03 | Positive | INS4 | BASELINE | Click "All" tab | - | Read and unread notifications are listed, newest first |
| C5-N-c-04 | Positive | INS4 | BASELINE, unread count U >= 2 | Click Mark as read on N4 | N4 | Success message includes "successfully"; N4 now shown as read; unread count U-1; N4 leaves the Unread tab and remains in All. DB: Notification_Recipient (4, N4) ReadStatus = 1 |
| C5-N-c-05 | Positive | INS4 | After -04 | Sign out, sign in, open Notifications | - | N4 still read (persisted); other notifications unchanged |
| C5-N-c-06 | Positive | INS4 | BASELINE, U unread | Click "Mark all as read" | - | Success message reports how many were marked (U); unread count 0; Unread tab shows an empty state ("No unread notifications"); all rows read |
| C5-N-c-07 | Positive | Each role (DEAN1, INS5, TA8, UM11, REV13, UM16) | BASELINE | Each opens Notifications from the sidebar | - | Page opens for every role; each sees only own notifications (member 13 sees N3 and N5; member 1 sees N3 read and N5 unread; member 8 sees N1; member 5 sees N2, N4, N5) |
| C5-N-c-08 | Positive | TA9 | BASELINE | Open Notifications | - | Sees N2 (read) and N4 (read); no unread; "Unread" tab empty state |
| C5-N-c-09 | Positive | SA18 | BASELINE | Sidebar > Notifications (System Admin has no academic role) | - | Page opens with an empty state ("You have no notifications") or the admin's own list; no error (assumption A7) |
| C5-N-c-10 | Positive | DEAN15 | BASELINE | Open Notifications | - | Page opens; shows only own notifications (probably none); empty state with no error |
| C5-N-c-11 | Positive | INS4 | After a Dean decision (C5-N-a-05) | Open Notifications | - | The decision notification is the first row |
| C5-N-c-12 | Positive | INS4 | Two notifications created within the same minute (e.g. -05 then another broadcast) | Open page | - | Order is by creation time descending; newest first |
| C5-N-c-13 | Boundary | INS4 | Notification with 1000-character message | Open page | message length 1000 | Full text readable (wrapped or expandable); layout not broken |
| C5-N-c-14 | Boundary | New member (SA18 adds member 19) | No notifications | Open Notifications and Home | - | Empty state text; Home card says "Notifications (0 unread)"; Mark all as read button hidden or disabled |
| C5-N-c-15 | Negative | INS4 | After -06, no unread | Click Mark all as read again (stale page / direct POST) | - | Info/failure message: nothing to mark, you have no unread notifications. No change |
| C5-N-c-16 | Negative | INS4 | N1 already read | Mark N1 as read again (stale tab) | N1 | Info or failure message "already read"; ReadStatus stays 1; no error page |
| C5-N-c-17 | Negative | INS4 | BASELINE | Tamper the Mark-as-read request with NotificationID of another member's only notification (N2, recipients 5, 9) | NotificationID 2 | Failure: notification not found among your notifications. DB: row (5, N2) unchanged |
| C5-N-c-18 | Negative | INS4 | BASELINE | Tamper with NotificationID 9999 | 9999 | Failure: notification not found; no error page, no change |
| C5-N-c-19 | Negative | INS4 | BASELINE | Tamper with NotificationID = "abc" / empty / -1 | invalid ids | Failure with a clear message (not a server error page); nothing changes |
| C5-N-c-20 | Negative | INS4 | BASELINE | Tamper the member id in the request (try marking for member 5) | MemberID 5 | The site uses the signed-in member only; the request marks nothing for member 5 (N4 for member 5 remains unread) |
| C5-N-c-21 | Authorization | ANON | not logged in | Open the Notifications URL directly | - | Login page |
| C5-N-c-22 | Authorization | ANON | not logged in | POST Mark as read directly | - | Redirected to Login; nothing changes |
| C5-N-c-23 | State | INS4 | Two browser tabs on Notifications with the same unread N5 | Mark N5 as read in tab 1, then in tab 2 | N5 | Second attempt shows "already read" and no error; unread count correct (not negative) |
| C5-N-c-24 | State | INS4 | INS4 has 2 unread; another tab receives a new broadcast | Click Mark all as read in the old tab | - | Reports the number actually marked (only those that were unread, one MarkNotificationRead call per unread); notifications received after the page load may remain unread or also be marked; message count equals rows changed in DB |
| C5-N-c-25 | State | INS4 | Account suspended by SA18 while signed in | Click Mark as read | - | Signed out with message that the account is no longer active; nothing changes |
| C5-N-c-26 | Integration | INS4 | BASELINE | Check Home page card | - | Card shows "Notifications (U unread)" where U equals the Unread tab count; clicking it opens the Notifications page |
| C5-N-c-27 | Integration | INS4 | BASELINE | Sidebar link "Notifications" | - | Plain link (no number badge, C5-4). Link is present for every role |
| C5-N-c-28 | Integration | INS4 | After mark as read | Return to Home | - | Card number reduced by the same amount (no stale value) |
| C5-N-c-29 | Integration | UM11 then INS5 | UM11 sends a broadcast to Instructor | INS5 opens Notifications | - | Broadcast text, urgency and category visible; unread; marking it read changes only INS5's row (member 4's stays unread) |
| C5-N-c-30 | Data integrity | INS4 | counts of Notification, Notification_Recipient | Mark a notification as read | - | Notification count unchanged; only ReadStatus of (member, notification) changed to 1; no row created or deleted |
| C5-N-c-31 | Data integrity | INS4 | BASELINE | Mark all as read | - | Only INS4's rows change; members 5, 13, 1 unchanged |
| C5-N-c-32 | Data integrity | INS4 (FI) | FI: update on Notification_Recipient fails | Click Mark as read | - | Failure message with reason and fix (try again later); row stays unread; page still usable |

---

## C5-A-a - Curriculum Reviewers can open an accreditation review for a program

Reached through the sidebar group for Curriculum Reviewers ("Accreditation"). Form: Program (own faculty only), Accrediting body (required, max 150), Review type, Review cycle, Next review due (must be after today).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-A-a-01 | Positive | REV13 | BASELINE; counts of Accreditation_Review = 5 | Sidebar > Accreditation > Open new review. Fill and save | Program BSc Data Science (P5), body "ABET", type Program Accreditation, cycle 5 years, next due 2027-12-31 | Success message with the new review number (6). Review appears in the list with status Open, no decision, no submission date, next due 2027-12-31. DB: ReviewID 6, ReviewStatus 'Open', Decision NULL, SubmissionDate NULL |
| C5-A-a-02 | Positive | REV14 | BASELINE | Open a review for MSc Artificial Intelligence (P4) | body "ASIIN", Interim Review, Annual, 2027-06-30 | Success; Reviewer 14 and 13 both see it in the list (same faculty) |
| C5-A-a-03 | Positive | REV16 | BASELINE | Open review for BSc Mechatronics (P2) | body "ABET", Program Accreditation, 6 years, 2028-01-15 | Success; REV16's program picker offered only P2 |
| C5-A-a-04 | Positive | REV-F3 | S-REV3 done | Open review for BSc Business Informatics (P3) | body "ACBSP", Interim Review, Annual, 2027-12-01 | Success |
| C5-A-a-05 | Positive | INS14 | Member 14 has both roles | Open review as Reviewer (sidebar group "Curriculum review/Accreditation") | P1, "ABET", Program Accreditation, 5 years, 2028-03-01 | Success; Instructor links unaffected |
| C5-A-a-06 | Positive | REV13 | BASELINE | Open review with the maximum body length | body 150 characters, P5 | Success; body saved and shown in full |
| C5-A-a-07 | Positive | REV13 | BASELINE | Next review due left empty | body "ABET", P5, due empty | Success if due date is optional (assumption A8); NextReviewDue NULL, shown as "-" |
| C5-A-a-08 | Positive | REV13 | BASELINE | Next review due = tomorrow | 2026-12-12 | Success (boundary: first allowed day) |
| C5-A-a-09 | Boundary | REV13 | BASELINE | Next review due = today | 2026-12-11 | Failure: due date must be after today, choose a later date. No review created |
| C5-A-a-10 | Boundary | REV13 | BASELINE | Next review due = yesterday | 2026-12-10 | Failure as -09 |
| C5-A-a-11 | Boundary | REV13 | BASELINE | Body 151 characters | 151 "A" | Failure: accrediting body too long (max 150), shorten it. Typed values kept; nothing stored |
| C5-A-a-12 | Negative | REV13 | counts R0 | Body empty | "" | Failure: accrediting body is required, enter the name. No review created |
| C5-A-a-13 | Negative | REV13 | counts R0 | Body only spaces | "   " | Same failure as -12 |
| C5-A-a-14 | Negative | REV13 | counts R0 | No program selected | - | Failure: choose a program. Nothing stored |
| C5-A-a-15 | Negative | REV13 | counts R0 | Review type left empty / tamper with "Random Audit" | invalid type | Failure: choose Program Accreditation or Interim Review. Nothing stored |
| C5-A-a-16 | Negative | REV13 | counts R0 | Cycle tamper "10 years" / empty | invalid cycle | Failure: choose Annual, 5 years or 6 years. Nothing stored |
| C5-A-a-17 | Negative | REV13 | counts R0 | Invalid date text | "31/31/2027", "abc" | Failure: enter a valid date. Nothing stored |
| C5-A-a-18 | Negative | REV13 | counts R0 | Tamper the program id to P2 (another faculty) | ProgramID 2 | Failure: program not in your faculty. No review created |
| C5-A-a-19 | Negative | REV13 | counts R0 | Tamper ProgramID 999 | 999 | Failure: program not found; no error page; nothing stored |
| C5-A-a-20 | Negative | REV13 | counts R0 | Program picker for REV13 | - | Lists only P1, P4, P5 (no P2, P3); P2 is hidden |
| C5-A-a-21 | Negative | REV13 | BASELINE | Enter body with quotes and apostrophes | `Ass'n of "Engineers" & Co.` | Saved and shown unchanged |
| C5-A-a-22 | State | REV13 | P1 already has reviews 1 and 2 | Open another review for P1 | body "ABET", Program Accreditation, 6 years, 2028-01-01 | Success (history of reviews allowed, assumption A9); new review is Open; the list shows all three P1 reviews |
| C5-A-a-23 | State | REV13 | After -01 | Double-click Save / refresh after redirect | same data | Only one review created |
| C5-A-a-24 | Authorization | INS4 | signed in | Check sidebar and direct URL of review list and "open review" form | - | No accreditation link; direct URL gives Access denied |
| C5-A-a-25 | Authorization | DEAN1, TA8, UM11, SA18 | each signed in | Sidebar and direct URLs | - | No link for each; direct URL Access denied. (UM11 sees the accreditation overview on the dashboard but cannot open/update reviews) |
| C5-A-a-26 | Authorization | ANON | not logged in | Direct URL of the form | - | Login page |
| C5-A-a-27 | Authorization | REV13 | BASELINE | Direct URL of the review list | - | List shows only reviews of P1, P4, P5: reviews 1, 2, 5. Reviews 3 and 4 are not listed |
| C5-A-a-28 | Authorization | REV16 | BASELINE | Open review list | - | Only review 3 |
| C5-A-a-29 | Authorization | REV13 | BASELINE | Direct URL of details page for review 3 (P2) | ReviewID 3 | Not found / Access denied; no data from review 3 shown |
| C5-A-a-30 | Integration | REV13 | After -01 | Go to Accreditation list through the sidebar | - | New review 6 in the list; details page shows all values entered; attach and pack options available |
| C5-A-a-31 | Integration | UM11 | After -01 | UM11 opens the university dashboard > accreditation overview | - | Program P5 now shows review 6 with status Open (latest review per program) |
| C5-A-a-32 | Data integrity | REV13 | counts R0 | Any failed attempt of -09 to -19 | - | Accreditation_Review = R0; Review_Mapping, Review_Assessment, Review_Evidence unchanged |
| C5-A-a-33 | Data integrity | REV13 (FI) | FI: insert into Accreditation_Review fails | Try -01 | - | Failure message (generic) with fix; no row created; form values kept |

---

## C5-A-b - Curriculum Reviewers can update the status and decision of an accreditation review

Form fields: Status (Open / Under Review / Submitted / Completed), Decision ((none) / Accredited / Accredited with Conditions / Not Accredited / Deferred), Submission date. Rules from C5-7.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-A-b-01 | Positive | REV13 | BASELINE; review 2 Submitted | Accreditation > review 2 > Update. Open the form | - | Form shows current values: status Submitted, decision (none), submission date 2026-03-01 |
| C5-A-b-02 | Positive | REV13 | BASELINE; review 5 Submitted | Change status to Under Review | Status Under Review, date 2026-11-20 | Success; list shows Under Review, decision still none; DB ReviewStatus 'Under Review' |
| C5-A-b-03 | Positive | REV13 | BASELINE; review 2 | Complete the review | Status Completed, Decision Accredited, date 2026-03-01 | Success; status Completed, decision Accredited; review appears final (no Update button) |
| C5-A-b-04 | Positive | REV13 | BASELINE; review 5 | Complete with Accredited with Conditions | Completed, Accredited with Conditions, date 2026-11-20 | Success; decision shown as typed |
| C5-A-b-05 | Positive | REV13 | BASELINE; review 2 | Complete with Not Accredited | Completed, Not Accredited, 2026-03-01 | Success |
| C5-A-b-06 | Positive | REV13 | BASELINE; review 5 | Complete with Deferred | Completed, Deferred, 2026-11-20 | Success |
| C5-A-b-07 | Positive | REV16 | BASELINE; review 3 Under Review | Change to Submitted with date 2026-12-01 | Submitted, date 2026-12-01 | Success; review 3 shows Submitted |
| C5-A-b-08 | Positive | REV-F3 | S-REV3; review 4 Open | Change to Under Review with date 2026-12-10 | Under Review, 2026-12-10 | Success |
| C5-A-b-09 | Positive | REV13 | A new review 6 (status Open, from A-a-01) | Keep Open and submit with empty date | Open, none, no date | Success or "Nothing changed" (assumption A10); no error page |
| C5-A-b-10 | Boundary | REV13 | review 5 Submitted | Submission date = today | 2026-12-11, Submitted | Success (not in the future) |
| C5-A-b-11 | Boundary | REV13 | review 5 | Submission date = tomorrow | 2026-12-12, Submitted | Failure: submission date cannot be in the future, choose today or an earlier date. Status unchanged |
| C5-A-b-12 | Boundary | REV13 | review 5 | Submission date far past | 2000-01-01, Under Review | Success (past dates are allowed) or a documented limit (A11) |
| C5-A-b-13 | Negative | REV13 | review 2 | Completed without a decision | Completed, decision (none), date 2026-03-01 | Failure: a completed review needs a decision, choose one. Review stays Submitted |
| C5-A-b-14 | Negative | REV13 | review 2 | Decision with status Submitted | Submitted, Accredited | Failure: a decision can only be recorded when the status is Completed. Nothing changes |
| C5-A-b-15 | Negative | REV13 | review 5 | Decision with status Under Review | Under Review, Deferred | Same failure as -14 |
| C5-A-b-16 | Negative | REV13 | review 6 (Open) | Decision with status Open | Open, Accredited | Same failure as -14 |
| C5-A-b-17 | Negative | REV13 | review 5 | Submitted with empty date | Submitted, date empty | Failure: a submission date is required for this status. Status unchanged |
| C5-A-b-18 | Negative | REV13 | review 5 | Under Review with empty date | Under Review, date empty | Failure as -17 |
| C5-A-b-19 | Negative | REV13 | review 2 | Completed with empty date | Completed, Accredited, date empty | Failure as -17 |
| C5-A-b-20 | Negative | REV13 | review 2 | Completed with future date | Completed, Accredited, 2027-01-01 | Failure as -11 |
| C5-A-b-21 | Negative | REV13 | review 5 | Tamper status value | "Done" | Failure: choose Open, Under Review, Submitted or Completed. Nothing changes |
| C5-A-b-22 | Negative | REV13 | review 5 | Tamper decision value | "Approved" | Failure: choose one of the listed decisions. Nothing changes |
| C5-A-b-23 | Negative | REV13 | review 5 | Invalid date text | "2026-13-45" | Failure: enter a valid date |
| C5-A-b-24 | Negative | REV13 | review 5 | Tamper ReviewID to 999 | 999 | Failure: review not found; no error page |
| C5-A-b-25 | Negative | REV13 | review 3 belongs to F2 | Direct URL / direct post to update review 3 | ReviewID 3, Submitted, 2026-12-01 | Refused (not found / not your faculty). Review 3 unchanged (still Under Review); REV16 still sees Under Review |
| C5-A-b-26 | State | REV13 | review 1 is Completed (Accredited) | Open review 1 | - | Details show Completed; no Update button; form is read-only |
| C5-A-b-27 | State | REV13 | Review 1 Completed | Direct URL of the update form / post for review 1 with status Under Review | Under Review, 2026-12-01 | Failure: a completed review is final and cannot be changed. DB unchanged |
| C5-A-b-28 | State | REV13 | After -03 (review 2 Completed) | Try to change decision to Not Accredited | Completed, Not Accredited | Failure as -27; decision stays Accredited |
| C5-A-b-29 | State | REV13 | review 5 | Submit the same values as stored (no change) | Submitted, date 2026-11-20 | Success with "nothing changed" notice or plain success (assumption A10); no error; DB unchanged |
| C5-A-b-30 | State | REV13 | Two tabs on review 2 | Complete in tab 1, then submit tab 2 (Under Review) | - | Tab 2 fails: review is already completed and final; state remains Completed |
| C5-A-b-31 | State | REV13 | review 2 Submitted | Move backwards to Open with no date | Open, no date | Behaviour per assumption A12 (allowed if the review is not Completed); message clear either way |
| C5-A-b-32 | Authorization | INS4, DEAN1, TA8, UM11, SA18 | each signed in | Direct URL of update form for review 5 | ReviewID 5 | Access denied for each; review 5 unchanged |
| C5-A-b-33 | Authorization | ANON | not logged in | Direct URL | - | Login page |
| C5-A-b-34 | Authorization | REV14 | review 5 in P4, F1 | REV14 (same faculty as REV13) updates review 5 | Under Review, 2026-11-20 | Success: any reviewer of the faculty may update (not only the opener) |
| C5-A-b-35 | Integration | REV13 | review 2 | Complete review 2 (as -03), then UM11 opens the university dashboard | - | Accreditation overview row for P1 shows review 2 Completed with decision Accredited (latest review of P1, assuming ReviewID/most recent date rule A13) |
| C5-A-b-36 | Integration | REV13 | After -03 | Open the review list | - | Review 2 shows Completed with Accredited in list and details |
| C5-A-b-37 | Data integrity | REV13 | counts of Accreditation_Review, Review_* tables | Any failed update of -11 to -25 | - | Row unchanged (ReviewStatus, Decision, SubmissionDate same as before); counts unchanged |
| C5-A-b-38 | Data integrity | REV13 | review 5 | Successful update -02 | - | Only review 5's ReviewStatus changed; other reviews and Review_Mapping/Review_Assessment/Review_Evidence rows unchanged (1 / 1 / 1 stay attached) |
| C5-A-b-39 | Data integrity | REV13 (FI) | FI: update on Accreditation_Review fails | Try -02 | - | Failure message with reason (generic) and fix; row unchanged |

### C5-A extras (accreditation pack, C5-9; counted with A-a/A-b)

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-A-b-40 | Positive | REV13 | BASELINE; review 2 | Details > Accreditation pack | - | Read-only pack lists 7 mappings, 4 assessments and 4 evidence items attached to review 2 (matches the pack function); no edit controls |
| C5-A-b-41 | Positive | REV13 | BASELINE; review 5 | Details > Attach approved mappings | - | Success message (for example "mappings attached successfully"); P4 has 1 approved mapping (mapping 14), already attached: no duplicate rows (Review_Mapping count for review 5 stays 1) |
| C5-A-b-42 | Positive | REV13 | New review 6 on P5 (no approved mappings) | Attach approved mappings | - | Message that P5 has no approved mappings, nothing attached; no error page |
| C5-A-b-43 | Positive | REV-F3 | S-REV3; review 4 (P3: mapping 12 approved, 13 pending) | Attach approved mappings | - | Success; only mapping 12 is attached (Review_Mapping +1); the Pending mapping 13 is not attached; pack shows 1 mapping |
| C5-A-b-44 | State | REV-F3 | After -43 | Attach again | - | No duplicates; message "already attached" or 0 added; Review_Mapping count unchanged |
| C5-A-b-45 | State | REV13 | Review 1 Completed | Attach approved mappings | - | Refused: a completed review is final (assumption A14); nothing attached |
| C5-A-b-46 | Authorization | REV13 | BASELINE | Direct URL to the pack and attach of review 3 (P2) | ReviewID 3 | Refused / not found; nothing attached |
| C5-A-b-47 | Authorization | INS4, UM11 | each signed in | Direct URL to the pack of review 2 | ReviewID 2 | Access denied |
| C5-A-b-48 | Data integrity | REV13 (FI) | FI: insert into Review_Mapping fails | Attach on review 5 / 6 with something to attach | - | Failure message; Review_Mapping unchanged |

---

## C5-D-a - Deans can view the dashboard of their faculty for a semester

Reached through the Dean sidebar group ("Faculty dashboard") or Home card. Shows tiles from the faculty dashboard function and the average approval turnaround; semester picker lists all 6 semesters and starts on Winter 2026/2027.

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-D-a-01 | Positive | DEAN1 | BASELINE | Sidebar > Faculty dashboard | - | Page title shows Faculty of Informatics and Computer Science; semester picker preselected to Winter 2026/2027; tiles appear; every tile value equals the corresponding column of `GetFacultyDashboard(1, 5)` run directly; average approval turnaround equals `GetApprovalTurnaround(1)` (shown in days, 2 decimals or "No data") |
| C5-D-a-02 | Positive | DEAN2 | BASELINE | Open Faculty dashboard | - | Shows Faculty of Engineering values equal to `GetFacultyDashboard(2, 5)` |
| C5-D-a-03 | Positive | DEAN3 | BASELINE | Open Faculty dashboard | - | Shows Faculty of Business Informatics equal to `GetFacultyDashboard(3, 5)` |
| C5-D-a-04 | Positive | DEAN1 | BASELINE | Select each of the 6 semesters in turn and apply | Semesters 1 to 6 | Each load succeeds; tile values match `GetFacultyDashboard(1, n)`; the selected semester stays selected |
| C5-D-a-05 | Positive | DEAN1 | BASELINE | Check picker | - | Options: Winter 2024/2025, Spring 2024/2025, Winter 2025/2026, Spring 2025/2026, Winter 2026/2027, Spring 2026/2027; default Winter 2026/2027 |
| C5-D-a-06 | Boundary | DEAN1 | BASELINE | Select Spring 2026/2027 (future, no data) | Semester 6 | Page loads with zero / empty tiles and a friendly note ("No data for this semester"); no error |
| C5-D-a-07 | Boundary | DEAN1 | BASELINE | Select Winter 2024/2025 (oldest) | Semester 1 | Page loads; values equal the function output (likely zeros) |
| C5-D-a-08 | Boundary | DEAN15 | BASELINE; Faculty 4 has no programs and no proposers | Open Faculty dashboard | - | Title shows Faculty of Applied Arts; all tiles are 0 / "No data"; turnaround shows "No data" (not an error, not NaN) |
| C5-D-a-09 | Negative | DEAN1 | BASELINE | Tamper semester parameter | semester 999, "abc", empty | Failure/notice "Choose a semester from the list"; falls back to the current semester or shows error message; no error page |
| C5-D-a-10 | Negative | DEAN1 | BASELINE | Tamper a faculty parameter to 2 in the URL / request | facultyId=2 | Faculty id is ignored or refused: dashboard still shows Faculty 1 only (no data of F2) |
| C5-D-a-11 | Authorization | INS4, INS14, TA8, REV13, UM11, SA18, UM16 | each signed in | Check sidebar; open Faculty dashboard URL directly | - | No Dean link in the sidebar; direct URL shows Access denied for each |
| C5-D-a-12 | Authorization | ANON | not logged in | Direct URL | - | Login page |
| C5-D-a-13 | State | DEAN1 | A dean after being demoted/replaced (SA18 reassigns Faculty 1's dean to another Dean, if supported) | Open dashboard | - | Shows only the faculty where Faculty.DeanID equals the member; if none: message "You are not assigned as dean of a faculty" (assumption A15) |
| C5-D-a-14 | Integration | DEAN1 | BASELINE; proposal 6 pending | Note dashboard tiles for current semester; DEAN1 approves proposal 6; reload dashboard | - | Tiles that count approvals / pending items change per function output (re-run `GetFacultyDashboard(1,5)` and compare); no stale data |
| C5-D-a-15 | Integration | DEAN1 | Home page | Home card for Dean | - | Card links to the Faculty dashboard; navigation through links works without typing URLs |
| C5-D-a-16 | Integration | DEAN1 | After a new initiative is registered in F1 (Component 4) | Reload dashboard | - | Counts reflect the new initiative according to the function |
| C5-D-a-17 | Data integrity | DEAN1 | counts of all tables | Open dashboard and change semesters repeatedly | - | No data changed (read-only); no Audit_Log rows added |
| C5-D-a-18 | Positive | DEAN1 | BASELINE | Average approval turnaround | - | Number equals `dbo.GetApprovalTurnaround(1)` direct result; unit (days) shown |

---

## C5-D-b - University Management members can view the university-wide dashboard for a semester

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-D-b-01 | Positive | UM11 | BASELINE | Sidebar > University dashboard | - | Semester picker preselected Winter 2026/2027; table has one row per faculty (4 faculties incl. Applied Arts) with values equal to `GetUniversityDashboard(5)`; a totals row at the bottom |
| C5-D-b-02 | Positive | UM11 | BASELINE | Check the totals row | - | Every numeric total equals the sum of the faculty rows above it (verify each column) |
| C5-D-b-03 | Positive | UM12 | BASELINE | Open dashboard | - | Same data as UM11 (university-wide, not limited to member's own faculty) |
| C5-D-b-04 | Positive | UM16 | BASELINE | Open dashboard | - | Same data; Heba (F2) sees all four faculties |
| C5-D-b-05 | Positive | UM11 | BASELINE | Select each of the 6 semesters | 1 to 6 | Each loads; values equal `GetUniversityDashboard(n)`; selection preserved |
| C5-D-b-06 | Positive | UM11 | BASELINE | Check the picker | - | Lists 6 semesters, default Winter 2026/2027 |
| C5-D-b-07 | Positive | UM11 | BASELINE | Accreditation overview section | - | One row per program with latest review: P1 -> review 2 (Submitted) (or latest by rule A13), P2 -> review 3 Under Review, P3 -> review 4 Open, P4 -> review 5 Submitted; P5 shows "No review" or is omitted (as the overview function); values equal `GetAccreditationOverview()` |
| C5-D-b-08 | Positive | UM11 | BASELINE | Initiative statistics by type section | - | Rows/columns by initiative type (AI tool integration, methodology change, assessment redesign) and status equal `GetInitiativeStatsByType()`; initiative 8 (escalated, AI + assessment redesign) is counted |
| C5-D-b-09 | Boundary | UM11 | BASELINE | Select Spring 2026/2027 (no data) | semester 6 | Rows for each faculty with zeros; totals row zeros; no error |
| C5-D-b-10 | Boundary | UM11 | BASELINE | Faculty with no programs (Applied Arts) | - | Row for F4 shows zeros (assumption A16: function returns all faculties) |
| C5-D-b-11 | Negative | UM11 | BASELINE | Tamper semester | 999, "abc", empty | Message "Choose a semester from the list" or fallback to current; no error page |
| C5-D-b-12 | Authorization | DEAN1, INS4, TA8, REV13, SA18 | each signed in | Sidebar and direct URL | - | No University dashboard link; Access denied for the direct URL |
| C5-D-b-13 | Authorization | ANON | not logged in | Direct URL | - | Login page |
| C5-D-b-14 | Authorization | UM16 | roles Instructor + UM + Reviewer | Sidebar | - | University dashboard link visible together with Reviewer and Instructor links; no Dean dashboard link |
| C5-D-b-15 | Integration | UM11 then REV13 | BASELINE | REV13 opens review 5 and completes it with Accredited (A-b-04 style); UM11 reloads dashboard | - | Accreditation overview P4 row now shows status Completed and the decision |
| C5-D-b-16 | Integration | UM11 | BASELINE | UM11 approves initiative 8, then reloads dashboard | Approved | Initiative stats row for the escalated/approved counts updates accordingly (matches `GetInitiativeStatsByType()` after) |
| C5-D-b-17 | Integration | UM11 | Home | Click the Home card "University dashboard" | - | Opens the dashboard; navigation works without typing URLs |
| C5-D-b-18 | Data integrity | UM11 | counts of all tables | Open dashboard, switch semesters | - | Read-only: no row changes anywhere |
| C5-D-b-19 | Positive | UM11 | BASELINE | Compare one faculty row with the Dean's dashboard of the same faculty and semester | Faculty 1, semester 5 | The shared metrics equal those on DEAN1's dashboard |

---

## C5-D-c - University Management members can view how widely each tool has been adopted

Page "Tool adoption" (sidebar for Management): table with bars, one row per tool (initiatives, faculties, trained members).

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-D-c-01 | Positive | UM11 | BASELINE | Sidebar > Tool adoption | - | Table lists the 7 tools (Tool 7 "Quiz Generator AI" too); every row equals `GetToolAdoptionReport()` output (initiatives, faculties, trained members) |
| C5-D-c-02 | Positive | UM11 | BASELINE | Check seed expectations | - | LLM Programming Tutor: 2 initiatives (1, 8), 1 faculty (F1); Code Completion Assistant: 1 initiative; Notebook AI Assistant: 1; Flipped Classroom: 1; Case-Based Learning: 1; Peer Instruction: 2 initiatives (4, 7), 2 faculties (F2 and F1); Quiz Generator AI: 0 (assumption A17) |
| C5-D-c-03 | Positive | UM11 | BASELINE | Check bars | - | A bar appears for each row, its length proportional to the value; the tool with the highest value has the longest bar; a zero value has an empty bar; the numeric value is also written |
| C5-D-c-04 | Positive | UM12, UM16 | BASELINE | Open Tool adoption | - | Same table as UM11 |
| C5-D-c-05 | Boundary | UM11 | New tool with no initiatives (Tool 7) | Look at Tool 7 row | - | Zero initiatives, zero faculties, zero trained, bar empty; no divide-by-zero error |
| C5-D-c-06 | State | UM11 | BASELINE | Component 4 adopts Tool 7 on initiative 8 (or direct `AdoptTool`), then reload | AdoptTool(8, 7) | Tool 7 row shows 1 initiative and 1 faculty; Tool 1 unchanged |
| C5-D-c-07 | State | UM11 | A member registers for training of Tool 1 and attends (data via Component 4 / direct) | Reload page | - | Trained members count for Tool 1 changes as the report function returns |
| C5-D-c-08 | Authorization | DEAN1, INS4, TA8, REV13, SA18 | each signed in | Sidebar and direct URL | - | No link; Access denied for each |
| C5-D-c-09 | Authorization | ANON | not logged in | Direct URL | - | Login page |
| C5-D-c-10 | Integration | UM11 | Home | Navigate through the sidebar link (not typing the URL) | - | Opens Tool adoption |
| C5-D-c-11 | Integration | UM11 | BASELINE | Tool names on the page vs the Tools in Component 4 pages / DB | - | Same names (7 tools, unique) |
| C5-D-c-12 | Data integrity | UM11 | counts of Tool, Initiative_Tool | Open and reload page | - | Read-only: nothing changes |

---

## C5-X - Cross-cutting

| ID | Type | Role | Preconditions | Steps | Test data | Expected result |
|---|---|---|---|---|---|---|
| C5-X-01 | Integration | DEAN1 | BASELINE | Check sidebar and Home | - | Dean group: Faculty dashboard (plus Component 3 Dean links); Notifications link; no Management, Reviewer accreditation links |
| C5-X-02 | Integration | UM11 | BASELINE | Check sidebar and Home | - | Management group: University dashboard, Tool adoption, Broadcast, Escalated items; Notifications; no Dean, accreditation links |
| C5-X-03 | Integration | REV13 | BASELINE | Check sidebar and Home | - | Reviewer group: Accreditation reviews (plus Component 2/3 links); Notifications; no dashboard links |
| C5-X-04 | Integration | INS4, TA8, SA18 | BASELINE | Check sidebar | - | Only Notifications from Component 5 (Instructor/TA own links remain); no dashboard, broadcast or accreditation links |
| C5-X-05 | Integration | UM16 | BASELINE | Check sidebar | - | Union of Instructor, Management and Reviewer links, including University dashboard, Tool adoption, Broadcast and Accreditation; Notifications once (no duplicates) |
| C5-X-06 | Integration | INS14 | BASELINE | Check sidebar | - | Instructor and Reviewer (accreditation) links; no Management or Dean links |
| C5-X-07 | Authorization | ANON | not logged in | Open each Component 5 URL (notifications, broadcast, accreditation list, new review, update review, pack, faculty dashboard, university dashboard, tool adoption) | - | Each redirects to the Login page (never data, never a stack trace) |
| C5-X-08 | Authorization | Each wrong role | See rows above | Direct URL of every protected page | - | Access denied page for every wrong role |
| C5-X-09 | Negative | Any | A server-side failure (FI) | Cause a failing action | - | The user sees a plain message with the reason and the next step; SQL or exception text never shown |
| C5-X-10 | Positive | Any | A success | - | - | Success banner (green) with a clear message; shown once only (not duplicated with the layout alerts) and disappears on next navigation |
| C5-X-11 | State | INS4 | Signed in; SA18 suspends member 4 | INS4 clicks any Component 5 page | - | Signed out with a message; login refused with the suspended-account message |
| C5-X-12 | Integration | DEAN1 | After a proposal decision | Dean decides; then INS4 reads the notification; then UM11 reloads dashboard | - | End-to-end: Approval_Record, notification, dashboard counts all consistent |
| C5-X-13 | Positive | Any | Browser at narrow width (mobile) | Open each Component 5 page | - | Tables scroll or stack; buttons reachable; no overlapping text |
| C5-X-14 | Negative | Any | Browser back button after posting | Press back after sending a broadcast / marking read / saving review | - | No duplicate submissions on re-post warning acceptance beyond one more attempt; no data corruption (a repeated broadcast would be a second distinct Notification and the user must have re-submitted intentionally) |
| C5-X-15 | Data integrity | Any | Run every refused attempt in this file | - | - | Notification, Notification_Recipient, Accreditation_Review, Review_* and Approval_Record counts unchanged after each failed action |

---

## Assumptions / questions

| # | Assumption / question | Used by |
|---|---|---|
| A1 | The text of an automatic decision notification is not specified. Rows check it names the decision (Approved / Rejected / Returned for Revision / Escalated) and the item (proposal or initiative title or ID), not the exact wording. | N-a |
| A2 | Category/urgency of automatic decision notifications are produced by the procedure (assumed Category "Approval", Urgency "Normal"). Rows do not fix these values. | N-a |
| A3 | Only the proposer or initiative submitter is notified; other initiative members, deans and reviewers are not. | N-a-16, N-a-28 |
| A4 | The broadcasting member is a recipient if he holds the target role (member 16 is both). | N-b-05, N-b-07 |
| A5 | A broadcast to a role with no members: unknown whether a Notification row is still created and what message appears. Rows require a clear message and "Notification sent to 0 member(s)" style; confirm with the team. | N-b-17 |
| A6 | Suspended or deactivated members are not recipients of a broadcast (Active only). Confirm with the procedure owner. | N-b-21 |
| A7 | System Admin 18 may open the Notifications page (every signed-in member can) and sees an empty list. | N-c-09, X-04 |
| A8 | "Next review due" is optional in the Open form but, when entered, must be after today. | A-a-07 |
| A9 | More than one review for the same program is allowed (history). Not stated in the milestone. | A-a-22 |
| A10 | Saving unchanged values is either accepted silently or answered with "Nothing changed"; both are acceptable provided no error page and no DB change. | A-b-09, A-b-29 |
| A11 | No lower limit is specified for old submission dates. | A-b-12 |
| A12 | Moving a not-yet-completed review back to an earlier status (Submitted -> Open) is allowed. If the team forbids it, expect a refusal message instead. | A-b-31 |
| A13 | "Latest review per program" on the overview is the most recent one (highest ReviewID or latest submission date); P1 has reviews 1 and 2 in BASELINE, expected review 2. | D-b-07, A-b-35 |
| A14 | Attaching mappings to a Completed review is refused because a Completed review is final (C5-7 only states this for status/decision). | A-b-45 |
| A15 | If a member is a Dean but no faculty has them as dean, the dashboard shows an explanatory message. | D-a-13 |
| A16 | `GetUniversityDashboard` returns a row for every faculty including those without programs. | D-b-01, D-b-10 |
| A17 | `GetToolAdoptionReport` returns tools without initiatives with zeros. | D-c-02, D-c-05 |
| A18 | Exact tile names of the faculty and university dashboards are not given; rows compare values to the direct function output. | D-a, D-b |
| A19 | Member 18 and fresh members have no notifications in BASELINE (executions.sql sends to instructors and members tied to initiatives). Verify before running N-c-09 and N-c-14. | N-c |
| A20 | Accreditation reviews have no automatic notification when status or decision changes (not in the spec). | A-b |

## Coverage checklist

Types: P = Positive, N = Negative/validation, B = Boundary, Au = Authorization, S = State/workflow, I = Integration, D = Data integrity. "-" = not applicable.

| Spec | P | N | B | Au | S | I | D |
|---|---|---|---|---|---|---|---|
| C5-N-a | 01-14, 29 | 17, 18, 22 | 21, 22 | 28 | 19, 20 | 26, 27 | 15, 16, 23-25 |
| C5-N-b | 01-07, 33 | 11-18 | 08-10, 19 | 23-27 | 20-22 | 28, 29 | 30-32 |
| C5-N-c | 01-12 | 15-20 | 13, 14 | 21, 22 | 23-25 | 26-29 | 30-32 |
| C5-A-a | 01-08 | 12-21 | 06, 09-11 | 24-29 | 22, 23 | 30, 31 | 32, 33 |
| C5-A-b | 01-09, 40-43 | 13-25 | 10-12 | 32-34, 46, 47 | 26-31, 44, 45 | 35, 36 | 37-39, 48 |
| C5-D-a | 01-05, 18 | 09, 10 | 06-08 | 11, 12 | 13 | 14-16 | 17 |
| C5-D-b | 01-08, 19 | 11 | 09, 10 | 12-14 | - | 15-17 | 18 |
| C5-D-c | 01-04 | - | 05 | 08, 09 | 06, 07 | 10, 11 | 12 |
| C5-X | 10, 13 | 09, 14 | - | 07, 08 | 11 | 01-06, 12 | 15 |

Negative cases for C5-D-c are not applicable (the page has no input); the dashboards have no state-changing actions, so their State/Data integrity rows are read-only checks.
