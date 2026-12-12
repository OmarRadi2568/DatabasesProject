# GCAIMP security test report

Run by the `security-tester` agent on the throwaway database `GCAIMP_Sec`. Date: 2026-12-11.
Result: 6 bugs (1 High, 2 Medium, 3 Low). 5 fixed and re-tested, 1 Low open. Build: 0 errors.

## Bugs (most severe first)

### H1. High. Race: the same item can be decided many times. FIXED
- **Affected:** `/Reviews/Decide`, `/Approvals/Decide`, `/InitiativeDecisions/Decide`, `/University/Decide`.
- **Expected:** one decision record and one notification. A double-click or second tab is refused (C3-P-e-25, C3-A-b-22, C3-A-c-16). `Approval_Record` agrees with the item's status.
- **Found:** the procedures check the state, then insert, with no lock. Parallel posts all passed:
  - 7 Reviewer approvals on proposal 7.
  - 6 Dean approvals on initiative 5.
  - 14 University approvals on initiative 8.
  - 12 contradictory decisions on proposal 9 (4 Approved, 4 Rejected, 4 Returned for Revision).
- **Repro:** 12 to 15 threads with a barrier post the same form with one session and one antiforgery token. Then `select * from Approval_Record where ProposalID=9`.
- **Fix** (`DatabasesProject/procedures.sql`):
  - `ReviewModificationProposal`, `DecideOnProposal` and the proposal branch of `MakeUniversityDecision` lock the proposal row (`UPDLOCK, HOLDLOCK`) in the transaction, re-check the state, and roll back with a message if it changed.
  - `DecideOnInitiative`, `EscalateToUniversity` and the initiative branch of `MakeUniversityDecision` run `UPDATE ... WHERE InitiativeStatus = 'Pending Approval'` (or `'Escalated'`) first, and roll back before inserting if `@@ROWCOUNT = 0`.
- **Re-test:** one record each, including the mixed Approved/Rejected/Returned race.

### M1. Medium. Duplicate rows from a double-click or parallel submit. FIXED
- **Repro:** 8 parallel posts to `/Initiatives/AddMilestone` created 8 identical milestones (SeqNo 4 to 11). The test cases require exactly one row.
- **Fix:** new global filter `Services/DuplicateSubmitFilter.cs`, registered in `Program.cs`. If the same member posts identical form data to the same action within 4 seconds, the second post is not run and the member sees an "already submitted, not saved twice" message. Login and logout are excluded.
- **Re-test:** 1 milestone created.

### M2. Medium. A reviewer or dean can read proposals of other faculties. FIXED
- **Repro:** reviewer 13 (Informatics) requests `GET /Reviews/Decide/5`. Dean 1 requests `GET /Approvals/Decide/5` and `/Approvals/Decide/4`.
- **Found:** the pages returned the full proposal (title, proposer, rationale). Only the final POST was blocked, by the procedure.
- **Fix:** C# own-faculty checks on both Decide GET and POST, using new `InReviewerFacultyAsync` and `InDeanFacultyAsync` in `ProposalQueries`. They mirror the procedure rules and return the same "not found among your faculty's proposals" redirect as a missing ID.
- **Re-test:** cross-faculty IDs redirect, and own-faculty proposal 1 still opens.

### L1. Low. SQL Server text shown to users. FIXED
- **Repro:** 10 parallel `POST /Members/Add` with the same e-mail. Some responses showed `Violation of UNIQUE KEY constraint 'UQ_Member_Email'...`.
- **Cause:** 71 `CATCH` blocks return `'Error: ' + ERROR_MESSAGE()`.
- **Fix:** `ProcedureRunner` logs messages that start with `Error:` followed by known engine text (violation, truncation, conversion and similar) and returns the generic database message. Some procedures deliberately start business messages with `Error:`, so there is no blanket replace.
- **Re-test:** the generic message appears.

### L2. Low. Login throttle overshoot under parallel guesses. FIXED
- **Repro:** 60 parallel wrong passwords for one e-mail. 21 reached the password check against a limit of 10.
- **Fix:** new atomic `AttemptThrottle.TryAttempt`. The attempt is counted before the password is checked, and a correct password resets the count.
- **Re-test:** 10 failed and 50 blocked.

### L3. Low. Evidence uploads readable without logging in. OPEN
- `GET /uploads/evidence/<guid>.pdf` returns 200 to anyone with the link. The GUID is unguessable, so it was left. Proper fix: serve the files through an authorised action.

## Observations, not bugs
- "No password has been set" is shown to anonymous users and confirms member 17 exists. This is the specified behaviour (C0-c-11).
- Ten bad guesses lock one e-mail's login for 15 minutes. Other users are unaffected, as required.
- The auth cookie uses `SecurePolicy.SameAsRequest`. The CSP only sets `frame-ancestors`, `object-src` and `base-uri`. `TRACE /` returns 200.
- Uploads over about 12 MB reset the connection instead of showing a friendly message.

## Tested and found clean
- **Role matrix:** 8 role combinations by 68 GET routes (544 cells): no 500s, no wrong allow or deny.
- **Wrong-role POSTs refused:** SetStatus, ResetPassword, Broadcast, ApproveVersion, Register, all Decide actions, AddProgram.
- **Anonymous access:** every route redirects to login except `/` and `/Home/Privacy`.
- **Sidebar links:** all return 200 for the role that sees them.
- **Antiforgery:** missing, bogus or cross-session token gives 400. GET on POST-only actions gives 404.
- **Sessions:** a cookie replayed after logout, suspension or password reset is rejected. The forced password change cannot be skipped. Suspended status is only revealed after the right password.
- **ReturnUrl:** open redirects blocked.
- **Mass assignment:** extra fields (`IsSystemAdmin`, `MemberId`, `MustChangePassword`, `PasswordHash`) ignored.
- **IDOR and ownership:** other members' proposals, initiatives, milestones, evidence, outcomes, assessments and notifications refused. Accreditation and OutcomeReview pages and writes for other faculties refused. A dean cannot decide another faculty's initiative or approve another faculty's version.
- **XSS:** payloads in proposals and broadcasts are HTML-encoded.
- **Uploads (profile and evidence):** fake, truncated, over-2 MB or 11 MB, double-extension, SVG and HTML files rejected. `javascript:` links rejected. Path traversal and static-file probes return 404.
- **Training:** 13 parallel registrations for a 10-seat session filled exactly 10 seats. A parallel double-register by one member created 1 row.
- **Other races after the fix:** parallel `ApproveCurriculumVersion` and mapping approval leave a consistent state.

## Files changed
- `DatabasesProject/procedures.sql`
- `GCAIMP UI/GCAIMP UI/Services/DuplicateSubmitFilter.cs` (new)
- `GCAIMP UI/GCAIMP UI/Program.cs`
- `GCAIMP UI/GCAIMP UI/Services/ProcedureRunner.cs`
- `GCAIMP UI/GCAIMP UI/Services/ProposalQueries.cs`
- `GCAIMP UI/GCAIMP UI/Services/SecurityServices.cs`
- `GCAIMP UI/GCAIMP UI/Controllers/AccountController.cs`
- `GCAIMP UI/GCAIMP UI/Controllers/ReviewsController.cs`
- `GCAIMP UI/GCAIMP UI/Controllers/ApprovalsController.cs`

Nothing is committed.
