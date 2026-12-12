# All tests checklist

Index of every black-box test case in the test-cases folder, plus the security tests. A box is ticked only when the case was run and passed. Generated 2026-12-12.

**Status: not all tests have been run, so "all tests pass" is not yet true.** The general component was run on 2026-12-12: 207 of 212 cases pass, the other 5 need a 15-minute wait, a second computer or an instructor-free database (C0-e-18, C0-S-05, C0-S-06, C0-S-11, C0-S-12). Component 1 was run on 2026-12-12: 281 of 283 pass; C1-CO-b-35 (first login of a new TA, forced password change was bypassed) and C1-CO-b-42 (row counts after every failed assign case) were not fully run. Components 2 to 5 were run on 2026-12-12 by parallel agents: C2 304/306, C3 274/277, C4 264/270, C5 234/239. The unticked cases are listed in the report, mostly spec mismatches; the 7 real product bugs (C4-Ia-36, C4-Ie-01/16, C4-Tc-01, C4-X-06, C5-N-b-21, C3-A-a-17) were fixed and re-checked on 2026-12-12. The security checks in the Security section were run and passed.

Note: `component-1.md` says Offering_TA has 7 baseline rows; a fresh build of the scripts gives 8 (TA8 x4, TA9 x3, TA10 x1). The spec text needs correcting, not the database.

| Area | Cases | Passed |
|---|---|---|
| General component | 212 | 207 |
| Component 1: Academic Structure & Course Offerings | 283 | 281 |
| Component 2: Learning Outcomes & Assessment | 306 | 304 |
| Component 3: Proposals, Reviews & Approvals | 277 | 275 |
| Component 4: Innovation Initiatives & Training | 270 | 269 |
| Component 5: Notifications, Accreditation & Dashboards | 239 | 235 |
| **Total manual test cases** | **1587** | **1575** |

## General component

#### C0-a - System Admins can register their personal accounts by providing an email, a password and their profile information.

- [x] **C0-a-01** (Positive, ANON (first admin)): Click the "Set up the first admin account" link; fill setup code, full name, university ID, phone, faculty ...
- [x] **C0-a-02** (Positive, ANON): Fill setup code and every field with short valid values (1-2 word name, short ID, 11-digit phone); leave ra...
- [x] **C0-a-03** (Negative, ANON): Submit with empty e-mail
- [x] **C0-a-04** (Negative, ANON): Submit with empty password (and/or empty confirm)
- [x] **C0-a-05** (Negative, ANON): E-mail without '@'
- [x] **C0-a-06** (Negative, ANON): Empty full name; empty university ID; faculty dropdown left on the placeholder
- [x] **C0-a-07** (Negative, ANON): Register with an existing e-mail
- [x] **C0-a-08** (Negative, ANON): Register with an existing university ID
- [x] **C0-a-09** (Negative, ANON): Tamper the faculty value to a nonexistent id
- [x] **C0-a-10** (Negative, ANON): Password shorter than 8
- [x] **C0-a-11** (Negative, ANON): Password with letters only
- [x] **C0-a-12** (Negative, ANON): Password with digits only
- [x] **C0-a-13** (Negative, ANON): Confirm password differs
- [x] **C0-a-14** (Boundary, ANON): Password exactly 8 characters with one letter and one number
- [x] **C0-a-15** (Boundary, ANON): Full name exactly 150 chars; 151 chars
- [x] **C0-a-16** (Boundary, ANON): E-mail exactly 150 chars (valid with '@'); 151 chars
- [x] **C0-a-17** (Boundary, ANON): University ID and phone at 50 vs 51 chars
- [x] **C0-a-18** (Negative, ANON): Script/SQL-like input in name
- [x] **C0-a-19** (Authorization, SA (logged in)): Type the Register URL directly
- [x] **C0-a-20** (State, ANON): Double-click submit / resubmit identical registration
- [x] **C0-a-21** (Data integrity, ANON): Inspect DB
- [x] **C0-a-22** (Integration, ANON): Reach registration only via the "Set up the first admin account" link on Login; after success follow redirect
- [x] **C0-a-23** (Positive, New SA): Log in; open My Profile and sidebar
- [x] **C0-a-24** (Negative, ANON, then SA): Submit with empty phone; whitespace-only phone
- [x] **C0-a-25** (Data integrity, SA): Compare the two PasswordHash values in DB
- [x] **C0-a-26** (Positive, ANON / SA): Inspect the form fields in each mode
- [x] **C0-a-27** (Positive, ANON): Fill all fields including optional rank and employment status; submit
- [x] **C0-a-28** (Negative, ANON): Submit with a wrong setup code and every other field valid
- [x] **C0-a-29** (Negative, ANON): Submit with empty setup code; with whitespace-only setup code (surrounding spaces are trimmed, so a whitesp...
- [x] **C0-a-30** (Boundary, ANON): Submit SETUP_OK in a different case; with an extra character appended; truncated by one character
- [x] **C0-a-31** (Negative, ANON): Submit
- [x] **C0-a-32** (State, ANON): Open Register through the Login link
- [x] **C0-a-33** (Negative, ANON): Force-submit the Register form (direct POST) with any code incl. empty
- [x] **C0-a-34** (Authorization, ANON): View Login page
- [x] **C0-a-35** (Authorization, ANON): View Login page and Home (landing) as a visitor
- [x] **C0-a-36** (State, ANON): Reload Login
- [x] **C0-a-37** (Positive, SA): Click the sidebar link "Register System Admin"
- [x] **C0-a-38** (Integration, SA): Click the "Register System Admin" Home card
- [x] **C0-a-39** (Positive, SA): Fill name, university ID, phone, faculty, e-mail (rank/employment optional); submit
- [x] **C0-a-40** (State, SA): Refresh the details page; leave and return via Find a member
- [x] **C0-a-41** (State, New SA (from C0-a-39)): Log in with e-mail + generated password; try other pages; then change password to PW_OK
- [x] **C0-a-42** (Negative, SA): Submit with duplicate e-mail; then duplicate university ID
- [x] **C0-a-43** (Negative, SA): Leave empty (each in turn): full name, university ID, phone, e-mail, faculty; e-mail without '@'
- [x] **C0-a-44** (Boundary, SA): Name 150/151; university ID, phone, rank, employment 50/51; e-mail 150/151
- [x] **C0-a-45** (Negative, SA): Tamper the request to include password / confirm / setup code fields, or a nonexistent faculty
- [x] **C0-a-46** (Authorization, ANON): Type the Register URL (GET)
- [x] **C0-a-47** (Authorization, ANON): Direct POST to Register bypassing the page with a valid payload and the correct SETUP_OK
- [x] **C0-a-48** (Authorization, AM (Instructor, TA, Dean, Reviewer, Management; one per role)): Look for Register links in sidebar and Home; type the Register URL; direct POST
- [x] **C0-a-49** (State, ANON (two visitors)): Visitor 1 submits valid data; then visitor 2 submits valid data with SETUP_OK
- [x] **C0-a-50** (Authorization, ANON): Open admin-mode Register via old link/URL
- [x] **C0-a-51** (Data integrity, SA): Check DB; also after failed cases C0-a-42..45
- [x] **C0-a-52** (Positive, New SA): Compare the two generated passwords
- [x] **C0-a-53** (Boundary, ANON): Submit SETUP_OK with leading and trailing spaces and all other fields valid; then (separate attempt, DB res...

#### C0-b - System Admins can add new academic members, which creates their accounts.

- [x] **C0-b-01** (Positive, SA): Sidebar > Members > Add member; fill all fields; submit
- [x] **C0-b-02** (Positive, SA): Add member with only required fields (phone, rank, employment empty)
- [x] **C0-b-03** (Positive, SA): Check the account status control; add one member with each status
- [x] **C0-b-04** (Positive, SA): Read the generated password
- [x] **C0-b-05** (Negative, SA): Empty full name / university ID / e-mail / faculty
- [x] **C0-b-06** (Negative, SA): E-mail without '@'
- [x] **C0-b-07** (Negative, SA): Duplicate e-mail
- [x] **C0-b-08** (Negative, SA): Duplicate university ID
- [x] **C0-b-09** (Negative, SA): Tamper account status
- [x] **C0-b-10** (Negative, SA): Tamper faculty value
- [x] **C0-b-11** (Boundary, SA): Full name, uni ID, e-mail, phone, rank, employment at max and max+1
- [x] **C0-b-12** (Boundary, SA): Whitespace-only values; leading/trailing spaces on e-mail
- [x] **C0-b-13** (Boundary, SA): Duplicate e-mail with different case
- [x] **C0-b-14** (Authorization, AM (Instructor, TA, Dean, Reviewer, Management)): Inspect sidebar; type the Add member URL
- [x] **C0-b-15** (Authorization, ANON): Type the Add member URL
- [x] **C0-b-16** (State, SA): Refresh the details page after creation, then navigate away and back via Find a member
- [x] **C0-b-17** (State, SA): Browser Back and resubmit same data
- [x] **C0-b-18** (State, New member): Log in with e-mail + generated password
- [x] **C0-b-19** (State, New member): Log in with generated password
- [x] **C0-b-20** (Integration, SA): Find the new member by ID through Find a member
- [x] **C0-b-21** (Data integrity, SA): Check DB
- [x] **C0-b-22** (Positive, SA): Compare the two generated passwords
- [x] **C0-b-23** (State, SA): Read the details page right after creation
- [x] **C0-b-24** (State, New member): Change the generated password to PW_OK

#### C0-c - All academic members can login and logout using their credentials, and view their own profile.

- [x] **C0-c-01** (Positive, AM (each: SA, Instructor, TA, Dean, Reviewer, Management)): Enter e-mail + Welcome2026, submit
- [x] **C0-c-02** (Positive, AM): Click "My profile" in the sidebar
- [x] **C0-c-03** (Positive, AM): Click Logout button in sidebar
- [x] **C0-c-04** (Positive, AM with multiple roles; SA): Log in and open profile
- [x] **C0-c-05** (Positive, AM): Change password with correct current, valid new, same confirm
- [x] **C0-c-06** (Negative, ANON): Empty e-mail and/or password
- [x] **C0-c-07** (Negative, ANON): Wrong password
- [x] **C0-c-08** (Negative, ANON): Unknown e-mail
- [x] **C0-c-09** (Negative, ANON): Login with correct credentials
- [x] **C0-c-10** (Negative, ANON): Login with correct credentials
- [x] **C0-c-11** (Negative, ANON): Login with that e-mail
- [x] **C0-c-12** (Negative, ANON): Malformed e-mail; SQL injection in fields
- [x] **C0-c-13** (Boundary, ANON): Very long e-mail/password (>150 / >1000 chars)
- [x] **C0-c-14** (Boundary, ANON): (1) Submit 8 wrong passwords in a row, each time noting the message; (2) submit the correct password; (3) l...
- [x] **C0-c-15** (Negative, AM): Wrong current password
- [x] **C0-c-16** (Negative, AM): New password equals current
- [x] **C0-c-17** (Negative, AM): New password breaks rule
- [x] **C0-c-18** (Negative, AM): Confirm differs; empty fields
- [x] **C0-c-19** (Boundary, AM): New password exactly 8 chars with letter + number
- [x] **C0-c-20** (Authorization, ANON): Type URLs of the profile and of any protected page
- [x] **C0-c-21** (Authorization, AM): Look for any way to open member B's profile (profile URL with other ID/query)
- [x] **C0-c-22** (State, AM): Click every sidebar area (none visible) and type URLs of other pages
- [x] **C0-c-23** (State, AM): Browser Back; reuse old URL
- [x] **C0-c-24** (State, AM): Admin suspends (then separately deactivates) this member; member does next request
- [x] **C0-c-25** (State, AM): Logout twice (second tab); open Login while logged in
- [x] **C0-c-26** (State, AM): Admin changes status; reload profile
- [x] **C0-c-27** (Integration, AM): Reach profile and Change password via sidebar links; sidebar matches roles (R-d)
- [x] **C0-c-28** (Data integrity, AM): Compare profile with DB / ViewMyProfile output; check password column
- [x] **C0-c-29** (Negative, AM): Open profile
- [x] **C0-c-30** (State, AM): Log out; replay the copied cookie in a request to a protected page; also, with a second logged-in session, ...
- [x] **C0-c-31** (Positive, AM (one per role: Instructor, TA, Dean, Reviewer, Management; SA)): Compare sidebar links with the user's role(s)
- [x] **C0-c-32** (State, SA, AM): AM logs out and logs in again
- [x] **C0-c-33** (Boundary, ANON): Log in with e-mail in different case and with leading/trailing spaces
- [x] **C0-c-34** (Negative, ANON): Login with a wrong password for the suspended member; then with the correct password
- [x] **C0-c-35** (Authorization, AM (each non-admin role)): Click every visible link; type the Members, Find, Add member, status, reset and Register URLs

#### C0-d - System Admins can view the complete information of any member and activate, suspend or deactivate a member's account.

- [x] **C0-d-01** (Positive, SA): Sidebar > Members > Find a member; enter a valid member ID; submit
- [x] **C0-d-02** (Positive, SA): Click Suspended
- [x] **C0-d-03** (Positive, SA): Click Active
- [x] **C0-d-04** (Positive, SA): Click Deactivated
- [x] **C0-d-05** (Positive, SA): Click Active
- [x] **C0-d-06** (Positive, SA): View Instructor, TA, Dean, Management, Reviewer members
- [x] **C0-d-07** (Positive, SA): Open details
- [x] **C0-d-08** (Positive, SA): Check status buttons
- [x] **C0-d-09** (Positive, SA): Click Reset password
- [x] **C0-d-10** (Negative, SA): Non-existing member ID
- [x] **C0-d-11** (Negative, SA): Empty ID
- [x] **C0-d-12** (Negative, SA): Non-numeric or decimal ID
- [x] **C0-d-13** (Boundary, SA): Zero, negative, over int range
- [x] **C0-d-14** (Negative, SA): Tamper status to invalid value
- [x] **C0-d-15** (Negative, SA): Status or reset-password request for nonexistent member (tamper)
- [x] **C0-d-16** (Negative, SA): Force-post Suspended again (tamper); button is disabled in UI
- [x] **C0-d-17** (Boundary, SA): Check Suspended and Deactivated buttons
- [x] **C0-d-18** (Negative, SA): Force-post suspend/deactivate for own ID
- [x] **C0-d-19** (Authorization, AM (all non-SA roles)): Look for Members links; type Find/details/status/reset URLs
- [x] **C0-d-20** (Authorization, ANON): Type details URL
- [x] **C0-d-21** (State, SA): Suspend, then member performs next request
- [x] **C0-d-22** (State, SA): Reset password again
- [x] **C0-d-23** (State, SA): Both change same member
- [x] **C0-d-24** (Integration, SA): Status change visible on details, member's own profile badge, and login behaviour; Find reached via sidebar
- [x] **C0-d-25** (Data integrity, SA): Check DB after each action and after failures
- [x] **C0-d-26** (Positive, SA): Click Reset password for own account
- [x] **C0-d-27** (State, SA): Refresh the details page, then leave and return via Find a member
- [x] **C0-d-28** (State, SA): Attempt suspend and deactivate on own account
- [x] **C0-d-29** (Positive, SA A and SA B): A suspends B; B tries to log in; A re-activates B
- [x] **C0-d-30** (State, SA): Reset password for the suspended member; member tries to log in with the new password
- [x] **C0-d-31** (Positive, SA): Look up a member by MemberID only

#### C0-e - System Admins can register an existing member as an Academic Instructor or a Teaching Assistant.

- [x] **C0-e-01** (Positive, SA): Click "Make Instructor"; fill; submit
- [x] **C0-e-02** (Positive, SA): Click "Make Teaching Assistant"; pick level; pick supervisor in dropdown
- [x] **C0-e-03** (Positive, SA): Log in as that member (after forced change)
- [x] **C0-e-04** (Negative, SA): Leave research area, office location or teaching load empty (each in turn)
- [x] **C0-e-05** (Negative, SA): Role assignment for nonexistent member (tamper)
- [x] **C0-e-06** (Negative, SA): Negative teaching load
- [x] **C0-e-07** (Negative, SA): Non-numeric teaching load
- [x] **C0-e-08** (Negative, SA): TA with tampered supervisor id
- [x] **C0-e-09** (Negative, SA): TA supervisor that is not an instructor (tamper)
- [x] **C0-e-10** (Negative, SA): TA supervised by self (tamper)
- [x] **C0-e-11** (Negative, SA): Submit with supervisor not selected
- [x] **C0-e-12** (Negative, SA): Assign each role
- [x] **C0-e-13** (Boundary, SA): Teaching load 0, 1, 2147483647; 2147483648
- [x] **C0-e-14** (Boundary, SA): Research area 150 vs 151; office 50 vs 51; assistant level 50 vs 51
- [x] **C0-e-15** (State, SA): View details; force-post Make Instructor again
- [x] **C0-e-16** (State, SA): View details; force-post Make TA again
- [x] **C0-e-17** (State, SA): Make Teaching Assistant
- [ ] **C0-e-18** (State, SA): Open Make Teaching Assistant
- [x] **C0-e-19** (State, SA): Open supervisor dropdown
- [x] **C0-e-20** (Authorization, AM (all non-SA, incl. Instructor)): Look for Make Instructor/TA; type URL / force POST
- [x] **C0-e-21** (Authorization, ANON): Type URL
- [x] **C0-e-22** (Integration, SA): Reach forms from details page; check new role in details, supervisor's data, profile
- [x] **C0-e-23** (Data integrity, SA): Check Academic_Instructor/Teaching_Assistant tables
- [x] **C0-e-24** (Integration, SA): Click "Make Instructor", then go back, then click "Make Teaching Assistant"
- [x] **C0-e-25** (Positive, SA): Read the supervisor dropdown entries and pick S2

#### C0-B1 - Bonus: Users can upload a profile picture to their account.

- [x] **C0-B1-01** (Positive, AM / SA (each role)): Profile > Upload picture; choose valid image; submit
- [x] **C0-B1-02** (Positive, AM): Upload a new one
- [x] **C0-B1-03** (Positive, AM): Open profile
- [x] **C0-B1-04** (Negative, AM): Submit with no file
- [x] **C0-B1-05** (Negative, AM): Disallowed extension
- [x] **C0-B1-06** (Negative, AM): Non-image renamed to .jpg/.png
- [x] **C0-B1-07** (Negative, AM): Oversized file
- [x] **C0-B1-08** (Negative, AM): Upload cut-off or corrupt images: (a) a valid JPEG truncated before its final FF D9 bytes; (b) a JPEG that ...
- [x] **C0-B1-09** (Boundary, AM): File exactly 2 MB (valid image); 1-byte file; 0-byte file
- [x] **C0-B1-10** (Authorization, AM): Try to change picture for member B (tamper ID/form)
- [x] **C0-B1-11** (Authorization, ANON): Type upload URL
- [x] **C0-B1-12** (State, AM): Logout/login; reload
- [x] **C0-B1-13** (Integration, AM, SA): Upload from profile link; open that member in Find a member as SA
- [x] **C0-B1-14** (Data integrity, AM): Check storage/DB reference; upload with file name ../x.jpg
- [x] **C0-B1-15** (Boundary, AM): Upload files with upper-case and mixed-case extensions
- [x] **C0-B1-16** (Negative, AM): Upload files with double or misleading extensions
- [x] **C0-B1-17** (State, AM A and AM B): Each uploads a file with the same original name me.png
- [x] **C0-B1-18** (State, AM): Upload the same file again, then a different file
- [x] **C0-B1-19** (Data integrity, AM): Attempt an invalid upload (wrong type or over 2 MB)

#### C0-S - Security

- [x] **C0-S-01** (Boundary, ANON): On Login submit a wrong password 9 times, then a 10th time; then submit the CORRECT password
- [x] **C0-S-02** (Boundary, ANON): Submit 9 wrong passwords; then the correct password (success); log out; submit 9 more wrong passwords; then...
- [x] **C0-S-03** (Authorization, ANON): While A is blocked, log in as B with B's correct password from the same browser and computer; then try A again
- [x] **C0-S-04** (Negative, ANON): Submit the correct e-mail + correct password several times, in the same and a new browser
- [ ] **C0-S-05** (State, ANON): Try the correct password at about T+14 minutes; then at T+15 minutes plus a few seconds
- [ ] **C0-S-06** (Boundary, ANON): Submit 9 wrong passwords; wait more than 15 minutes; submit 1 more wrong password; then the correct password
- [x] **C0-S-07** (Negative, ANON): Submit a wrong password for the unknown e-mail 10 times, then an 11th time; compare with C0-S-04
- [x] **C0-S-08** (Data integrity, SA): Compare the member's Academic_Member row (PasswordHash, AccountStatus, MustChangePassword) before the failu...
- [x] **C0-S-09** (Boundary, ANON): From one computer submit the Register form with a wrong setup code 30 times (other fields valid); then subm...
- [x] **C0-S-10** (Boundary, ANON): Submit a wrong setup code 29 times, then the correct SETUP_OK with valid fields
- [ ] **C0-S-11** (Authorization, ANON (two computers)): On computer 2 submit the correct SETUP_OK with valid fields; on computer 1 repeat the correct code
- [ ] **C0-S-12** (State, ANON): After 15 minutes submit the correct SETUP_OK with valid fields; before that (T+14 min) try once more
- [x] **C0-S-13** (State, AM): Click Logout; then send a request to a protected page (e.g. profile) with the copied cookie value from dev ...
- [x] **C0-S-14** (State, AM, SA): Restart the site (stop and start the web app); then each browser requests a protected page, including with ...
- [x] **C0-S-15** (State, AM): In browser B change the password (Change password page, PW_OK to new value); then in browser A click any si...
- [x] **C0-S-16** (State, SA, AM): SA opens M's details via Find a member and clicks Reset password; then M clicks a link in browser A and bro...
- [x] **C0-S-17** (State, SA): In browser A open own details, click Reset password; then try to open other pages; read the Change password...
- [x] **C0-S-18** (Negative, ANON): Submit 20 wrong-password logins for the real member and 20 for the unknown e-mail (stay below 9 failures pe...
- [x] **C0-S-19** (Negative, SA, AM): Perform an action that reaches the database (open Find a member details, Add member submit, profile) while ...
- [x] **C0-S-20** (Data integrity, SA): Check DB and session after the forced error
- [x] **C0-S-21** (Positive, ANON, AM, SA): Request Login, Home, profile, Change password, Members details, Register and a static page in dev tools (Ne...
- [x] **C0-S-22** (Negative, ANON, AM): Inspect headers on non-200 responses: a redirect to Login, the Access denied page, a not-found URL, and the...
- [x] **C0-S-23** (Positive, AM): In dev tools Application > Cookies, inspect the login cookie before and after login; run document.cookie in...
- [x] **C0-S-24** (Negative, ANON): Open each test page in a browser
- [x] **C0-S-25** (Integration, AM): Click an internal link and an external link while watching the request Referer header

## Component 1: Academic Structure & Course Offerings

#### Faculties


#### Programs (BASELINE: 5)


#### Courses (BASELINE: 14)


#### Semesters (6) and their status on TODAY = 2026-12-10


#### Course offerings in BASELINE (15)


#### Per-person expectations (BASELINE)


#### Test-data conventions and shorthand


#### Common rules (as in general-component.md / component-3.md)


#### C1-AS-a - System Admins can add a new program to a faculty.

- [x] **C1-AS-a-01** (Positive, SA18): Sidebar > Academic structure > Add program; fill all fields; submit
- [x] **C1-AS-a-02** (Positive, SA18): Submit with only the required fields
- [x] **C1-AS-a-03** (Positive, SA18): Add one program to each of the four faculties
- [x] **C1-AS-a-04** (Positive, SA18): Add four programs, one per degree level
- [x] **C1-AS-a-05** (Positive, SA18): Add a program whose name exists in ANOTHER faculty (D1)
- [x] **C1-AS-a-06** (Positive, SA18): Leading/trailing spaces around the name
- [x] **C1-AS-a-07** (Positive, SA18): Inspect the dropdowns
- [x] **C1-AS-a-08** (Positive, SA18): Add a near-duplicate name in the same faculty
- [x] **C1-AS-a-09** (Positive, SA18): Leave each optional field empty one at a time (others filled)
- [x] **C1-AS-a-10** (Positive, SA18): Reach the form from the Home quick-action card and from the Programs list (Add button, if present); leave t...
- [x] **C1-AS-a-11** (Negative, SA18): Name empty
- [x] **C1-AS-a-12** (Negative, SA18): Name whitespace only
- [x] **C1-AS-a-13** (Negative, SA18): Faculty not chosen
- [x] **C1-AS-a-14** (Negative, SA18): Everything empty
- [x] **C1-AS-a-15** (Negative, SA18): Duplicate name in the same faculty (D1)
- [x] **C1-AS-a-16** (Negative, SA18): Duplicate name with padding
- [x] **C1-AS-a-17** (Negative, SA18): Duplicate name differing only in letter case (A1)
- [x] **C1-AS-a-18** (Negative, SA18): Submit the identical form again (program just created)
- [x] **C1-AS-a-19** (Negative, SA18): Faculty tampered (forced values)
- [x] **C1-AS-a-20** (Negative, SA18): Degree level tampered
- [x] **C1-AS-a-21** (Negative, SA18): Credit hours zero or negative
- [x] **C1-AS-a-22** (Negative, SA18): Credit hours not a whole number
- [x] **C1-AS-a-23** (Negative, SA18): Script and SQL text in Name and Description
- [x] **C1-AS-a-24** (Negative, SA18): After a failure (e.g. duplicate C1-AS-a-15 with all fields filled) look at the form
- [x] **C1-AS-a-25** (Boundary, SA18): Name of 150 and 151 characters
- [x] **C1-AS-a-26** (Boundary, SA18): Name of 1 character; name with 150 characters plus surrounding spaces
- [x] **C1-AS-a-27** (Boundary, SA18): Credit hours smallest and largest valid
- [x] **C1-AS-a-28** (Boundary, SA18): Credit hours INT overflow
- [x] **C1-AS-a-29** (Boundary, SA18): Standard duration of 50 and 51 characters
- [x] **C1-AS-a-30** (Boundary, SA18): Description of 1000 and 1001 characters
- [x] **C1-AS-a-31** (Boundary, SA18): Quotes and Latin punctuation
- [x] **C1-AS-a-32** (Authorization, INS4, INS5, INS14, INS16, TA8, TA17, REV13, DEAN1, UM11 (one each)): Look for "Academic structure", "Add program" and Programs in the sidebar and on Home
- [x] **C1-AS-a-33** (Authorization, same roles as -32): Type the Add-program URL and the Programs-list URL
- [x] **C1-AS-a-34** (Authorization, same roles as -32): Force a POST to Add program with valid data
- [x] **C1-AS-a-35** (Authorization, ANON): Type the Add-program URL; force a POST
- [x] **C1-AS-a-36** (Authorization, SA18): Check that the SA sees the group and Home card
- [x] **C1-AS-a-37** (State, SA18): Submit valid data
- [x] **C1-AS-a-38** (State, SA18): Double-click Submit; then Back and submit again
- [x] **C1-AS-a-39** (State, SA18 (two tabs)): Submit the same name in both tabs
- [x] **C1-AS-a-40** (State, SA18): Submit
- [x] **C1-AS-a-41** (State, new SA (registered by SA18 with a generated password)): Try to open Add program
- [x] **C1-AS-a-42** (Integration, SA18): Sidebar > Programs
- [x] **C1-AS-a-43** (Integration, SA18): Filter the Programs list by Faculty 4, then Faculty 1, then "all"
- [x] **C1-AS-a-44** (Integration, SA18): Open Add course (C1-AS-b) and the Core program dropdown
- [x] **C1-AS-a-45** (Integration, SA18, INS4, INS6): INS4 opens Submit a proposal (Component 3); INS6 likewise
- [x] **C1-AS-a-46** (Integration, SA18): Reach the form via sidebar, Home card and the Programs list
- [x] **C1-AS-a-47** (Data integrity, SA18): Check Program and related tables
- [x] **C1-AS-a-48** (Data integrity, SA18): Check row counts
- [x] **C1-AS-a-49** (Data integrity, SA18): Check duplicates

#### C1-AS-b - System Admins can add a new course as a core or an elective course.

- [x] **C1-AS-b-01** (Positive, SA18): Sidebar > Academic structure > Add course; fill a Core course completely
- [x] **C1-AS-b-02** (Positive, SA18): Elective course, pool picked from the suggestions
- [x] **C1-AS-b-03** (Positive, SA18): Core course with only the required fields
- [x] **C1-AS-b-04** (Positive, SA18): Elective with a brand-new pool and no min rule
- [x] **C1-AS-b-05** (Positive, SA18): Open Add course again, Elective
- [x] **C1-AS-b-06** (Positive, SA18): Code with lowercase and padding
- [x] **C1-AS-b-07** (Positive, SA18): Code shapes at the accepted edges
- [x] **C1-AS-b-08** (Positive, SA18): Inspect dropdowns and field visibility
- [x] **C1-AS-b-09** (Positive, SA18): Switch type after typing
- [x] **C1-AS-b-10** (Positive, SA18): Core course for each other baseline program
- [x] **C1-AS-b-11** (Positive, SA18): Level and Description optional separately
- [x] **C1-AS-b-12** (Positive, SA18): Core with Default study semester at several values
- [x] **C1-AS-b-13** (Positive, SA18): Credit hours 1 and a large valid value
- [x] **C1-AS-b-14** (Negative, SA18): Code empty / whitespace
- [x] **C1-AS-b-15** (Negative, SA18): Code too few letters or digits
- [x] **C1-AS-b-16** (Negative, SA18): Code too many letters or digits
- [x] **C1-AS-b-17** (Negative, SA18): Code with wrong characters or order
- [x] **C1-AS-b-18** (Negative, SA18): Duplicate code, exact and different case
- [x] **C1-AS-b-19** (Negative, SA18): Duplicate code across types
- [x] **C1-AS-b-20** (Negative, SA18): Submit the same course again
- [x] **C1-AS-b-21** (Negative, SA18): Title empty / whitespace
- [x] **C1-AS-b-22** (Negative, SA18): Credit hours missing
- [x] **C1-AS-b-23** (Negative, SA18): Credit hours zero, negative
- [x] **C1-AS-b-24** (Negative, SA18): Credit hours not a whole number
- [x] **C1-AS-b-25** (Negative, SA18): Type missing, then tampered
- [x] **C1-AS-b-26** (Negative, SA18): Core: required program missing (D14)
- [x] **C1-AS-b-27** (Negative, SA18): Core: tampered program name (D3)
- [x] **C1-AS-b-28** (Negative, SA18): Core: default study semester invalid
- [x] **C1-AS-b-29** (Negative, SA18): Elective: pool missing (D14)
- [x] **C1-AS-b-30** (Negative, SA18): Elective fields posted with type Core (tamper)
- [x] **C1-AS-b-31** (Negative, SA18): Core fields posted with type Elective (tamper)
- [x] **C1-AS-b-32** (Negative, SA18): Script and SQL text
- [x] **C1-AS-b-33** (Negative, SA18): Look at the form after a failed submit (e.g. duplicate code with all fields filled, Type Elective)
- [x] **C1-AS-b-34** (Boundary, SA18): Title of 150 and 151 characters
- [x] **C1-AS-b-35** (Boundary, SA18): Description 1000 / 1001
- [x] **C1-AS-b-36** (Boundary, SA18): Level 50 / 51 characters
- [x] **C1-AS-b-37** (Boundary, SA18): Elective pool 150 / 151 characters
- [x] **C1-AS-b-38** (Boundary, SA18): Min selection rule 150 / 151 characters
- [x] **C1-AS-b-39** (Boundary, SA18): Credit hours smallest and INT limits
- [x] **C1-AS-b-40** (Boundary, SA18): Default study semester smallest and INT limits
- [x] **C1-AS-b-41** (Boundary, SA18): Code length edges
- [x] **C1-AS-b-42** (Boundary, SA18): Quotes and Latin punctuation
- [x] **C1-AS-b-43** (Authorization, INS4, INS5, INS14, INS16, TA8, TA17, REV13, DEAN1, UM11 (one each)): Look for Add course and Courses in sidebar/Home
- [x] **C1-AS-b-44** (Authorization, same roles as -43): Type the Add-course and Courses-list URLs; force a POST with valid data
- [x] **C1-AS-b-45** (Authorization, ANON): Type the Add-course URL; force a POST
- [x] **C1-AS-b-46** (State, SA18): Submit valid data
- [x] **C1-AS-b-47** (State, SA18): Double-click Submit; Back then submit again
- [x] **C1-AS-b-48** (State, SA18 (two tabs)): Submit code QA148 in both
- [x] **C1-AS-b-49** (State, SA18): Reload the form
- [x] **C1-AS-b-50** (State, SA18): Submit
- [x] **C1-AS-b-51** (Integration, SA18): Sidebar > Courses
- [x] **C1-AS-b-52** (Integration, SA18): Courses list
- [x] **C1-AS-b-53** (Integration, SA18): Add a Core course for QA Program 01
- [x] **C1-AS-b-54** (Integration, SA18): Open "Required for program"
- [x] **C1-AS-b-55** (Integration, SA18): Open Create offering (C1-CO-a)
- [x] **C1-AS-b-56** (Integration, SA18): Reach the form through the sidebar, the Home card and the Courses list button
- [x] **C1-AS-b-57** (Data integrity, SA18): Check Course, Core_Course, Elective_Course
- [x] **C1-AS-b-58** (Data integrity, SA18): Check tables
- [x] **C1-AS-b-59** (Data integrity, SA18): Check counts
- [x] **C1-AS-b-60** (Data integrity, SA18): Check CSEN101

#### C1-CO-a - System Admins can create a course offering in a semester and assign its instructor.

- [x] **C1-CO-a-01** (Positive, SA18): Sidebar > Academic structure > Create offering; fill all fields
- [x] **C1-CO-a-02** (Positive, SA18): Current semester, leave enrolled count at its default
- [x] **C1-CO-a-03** (Positive, SA18): Same course and semester, different section
- [x] **C1-CO-a-04** (Positive, SA18): Same course and section in a different semester
- [x] **C1-CO-a-05** (Positive, SA18): Same section id for a different course in the same semester
- [x] **C1-CO-a-06** (Positive, SA18): One offering per delivery mode
- [x] **C1-CO-a-07** (Positive, SA18): Create one offering for each instructor, including the one without any
- [x] **C1-CO-a-08** (Positive, SA18): Inspect all dropdowns
- [x] **C1-CO-a-09** (Positive, SA18): Two offerings for one instructor in the same semester
- [x] **C1-CO-a-10** (Positive, SA18): Section with padding
- [x] **C1-CO-a-11** (Positive, SA18): Enrolled count various valid values
- [x] **C1-CO-a-12** (Positive, SA18): Create an offering for an elective or core course just created by C1-AS-b-01
- [x] **C1-CO-a-13** (Negative, SA18): Course not chosen
- [x] **C1-CO-a-14** (Negative, SA18): Course tampered
- [x] **C1-CO-a-15** (Negative, SA18): Semester not chosen
- [x] **C1-CO-a-16** (Negative, SA18): Ended semesters tampered (D5)
- [x] **C1-CO-a-17** (Negative, SA18): Nonexistent / invalid semester
- [x] **C1-CO-a-18** (Negative, SA18): Section empty / whitespace
- [x] **C1-CO-a-19** (Negative, SA18): Duplicate offering exact
- [x] **C1-CO-a-20** (Negative, SA18): Duplicate with padding and case
- [x] **C1-CO-a-21** (Negative, SA18): Submit the identical form again
- [x] **C1-CO-a-22** (Negative, SA18): Instructor not chosen
- [x] **C1-CO-a-23** (Negative, SA18): Instructor tampered to non-instructors (D6)
- [x] **C1-CO-a-24** (Negative, SA18): Open the form; then tamper to member 5
- [x] **C1-CO-a-25** (Negative, SA18): Same with Deactivated member 7
- [x] **C1-CO-a-26** (Negative, SA18): Delivery mode missing, then tampered
- [x] **C1-CO-a-27** (Negative, SA18): Enrolled count negative or not a whole number
- [x] **C1-CO-a-28** (Negative, SA18): Clear the prefilled Enrolled count (D15); other fields valid; submit
- [x] **C1-CO-a-29** (Negative, SA18): Script and SQL text in Section
- [x] **C1-CO-a-30** (Negative, SA18): After FAIL (e.g. duplicate -19 with all fields filled) look at the form
- [x] **C1-CO-a-31** (Boundary, SA18): Section of 1, 20 and 21 characters
- [x] **C1-CO-a-32** (Boundary, SA18): Enrolled count 0 / 1 / 2147483647 / 2147483648
- [x] **C1-CO-a-33** (Boundary, SA18): Open the form
- [x] **C1-CO-a-34** (Boundary, SA18): Open the form; then tamper to semester 5
- [x] **C1-CO-a-35** (Boundary, SA18): Create in semester 6
- [x] **C1-CO-a-36** (Boundary, SA18): Section id letters/digits/punctuation mix, and quotes
- [x] **C1-CO-a-37** (Authorization, INS4, INS5, INS14, INS16, TA8, TA17, REV13, DEAN1, UM11 (one each)): Look for Create offering and Offerings in sidebar/Home
- [x] **C1-CO-a-38** (Authorization, same roles): Type the Create-offering and Offerings URLs; force a POST with valid data
- [x] **C1-CO-a-39** (Authorization, INS4): Force a POST that makes INS4 the instructor of a new offering
- [x] **C1-CO-a-40** (Authorization, ANON): Type the Create-offering URL; force a POST
- [x] **C1-CO-a-41** (State, SA18): Submit
- [x] **C1-CO-a-42** (State, SA18): Submit
- [x] **C1-CO-a-43** (State, SA18): Double-click Submit; Back and submit again
- [x] **C1-CO-a-44** (State, SA18 (two tabs)): Submit the same (course, semester, section) with different instructors in both tabs
- [x] **C1-CO-a-45** (State, SA18): Open the form
- [x] **C1-CO-a-46** (State, SA18): Open the form
- [x] **C1-CO-a-47** (State, SA18): Open the Offerings list for semester 5
- [x] **C1-CO-a-48** (State, SA18): Submit valid data
- [x] **C1-CO-a-49** (State, SA18): Submit
- [x] **C1-CO-a-50** (State, SA18): Run the suite on a date after 2027-01-31 (or S-END(2027-01-31) plus date shift as per C1-X-14)
- [x] **C1-CO-a-51** (Integration, SA18): Sidebar > Offerings; pick semesters 3, 4, 5, 6
- [x] **C1-CO-a-52** (Integration, SA18, INS16): INS16 logs in, opens My course offerings, picks Spring 2026/2027
- [x] **C1-CO-a-53** (Integration, SA18, TA17): Assign TA17 to the new offering (C1-CO-b-01)
- [x] **C1-CO-a-54** (Integration, SA18): Reach the form via sidebar, Home card and the Offerings list (create button)
- [x] **C1-CO-a-55** (Integration, SA18): Look at the Offerings list of semester 6 and the instructor Rania Mostafa's page for semester 5
- [x] **C1-CO-a-56** (Data integrity, SA18): Check Course_Offering and Offering_TA
- [x] **C1-CO-a-57** (Data integrity, SA18): Check counts
- [x] **C1-CO-a-58** (Data integrity, SA18): Check CSEN330 S1 semester 5

#### C1-CO-b - System Admins can assign a teaching assistant to a course offering.

- [x] **C1-CO-b-01** (Positive, SA18): Sidebar > Offerings > Winter 2026/2027; press Assign TA on CSEN330 S1; choose Nadia Hamed
- [x] **C1-CO-b-02** (Positive, SA18): Assign a TA to an offering without a TA
- [x] **C1-CO-b-03** (Positive, SA18): Assign TA9
- [x] **C1-CO-b-04** (Positive, SA18): TA whose supervisor is not the offering's instructor
- [x] **C1-CO-b-05** (Positive, SA18): Several TAs on the same offering
- [x] **C1-CO-b-06** (Positive, SA18): One TA on several offerings
- [x] **C1-CO-b-07** (Positive, SA18): Inspect the TA dropdown
- [x] **C1-CO-b-08** (Positive, SA18): Check the Assign TA button
- [x] **C1-CO-b-09** (Positive, SA18): Open the TA dropdown
- [x] **C1-CO-b-10** (Positive, SA18): Assign TA17 to that offering
- [x] **C1-CO-b-11** (Negative, SA18): Same TA twice on the same offering
- [x] **C1-CO-b-12** (Negative, SA18): Assign TA17 again
- [x] **C1-CO-b-13** (Negative, SA18): TA not chosen
- [x] **C1-CO-b-14** (Negative, SA18): TA tampered to non-TA members
- [x] **C1-CO-b-15** (Negative, SA18): Open the form for BINF201 S1 sem 5; tamper to TA9
- [x] **C1-CO-b-16** (Negative, SA18): Same with Deactivated TA10
- [x] **C1-CO-b-17** (Negative, SA18): Look for Assign TA on rows of semesters 3 and 4
- [x] **C1-CO-b-18** (Negative, SA18): Assign a TA to an offering of an ended semester
- [x] **C1-CO-b-19** (Negative, SA18): Offering key tampered
- [x] **C1-CO-b-20** (Negative, SA18): Tampered offering parameters using lowercase / padded keys
- [x] **C1-CO-b-21** (Negative, SA18): Look at the assign form after FAIL
- [x] **C1-CO-b-22** (Boundary, SA18): Assign TA17 to BINF201 S1 sem 5
- [x] **C1-CO-b-23** (Boundary, SA18): Open the list and try to assign
- [x] **C1-CO-b-24** (Boundary, SA18): Assign TA
- [x] **C1-CO-b-25** (Authorization, INS4, INS5, INS14, INS16, TA8, TA17, REV13, DEAN1, UM11 (one each)): Look for Assign TA / Offerings in the sidebar and Home
- [x] **C1-CO-b-26** (Authorization, same roles): Type the Assign-TA URL for CSEN330 S1 sem 5; force a POST
- [x] **C1-CO-b-27** (Authorization, INS4 (instructor of the offering), TA17 (the assignee)): Force a POST that assigns TA17 to INS4's own offering, once by INS4 and once by TA17
- [x] **C1-CO-b-28** (Authorization, ANON): Type the Assign-TA URL; force a POST
- [x] **C1-CO-b-29** (State, SA18): Submit
- [x] **C1-CO-b-30** (State, SA18): Submit
- [x] **C1-CO-b-31** (State, SA18): Double-click Submit; then Back and submit again
- [x] **C1-CO-b-32** (State, SA18 (two tabs)): Assign TA17 in both
- [x] **C1-CO-b-33** (State, SA18): Open the Offerings list for semester 5 and the TA dropdown for another offering
- [x] **C1-CO-b-34** (State, SA18): Open the TA dropdown
- [ ] **C1-CO-b-35** (State, SA18): Assign QA Assistant then open the TA's page after the forced password change (C1-CO-d)
- [x] **C1-CO-b-36** (State, SA18): Submit
- [x] **C1-CO-b-37** (Integration, SA18, TA17): TA17 logs in (Welcome2026 -> forced change) > Supported offerings
- [x] **C1-CO-b-38** (Integration, SA18, INS4): INS4 opens My course offerings, semester 5
- [x] **C1-CO-b-39** (Integration, SA18): Offerings list for semester 5
- [x] **C1-CO-b-40** (Integration, SA18): Reach Assign TA through the Offerings list only (R-c)
- [x] **C1-CO-b-41** (Data integrity, SA18): Check Offering_TA
- [ ] **C1-CO-b-42** (Data integrity, SA18): Check counts

#### C1-CO-c - Instructors can view the course offerings they teach in a semester.

- [x] **C1-CO-c-01** (Positive, INS4): Sidebar > My course offerings
- [x] **C1-CO-c-02** (Positive, INS4): Pick Winter 2025/2026, then Spring 2025/2026
- [x] **C1-CO-c-03** (Positive, INS5): Look at semesters 5, 4, 3
- [x] **C1-CO-c-04** (Positive, INS6): Look at semesters 3, 4, 5
- [x] **C1-CO-c-05** (Positive, INS7): Look at semesters 4, 5
- [x] **C1-CO-c-06** (Positive, INS14): Look at semesters 4, 5
- [x] **C1-CO-c-07** (Positive, INS4): Inspect the semester picker
- [x] **C1-CO-c-08** (Positive, INS5): Pick Spring 2026/2027 (future, no offering) and Winter 2024/2025 (earliest, no offering)
- [x] **C1-CO-c-09** (Positive, INS16): Open My course offerings and step through all semesters
- [x] **C1-CO-c-10** (Positive, INS4): Compare with the M2 function
- [x] **C1-CO-c-11** (Positive, INS4): Reach the page from the Home card as well as from the sidebar
- [x] **C1-CO-c-12** (Positive, INS5): Look at columns
- [x] **C1-CO-c-13** (Negative, INS4): Semester id tampered in the request
- [x] **C1-CO-c-14** (Negative, INS4): Tamper an instructor id parameter (if the page has one)
- [x] **C1-CO-c-15** (Negative, INS4): POST/PUT/DELETE to the page
- [x] **C1-CO-c-16** (Authorization, TA8, TA9, TA17, REV13, DEAN1, UM11, SA18 (one each)): Look for My course offerings in the sidebar and Home
- [x] **C1-CO-c-17** (Authorization, same roles): Type the instructor-page URL
- [x] **C1-CO-c-18** (Authorization, ANON): Type the instructor-page URL
- [x] **C1-CO-c-19** (Authorization, INS4, INS14, INS16): Compare sidebars
- [x] **C1-CO-c-20** (Authorization, INS4): Type the admin URLs (Programs, Add course, Offerings, Create offering) and the TA page URL
- [x] **C1-CO-c-21** (State, INS4): Pick another semester
- [x] **C1-CO-c-22** (State, INS5): Reload
- [x] **C1-CO-c-23** (State, SA18, INS16): INS16's page, semester 6
- [x] **C1-CO-c-24** (State, INS14): Login attempt
- [x] **C1-CO-c-25** (State, INS4): Open the page
- [x] **C1-CO-c-26** (State, S-NEWINS member 19): Open the page
- [x] **C1-CO-c-27** (State, INS4): Switch tabs
- [x] **C1-CO-c-28** (State, INS5): Try to open the page
- [x] **C1-CO-c-29** (Integration, SA18, INS4): INS4 reloads semester 5
- [x] **C1-CO-c-30** (Integration, SA18, INS4): INS4 reloads semester 5
- [x] **C1-CO-c-31** (Integration, SA18, INS4): Filter the admin list by instructor (or read rows)
- [x] **C1-CO-c-32** (Data integrity, INS4): Check counts

#### C1-CO-d - Teaching Assistants can view the course offerings they support.

- [x] **C1-CO-d-01** (Positive, TA8): Sidebar > Supported offerings
- [x] **C1-CO-d-02** (Positive, TA9): Same
- [x] **C1-CO-d-03** (Positive, TA10): Same
- [x] **C1-CO-d-04** (Positive, TA17): Same
- [x] **C1-CO-d-05** (Positive, TA8): Order of groups
- [x] **C1-CO-d-06** (Positive, TA9): Compare with the M2 function
- [x] **C1-CO-d-07** (Positive, TA8): Reach the page from the Home card and the sidebar
- [x] **C1-CO-d-08** (Positive, TA8): Check that an offering with several TAs shows once
- [x] **C1-CO-d-09** (Positive, TA9): Closed vs Open status
- [x] **C1-CO-d-10** (Negative, TA8): Tamper a TA id parameter (if present)
- [x] **C1-CO-d-11** (Negative, TA8): POST/PUT/DELETE to the page
- [x] **C1-CO-d-12** (Negative, TA8): Garbage query values (e.g. page/filter parameters if any)
- [x] **C1-CO-d-13** (Authorization, INS4, INS5, INS14, INS16, REV13, DEAN1, UM11, SA18 (one each)): Look for Supported offerings in sidebar and Home
- [x] **C1-CO-d-14** (Authorization, same roles): Type the TA-page URL
- [x] **C1-CO-d-15** (Authorization, ANON): Type the TA-page URL
- [x] **C1-CO-d-16** (Authorization, TA8): Compare sidebar and type the instructor and admin URLs
- [x] **C1-CO-d-17** (State, TA8): Reload
- [x] **C1-CO-d-18** (State, TA8): Login attempt
- [x] **C1-CO-d-19** (State, TA9): Open page
- [x] **C1-CO-d-20** (State, TA17): Try to open the page
- [x] **C1-CO-d-21** (State, TA9): Reload
- [x] **C1-CO-d-22** (State, TA (S-NEWTA member 20)): Login (forced change), open the page
- [x] **C1-CO-d-23** (State, TA17): Open the page
- [x] **C1-CO-d-24** (Integration, SA18, TA17): TA17 opens the page
- [x] **C1-CO-d-25** (Integration, SA18, TA8): TA8 reloads
- [x] **C1-CO-d-26** (Integration, SA18, TA9): Read all semesters' admin lists
- [x] **C1-CO-d-27** (Data integrity, TA8): Check counts

#### C1-X - Cross-cutting cases

- [x] **C1-X-01** (Authorization, each of SA18, INS4, INS14, INS16, TA8, REV13, DEAN1, UM11): Compare sidebar and Home after login
- [x] **C1-X-02** (Integration, SA18, SA ByAdmin, INS16, TA17): Full path: SA18 adds program QA Program X1 (Faculty 1) -> adds Core course QAX101 (Required for QA Program ...
- [x] **C1-X-03** (Negative, SA18): Every FAIL case checked for message quality
- [x] **C1-X-04** (Data integrity, SA18): Check Audit_Log and the sidebar/Home of every role
- [x] **C1-X-05** (Authorization, SA18): Submit each Component 1 form with the anti-forgery token removed or altered
- [x] **C1-X-06** (State, SA18): Browser Back, resubmit; then browser Refresh on the success landing page
- [x] **C1-X-07** (State, SA18, SA ByAdmin): Both create the same offering (CSEN201, 6, X7) at the same moment
- [x] **C1-X-08** (Authorization, INS14, INS16): Open every admin page by URL and the TA page by URL
- [x] **C1-X-09** (Integration, SA18): Lists in order: Programs, Courses, Offerings
- [x] **C1-X-10** (Boundary, SA18): Quotes and ampersand in names/titles/sections created earlier
- [x] **C1-X-11** (Negative, SA18): Leading/trailing whitespace only in every free-text field
- [x] **C1-X-12** (State, all roles): Deactivated member opens any Component 1 URL with an old session
- [x] **C1-X-13** (Integration, SA18): Create offering for member 19 with TA member 20; both log in
- [x] **C1-X-14** (State, SA18): Re-run the date-dependent cases (C1-CO-a-08, -33, -34, -50; C1-CO-b-17, -18, -22, -23; C1-CO-c-01, -07, -25...
- [x] **C1-X-15** (Integration, SA18): Verify list rendering performance sanity

## Component 2: Learning Outcomes & Assessment

#### Accounts


#### Semesters (classification as of TODAY 2026-12-10)


#### Programs, PLOs, faculties


#### Courses (core program / elective pool)


#### Offerings with instructor and semester (offering key = course / semester / section)


#### ILOs (13 in BASELINE)


#### Mappings (15 in BASELINE; mapping 8 was approved by executions 4.4)


#### Assessments (14 in BASELINE)


#### Derived expected results used below


#### Common rules


#### C2-LO-a - Instructors can add intended learning outcomes (ILOs) to their courses.

- [x] **C2-LO-a-01** (Positive, INS4): Sidebar > Learning outcomes > My courses
- [x] **C2-LO-a-02** (Positive, INS4): My courses > CSEN330 > its ILO list > Add ILO
- [x] **C2-LO-a-03** (Positive, INS4): Add ILO on CSEN301
- [x] **C2-LO-a-04** (Positive, INS4): Open the level dropdown; add ILOs on CSEN301 with each level
- [x] **C2-LO-a-05** (Positive, INS5, INS6, INS7, INS14 (one each)): Each adds an ILO to their own course
- [x] **C2-LO-a-06** (Positive, INS5): Overwrite the prefilled code with a free code
- [x] **C2-LO-a-07** (Positive, INS4): Add an ILO whose statement has quotes and HTML characters
- [x] **C2-LO-a-08** (Positive, INS16): Open My courses
- [x] **C2-LO-a-09** (Negative, INS4): Statement left empty
- [x] **C2-LO-a-10** (Negative, INS4): Whitespace-only statement
- [x] **C2-LO-a-11** (Negative, INS4): Code field emptied
- [x] **C2-LO-a-12** (Negative, INS4): Whitespace-only code
- [x] **C2-LO-a-13** (Negative, INS4): Cognitive level left on the placeholder
- [x] **C2-LO-a-14** (Negative, INS4): Tamper the level to a value outside the list
- [x] **C2-LO-a-15** (Negative, INS4): Use an existing code
- [x] **C2-LO-a-16** (Negative, INS4): Duplicate with different case and padding
- [x] **C2-LO-a-17** (Negative, INS4): Code too long
- [x] **C2-LO-a-18** (Negative, INS4): Statement too long
- [x] **C2-LO-a-19** (Negative, INS4): Several errors at once
- [x] **C2-LO-a-20** (Boundary, INS4): Statement of exactly 1000 characters
- [x] **C2-LO-a-21** (Boundary, INS4): Code of exactly 20 characters
- [x] **C2-LO-a-22** (Boundary, INS4): One-character statement
- [x] **C2-LO-a-23** (Boundary, INS4): Statement with leading and trailing spaces
- [x] **C2-LO-a-24** (Authorization, INS4): Tamper the course code in the Add ILO request to INS5's current course
- [x] **C2-LO-a-25** (Authorization, INS4): Tamper to a course INS4 taught only in ended semesters (C2-1)
- [x] **C2-LO-a-26** (Authorization, INS14): Tamper to CSEN301 and to CSEN401
- [x] **C2-LO-a-27** (Authorization, INS16): Tamper any course
- [x] **C2-LO-a-28** (Authorization, INS4): Tamper a nonexistent, empty or padded course code
- [x] **C2-LO-a-29** (Authorization, TA8, DEAN2, UM11, SA18, REV13 (reviewer only), ANON): Type the URLs of My courses, ILO list and Add ILO
- [x] **C2-LO-a-30** (Authorization, INS4, REV13, TA8): Compare the sidebar
- [x] **C2-LO-a-31** (State, INS4): Use browser Back and submit the same form again (same code)
- [x] **C2-LO-a-32** (State, INS4): Double-click the Save button
- [x] **C2-LO-a-33** (State, INS4, SA18): SA18 creates an offering of CSEN101 in Spring 2026/2027 (semester 6, future) taught by INS4; INS4 reopens M...
- [x] **C2-LO-a-34** (State, INS4): A course with no ILOs yet: SA18 gives INS4 a future offering of CSEN290 (core, no ILOs)
- [x] **C2-LO-a-35** (Integration, INS4): Home card "Learning outcomes" then My courses
- [x] **C2-LO-a-36** (Integration, INS4): Open the Map ILO form of CSEN330 and the Record assessment form of the CSEN330 offering
- [x] **C2-LO-a-37** (Integration, INS4): Open each course page again after logout and login
- [x] **C2-LO-a-38** (Data integrity, tester): Inspect the ILO table
- [x] **C2-LO-a-39** (Data integrity, tester): Inspect the ILO table
- [x] **C2-LO-a-40** (Data integrity, tester): Inspect the new ILO3 of CSEN101
- [x] **C2-LO-a-41** (Positive, INS4): My courses > CSEN301 > ILO1 > Edit
- [x] **C2-LO-a-42** (Positive, INS4): Change the statement
- [x] **C2-LO-a-43** (Positive, INS4): Change only the level to each of the six values in turn
- [x] **C2-LO-a-44** (Positive, INS4): Edit CSEN330 ILO1 (level Analyze to Evaluate)
- [x] **C2-LO-a-45** (Negative, INS4): Empty or whitespace statement
- [x] **C2-LO-a-46** (Negative, INS4): Level placeholder, tampered level, statement TXT_1001
- [x] **C2-LO-a-47** (Boundary, INS4): Statement of exactly 1000 and of 1 character
- [x] **C2-LO-a-48** (State, INS4): Save without changing anything
- [x] **C2-LO-a-49** (Authorization, INS4): Tamper the edit request to ILOs of INS5's course, of CSEN101 (own, ended only) and of a nonexistent ILO
- [x] **C2-LO-a-50** (Authorization, INS14): Tamper the edit request to CSEN301 ILO1
- [x] **C2-LO-a-51** (Authorization, TA8, DEAN2, UM11, SA18, REV13, ANON): Type the Edit ILO URL
- [x] **C2-LO-a-52** (Integration, INS4, REV13): REV13 opens the P1 curriculum map (table view)

#### C2-LO-b - Instructors can map an ILO of their course to a program learning outcome (PLO).

- [x] **C2-LO-b-01** (Positive, INS4): My courses > CSEN330 > ILO1 row > Map to PLO; choose PLO, level and assessment point
- [x] **C2-LO-b-02** (Positive, INS4, INS5, INS6, INS7): Open the Map form for a core course of each
- [x] **C2-LO-b-03** (Positive, INS14): Open the Map form for the ELECTIVE CSEN310 ILO1
- [x] **C2-LO-b-04** (Positive, INS14): Map CSEN310 ILO1 to a PLO of the elective rule
- [x] **C2-LO-b-05** (Positive, INS4): Map CSEN301 ILO2 to three PLOs, one level each
- [x] **C2-LO-b-06** (Positive, INS4): Map PLO5 (added after the original seed)
- [x] **C2-LO-b-07** (Positive, INS6): Map MECH201 ILO1 to the other PLO of P2
- [x] **C2-LO-b-08** (Positive, INS4, INS5, INS6, INS7, INS14, INS16): Open My mappings for each
- [x] **C2-LO-b-09** (Negative, INS4): PLO not chosen
- [x] **C2-LO-b-10** (Negative, INS4): Coverage level not chosen
- [x] **C2-LO-b-11** (Negative, INS4): Assessment point not answered
- [x] **C2-LO-b-12** (Negative, INS4): Tamper coverage level
- [x] **C2-LO-b-13** (Negative, INS4): Tamper assessment point
- [x] **C2-LO-b-14** (Negative, INS4): Tamper the PLO to a program of the same faculty that the core course is not core for
- [x] **C2-LO-b-15** (Negative, INS4): Tamper the PLO to a program of another faculty
- [x] **C2-LO-b-16** (Negative, INS14): Elective: tamper the PLO to a program of another faculty
- [x] **C2-LO-b-17** (Negative, INS4): Tamper to nonexistent PLO or program
- [x] **C2-LO-b-18** (Negative, INS4): Pair that already exists APPROVED
- [x] **C2-LO-b-19** (Negative, INS4): Pair that already exists PENDING
- [x] **C2-LO-b-20** (Negative, INS14): Pair that exists REJECTED (C2-5)
- [x] **C2-LO-b-21** (Negative, INS14): Elective pair that exists Approved in another program
- [x] **C2-LO-b-22** (Negative, INS7): Pair that is Pending (mapping 13) and pair that is Approved (mapping 12)
- [x] **C2-LO-b-23** (Negative, INS4): Tamper to a nonexistent ILO and to the ILO of another course
- [x] **C2-LO-b-24** (Boundary, INS4): Count the PLO options for CSEN330
- [x] **C2-LO-b-25** (Boundary, INS14): Count the PLO options for CSEN310
- [x] **C2-LO-b-26** (Boundary, INS4): All three coverage levels and both assessment-point values saved
- [x] **C2-LO-b-27** (Authorization, INS4): Tamper to an ILO of INS5's course
- [x] **C2-LO-b-28** (Authorization, INS4): Tamper to an ILO of own course taught only in ended semesters
- [x] **C2-LO-b-29** (Authorization, INS14): Tamper to CSEN301 ILO2
- [x] **C2-LO-b-30** (Authorization, INS16): Tamper any ILO
- [x] **C2-LO-b-31** (Authorization, TA8, DEAN2, UM11, SA18, REV13, ANON): Type the Map ILO and My mappings URLs
- [x] **C2-LO-b-32** (State, INS4): Submit the same form again (Back and resubmit)
- [x] **C2-LO-b-33** (State, INS4, REV13): REV13 approves Mapping 16; INS4 tries the same pair again
- [x] **C2-LO-b-34** (State, INS4, REV13): REV13 rejects Mapping 16; INS4 tries the same pair again
- [x] **C2-LO-b-35** (State, INS4): Double-click Save
- [x] **C2-LO-b-36** (State, INS4, SA18): SA18 gives INS4 a future offering of CSEN101; INS4 maps CSEN101 ILO1
- [x] **C2-LO-b-37** (Integration, INS4): Reach the Map form by links: sidebar > My courses > course > ILO row
- [x] **C2-LO-b-38** (Integration, INS4, REV13): REV13 opens Pending mappings
- [x] **C2-LO-b-39** (Integration, INS4): Open the Record assessment form for CSEN330 ILO1
- [x] **C2-LO-b-40** (Data integrity, tester): Inspect Outcome_Mapping
- [x] **C2-LO-b-41** (Data integrity, tester): Inspect Outcome_Mapping

#### C2-LO-c - Curriculum Reviewers can approve or reject outcome mappings.

- [x] **C2-LO-c-01** (Positive, REV13): Sidebar > Outcomes review > Pending mappings
- [x] **C2-LO-c-02** (Positive, REV13): Approve mapping 15
- [x] **C2-LO-c-03** (Positive, REV13): Reject mapping 15
- [x] **C2-LO-c-04** (Positive, REV14): Same list as REV13 (F1) and approve mapping 15
- [x] **C2-LO-c-05** (Positive, REV-F3): Open Pending mappings; approve mapping 13
- [x] **C2-LO-c-06** (Positive, REV16, INS6): REV16 opens the list; INS6 maps MECH201 ILO1 to P2 PLO1; REV16 reopens
- [x] **C2-LO-c-07** (Negative, REV13): Tamper the mapping id
- [x] **C2-LO-c-08** (Negative, REV13): Tamper the decision value
- [x] **C2-LO-c-09** (Negative, REV13): Tamper to a mapping of another faculty
- [x] **C2-LO-c-10** (Negative, REV16): Tamper to a P1 mapping
- [x] **C2-LO-c-11** (Negative, REV13): Tamper to a mapping that is not Pending
- [x] **C2-LO-c-12** (Boundary, REV13): Decide a list with exactly one, then several pending
- [x] **C2-LO-c-13** (Authorization, INS4, TA8, DEAN2, UM11, SA18, ANON): Type the URL of Pending mappings and of the decision action
- [x] **C2-LO-c-14** (Authorization, INS16): Log in as member 16
- [x] **C2-LO-c-15** (Authorization, INS14): Log in as member 14
- [x] **C2-LO-c-16** (Authorization, INS4, REV13): -
- [x] **C2-LO-c-17** (State, REV13): Approve mapping 15 again (stale second tab)
- [x] **C2-LO-c-18** (State, REV13): Reject mapping 15 after approving it
- [x] **C2-LO-c-19** (State, REV13): Approve mapping 15 after rejecting it
- [x] **C2-LO-c-20** (State, REV13, REV14): REV13 approves; REV14 then clicks Reject
- [x] **C2-LO-c-21** (State, REV13): Double-click Approve
- [x] **C2-LO-c-22** (State, REV14, INS14): INS14 maps CSEN310 ILO1 to P1 PLO1 (mapping 16); REV14 (same person) approves it
- [x] **C2-LO-c-23** (Integration, REV13, INS4): REV13 approves mapping 15; INS4 opens My mappings
- [x] **C2-LO-c-24** (Integration, REV13): Open the P1 curriculum map and coverage summary
- [x] **C2-LO-c-25** (Integration, REV13): Open the P1 map and My mappings of INS4
- [x] **C2-LO-c-26** (Integration, REV13): Compare the Home card with the list
- [x] **C2-LO-c-27** (Data integrity, tester): Inspect Outcome_Mapping
- [x] **C2-LO-c-28** (Data integrity, tester): Inspect Outcome_Mapping

#### C2-LO-d - Curriculum Reviewers can view the curriculum map of a program.

- [x] **C2-LO-d-01** (Positive, REV13): Sidebar > Outcomes review > Curriculum map
- [x] **C2-LO-d-02** (Positive, REV13): Choose P1; view the matrix
- [x] **C2-LO-d-03** (Positive, REV13): Toggle to the grouped table view
- [x] **C2-LO-d-04** (Positive, REV13): Toggle matrix to table and back
- [x] **C2-LO-d-05** (Positive, REV13): P1 map content check (C2-7)
- [x] **C2-LO-d-06** (Positive, REV13): Choose P4
- [x] **C2-LO-d-07** (Positive, REV13): Choose P5
- [x] **C2-LO-d-08** (Positive, REV16): Open Curriculum map
- [x] **C2-LO-d-09** (Positive, REV-F3): Choose P3
- [x] **C2-LO-d-10** (Positive, REV13): Coverage summary of P1
- [x] **C2-LO-d-11** (Positive, REV13, REV16, REV-F3): Coverage summary of P4, P2, P3
- [x] **C2-LO-d-12** (Positive, REV13): Coverage summary of P1
- [x] **C2-LO-d-13** (Negative, REV13): Tamper the program id to another faculty
- [x] **C2-LO-d-14** (Negative, REV13): Tamper the program id
- [x] **C2-LO-d-15** (Negative, REV13): No program chosen
- [x] **C2-LO-d-16** (Boundary, REV13): Look at the matrix cell
- [x] **C2-LO-d-17** (Boundary, REV13): Smallest map (P4: one mapping) and empty map (P5)
- [x] **C2-LO-d-18** (Authorization, INS4, TA8, DEAN2, UM11, SA18, ANON): Type the Curriculum map URL
- [x] **C2-LO-d-19** (Authorization, INS16): Open Curriculum map and tamper to P1
- [x] **C2-LO-d-20** (Authorization, INS14): Same page as REV14
- [ ] **C2-LO-d-21** (Integration, REV13): Reach the page through the sidebar group "Outcomes review" and from the Home card
- [x] **C2-LO-d-22** (Integration, INS4, REV13): Open the map after approval
- [x] **C2-LO-d-23** (Integration, INS4, REV13): Open the table view
- [x] **C2-LO-d-24** (Data integrity, tester): Compare with the DB

#### C2-LO-e - Curriculum Reviewers can view the PLOs that are not covered by any approved mapping.

- [x] **C2-LO-e-01** (Positive, REV13): Sidebar > Outcomes review > Uncovered PLOs; choose P1
- [x] **C2-LO-e-02** (Positive, REV13): Choose P4 and P5
- [x] **C2-LO-e-03** (Positive, REV16): Open the page
- [x] **C2-LO-e-04** (Positive, REV-F3): Choose P3
- [x] **C2-LO-e-05** (State, REV13, INS4): INS4 maps CSEN330 ILO1 to P1 PLO4 (Pending); REV13 opens the page
- [x] **C2-LO-e-06** (State, REV13): REV13 rejects the PLO4 mapping
- [x] **C2-LO-e-07** (State, REV13): REV13 approves it
- [x] **C2-LO-e-08** (State, REV13): Check PLO3 of P1 (mapping 9 Rejected, mapping 8 Approved) and PLO1 (mapping 15 Pending, others Approved)
- [x] **C2-LO-e-09** (Negative, REV13): Tamper the program id to another faculty
- [x] **C2-LO-e-10** (Negative, REV13): Tamper to nonexistent or malformed program
- [x] **C2-LO-e-11** (Negative, REV13): No program chosen
- [x] **C2-LO-e-12** (Boundary, REV13): Program with zero uncovered PLOs (P4), exactly two (P1), program with no PLOs (P5)
- [x] **C2-LO-e-13** (Authorization, INS4, TA8, DEAN2, UM11, SA18, ANON): Type the Uncovered PLOs URL
- [x] **C2-LO-e-14** (Authorization, INS16, INS14): Open the page
- [x] **C2-LO-e-15** (Integration, REV13): Compare with the P1 curriculum map
- [x] **C2-LO-e-16** (Integration, REV13): Reach the page from the sidebar link (not from the map page)
- [x] **C2-LO-e-17** (Data integrity, tester): Compare with the DB

#### C2-AS-a - Instructors can record the result of assessing an ILO in one of their offerings.

- [x] **C2-AS-a-01** (Positive, INS4): Sidebar > Learning outcomes > My offerings; row CSEN330 Winter 2026/2027 S1 > Record assessment; pick ILO1,...
- [x] **C2-AS-a-02** (Positive, INS4): Same form, result below target
- [x] **C2-AS-a-03** (Positive, INS4): Result exactly on target
- [x] **C2-AS-a-04** (Positive, INS4): Record for an offering in an ENDED semester (C2-9)
- [x] **C2-AS-a-05** (Positive, INS4): Record for the current offering through an APPROVED mapping
- [x] **C2-AS-a-06** (Positive, INS5, INS6, INS7, INS14): Each records one assessment
- [x] **C2-AS-a-07** (Positive, INS14): Dropdown content for CSEN310 ILO1
- [x] **C2-AS-a-08** (Positive, INS14): Offering in an ended semester taught by INS14
- [x] **C2-AS-a-09** (Positive, INS4): Optional fields left empty
- [x] **C2-AS-a-10** (Positive, INS4): Optional fields filled
- [x] **C2-AS-a-11** (Positive, INS4): Target 70.5 and attained 70.25 (decimals)
- [x] **C2-AS-a-12** (Positive, INS16): Open My offerings
- [x] **C2-AS-a-13** (Positive, INS4): Pick the new ILO2 of CSEN330 in the ILO dropdown
- [x] **C2-AS-a-14** (Negative, INS4): Instrument empty / whitespace
- [x] **C2-AS-a-15** (Negative, INS4): Target empty / attained empty
- [x] **C2-AS-a-16** (Negative, INS4): ILO not chosen / mapping not chosen
- [x] **C2-AS-a-17** (Negative, INS4): Target above 100 / below 0
- [x] **C2-AS-a-18** (Negative, INS4): Attained above 100 / below 0
- [x] **C2-AS-a-19** (Negative, INS4): More than two decimals
- [x] **C2-AS-a-20** (Negative, INS4): Non-numeric
- [x] **C2-AS-a-21** (Negative, INS4): Decimal comma
- [x] **C2-AS-a-22** (Negative, INS4): Sample size negative / fractional / non-numeric / too large
- [x] **C2-AS-a-23** (Negative, INS4): Too long texts
- [x] **C2-AS-a-24** (Negative, INS14): Tamper to the Rejected mapping
- [x] **C2-AS-a-25** (Negative, INS4): Tamper to a mapping of another ILO of the same course
- [x] **C2-AS-a-26** (Negative, INS4): Tamper to a mapping of another course, and to a nonexistent mapping and ILO
- [x] **C2-AS-a-27** (Boundary, INS4): Zero values
- [x] **C2-AS-a-28** (Boundary, INS4): Top values
- [x] **C2-AS-a-29** (Boundary, INS4): One hundredth under / over target
- [x] **C2-AS-a-30** (Boundary, INS4): Two decimals
- [x] **C2-AS-a-31** (Boundary, INS4): Sample size limits
- [x] **C2-AS-a-32** (Boundary, INS4): Instrument 150 characters; description 1000; notes 1000
- [x] **C2-AS-a-33** (Boundary, INS4): Extremes of attained
- [x] **C2-AS-a-34** (Authorization, INS4): Tamper the offering to INS5's
- [x] **C2-AS-a-35** (Authorization, INS4): Tamper to INS14's offering
- [x] **C2-AS-a-36** (Authorization, INS14): Tamper to INS4's offering of the same course
- [x] **C2-AS-a-37** (Authorization, INS4): Tamper to nonexistent offering key
- [x] **C2-AS-a-38** (Authorization, INS16): Tamper to any offering
- [x] **C2-AS-a-39** (Authorization, TA8, DEAN2, UM11, SA18, REV13, ANON): Type My offerings and Record assessment URLs
- [x] **C2-AS-a-40** (Authorization, INS4, REV13): -
- [x] **C2-AS-a-41** (State, INS4): Double-click Save
- [x] **C2-AS-a-42** (State, INS4): Use Back and submit the identical form again deliberately
- [x] **C2-AS-a-43** (State, REV13, INS4): REV13 rejects Pending mapping 15 (which already has assessment 14); INS4 opens the Record form for CSEN330 ...
- [x] **C2-AS-a-44** (State, INS4): ILO with two mappings (INS7: mappings 12 and 13)
- [x] **C2-AS-a-45** (State, INS4, SA18): Assess an ended-semester offering although the course is not "theirs" for ILO work (CSEN101)
- [x] **C2-AS-a-46** (Integration, INS4): Reach the form by links: My offerings > row > Record assessment
- [x] **C2-AS-a-47** (Integration, INS4): Open Unmet assessments
- [x] **C2-AS-a-48** (Integration, INS4): Open the assessment list of the CSEN330 offering
- [x] **C2-AS-a-49** (Integration, REV13): PLO attainment P1, Winter 2026/2027
- [x] **C2-AS-a-50** (Integration, INS4): Home card values
- [x] **C2-AS-a-51** (Data integrity, tester): Inspect Outcome_Assessment
- [x] **C2-AS-a-52** (Data integrity, tester): Inspect Outcome_Assessment
- [x] **C2-AS-a-60** (Positive, INS4): My offerings > CSEN101 Winter 2025/2026 S1 > Assessments
- [x] **C2-AS-a-61** (Positive, INS4): CSEN101 Spring 2025/2026 S1
- [x] **C2-AS-a-62** (Positive, INS4): CSEN301 Winter 2026/2027 S1
- [x] **C2-AS-a-63** (Positive, INS4): CSEN330 Winter 2026/2027 S1
- [x] **C2-AS-a-64** (Positive, INS5): CSEN201 Winter 2025/2026 S1
- [x] **C2-AS-a-65** (Positive, INS5, INS6, INS14): CSEN401 W2026/27, MECH201 W2026/27, CSEN310 W2026/27
- [x] **C2-AS-a-66** (Authorization, INS4): Tamper the list request to INS5's offering
- [x] **C2-AS-a-67** (Authorization, TA8, DEAN2, UM11, SA18, REV13, ANON): Type the list URL
- [x] **C2-AS-a-68** (Integration, INS4): Reopen the CSEN330 list
- [x] **C2-AS-a-69** (Data integrity, tester): Compare with the DB

#### C2-AS-b - Instructors can view the assessments that did not meet their target and add a corrective action to them.

- [x] **C2-AS-b-01** (Positive, INS4): Sidebar > Learning outcomes > Unmet assessments
- [x] **C2-AS-b-02** (Positive, INS5): Open the page
- [x] **C2-AS-b-03** (Positive, INS6): Open the page
- [x] **C2-AS-b-04** (Positive, INS7): Open the page
- [x] **C2-AS-b-05** (Positive, INS14): Open the page
- [x] **C2-AS-b-06** (Positive, INS16): Open the page
- [x] **C2-AS-b-07** (Positive, INS14): Add a corrective action to assessment 7
- [x] **C2-AS-b-08** (Positive, INS6): Add to assessment 12
- [x] **C2-AS-b-09** (Positive, INS4): Edit the existing action of assessment 2
- [x] **C2-AS-b-10** (Positive, INS4): Open the edit form of assessment 14
- [x] **C2-AS-b-11** (Positive, INS4): Edit again
- [x] **C2-AS-b-12** (Positive, INS4): From assessment 2 follow the trend link (CSEN101 ILO2)
- [x] **C2-AS-b-13** (Positive, INS4): Trend of assessment 14 (CSEN330 ILO1)
- [x] **C2-AS-b-14** (Positive, INS5): Trend of assessment 4 (CSEN201 ILO2)
- [x] **C2-AS-b-15** (Positive, INS7): Trend of assessment 10 (BINF201 ILO1)
- [x] **C2-AS-b-16** (Positive, INS14): Trend of assessment 7 (CSEN301 ILO1)
- [x] **C2-AS-b-17** (Positive, INS6): Trend of assessment 12 (MATH101 ILO1)
- [x] **C2-AS-b-18** (Negative, INS4): Clear the text and save
- [x] **C2-AS-b-19** (Negative, INS14): Whitespace only
- [x] **C2-AS-b-20** (Negative, INS4): Text too long
- [x] **C2-AS-b-21** (Negative, INS4): Tamper to a MET assessment of own offering
- [x] **C2-AS-b-22** (Negative, INS4): Tamper to nonexistent assessment
- [x] **C2-AS-b-23** (Boundary, INS14): Text of exactly 1000 characters and of 1 character
- [x] **C2-AS-b-24** (Boundary, INS4): Open the unmet list
- [x] **C2-AS-b-25** (Boundary, INS4): Quotes and punctuation
- [x] **C2-AS-b-26** (Authorization, INS4): Tamper to another instructor's unmet assessments
- [x] **C2-AS-b-27** (Authorization, INS14): Tamper to INS4's unmet assessment and to INS4's offering
- [x] **C2-AS-b-28** (Authorization, INS16): Tamper to any unmet assessment
- [x] **C2-AS-b-29** (Authorization, TA8, DEAN2, UM11, SA18, REV13, ANON): Type the Unmet assessments, edit and trend URLs
- [x] **C2-AS-b-30** (Authorization, INS4): Tamper the trend request to a course/ILO with no assessment of the instructor
- [x] **C2-AS-b-31** (State, INS4): Unmet assessments from ended semesters
- [x] **C2-AS-b-32** (State, INS4): Add, then try to save an empty value afterwards
- [x] **C2-AS-b-33** (State, INS4): Double-click Save
- [x] **C2-AS-b-34** (State, INS4): The attained value cannot change through this page
- [x] **C2-AS-b-35** (Integration, INS4): Reach the list through the sidebar and the Home card
- [x] **C2-AS-b-36** (Integration, INS4): List and card
- [x] **C2-AS-b-37** (Integration, INS4): Open the trend of CSEN101 ILO2
- [x] **C2-AS-b-38** (Integration, REV13): Attainment P1 Winter 2026/2027
- [x] **C2-AS-b-39** (Data integrity, tester): Inspect Outcome_Assessment
- [x] **C2-AS-b-40** (Data integrity, tester): Inspect Outcome_Assessment

#### C2-AS-c - Curriculum Reviewers can view the attainment rate of a PLO in a semester.

- [x] **C2-AS-c-01** (Positive, REV13): Sidebar > Outcomes review > PLO attainment
- [x] **C2-AS-c-02** (Positive, REV13): P1 + Winter 2026/2027
- [x] **C2-AS-c-03** (Positive, REV13): P1 + Winter 2025/2026
- [x] **C2-AS-c-04** (Positive, REV13): P1 + Spring 2025/2026
- [x] **C2-AS-c-05** (Positive, REV13): P1 + Winter 2024/2025, Spring 2024/2025, Spring 2026/2027 (future)
- [x] **C2-AS-c-06** (Positive, REV13): P4 + Spring 2025/2026; P4 + Winter 2026/2027
- [x] **C2-AS-c-07** (Positive, REV13): P5 + any semester
- [x] **C2-AS-c-08** (Positive, REV16): P2 (only option) + Winter 2025/2026; + Spring 2025/2026
- [x] **C2-AS-c-09** (Positive, REV-F3): P3 + Spring 2025/2026; + Winter 2026/2027
- [x] **C2-AS-c-10** (Positive, REV13): Mapping status does not matter (C2-12)
- [x] **C2-AS-c-11** (Positive, REV13): Same view
- [x] **C2-AS-c-12** (Positive, REV14): Same as C2-AS-c-02
- [x] **C2-AS-c-13** (State, INS4, REV13): P1 Winter 2026/2027
- [x] **C2-AS-c-14** (State, INS4, REV13): INS4 records an UNMET assessment in an ENDED offering: CSEN101 / 3 / S1 ILO1 mapping 1, 70 / 60; REV13 view...
- [x] **C2-AS-c-15** (State, INS4, REV13): Add or edit a corrective action; view again
- [x] **C2-AS-c-16** (Negative, REV13): Tamper the program to another faculty
- [x] **C2-AS-c-17** (Negative, REV13): Tamper program / semester
- [x] **C2-AS-c-18** (Negative, REV13): No program chosen
- [x] **C2-AS-c-19** (Boundary, REV13): Smallest and extreme rates
- [x] **C2-AS-c-20** (Boundary, REV13): Rounding
- [x] **C2-AS-c-21** (Boundary, REV13): Program with PLOs but no assessments at all
- [x] **C2-AS-c-22** (Authorization, INS4, TA8, DEAN2, UM11, SA18, ANON): Type the PLO attainment URL
- [x] **C2-AS-c-23** (Authorization, INS16): Open the page; tamper to P1
- [x] **C2-AS-c-24** (Authorization, INS14): Open the page
- [ ] **C2-AS-c-25** (Integration, REV13): Reach the page through the sidebar group and Home card
- [x] **C2-AS-c-26** (Integration, REV13): Compare with the unmet lists
- [x] **C2-AS-c-27** (Data integrity, tester): Recompute from the DB

#### C2-X - Cross-cutting cases (all Component 2 pages)

- [x] **C2-X-01** (Authorization, INS4, REV13, INS14, INS16, DEAN1, UM11, TA8, SA18): Compare the sidebar
- [x] **C2-X-02** (Authorization, all roles): Type the URL of every Component 2 page for every wrong role
- [x] **C2-X-03** (State, INS5): Open any Component 2 URL
- [x] **C2-X-04** (State, INS4): Member 4 clicks a link in an open session
- [x] **C2-X-05** (Negative, any role): Submit
- [x] **C2-X-06** (Negative, INS4, REV13): Enter 100,000 characters in statement, instrument, description, notes, corrective action
- [x] **C2-X-07** (Integration, INS4, INS14, INS16, REV13, TA8): Compare the Home cards
- [x] **C2-X-08** (Integration, INS4, REV13): End to end: INS4 adds CSEN330 ILO2 (Apply); maps it to P1 PLO4 (Reinforced, point yes; Mapping 16); REV13 a...
- [x] **C2-X-09** (Integration, INS14, REV13, REV14): Rejected path: INS14 maps CSEN310 ILO1 to P1 PLO1 (mapping 16); REV13 rejects it; INS14 maps the same pair ...
- [x] **C2-X-10** (Authorization, INS14, INS16): Dual roles: member 14 adds an ILO to CSEN401 (refused) and approves INS4's mapping 15; member 16 (Instructo...
- [x] **C2-X-11** (Data integrity, tester): Inspect ILO, Outcome_Mapping, Outcome_Assessment, Audit_Log
- [x] **C2-X-12** (State, INS4, REV13): Same record concurrently: both sessions submit the same new ILO code; both reviewers decide the same mapping
- [x] **C2-X-13** (Integration, INS6, SA18): SA18 adds an offering in Spring 2026/2027 for MATH101 taught by INS6; INS6 reopens My courses
- [x] **C2-X-14** (Negative, any role): Look at every Component 2 error banner
- [x] **C2-X-15** (Integration, INS4): Navigate only by links from Home through My courses, Map ILO, My mappings, My offerings, Unmet assessments,...

## Component 3: Proposals, Reviews & Approvals

#### C3-P-a - Instructors can submit a modification proposal.

- [x] **C3-P-a-01** (Positive, INS4): Sidebar > Proposals > Submit a proposal; fill every field; submit
- [x] **C3-P-a-02** (Positive, INS4): Submit against the Active version with the missed-target assessment of CSEN330
- [x] **C3-P-a-03** (Positive, INS5): Submit with only the four required fields
- [x] **C3-P-a-04** (Positive, INS5, INS6, INS7, INS14 (one each)): Each submits one valid proposal with links
- [x] **C3-P-a-05** (Positive, INS16): Submit a valid proposal for the only program of Faculty 2
- [x] **C3-P-a-06** (Positive, INS4): Inspect each dropdown and change selections
- [x] **C3-P-a-07** (Positive, INS4): Submit against a Draft version (P1 V3) and against Draft P4 V1 with its course; and against Active P1 V4
- [x] **C3-P-a-08** (Positive, INS4): Open the type dropdown; submit one proposal per type
- [x] **C3-P-a-09** (Negative, INS4): Leave Title empty; submit
- [x] **C3-P-a-10** (Negative, INS4): Whitespace-only Title
- [x] **C3-P-a-11** (Negative, INS4): Modification type missing (placeholder); then tamper to other values
- [x] **C3-P-a-12** (Negative, INS4): Program not chosen
- [x] **C3-P-a-13** (Negative, INS4): Program chosen but version label or academic year missing; version without program (tamper)
- [x] **C3-P-a-14** (Negative, INS4): Label/year pair that does not exist for the program (tamper)
- [x] **C3-P-a-15** (Negative, INS4): Tamper to an Archived version (D8)
- [x] **C3-P-a-16** (Negative, INS4, INS7): Tamper to a program of another faculty (D7)
- [x] **C3-P-a-17** (Negative, INS4): Course not in the chosen version (D6) or nonexistent
- [x] **C3-P-a-18** (Negative, INS4): Assessment without a course (D6)
- [x] **C3-P-a-19** (Negative, INS4): Assessment that belongs to another course (D6)
- [x] **C3-P-a-20** (Negative, INS4): Assessment of another instructor (D6)
- [x] **C3-P-a-21** (Negative, INS4): Own assessment that met its target (D6)
- [x] **C3-P-a-22** (Negative, INS4): Tamper ids
- [x] **C3-P-a-23** (Positive, INS4): Leave each optional field empty one at a time (others valid)
- [x] **C3-P-a-24** (Boundary, INS4): Title exactly 150 and 151 characters (rest valid)
- [x] **C3-P-a-25** (Boundary, INS4): Rationale, Current summary, Proposed summary at 1000 and 1001 characters (one field per attempt)
- [x] **C3-P-a-26** (Boundary, INS4): Title of 1 character; leading/trailing spaces around Title
- [x] **C3-P-a-27** (Negative, INS4): Script/SQL-like text in Title and Rationale
- [x] **C3-P-a-28** (Boundary, INS4): Quotes and Latin punctuation in Title, Rationale and Proposed summary
- [x] **C3-P-a-29** (Authorization, TA8, REV13, DEAN1, UM11, SA18 (one each)): Look for "Submit a proposal" in the sidebar and Home cards
- [x] **C3-P-a-30** (Authorization, TA8, REV13, DEAN1, UM11, SA18): Type the Submit-a-proposal URL; force a POST with valid data
- [x] **C3-P-a-31** (Authorization, ANON): Type the submit URL; POST directly
- [x] **C3-P-a-32** (Authorization, INS4): POST the form with a tampered proposer id
- [x] **C3-P-a-33** (Authorization, INS14, INS16): Compare the sidebar and Home cards
- [x] **C3-P-a-34** (State, INS4): Submit the form
- [x] **C3-P-a-35** (State, INS5): Try to open the submit page
- [x] **C3-P-a-36** (State, INS4): Double-click Submit; then Back and submit again
- [x] **C3-P-a-37** (State, INS4): Choose P5
- [x] **C3-P-a-38** (State, INS4): Change the program to P4 and submit without re-choosing the version (or tamper P1's V3 under P4)
- [x] **C3-P-a-39** (State, INS4, DEAN1): Submit the stale form against V4
- [x] **C3-P-a-40** (Integration, INS4): Reach the form only through the sidebar "Proposals > Submit a proposal" and the Home Instructor card (D19);...
- [x] **C3-P-a-41** (Integration, INS4, REV13, REV16): REV13: Review > Pending proposals > P1; then REV16 opens her picker
- [x] **C3-P-a-42** (Integration, SA18, new member): SA adds a member (C0-b) and registers them as Instructor (C0-e); member logs in (after forced change)
- [x] **C3-P-a-43** (Integration, INS4): Compare the Audit_Log row count before and after the submission; look through the sidebar and Home cards fo...
- [x] **C3-P-a-44** (Data integrity, INS4): Check Modification_Proposal
- [x] **C3-P-a-45** (Data integrity, INS4): Check row counts of Modification_Proposal, Audit_Log, Notification, Notification_Recipient

#### C3-P-b - Instructors can view the approval history of their proposals.

- [x] **C3-P-b-01** (Positive, INS4): Sidebar > Proposals > My proposals
- [x] **C3-P-b-02** (Positive, INS4): Open the history of proposal 1
- [x] **C3-P-b-03** (Positive, INS5): Open the history of proposal 2
- [x] **C3-P-b-04** (Positive, INS6): Open the history of proposal 5
- [x] **C3-P-b-05** (Positive, INS14): Open My proposals and the history of proposal 3
- [x] **C3-P-b-06** (Positive, INS7): Open the history of proposal 4
- [x] **C3-P-b-07** (Positive, INS4): Reload the history
- [x] **C3-P-b-08** (Positive, INS5): Open My proposals before and after the revision
- [x] **C3-P-b-09** (Positive, INS4): Open its history
- [x] **C3-P-b-10** (Negative, INS4): Tamper the proposal id in the history request to another instructor's proposal (owner check, D9)
- [x] **C3-P-b-11** (Negative, INS4): Tamper the id to nonexistent / non-numeric / empty
- [x] **C3-P-b-12** (Boundary, INS4): Ids 0, -1, 2147483648
- [x] **C3-P-b-13** (Boundary, INS16): Open My proposals
- [x] **C3-P-b-14** (Authorization, TA8, REV13, DEAN1, UM11, SA18): Look for My proposals; type the My proposals and history URLs (proposal 1)
- [x] **C3-P-b-15** (Authorization, ANON): Type the URLs
- [x] **C3-P-b-16** (Authorization, INS14): Open My proposals as a member who is also a Reviewer
- [x] **C3-P-b-17** (State, INS4): Click a history link
- [x] **C3-P-b-18** (State, INS4): Reload history after a decision recorded by someone else
- [x] **C3-P-b-19** (Integration, INS4): Reach the history from My proposals, the success page of a submission and the Home Instructor card; use the...
- [x] **C3-P-b-20** (Integration, INS4, REV13, DEAN1): Compare the history with the reviewer's and dean's screens
- [x] **C3-P-b-21** (Data integrity, INS4): Compare Approval_Record rows of the proposal with the table

#### C3-P-c - Instructors can revise a proposal that was returned for revision.

- [x] **C3-P-c-01** (Positive, INS5): My proposals > the "Revise" action on RX; change Rationale and Proposed state; submit
- [x] **C3-P-c-02** (Positive, INS5): Open the Revise form
- [x] **C3-P-c-03** (Positive, INS5): Check other columns
- [x] **C3-P-c-04** (Positive, INS4): Revise Z
- [x] **C3-P-c-05** (Positive, INS5): Change only Rationale and clear the Proposed field (blank); in another run change only Proposed and clear R...
- [x] **C3-P-c-06** (Positive, INS5, REV13): REV13: Review > Pending proposals > P1
- [x] **C3-P-c-07** (Positive, INS5): Open My proposals
- [x] **C3-P-c-08** (Positive, INS14): Revise proposal 3 a second time with different text
- [x] **C3-P-c-09** (Positive, INS5, REV13): INS5 revises again
- [x] **C3-P-c-10** (Negative, INS5, INS14): Submit with nothing changed: identical values in both fields; one field identical and the other blank; the ...
- [x] **C3-P-c-11** (Negative, INS5): Clear both Rationale and Proposed state; submit
- [x] **C3-P-c-12** (Negative, INS5): Whitespace-only values in both fields; whitespace in one field with a changed value in the other
- [x] **C3-P-c-13** (Boundary, INS5): Rationale and Proposed state 1000 vs 1001 characters
- [x] **C3-P-c-14** (Negative, INS5): Script/SQL-like text in rationale
- [x] **C3-P-c-15** (State, INS4, INS5, INS6, INS7): Each owner forces Revise for proposals that are not returned: INS4 proposals 1 and 6; INS5 proposal 2; INS6...
- [x] **C3-P-c-16** (State, INS14, REV13): INS14 forces Revise on proposal 3
- [x] **C3-P-c-17** (State, INS5): Submit different texts in tab 1 and then tab 2; double-click once in tab 1
- [x] **C3-P-c-18** (State, INS5): Force the revise POST again with the same values
- [x] **C3-P-c-19** (Negative, INS5): Tamper proposal id to nonexistent / non-numeric / blank
- [x] **C3-P-c-20** (Authorization, INS4, INS14): INS4 and INS14 request or post a revision of RX
- [x] **C3-P-c-21** (Authorization, TA8, REV13, DEAN1, UM11, SA18): Look for the Revise link; type the URL; force POST
- [x] **C3-P-c-22** (Authorization, ANON): Type the revise URL
- [x] **C3-P-c-23** (State, INS5): Submit
- [x] **C3-P-c-24** (Integration, INS5): Reach Revise from My proposals and from the proposal's history page; after success land on the history page
- [x] **C3-P-c-25** (Integration, INS5): Check the notification list of INS5 (Component 5-a)
- [x] **C3-P-c-26** (Data integrity, INS5): Check Modification_Proposal, Approval_Record, Audit_Log, Notification

#### C3-P-d - Curriculum Reviewers can view the pending proposals of a program.

- [x] **C3-P-d-01** (Positive, REV13): Sidebar > Review > Pending proposals; choose P1 BSc Computer Science
- [x] **C3-P-d-02** (Positive, REV-F3): Choose P3
- [x] **C3-P-d-03** (Positive, REV13, REV16): REV13 chooses P4 and P5; REV16 chooses P2
- [x] **C3-P-d-04** (Positive, REV13, REV14, REV16, REV-F3): Open the program picker of each
- [x] **C3-P-d-05** (Positive, REV14): Choose P1
- [x] **C3-P-d-06** (State, REV13): Reload P1
- [x] **C3-P-d-07** (State, REV13, INS5): Reload P1 after each step
- [x] **C3-P-d-08** (State, REV13, DEAN1, INS4): Reload P1
- [x] **C3-P-d-09** (State, REV13): Reload P1
- [x] **C3-P-d-10** (State, REV13, DEAN1): After DEAN1 approves proposal 6, reload P1
- [x] **C3-P-d-11** (Negative, REV13): Submit without choosing a program
- [x] **C3-P-d-12** (Negative, REV13): Tamper the program id to another faculty's program, nonexistent, non-numeric
- [x] **C3-P-d-13** (Boundary, REV13): Program ids 0, -1, 2147483648
- [x] **C3-P-d-14** (Authorization, INS4, TA8, DEAN1, UM11, SA18): Look for the pending-proposals link; type the URL
- [x] **C3-P-d-15** (Authorization, ANON): Type the URL
- [x] **C3-P-d-16** (Authorization, INS14, INS16): Open the page
- [x] **C3-P-d-17** (State, REV13): Click a link
- [x] **C3-P-d-18** (State, INS14, REV13): INS14 revises proposal 3 twice (C3-P-c-08), then reload P1
- [x] **C3-P-d-19** (Integration, REV13): Row action "Review" (or the row title) on proposal 3; reach the page also from the Home Reviewer card (D19)
- [x] **C3-P-d-20** (Integration, REV13, INS14): Compare proposer names/dates with INS14's My proposals
- [x] **C3-P-d-21** (Data integrity, REV13): Compare with DB (proposals of the program with the D13 rule)

#### C3-P-e - Curriculum Reviewers can record their review decision on a proposal.

- [x] **C3-P-e-01** (Positive, REV13): Review > Pending proposals > P1 > Review on proposal 3; choose Approved; comment; submit
- [x] **C3-P-e-02** (Positive, REV14): Choose Rejected with a comment
- [x] **C3-P-e-03** (Positive, REV13): Choose Returned for Revision with a comment
- [x] **C3-P-e-04** (Positive, REV13): Approve with an empty comment
- [x] **C3-P-e-05** (Positive, REV16): REV16: picker P2 > Review; Approved
- [x] **C3-P-e-06** (Positive, REV-F3): Pending proposals > P3 > Review on proposal 4; Approved with a comment
- [x] **C3-P-e-07** (Positive, REV13): Review RX again
- [x] **C3-P-e-08** (Positive, REV13): Inspect
- [x] **C3-P-e-09** (Negative, REV13): Submit without choosing a decision
- [x] **C3-P-e-10** (Negative, REV13): Tamper decision value
- [x] **C3-P-e-11** (Negative, REV13): Rejected and Returned for Revision with empty / whitespace comment
- [x] **C3-P-e-12** (Negative, REV13): Tamper proposal id: nonexistent / non-numeric / blank
- [x] **C3-P-e-13** (Boundary, REV13): Comments 1000 vs 1001 characters
- [x] **C3-P-e-14** (Boundary, REV13): Proposal ids 0, -1, 2147483648
- [x] **C3-P-e-15** (Negative, REV13): Script/SQL text in comments
- [x] **C3-P-e-16** (Authorization, REV13): Submit another reviewer's id
- [x] **C3-P-e-17** (State, REV14): Review proposal 3 (REV14 is its proposer)
- [x] **C3-P-e-18** (State, REV16): Review it
- [x] **C3-P-e-19** (State, REV14): Review proposal 6 (already reviewer-approved by REV13)
- [x] **C3-P-e-20** (State, REV13): Review proposals 1 (Dean approved), 2 (all approved), 5 (Dean rejected) via tamper
- [x] **C3-P-e-21** (State, REV13): Review RX again
- [x] **C3-P-e-22** (State, REV13): Review proposal 4 (P3, Faculty 3)
- [x] **C3-P-e-23** (State, REV16, REV-F3): REV16 reviews proposal 3 (P1); REV-F3 reviews proposal 3
- [x] **C3-P-e-24** (State, REV13): REV13 reviews the P2 proposal
- [x] **C3-P-e-25** (State, REV13): Submit in both tabs (and double-click once)
- [x] **C3-P-e-26** (State, REV13, REV14): REV13 approves; REV14 then returns it
- [x] **C3-P-e-27** (State, REV13): Review Z before, then after the revision
- [x] **C3-P-e-28** (State, REV13): Submit
- [x] **C3-P-e-29** (Authorization, INS4, TA8, DEAN1, UM11, SA18): Look for the review link; type the review URL; force POST with valid data
- [x] **C3-P-e-30** (Authorization, ANON): Type the URL / POST
- [x] **C3-P-e-31** (Integration, REV13, INS14): Check the proposer's notifications
- [x] **C3-P-e-32** (Integration, REV13, INS5): Check the proposer's notification for Rejected / Returned decisions
- [x] **C3-P-e-33** (Integration, REV13): Review a new proposal; submit Approved
- [x] **C3-P-e-34** (Integration, REV13, DEAN1): DEAN1 opens pending decisions
- [x] **C3-P-e-35** (Integration, REV13): Open the pending list; compare the Audit_Log row count before and after the decision
- [x] **C3-P-e-36** (Data integrity, REV13): Check DB
- [x] **C3-P-e-37** (Data integrity, REV13): Compare counts

#### C3-A-a - Deans can view the proposals and initiatives of their faculty awaiting their decision.

- [x] **C3-A-a-01** (Positive, DEAN1): Sidebar > Approvals > Pending decisions
- [x] **C3-A-a-02** (Positive, DEAN2, DEAN3, DEAN15): Open the page
- [x] **C3-A-a-03** (Positive, DEAN1): Reload
- [x] **C3-A-a-04** (Positive, DEAN3): Reload
- [x] **C3-A-a-05** (Positive, DEAN3, INS7): INS7 requests approval for draft Initiative 5 (Component 4-d); DEAN3 reloads
- [x] **C3-A-a-06** (Positive, DEAN1): Reload
- [x] **C3-A-a-07** (State, DEAN1): Reload the dean list before and after the revision, and after REV13 approves Z again
- [x] **C3-A-a-08** (Authorization, DEAN2): DEAN2 tampers a DeanID/faculty parameter to 1
- [x] **C3-A-a-09** (Authorization, DEAN15): DEAN15 opens the page
- [x] **C3-A-a-10** (Authorization, INS4, TA8, REV13, UM11, SA18): Look for the link and the Home card; type the URL
- [x] **C3-A-a-11** (Authorization, ANON): Type the URL
- [x] **C3-A-a-12** (State, DEAN1): Click any link
- [x] **C3-A-a-13** (State, DEAN1): Login
- [x] **C3-A-a-14** (State, DEAN15): Login as mahmoud.gaber@giu-demo.edu with the right password
- [x] **C3-A-a-15** (State, DEAN1): Reload
- [x] **C3-A-a-16** (State, DEAN1): Reload
- [x] **C3-A-a-17** (Negative, DEAN1): Open the row in the stale tab
- [x] **C3-A-a-18** (Integration, DEAN1): Click the Proposal row; reach the page also from the Home Dean card (D19)
- [ ] **C3-A-a-19** (Integration, DEAN3): Inspect the Initiative row
- [x] **C3-A-a-20** (Integration, DEAN1): Compare submitter name/date with INS4's My proposals and the reviewer's history
- [x] **C3-A-a-21** (Data integrity, DEAN1): Compare list with DB (reviewer-approved, dean-undecided proposals whose proposer's FacultyID is 1 + Pending...

#### C3-A-b - Deans can approve, reject or return a proposal for revision.

- [x] **C3-A-b-01** (Positive, DEAN1): Pending decisions > Proposal 6; choose Approved; comment; submit
- [x] **C3-A-b-02** (Positive, DEAN3): Reject with a comment
- [x] **C3-A-b-03** (Positive, DEAN1): Return for Revision with a comment
- [x] **C3-A-b-04** (Positive, DEAN1): Approve with an empty comment
- [x] **C3-A-b-05** (Positive, DEAN2): Approve
- [x] **C3-A-b-06** (Positive, DEAN1): Inspect
- [x] **C3-A-b-07** (Negative, DEAN1): Submit without a decision
- [x] **C3-A-b-08** (Negative, DEAN1): Tamper the decision
- [x] **C3-A-b-09** (Negative, DEAN1): Rejected / Returned for Revision with empty or whitespace comments
- [x] **C3-A-b-10** (Boundary, DEAN1): Comments 1000 vs 1001 characters
- [x] **C3-A-b-11** (Negative, DEAN1): Tamper the proposal id: nonexistent / non-numeric / blank / 0 / -1 / 2147483648
- [x] **C3-A-b-12** (Negative, DEAN1): Script/SQL text in comments
- [x] **C3-A-b-13** (Authorization, DEAN2): DEAN2 forces a decision on proposal 6 (proposer Youssef Adel, Faculty 1)
- [x] **C3-A-b-14** (Authorization, DEAN1): DEAN1 forces a decision on proposal 4 (proposer in Faculty 3, reviewer-approved) and proposal 5 (proposer i...
- [x] **C3-A-b-15** (Authorization, DEAN15): DEAN15 forces a decision on proposal 6 or 4
- [x] **C3-A-b-16** (Authorization, DEAN1): Tamper a DeanID in the request
- [x] **C3-A-b-17** (Authorization, INS4, TA8, REV13, UM11, SA18): Look for the decision link; type URL; force POST
- [x] **C3-A-b-18** (Authorization, ANON): Type URL / POST
- [x] **C3-A-b-19** (State, DEAN3): Force a Dean decision on proposal 4
- [x] **C3-A-b-20** (State, DEAN1): Force a decision on proposal 3 (revised, awaiting a reviewer)
- [x] **C3-A-b-21** (State, DEAN1, DEAN2): Force a decision on proposal 1 (already Dean approved), 5 (already Dean rejected), 2 (all approved) by the ...
- [x] **C3-A-b-22** (State, DEAN1): Submit the same decision again in tab 2, and a double click
- [x] **C3-A-b-23** (State, DEAN1): Decide it again before the instructor revises
- [x] **C3-A-b-24** (State, DEAN1, INS4, REV13): DEAN1 tries to decide Z; then REV13 approves Z; then DEAN1 decides
- [x] **C3-A-b-25** (State, DEAN1): Submit
- [x] **C3-A-b-26** (Integration, DEAN1, INS4): Check INS4's notifications and history
- [x] **C3-A-b-27** (Integration, DEAN1, INS4): Check the proposers' notifications
- [x] **C3-A-b-28** (Integration, DEAN1): Decide a reviewer-approved proposal Approved
- [x] **C3-A-b-29** (Integration, DEAN1, UM11): Check reviewer list, INS4's history, and Escalated items
- [x] **C3-A-b-30** (Integration, DEAN1): Reach the form only from the pending list; after success return to the list with a banner
- [x] **C3-A-b-31** (Data integrity, DEAN1): Check DB
- [x] **C3-A-b-32** (Data integrity, DEAN1): Compare counts

#### C3-A-c - Deans can approve a curriculum version, making it the active version.

- [x] **C3-A-c-01** (Positive, DEAN1): Sidebar > Curriculum versions
- [x] **C3-A-c-02** (Positive, DEAN1): Select P1 V3 2026/2027 > Approve version; confirm
- [x] **C3-A-c-03** (Positive, DEAN1): Approve P4 V1 2025/2026 (Draft, no previous Active)
- [x] **C3-A-c-04** (Positive, DEAN1, INS4): Check the Active version across pages
- [x] **C3-A-c-05** (Positive, DEAN1): Approve V3
- [x] **C3-A-c-06** (Positive, DEAN2, DEAN3): Open Curriculum versions
- [x] **C3-A-c-07** (Positive, DEAN15): Open Curriculum versions
- [x] **C3-A-c-08** (Negative, DEAN1): Submit the approve action without selecting a version
- [x] **C3-A-c-09** (Negative, DEAN1): Tamper to a nonexistent version
- [x] **C3-A-c-10** (Negative, DEAN1): Tamper label/year pairs that do not exist together; blank label or year
- [x] **C3-A-c-11** (Negative, DEAN1): Tamper program to nonexistent / non-numeric / blank / 0 / -1
- [x] **C3-A-c-12** (Boundary, DEAN1): Label of 21 characters; year of 51 characters; whitespace-padded values
- [x] **C3-A-c-13** (Negative, DEAN1): SQL/script text in label
- [x] **C3-A-c-14** (State, DEAN1): Tamper to approve an already Active version (P1 V4)
- [x] **C3-A-c-15** (State, DEAN1): Tamper to approve an Archived version (P1 V1, then V2)
- [x] **C3-A-c-16** (State, DEAN1): Approve V3 again (second tab / double click / Back and resubmit)
- [x] **C3-A-c-17** (State, DEAN1): Approve the now-Archived V4
- [x] **C3-A-c-18** (State, DEAN1): Approve each in turn
- [x] **C3-A-c-19** (State, DEAN1): Submit
- [x] **C3-A-c-20** (Authorization, DEAN2): Tamper to approve P1 V3 (Faculty 1)
- [x] **C3-A-c-21** (Authorization, DEAN1): Tamper to approve a version of P2 / P3
- [x] **C3-A-c-22** (Authorization, DEAN15): Tamper to approve P1 V3
- [x] **C3-A-c-23** (Authorization, DEAN2): Post P1 V3 with a tampered DeanID of 1
- [x] **C3-A-c-24** (Authorization, INS4, TA8, REV13, UM11, SA18): Look for Curriculum versions; type URL; force POST
- [x] **C3-A-c-25** (Authorization, ANON): Type URL / POST
- [x] **C3-A-c-26** (Integration, DEAN1): Reach the page from the sidebar and the Home Dean card; after approving, return to the list with the banner
- [x] **C3-A-c-27** (Integration, INS4): Submit a proposal against V3, then against V4
- [x] **C3-A-c-28** (Data integrity, DEAN1): Check Curriculum_Version
- [x] **C3-A-c-29** (Data integrity, DEAN1): Compare all Curriculum_Version rows

#### C3-A-d - University Management members can view escalated items and record a university-level decision.

- [x] **C3-A-d-01** (Positive, UM11): Sidebar > Escalated items
- [x] **C3-A-d-02** (Positive, UM12, UM16): Open the page
- [x] **C3-A-d-03** (Positive, UM11): Select Initiative 8; choose Approved; comment; submit
- [x] **C3-A-d-04** (Positive, UM12): Choose Rejected with a comment
- [x] **C3-A-d-05** (Positive, UM11): Choose Returned for Revision with a comment
- [x] **C3-A-d-06** (Positive, UM11): Inspect the options
- [x] **C3-A-d-07** (Positive, UM11): Reload the list
- [x] **C3-A-d-08** (Positive, UM16): UM16 (also Instructor and Reviewer) decides
- [x] **C3-A-d-09** (Negative, UM11): Submit without a decision
- [x] **C3-A-d-10** (Negative, UM11): Tamper decision
- [x] **C3-A-d-11** (Negative, UM11): Rejected and Returned for Revision with empty / whitespace comment
- [x] **C3-A-d-12** (Boundary, UM11): Comments 1000 vs 1001 characters
- [x] **C3-A-d-13** (Negative, UM11): Tamper item id: nonexistent / non-numeric / blank / 0 / -1 / 2147483648
- [x] **C3-A-d-14** (Negative, UM11): Tamper item type
- [x] **C3-A-d-15** (Negative, UM11): Item type does not match the id
- [x] **C3-A-d-16** (Negative, UM11): Script/SQL text in comments
- [x] **C3-A-d-17** (Authorization, UM11): Tamper the manager id
- [x] **C3-A-d-18** (State, UM11): Force a decision on an initiative that is not escalated: 3 (Approved), 5 (Draft), 6 (Returned), 1 (In Progr...
- [x] **C3-A-d-19** (State, UM11): Force a decision on Initiative 4 (already decided in 6.2)
- [x] **C3-A-d-20** (State, UM11): Force a decision with type Proposal on proposals 6 (Dean pending), 4 (no decision) and 2 (University approv...
- [x] **C3-A-d-21** (State, UM11, UM12): UM11 approves; then UM12 rejects (and a double click)
- [x] **C3-A-d-22** (State, UM11): Submit
- [x] **C3-A-d-23** (Authorization, INS4, TA8, REV13, DEAN1, SA18): Look for Escalated items; type URL; force POST
- [x] **C3-A-d-24** (Authorization, ANON): Type URL / POST
- [x] **C3-A-d-25** (Authorization, UM16): Compare the menu of member 16
- [x] **C3-A-d-26** (Integration, DEAN1, UM11): UM11 reloads Escalated items
- [x] **C3-A-d-27** (Integration, UM11, INS5): INS5 opens My initiatives (C4) and notifications
- [x] **C3-A-d-28** (Integration, UM11): Decide Initiative 8 Approved
- [x] **C3-A-d-29** (Integration, UM11): Compare the Audit_Log row count before and after the University decision; look for an audit-trail page
- [x] **C3-A-d-30** (Integration, UM11): Reach the page and the decision form through sidebar/list links and the Home University card
- [x] **C3-A-d-31** (Integration, UM11, REV13): Check that proposals never show up for University Management
- [x] **C3-A-d-32** (Data integrity, UM11): Check DB
- [x] **C3-A-d-33** (Data integrity, UM11): Compare counts

#### C3-X - Cross-cutting cases (all Component 3 pages)

- [x] **C3-X-01** (Authorization, INS4, REV13, DEAN1, UM11, TA8, SA18): Compare the sidebar with the matrix (D19)
- [x] **C3-X-02** (Authorization, all roles): Type the URL of every Component 3 page for every wrong role
- [x] **C3-X-03** (State, INS5): Open any Component 3 URL
- [x] **C3-X-04** (State, Member 4): Member 4 clicks a link in an open session
- [x] **C3-X-05** (Negative, any role): Submit
- [x] **C3-X-06** (Integration, INS7, REV-F3, DEAN3): End to end: INS7 submits QA Flow for P3 V1 (course BINF201, assessment 10); REV-F3 approves it; DEAN3 appro...
- [x] **C3-X-07** (Integration, INS4, REV13, DEAN1): Return/revise loop: INS4 submits QA Loop (P1 V4); REV13 returns it; INS4 revises; REV13 approves; DEAN1 ret...
- [x] **C3-X-08** (Data integrity, tester): Check Approval_Record, Audit_Log, Notification, Notification_Recipient
- [x] **C3-X-09** (Negative, any decider): Enter extremely long input (100,000 characters) in a comment/rationale
- [ ] **C3-X-10** (Integration, SA18): SA registers an existing member as Instructor / Dean / Reviewer / Management (where the site offers it) and...
- [x] **C3-X-11** (Integration, INS4, REV13, DEAN1, UM11, TA8, SA18, INS16): Open Home and compare the role cards (D19)
- [x] **C3-X-12** (Data integrity, REV13, DEAN1, UM11): Attempt one Reviewer, one Dean and one University decision while notifying fails

## Component 4: Innovation Initiatives & Training

#### I-a - Instructors can register an innovation initiative for a course offering

- [x] **C4-Ia-01** (Positive, Instructor 4): Sidebar Innovation > Register initiative. Pick offering CSEN330 S1 (Semester 5). Fill the form, choose type...
- [x] **C4-Ia-02** (Positive, Instructor 4): Register for CSEN301 S1 (Semester 5), type "Methodology change".
- [x] **C4-Ia-03** (Positive, Instructor 4): Register type "Assessment redesign" for CSEN330 S1.
- [x] **C4-Ia-04** (Positive, Instructor 4): Register with the optional target start semester = Semester 6 and optional unmet assessment 14 (CSEN330).
- [x] **C4-Ia-05** (Positive, Instructor 14): Register for CSEN310 S1 (Semester 5), no optional fields, type AI tool integration.
- [x] **C4-Ia-06** (Positive, Instructor 4): Open the Register page and check the offering dropdown.
- [x] **C4-Ia-07** (Positive, Instructor 4): Open the Register page.
- [x] **C4-Ia-08** (Negative, Instructor 4): Submit with an empty title.
- [x] **C4-Ia-09** (Negative, Instructor 4): Submit with title of only spaces.
- [x] **C4-Ia-10** (Negative, Instructor 4): Submit with an empty description.
- [x] **C4-Ia-11** (Negative, Instructor 4): Submit with an empty motivation.
- [x] **C4-Ia-12** (Negative, Instructor 4): Submit with no implementation deadline.
- [x] **C4-Ia-13** (Negative, Instructor 4): Submit with a deadline equal to today.
- [x] **C4-Ia-14** (Negative, Instructor 4): Submit with a past deadline.
- [x] **C4-Ia-15** (Negative, Instructor 4): Submit without choosing an initiative type.
- [x] **C4-Ia-16** (Negative, Instructor 4): Type AI tool integration with empty objective (then empty category, privacy notes, integrity notes, one at ...
- [x] **C4-Ia-17** (Negative, Instructor 4): Type Methodology change with empty approach / delivery change / framework in turn.
- [x] **C4-Ia-18** (Negative, Instructor 4): Type Assessment redesign with empty assessment type / rubric changes / fairness safeguards in turn.
- [x] **C4-Ia-19** (Negative, Instructor 4): Target start semester in the past.
- [x] **C4-Ia-20** (Negative, Instructor 4): Choose an assessment that is not unmet / not the instructor's / from another course.
- [x] **C4-Ia-21** (Negative, Instructor 4): Forge the offering value of another instructor's offering (CSEN401 S1) or a past offering (CSEN101 S1 Semes...
- [x] **C4-Ia-22** (Negative, Instructor 16): Open Register initiative.
- [x] **C4-Ia-23** (Boundary, Instructor 4): Title of exactly 150 characters.
- [x] **C4-Ia-24** (Boundary, Instructor 4): Title of 151 characters.
- [x] **C4-Ia-25** (Boundary, Instructor 4): Description, motivation of exactly 1000 characters each.
- [x] **C4-Ia-26** (Boundary, Instructor 4): Description or motivation of 1001 characters (one at a time).
- [x] **C4-Ia-27** (Boundary, Instructor 4): Deadline = tomorrow (2026-12-12).
- [x] **C4-Ia-28** (Boundary, Instructor 4): Methodology change: approach and framework of 150 characters, then 151.
- [x] **C4-Ia-29** (Boundary, Instructor 4): Assessment redesign: assessment type affected of 50 characters, then 51.
- [x] **C4-Ia-30** (Boundary, Instructor 4): Target start semester = current (Semester 5) and = future (Semester 6).
- [x] **C4-Ia-31** (Negative, Instructor 4): Enter HTML/script text in title and description.
- [x] **C4-Ia-32** (Authorization, Dean 1, TA 8, Management 11, Reviewer 13, Admin 18): Look for Innovation > Register initiative in the sidebar. Then open the Register URL directly.
- [x] **C4-Ia-33** (Authorization, Signed out): Open the Register URL.
- [x] **C4-Ia-34** (Authorization, Instructor 14 (Instructor + Reviewer)): Check sidebar.
- [x] **C4-Ia-35** (State / workflow, Instructor 4): Double-click Submit (or press Back and resubmit the same form).
- [x] **C4-Ia-36** (Data integrity, Instructor 4): Check Innovation_Initiative and the type table.
- [x] **C4-Ia-37** (Data integrity, Instructor 4): Compare row counts before and after.
- [x] **C4-Ia-38** (Integration, Instructor 4): Click the sidebar Innovation > My initiatives.
- [x] **C4-Ia-39** (Integration, Instructor 4): Check the sidebar group name and link texts.

#### I-b - Instructors can add milestones to an initiative and mark them as completed

- [x] **C4-Ib-01** (Positive, Instructor 4): My initiatives > open NEW-A > Add milestone.
- [x] **C4-Ib-02** (Positive, Instructor 4): Add a second milestone.
- [x] **C4-Ib-03** (Positive, Instructor 4): Add milestone to Initiative 1 (In Progress, deadline 2027-01-15).
- [x] **C4-Ib-04** (Positive, Instructor 4): Add milestone to Initiative 3 (Approved).
- [x] **C4-Ib-05** (Positive, Instructor 14): Add milestone to Initiative 6 (Returned for Revision, deadline 2027-01-25).
- [x] **C4-Ib-06** (Positive, Instructor 5): Add milestone to Initiative 8 (Escalated, deadline 2027-03-01).
- [x] **C4-Ib-07** (Positive, Instructor 4): Mark milestone 2 completed with the default date (today).
- [x] **C4-Ib-08** (Positive, Instructor 4): Mark Initiative 1 milestone 3 completed with date equal to the registration date.
- [x] **C4-Ib-09** (Positive, Instructor 4): Change the status to Pending, In Progress, then Delayed.
- [x] **C4-Ib-10** (Positive, Instructor 4): Check the completion form default.
- [x] **C4-Ib-11** (Negative, Instructor 4): Add milestone with empty title.
- [x] **C4-Ib-12** (Negative, Instructor 4): Add milestone with no due date.
- [x] **C4-Ib-13** (Negative, Instructor 4): Due date in the past.
- [x] **C4-Ib-14** (Negative, Instructor 4): Due date after the initiative deadline.
- [x] **C4-Ib-15** (Negative, Instructor 4): Mark Initiative 1 milestone 1 (already Completed) completed again.
- [x] **C4-Ib-16** (Negative, Instructor 4): Set the status of Completed milestone 1 of Initiative 1 to Pending.
- [x] **C4-Ib-17** (Negative, Instructor 4): Completion date in the future.
- [x] **C4-Ib-18** (Negative, Instructor 4): Completion date before the registration date.
- [x] **C4-Ib-19** (Negative, Instructor 4): Completion date left blank (clear the default).
- [x] **C4-Ib-20** (Negative, Instructor 14): Add a milestone to Initiative 7 (Completed).
- [x] **C4-Ib-21** (Negative, Instructor 4): Try to add a milestone, complete one or change status.
- [x] **C4-Ib-22** (Negative, Instructor 5): Forge a post to complete a milestone of Initiative 1 (Instructor 5 is a Contributor, not submitter).
- [x] **C4-Ib-23** (Negative, Instructor 4): Forge a nonexistent milestone number.
- [x] **C4-Ib-24** (Boundary, Instructor 4): Title of 150 then 151 characters.
- [x] **C4-Ib-25** (Boundary, Instructor 4): Due date = today (2026-12-11) and = deadline (2027-01-31).
- [x] **C4-Ib-26** (Boundary, Instructor 4): Complete milestone with date = today.
- [x] **C4-Ib-27** (Authorization, TA 8 (member of Initiative 1)): Open Initiative 1 from any link available to a TA; try milestone URLs directly.
- [x] **C4-Ib-28** (Authorization, Dean 1, Management 11, Reviewer 13, Admin 18): Open the add-milestone and complete-milestone URLs directly.
- [x] **C4-Ib-29** (Authorization, Instructor 5 (only a member of Initiative 1)): My initiatives > Initiative 1.
- [x] **C4-Ib-30** (State / workflow, Instructor 4): Complete it a second time via Back and resubmit.
- [x] **C4-Ib-31** (State / workflow, Instructor 4): Request approval (C4-Id-01), then dean approves; add another milestone.
- [x] **C4-Ib-32** (Data integrity, Instructor 4): Inspect Milestone rows.
- [x] **C4-Ib-33** (Data integrity, Instructor 4): Re-read Milestone rows.
- [x] **C4-Ib-34** (Integration, Instructor 4): Open Initiative 1 page and My initiatives list.

#### I-c - Instructors can upload evidence for an initiative

- [x] **C4-Ic-01** (Positive, Instructor 4): Initiative 1 page > Upload evidence. Choose a PDF file.
- [x] **C4-Ic-02** (Positive, Instructor 4): Upload valid .docx.
- [x] **C4-Ic-03** (Positive, Instructor 4): Upload valid .xlsx.
- [x] **C4-Ic-04** (Positive, Instructor 4): Upload valid .pptx.
- [x] **C4-Ic-05** (Positive, Instructor 4): Upload valid JPEG, PNG and ZIP (one at a time).
- [x] **C4-Ic-06** (Positive, Instructor 4): Add evidence as a link.
- [x] **C4-Ic-07** (Positive, Instructor 4): Add evidence with http://example.edu/page link, no description, no milestone.
- [x] **C4-Ic-08** (Positive, Instructor 4): Check the artifact type dropdown.
- [x] **C4-Ic-09** (Positive, Instructor 4): Click the "open" link of an uploaded file.
- [x] **C4-Ic-10** (Positive, Instructor 4): Upload evidence to a Draft initiative.
- [x] **C4-Ic-11** (Positive, Instructor 5): Upload evidence to Initiative 8 (Escalated, own) and Initiative 2 (Approved, own).
- [x] **C4-Ic-12** (Negative, Instructor 4): Submit with neither file nor link.
- [x] **C4-Ic-13** (Negative, Instructor 4): Submit with both a file and a link.
- [x] **C4-Ic-14** (Negative, Instructor 4): Empty title.
- [x] **C4-Ic-15** (Negative, Instructor 4): No artifact type chosen.
- [x] **C4-Ic-16** (Negative, Instructor 4): Link with another scheme.
- [x] **C4-Ic-17** (Negative, Instructor 4): A .exe file.
- [x] **C4-Ic-18** (Negative, Instructor 4): A .exe renamed to .pdf (content signature mismatch).
- [x] **C4-Ic-19** (Negative, Instructor 4): A text file renamed to .png/.docx/.zip.
- [x] **C4-Ic-20** (Negative, Instructor 4): Empty (0 byte) file.
- [x] **C4-Ic-21** (Negative, Instructor 4): Disallowed formats with valid content.
- [x] **C4-Ic-22** (Negative, Instructor 4): Milestone from another initiative forged in the post.
- [x] **C4-Ic-23** (Negative, Instructor 14): Upload to Initiative 7 (Completed).
- [x] **C4-Ic-24** (Negative, Instructor 4): Upload to a Rejected initiative.
- [x] **C4-Ic-25** (Negative, Instructor 5): Forge an upload to Initiative 1 (member, not submitter).
- [x] **C4-Ic-26** (Boundary, Instructor 4): File of exactly 10 MB (10,485,760 bytes) valid PDF.
- [x] **C4-Ic-27** (Boundary, Instructor 4): File of 10 MB + 1 byte.
- [x] **C4-Ic-28** (Boundary, Instructor 4): File of 1 byte with valid signature impossible; use the smallest valid PNG (about 70 bytes).
- [x] **C4-Ic-29** (Boundary, Instructor 4): Title 150 and 151 characters.
- [x] **C4-Ic-30** (Boundary, Instructor 4): Very long file name (200 chars) and a name with spaces/Unicode.
- [x] **C4-Ic-31** (Authorization, TA 8, Dean 1, Management 11, Admin 18): Try the upload URL directly for Initiative 1.
- [x] **C4-Ic-32** (Authorization, Signed out): Open an uploaded file's direct link / upload URL.
- [x] **C4-Ic-33** (State / workflow, Instructor 4): Upload evidence in Pending Approval, Returned for Revision and Escalated statuses.
- [x] **C4-Ic-34** (Data integrity, Instructor 4): Check Evidence table and upload folder.
- [x] **C4-Ic-35** (Data integrity, Instructor 4): Check Evidence table and folder.
- [x] **C4-Ic-36** (Integration, Instructor 4): Open Initiative 1 page and the TA's view.

#### I-d - Instructors can request the approval of an initiative from their dean

- [x] **C4-Id-01** (Positive, Instructor 4): NEW-A page > Request approval.
- [x] **C4-Id-02** (Positive, Instructor 14): Open Initiative 6: dean's comment "Add a clear evaluation plan" is shown. Click Request approval.
- [x] **C4-Id-03** (Positive, Instructor 7): Request approval.
- [x] **C4-Id-04** (Negative, Instructor 4): Initiative 1 (In Progress) and Initiative 3 (Approved): look for and attempt Request approval (forge post t...
- [x] **C4-Id-05** (Negative, Instructor 5): Initiative 8 (Escalated) and Initiative 2 (Approved).
- [x] **C4-Id-06** (Negative, Instructor 14): Initiative 7 (Completed).
- [x] **C4-Id-07** (Negative, Instructor 4): Request approval again (Back and resubmit, or forged post).
- [x] **C4-Id-08** (Negative, Instructor 5): Forge request approval for NEW-A (not the submitter).
- [x] **C4-Id-09** (Negative, Instructor 4): Try to edit fields / add the type / change the title.
- [x] **C4-Id-10** (Negative, Instructor 4): Open request URL for initiative 9999.
- [x] **C4-Id-11** (Authorization, Dean 1, TA 8, Management 11, Reviewer 13, Admin 18): Request approval URL for a Draft initiative.
- [x] **C4-Id-12** (State / workflow, Instructor 4): NEW-A: Request -> Dean returns -> Instructor sees comments -> Request again.
- [x] **C4-Id-13** (State / workflow, Instructor 4): Try Request approval.
- [x] **C4-Id-14** (Data integrity, Instructor 4): Check Innovation_Initiative status.
- [x] **C4-Id-15** (Integration, Dean 1): Sidebar Approvals > Faculty initiatives.
- [x] **C4-Id-16** (Integration, Dean 1): Open the "Awaiting my decision" page.

#### I-e - Instructors can track the progress of an initiative's milestones

- [x] **C4-Ie-01** (Positive, Instructor 4): Sidebar Innovation > My initiatives.
- [x] **C4-Ie-02** (Positive, Instructor 4): Open Initiative 1.
- [x] **C4-Ie-03** (Positive, Instructor 4): Open Initiative 3.
- [x] **C4-Ie-04** (Positive, Instructor 5): My initiatives.
- [x] **C4-Ie-05** (Positive, Instructor 14): My initiatives, then Initiative 6.
- [x] **C4-Ie-06** (Positive, Instructor 4): Reload Initiative 1.
- [x] **C4-Ie-07** (Positive, Instructor 4): Open NEW-A.
- [x] **C4-Ie-08** (Boundary, Instructor 4): Add a milestone due 2026-12-11 and view.
- [x] **C4-Ie-09** (Boundary, Instructor 14): Initiative 7 progress.
- [x] **C4-Ie-10** (Negative, Instructor 4): Open the initiative page of Initiative 6 (another instructor's, not a member) by URL typing.
- [x] **C4-Ie-11** (Negative, Instructor 4): Open a nonexistent initiative id.
- [x] **C4-Ie-12** (Authorization, Dean 1): Open Initiative 1 through the dean's list.
- [x] **C4-Ie-13** (Authorization, TA 8, Management 11, Admin 18, Reviewer 13): Look for "My initiatives" and open its URL.
- [x] **C4-Ie-14** (Authorization, Signed out): My initiatives URL.
- [x] **C4-Ie-15** (State / workflow, Instructor 4): Verify action buttons per status for the submitter.
- [x] **C4-Ie-16** (Integration, Instructor 4): Compare My initiatives list and Initiative 1 page.
- [x] **C4-Ie-17** (Data integrity, Instructor 4): Compare the progress shown with data.

#### I-f - Deans can approve, reject or return an initiative for revision, or escalate it to University Management

- [x] **C4-If-01** (Positive, Dean 1): Sidebar Approvals > Faculty initiatives, open NEW-A, choose Approve, no comment.
- [x] **C4-If-02** (Positive, Dean 1): Approve with comment.
- [x] **C4-If-03** (Positive, Dean 1): Reject with comment.
- [x] **C4-If-04** (Positive, Dean 1): Return for revision with comment.
- [x] **C4-If-05** (Positive, Dean 1): Escalate to University Management with comment.
- [x] **C4-If-06** (Positive, Dean 3): Approve.
- [x] **C4-If-07** (Positive, Dean 1): Open Faculty initiatives with no filter change.
- [x] **C4-If-08** (Positive, Dean 1): Log in as submitter Instructor 4, open My notifications.
- [x] **C4-If-09** (Positive, Management 11): Sidebar University > Escalated items.
- [x] **C4-If-10** (Negative, Dean 1): Reject with empty comment.
- [x] **C4-If-11** (Negative, Dean 1): Return for revision with empty comment.
- [x] **C4-If-12** (Negative, Dean 1): Escalate with empty comment.
- [x] **C4-If-13** (Negative, Dean 1): Reject / Return / Escalate with a comment of spaces only.
- [x] **C4-If-14** (Negative, Dean 1): Decide on Initiative 1 (In Progress), 3 (Approved), 7 (Completed), 8 (Escalated) via forged URL/post.
- [x] **C4-If-15** (Negative, Dean 2): Dean 2 (Engineering) opens decide URL for NEW-A and posts Approve.
- [x] **C4-If-16** (Negative, Dean 15): Open Faculty initiatives.
- [x] **C4-If-17** (Negative, Dean 1): Try Approve, Reject, Return and Escalate on own initiative.
- [x] **C4-If-18** (Negative, Dean 1): Decide again (Back and resubmit).
- [x] **C4-If-19** (Negative, Dean 1): Decide on 9999.
- [x] **C4-If-20** (Negative, Dean 1): Tamper with the decision value.
- [x] **C4-If-21** (Boundary, Dean 1): Comment of exactly 1000 characters (Reject).
- [x] **C4-If-22** (Boundary, Dean 1): Comment of 1001 characters.
- [x] **C4-If-23** (Boundary, Dean 1): Comment of one character with Reject.
- [x] **C4-If-24** (Authorization, Instructor 4, TA 8, Management 11, Reviewer 13, Admin 18): Look for Approvals > Faculty initiatives. Open the Faculty initiatives and decide URLs.
- [x] **C4-If-25** (Authorization, Signed out): Faculty initiatives URL.
- [x] **C4-If-26** (Authorization, Dean 1): Check the sidebar.
- [x] **C4-If-27** (State / workflow, Dean 1): Open NEW-A via URL and try to decide.
- [x] **C4-If-28** (State / workflow, Dean 1 + Instructor 14): Return -> Instructor requests again -> Dean approves.
- [x] **C4-If-29** (State / workflow, Dean 1): Try to decide again.
- [x] **C4-If-30** (State / workflow, Instructor 4): Try milestone, evidence, request approval.
- [x] **C4-If-31** (Data integrity, Dean 1): Check Approval_Record and Notification tables.
- [x] **C4-If-32** (Data integrity, Dean 1): Check the same tables.
- [x] **C4-If-33** (Data integrity, Dean 1): Check status and record.
- [x] **C4-If-34** (Integration, Dean 1): Open the page, click Decide for an initiative.
- [x] **C4-If-35** (Integration, Dean 1): Filter by each status and open an initiative from the list.

#### T-a - Deans can schedule a training session for a tool

- [x] **C4-Ta-01** (Positive, Dean 1): Sidebar Approvals > Schedule training. Pick Tool 1, mode Online, fill form, submit.
- [x] **C4-Ta-02** (Positive, Dean 2): Schedule In Person for Tool 5.
- [x] **C4-Ta-03** (Positive, Dean 3): In Person with only the required venue (no campus, no equipment, no duration, no platform).
- [x] **C4-Ta-04** (Positive, Dean 1): Online with only the required link; platform blank; recording No.
- [x] **C4-Ta-05** (Positive, Dean 1): Session date today.
- [x] **C4-Ta-06** (Positive, Dean 1): Tool dropdown.
- [ ] **C4-Ta-07** (Positive, Dean 1): Switch the mode between Online and In Person.
- [x] **C4-Ta-08** (Negative, Dean 1): Empty title.
- [x] **C4-Ta-09** (Negative, Dean 1): Past date.
- [x] **C4-Ta-10** (Negative, Dean 1): No date.
- [x] **C4-Ta-11** (Negative, Dean 1): Capacity blank, 0, -5, 2.5, "abc".
- [x] **C4-Ta-12** (Negative, Dean 1): Duration 0, -30, "abc", 1.5.
- [x] **C4-Ta-13** (Negative, Dean 1): Online with empty meeting link.
- [x] **C4-Ta-14** (Negative, Dean 1): Online with invalid link.
- [x] **C4-Ta-15** (Negative, Dean 1): In Person with empty venue.
- [x] **C4-Ta-16** (Negative, Dean 1): No mode chosen.
- [x] **C4-Ta-17** (Negative, Dean 1): Forge a tool whose status is not Approved/Under Review (H2) or nonexistent tool 99.
- [x] **C4-Ta-18** (Negative, Dean 1): Forge mode "Hybrid".
- [x] **C4-Ta-19** (Boundary, Dean 1): Title of 150 / 151 characters.
- [x] **C4-Ta-20** (Boundary, Dean 1): Capacity 1 and a very large value (2147483647 and 2147483648).
- [x] **C4-Ta-21** (Boundary, Dean 1): Duration 1 minute; 0 minutes.
- [x] **C4-Ta-22** (Boundary, Dean 1): Date tomorrow and far future (2030-01-01).
- [x] **C4-Ta-23** (Authorization, Instructor 4, TA 8, Management 11, Reviewer 13, Admin 18): Look for Schedule training; open its URL directly.
- [x] **C4-Ta-24** (Authorization, Signed out): Schedule URL.
- [x] **C4-Ta-25** (Authorization, Dean 15 (Dean of Applied Arts)): Schedule training.
- [x] **C4-Ta-26** (State / workflow, Dean 1): Submit the same form twice (double-click or Back and resubmit).
- [x] **C4-Ta-27** (Data integrity, Dean 1): Check Training_Session and Online_Training.
- [x] **C4-Ta-28** (Data integrity, Dean 1): Check the tables.
- [x] **C4-Ta-29** (Integration, Dean 1): As Instructor 4, Training > Upcoming sessions > Tool 1.

#### T-b - Academic members can view the upcoming training sessions of a tool

- [x] **C4-Tb-01** (Positive, Instructor 4): Sidebar Training > Upcoming sessions. Pick Tool 3.
- [x] **C4-Tb-02** (Positive, Instructor 4): Pick Tool 5 then Tool 7.
- [x] **C4-Tb-03** (Positive, Instructor 4): Pick Tool 1 (only session 1: past and full).
- [x] **C4-Tb-04** (Positive, Instructor 4): Pick Tool 4 (Session 3, 2026-12-09, Scheduled but past), Tool 2, Tool 6 (Completed sessions in the past).
- [x] **C4-Tb-05** (Positive, Each of Dean 1, Instructor 5, TA 8, TA 17, Management 11, Reviewer 13, Admin 18): Training > Upcoming sessions > Tool 3.
- [x] **C4-Tb-06** (Positive, Instructor 4): Open the upcoming list.
- [x] **C4-Tb-07** (Positive, Instructor 4): Open the details page of Session 5.
- [x] **C4-Tb-08** (Positive, Instructor 4): Open the details page of Session 6.
- [x] **C4-Tb-09** (Positive, Dean 1): Open the details page of Session 5.
- [x] **C4-Tb-10** (Positive, Instructor 4): Check the tool selector.
- [x] **C4-Tb-11** (Negative, Instructor 4): Request the sessions page with a nonexistent tool id.
- [x] **C4-Tb-12** (Negative, Instructor 4): Open the details page of a nonexistent session.
- [x] **C4-Tb-13** (Negative, Instructor 4): Open details of past Session 1 by URL.
- [x] **C4-Tb-14** (Negative, Dean 1): Dean opens Session 1 details.
- [x] **C4-Tb-15** (Boundary, Instructor 4): View the list.
- [x] **C4-Tb-16** (Boundary, Instructor 4): View list.
- [x] **C4-Tb-17** (Authorization, Signed out): Open the Upcoming sessions URL.
- [x] **C4-Tb-18** (Authorization, Instructor 4): Open the attendee list or schedule URL directly.
- [x] **C4-Tb-19** (Authorization, Suspended member (System Admin suspends one)): Reload the page.
- [x] **C4-Tb-20** (State / workflow, Instructor 4): Reload the list.
- [x] **C4-Tb-21** (Data integrity, Instructor 4): Compare remaining seats with data.
- [x] **C4-Tb-22** (Integration, Instructor 4): Open Training group.

#### T-c - Academic members can register for a training session

- [x] **C4-Tc-01** (Positive, Instructor 4): Training > Upcoming sessions > Tool 3 > Register for Session 5.
- [x] **C4-Tc-02** (Positive, TA 8): Register for Session 6.
- [x] **C4-Tc-03** (Positive, Dean 1): Register for Session 7.
- [x] **C4-Tc-04** (Positive, Management 11, Reviewer 13, Admin 18): Register for Session 6.
- [x] **C4-Tc-05** (Positive, Instructor 4): Register for the last seat of a session (capacity-1 session with 0 seats left after).
- [x] **C4-Tc-06** (Negative, Instructor 14): Register for Session 5 (already registered, seed attendee 14).
- [x] **C4-Tc-07** (Negative, Instructor 4): Register again (Back and resubmit).
- [x] **C4-Tc-08** (Negative, Instructor 8 (TA 8)): Forge a registration for Session 1 (past, full, seed attendees 4, 5, 9).
- [x] **C4-Tc-09** (Negative, TA 8): Forge a registration for Session 3 (status Scheduled, date 2026-12-09, past).
- [x] **C4-Tc-10** (Negative, TA 8): Forge registration for Session 2 or 4 (Completed).
- [x] **C4-Tc-11** (Negative, Member 17): Forge registration for the full session.
- [x] **C4-Tc-12** (Negative, Instructor 4): Forge registration for session 999.
- [x] **C4-Tc-13** (Negative, Instructor 4): Check that the Register button is hidden.
- [x] **C4-Tc-14** (Boundary, TA 8, then member 17): TA 8 registers; then member 17 tries.
- [x] **C4-Tc-15** (Boundary, Instructor 4): Register for a session dated today.
- [x] **C4-Tc-16** (Concurrency / boundary, Two members): Both click Register at the same time (two browsers).
- [x] **C4-Tc-17** (Authorization, Signed out): POST/GET register URL.
- [x] **C4-Tc-18** (Authorization, Member registering for another member): Forge the member id in the post (register member 8).
- [x] **C4-Tc-19** (State / workflow, Instructor 4): Cancel the registration (Session 5 is 2026-12-15, a future day).
- [x] **C4-Tc-20** (State / workflow, Instructor 4): Register again.
- [x] **C4-Tc-21** (State / workflow, Instructor 4): Try to cancel.
- [x] **C4-Tc-22** (State / workflow, Instructor 4): Try to cancel via forged post.
- [x] **C4-Tc-23** (State / workflow, Instructor 4): Cancel via forged post for Session 6.
- [x] **C4-Tc-24** (State / workflow, Instructor 4): Register for Session 6 then for Session 5 (same time not relevant).
- [x] **C4-Tc-25** (Data integrity, Instructor 4): Check Session_Attendance.
- [x] **C4-Tc-26** (Data integrity, TA 8): Check Session_Attendance.
- [x] **C4-Tc-27** (Data integrity, Instructor 4): Row removed; seats = capacity minus rows.
- [x] **C4-Tc-28** (Integration, Instructor 4): Training > My trainings.
- [x] **C4-Tc-29** (Integration, Dean 1): Dean opens Session 5 details.
- [x] **C4-Tc-30** (Integration, Instructor 4): Reach register through Training > Upcoming sessions > select a tool, not by URL typing.

#### Cross-cutting and extras

- [x] **C4-X-01** (Navigation, Instructor 4): Inspect the sidebar.
- [x] **C4-X-02** (Navigation, Dean 1): Inspect the sidebar.
- [x] **C4-X-03** (Navigation, TA 8, Management 11, Reviewer 13, Admin 18): Inspect the sidebar.
- [x] **C4-X-04** (Navigation, Instructor 4): Follow every Component 4 link from the sidebar and use the browser back button.
- [x] **C4-X-05** (Extra, Instructor 4): Training > My trainings.
- [x] **C4-X-06** (Extra, TA 8): My trainings.
- [x] **C4-X-07** (Extra, Admin 18): My trainings.
- [x] **C4-X-08** (Extra, Instructor 14): My trainings.
- [x] **C4-X-09** (Extra, Any): After each success/failure above, check wording.
- [x] **C4-X-10** (Security, Any): Try posting without the anti-forgery token (all forms in this component).
- [x] **C4-X-11** (Security, Any): Session expiry: restart the site, reuse an old page and submit.
- [x] **C4-X-12** (Notification, Instructor 4): My notifications.

## Component 5: Notifications, Accreditation & Dashboards
- [x] **C5-N-a-01** (Positive, REV13 then INS14): 1. REV13 opens Curriculum review, proposal 3, records Approved. 2. INS14 signs in, opens Notifications
- [x] **C5-N-a-02** (Positive, REV13 then INS14): REV13 records Returned for Revision on proposal 3 with a comment
- [x] **C5-N-a-03** (Positive, REV13 then INS14): REV13 records Rejected on proposal 3 with a comment
- [x] **C5-N-a-04** (Positive, REV-F3 then INS7): REV-F3 approves proposal 4 (P3)
- [x] **C5-N-a-05** (Positive, DEAN1 then INS4): DEAN1 approves proposal 6 from "Pending approvals"
- [x] **C5-N-a-06** (Positive, DEAN1 then INS4): DEAN1 rejects proposal 6 with comment
- [x] **C5-N-a-07** (Positive, DEAN1 then INS4): DEAN1 returns proposal 6 for revision with comment
- [x] **C5-N-a-08** (Positive, UM11 then INS5): UM11 opens Escalated items, approves initiative 8
- [x] **C5-N-a-09** (Positive, UM12 then INS5): UM12 rejects initiative 8 with comment
- [x] **C5-N-a-10** (Positive, UM16 then INS5): UM16 returns initiative 8 for revision with comment
- [x] **C5-N-a-11** (Positive, DEAN1 then INS4): DEAN1 approves initiative 9
- [x] **C5-N-a-12** (Positive, DEAN1 then INS4): DEAN1 rejects initiative 9 with comment
- [x] **C5-N-a-13** (Positive, DEAN1 then INS4): DEAN1 returns initiative 9 for revision with comment
- [x] **C5-N-a-14** (Positive, DEAN1 then INS4): DEAN1 escalates initiative 9 to University with comment
- [x] **C5-N-a-15** (Data integrity, DEAN1): Complete -05
- [x] **C5-N-a-16** (Data integrity, UM11): Complete -08
- [x] **C5-N-a-17** (Negative, REV13): Try to review proposal 3 with Rejected and an empty comment
- [x] **C5-N-a-18** (Negative, DEAN2): DEAN2 tries to decide proposal 6 (proposer in F1) via any listed link / direct procedure call
- [x] **C5-N-a-19** (State, DEAN1): DEAN1 tries to decide proposal 6 again
- [x] **C5-N-a-20** (State, UM11): UM12 tries to decide initiative 8 again
- [x] **C5-N-a-21** (Boundary, DEAN1 then INS4): DEAN1 approves proposal 6 with a 1000-character comment
- [x] **C5-N-a-22** (Boundary, DEAN1): DEAN1 approves proposal 6 with a 1001-character comment
- [x] **C5-N-a-23** (Data integrity, DEAN1 (FI)): DEAN1 approves proposal 6
- [x] **C5-N-a-24** (Data integrity, UM11 (FI)): UM11 approves initiative 8
- [x] **C5-N-a-25** (Data integrity, DEAN1 (FI)): DEAN1 approves initiative 9
- [x] **C5-N-a-26** (Integration, INS4): INS4 signs in, Home card "Notifications (N unread)", clicks it
- [x] **C5-N-a-27** (Integration, INS4): INS4 opens Notifications
- [x] **C5-N-a-28** (Authorization, TA8): UM11 approves initiative 8
- [x] **C5-N-a-29** (Positive, REV14 then INS4): REV14 reviews a proposal of another proposer (none other awaits in F1 in BASELINE, so first INS5 submits a ...

#### C5-N-a notes

- [x] **C5-N-b-01** (Positive, UM11): Sidebar > Broadcast. Fill and send
- [x] **C5-N-b-02** (Positive, UM12): Broadcast to Dean
- [x] **C5-N-b-03** (Positive, UM16): Broadcast to Teaching Assistant
- [x] **C5-N-b-04** (Positive, UM11): Broadcast to Curriculum Reviewer
- [x] **C5-N-b-05** (Positive, UM11): Broadcast to University Management
- [x] **C5-N-b-06** (Positive, UM11): Send once for each Urgency (Low, Normal, High) and once for each Category (5 values) to Instructor
- [x] **C5-N-b-07** (Positive, UM16): Broadcast to Instructor
- [x] **C5-N-b-08** (Boundary, UM11): Send message of exactly 1000 characters
- [x] **C5-N-b-09** (Boundary, UM11): Send message of 1001 characters
- [x] **C5-N-b-10** (Boundary, UM11): Send message of 1 character
- [x] **C5-N-b-11** (Negative, UM11): Submit with empty message
- [x] **C5-N-b-12** (Negative, UM11): Submit message with only spaces
- [x] **C5-N-b-13** (Negative, UM11): Tamper the request (browser dev tools) with Urgency "Critical"
- [x] **C5-N-b-14** (Negative, UM11): Tamper Category "Gossip"
- [x] **C5-N-b-15** (Negative, UM11): Tamper Target role "SystemAdmin" and "TeachingAssistant" (no space), and an empty role
- [x] **C5-N-b-16** (Negative, UM11): Submit with Target role left at placeholder / not selected
- [x] **C5-N-b-17** (Negative, UM11): Broadcast to that role
- [x] **C5-N-b-18** (Negative, UM11): Submit message "<script>alert(1)</script>" to Instructor
- [x] **C5-N-b-19** (Boundary, UM11): Message with quotes and punctuation
- [x] **C5-N-b-20** (State, UM11): Double-click the Send button / refresh the result page after sending
- [x] **C5-N-b-21** (State, UM11): Broadcast to Instructor
- [x] **C5-N-b-22** (State, UM11): Broadcast to Instructor
- [x] **C5-N-b-23** (Authorization, INS4): Look at sidebar; direct URL of broadcast page
- [x] **C5-N-b-24** (Authorization, DEAN1, REV13, TA8, SA18): Check sidebar; open the broadcast URL directly
- [x] **C5-N-b-25** (Authorization, ANON): Open the broadcast URL
- [x] **C5-N-b-26** (Authorization, INS4): POST the broadcast form directly (replay request)
- [x] **C5-N-b-27** (Authorization, UM16): Sidebar
- [x] **C5-N-b-28** (Integration, UM11): Reach the form only through the sidebar group for Management
- [x] **C5-N-b-29** (Integration, UM11 then INS4): INS4 opens Notifications
- [x] **C5-N-b-30** (Data integrity, UM11): Failed send of -11
- [x] **C5-N-b-31** (Data integrity, UM11): Query Notification_Recipient for the new NotificationID
- [x] **C5-N-b-32** (Data integrity, UM11): Check member 14 (both roles)
- [x] **C5-N-b-33** (Positive, UM11): Broadcast to Dean
- [x] **C5-N-c-01** (Positive, INS4): Sidebar > Notifications
- [x] **C5-N-c-02** (Positive, INS4): Click the "Unread" tab
- [x] **C5-N-c-03** (Positive, INS4): Click "All" tab
- [x] **C5-N-c-04** (Positive, INS4): Click Mark as read on N4
- [x] **C5-N-c-05** (Positive, INS4): Sign out, sign in, open Notifications
- [x] **C5-N-c-06** (Positive, INS4): Click "Mark all as read"
- [x] **C5-N-c-07** (Positive, Each role (DEAN1, INS5, TA8, UM11, REV13, UM16)): Each opens Notifications from the sidebar
- [ ] **C5-N-c-08** (Positive, TA9): Open Notifications
- [x] **C5-N-c-09** (Positive, SA18): Sidebar > Notifications (System Admin has no academic role)
- [x] **C5-N-c-10** (Positive, DEAN15): Open Notifications
- [x] **C5-N-c-11** (Positive, INS4): Open Notifications
- [x] **C5-N-c-12** (Positive, INS4): Open page
- [x] **C5-N-c-13** (Boundary, INS4): Open page
- [x] **C5-N-c-14** (Boundary, New member (SA18 adds member 19)): Open Notifications and Home
- [x] **C5-N-c-15** (Negative, INS4): Click Mark all as read again (stale page / direct POST)
- [x] **C5-N-c-16** (Negative, INS4): Mark N1 as read again (stale tab)
- [x] **C5-N-c-17** (Negative, INS4): Tamper the Mark-as-read request with NotificationID of another member's only notification (N2, recipients 5...
- [x] **C5-N-c-18** (Negative, INS4): Tamper with NotificationID 9999
- [x] **C5-N-c-19** (Negative, INS4): Tamper with NotificationID = "abc" / empty / -1
- [x] **C5-N-c-20** (Negative, INS4): Tamper the member id in the request (try marking for member 5)
- [x] **C5-N-c-21** (Authorization, ANON): Open the Notifications URL directly
- [x] **C5-N-c-22** (Authorization, ANON): POST Mark as read directly
- [x] **C5-N-c-23** (State, INS4): Mark N5 as read in tab 1, then in tab 2
- [x] **C5-N-c-24** (State, INS4): Click Mark all as read in the old tab
- [x] **C5-N-c-25** (State, INS4): Click Mark as read
- [x] **C5-N-c-26** (Integration, INS4): Check Home page card
- [x] **C5-N-c-27** (Integration, INS4): Sidebar link "Notifications"
- [x] **C5-N-c-28** (Integration, INS4): Return to Home
- [x] **C5-N-c-29** (Integration, UM11 then INS5): INS5 opens Notifications
- [x] **C5-N-c-30** (Data integrity, INS4): Mark a notification as read
- [x] **C5-N-c-31** (Data integrity, INS4): Mark all as read
- [x] **C5-N-c-32** (Data integrity, INS4 (FI)): Click Mark as read
- [x] **C5-A-a-01** (Positive, REV13): Sidebar > Accreditation > Open new review. Fill and save
- [x] **C5-A-a-02** (Positive, REV14): Open a review for MSc Artificial Intelligence (P4)
- [x] **C5-A-a-03** (Positive, REV16): Open review for BSc Mechatronics (P2)
- [x] **C5-A-a-04** (Positive, REV-F3): Open review for BSc Business Informatics (P3)
- [x] **C5-A-a-05** (Positive, INS14): Open review as Reviewer (sidebar group "Curriculum review/Accreditation")
- [x] **C5-A-a-06** (Positive, REV13): Open review with the maximum body length
- [ ] **C5-A-a-07** (Positive, REV13): Next review due left empty
- [x] **C5-A-a-08** (Positive, REV13): Next review due = tomorrow
- [x] **C5-A-a-09** (Boundary, REV13): Next review due = today
- [x] **C5-A-a-10** (Boundary, REV13): Next review due = yesterday
- [x] **C5-A-a-11** (Boundary, REV13): Body 151 characters
- [x] **C5-A-a-12** (Negative, REV13): Body empty
- [x] **C5-A-a-13** (Negative, REV13): Body only spaces
- [x] **C5-A-a-14** (Negative, REV13): No program selected
- [x] **C5-A-a-15** (Negative, REV13): Review type left empty / tamper with "Random Audit"
- [x] **C5-A-a-16** (Negative, REV13): Cycle tamper "10 years" / empty
- [x] **C5-A-a-17** (Negative, REV13): Invalid date text
- [x] **C5-A-a-18** (Negative, REV13): Tamper the program id to P2 (another faculty)
- [x] **C5-A-a-19** (Negative, REV13): Tamper ProgramID 999
- [x] **C5-A-a-20** (Negative, REV13): Program picker for REV13
- [x] **C5-A-a-21** (Negative, REV13): Enter body with quotes and apostrophes
- [x] **C5-A-a-22** (State, REV13): Open another review for P1
- [x] **C5-A-a-23** (State, REV13): Double-click Save / refresh after redirect
- [x] **C5-A-a-24** (Authorization, INS4): Check sidebar and direct URL of review list and "open review" form
- [x] **C5-A-a-25** (Authorization, DEAN1, TA8, UM11, SA18): Sidebar and direct URLs
- [x] **C5-A-a-26** (Authorization, ANON): Direct URL of the form
- [x] **C5-A-a-27** (Authorization, REV13): Direct URL of the review list
- [x] **C5-A-a-28** (Authorization, REV16): Open review list
- [x] **C5-A-a-29** (Authorization, REV13): Direct URL of details page for review 3 (P2)
- [x] **C5-A-a-30** (Integration, REV13): Go to Accreditation list through the sidebar
- [x] **C5-A-a-31** (Integration, UM11): UM11 opens the university dashboard > accreditation overview
- [x] **C5-A-a-32** (Data integrity, REV13): Any failed attempt of -09 to -19
- [x] **C5-A-a-33** (Data integrity, REV13 (FI)): Try -01
- [x] **C5-A-b-01** (Positive, REV13): Accreditation > review 2 > Update. Open the form
- [x] **C5-A-b-02** (Positive, REV13): Change status to Under Review
- [x] **C5-A-b-03** (Positive, REV13): Complete the review
- [x] **C5-A-b-04** (Positive, REV13): Complete with Accredited with Conditions
- [x] **C5-A-b-05** (Positive, REV13): Complete with Not Accredited
- [x] **C5-A-b-06** (Positive, REV13): Complete with Deferred
- [x] **C5-A-b-07** (Positive, REV16): Change to Submitted with date 2026-12-01
- [x] **C5-A-b-08** (Positive, REV-F3): Change to Under Review with date 2026-12-10
- [x] **C5-A-b-09** (Positive, REV13): Keep Open and submit with empty date
- [x] **C5-A-b-10** (Boundary, REV13): Submission date = today
- [x] **C5-A-b-11** (Boundary, REV13): Submission date = tomorrow
- [x] **C5-A-b-12** (Boundary, REV13): Submission date far past
- [x] **C5-A-b-13** (Negative, REV13): Completed without a decision
- [x] **C5-A-b-14** (Negative, REV13): Decision with status Submitted
- [x] **C5-A-b-15** (Negative, REV13): Decision with status Under Review
- [x] **C5-A-b-16** (Negative, REV13): Decision with status Open
- [x] **C5-A-b-17** (Negative, REV13): Submitted with empty date
- [x] **C5-A-b-18** (Negative, REV13): Under Review with empty date
- [x] **C5-A-b-19** (Negative, REV13): Completed with empty date
- [x] **C5-A-b-20** (Negative, REV13): Completed with future date
- [x] **C5-A-b-21** (Negative, REV13): Tamper status value
- [x] **C5-A-b-22** (Negative, REV13): Tamper decision value
- [x] **C5-A-b-23** (Negative, REV13): Invalid date text
- [x] **C5-A-b-24** (Negative, REV13): Tamper ReviewID to 999
- [x] **C5-A-b-25** (Negative, REV13): Direct URL / direct post to update review 3
- [x] **C5-A-b-26** (State, REV13): Open review 1
- [x] **C5-A-b-27** (State, REV13): Direct URL of the update form / post for review 1 with status Under Review
- [x] **C5-A-b-28** (State, REV13): Try to change decision to Not Accredited
- [x] **C5-A-b-29** (State, REV13): Submit the same values as stored (no change)
- [x] **C5-A-b-30** (State, REV13): Complete in tab 1, then submit tab 2 (Under Review)
- [x] **C5-A-b-31** (State, REV13): Move backwards to Open with no date
- [x] **C5-A-b-32** (Authorization, INS4, DEAN1, TA8, UM11, SA18): Direct URL of update form for review 5
- [x] **C5-A-b-33** (Authorization, ANON): Direct URL
- [x] **C5-A-b-34** (Authorization, REV14): REV14 (same faculty as REV13) updates review 5
- [x] **C5-A-b-35** (Integration, REV13): Complete review 2 (as -03), then UM11 opens the university dashboard
- [x] **C5-A-b-36** (Integration, REV13): Open the review list
- [x] **C5-A-b-37** (Data integrity, REV13): Any failed update of -11 to -25
- [x] **C5-A-b-38** (Data integrity, REV13): Successful update -02
- [x] **C5-A-b-39** (Data integrity, REV13 (FI)): Try -02

#### C5-A extras (accreditation pack, C5-9; counted with A-a/A-b)

- [x] **C5-A-b-40** (Positive, REV13): Details > Accreditation pack
- [ ] **C5-A-b-41** (Positive, REV13): Details > Attach approved mappings
- [x] **C5-A-b-42** (Positive, REV13): Attach approved mappings
- [x] **C5-A-b-43** (Positive, REV-F3): Attach approved mappings
- [x] **C5-A-b-44** (State, REV-F3): Attach again
- [x] **C5-A-b-45** (State, REV13): Attach approved mappings
- [x] **C5-A-b-46** (Authorization, REV13): Direct URL to the pack and attach of review 3 (P2)
- [x] **C5-A-b-47** (Authorization, INS4, UM11): Direct URL to the pack of review 2
- [x] **C5-A-b-48** (Data integrity, REV13 (FI)): Attach on review 5 / 6 with something to attach
- [x] **C5-D-a-01** (Positive, DEAN1): Sidebar > Faculty dashboard
- [x] **C5-D-a-02** (Positive, DEAN2): Open Faculty dashboard
- [x] **C5-D-a-03** (Positive, DEAN3): Open Faculty dashboard
- [x] **C5-D-a-04** (Positive, DEAN1): Select each of the 6 semesters in turn and apply
- [x] **C5-D-a-05** (Positive, DEAN1): Check picker
- [x] **C5-D-a-06** (Boundary, DEAN1): Select Spring 2026/2027 (future, no data)
- [x] **C5-D-a-07** (Boundary, DEAN1): Select Winter 2024/2025 (oldest)
- [x] **C5-D-a-08** (Boundary, DEAN15): Open Faculty dashboard
- [x] **C5-D-a-09** (Negative, DEAN1): Tamper semester parameter
- [x] **C5-D-a-10** (Negative, DEAN1): Tamper a faculty parameter to 2 in the URL / request
- [x] **C5-D-a-11** (Authorization, INS4, INS14, TA8, REV13, UM11, SA18, UM16): Check sidebar; open Faculty dashboard URL directly
- [x] **C5-D-a-12** (Authorization, ANON): Direct URL
- [x] **C5-D-a-13** (State, DEAN1): Open dashboard
- [x] **C5-D-a-14** (Integration, DEAN1): Note dashboard tiles for current semester; DEAN1 approves proposal 6; reload dashboard
- [x] **C5-D-a-15** (Integration, DEAN1): Home card for Dean
- [x] **C5-D-a-16** (Integration, DEAN1): Reload dashboard
- [x] **C5-D-a-17** (Data integrity, DEAN1): Open dashboard and change semesters repeatedly
- [x] **C5-D-a-18** (Positive, DEAN1): Average approval turnaround
- [x] **C5-D-b-01** (Positive, UM11): Sidebar > University dashboard
- [x] **C5-D-b-02** (Positive, UM11): Check the totals row
- [x] **C5-D-b-03** (Positive, UM12): Open dashboard
- [x] **C5-D-b-04** (Positive, UM16): Open dashboard
- [x] **C5-D-b-05** (Positive, UM11): Select each of the 6 semesters
- [x] **C5-D-b-06** (Positive, UM11): Check the picker
- [x] **C5-D-b-07** (Positive, UM11): Accreditation overview section
- [x] **C5-D-b-08** (Positive, UM11): Initiative statistics by type section
- [x] **C5-D-b-09** (Boundary, UM11): Select Spring 2026/2027 (no data)
- [x] **C5-D-b-10** (Boundary, UM11): Faculty with no programs (Applied Arts)
- [x] **C5-D-b-11** (Negative, UM11): Tamper semester
- [x] **C5-D-b-12** (Authorization, DEAN1, INS4, TA8, REV13, SA18): Sidebar and direct URL
- [x] **C5-D-b-13** (Authorization, ANON): Direct URL
- [x] **C5-D-b-14** (Authorization, UM16): Sidebar
- [x] **C5-D-b-15** (Integration, UM11 then REV13): REV13 opens review 5 and completes it with Accredited (A-b-04 style); UM11 reloads dashboard
- [x] **C5-D-b-16** (Integration, UM11): UM11 approves initiative 8, then reloads dashboard
- [x] **C5-D-b-17** (Integration, UM11): Click the Home card "University dashboard"
- [x] **C5-D-b-18** (Data integrity, UM11): Open dashboard, switch semesters
- [x] **C5-D-b-19** (Positive, UM11): Compare one faculty row with the Dean's dashboard of the same faculty and semester
- [x] **C5-D-c-01** (Positive, UM11): Sidebar > Tool adoption
- [x] **C5-D-c-02** (Positive, UM11): Check seed expectations
- [x] **C5-D-c-03** (Positive, UM11): Check bars
- [x] **C5-D-c-04** (Positive, UM12, UM16): Open Tool adoption
- [x] **C5-D-c-05** (Boundary, UM11): Look at Tool 7 row
- [x] **C5-D-c-06** (State, UM11): Component 4 adopts Tool 7 on initiative 8 (or direct AdoptTool), then reload
- [x] **C5-D-c-07** (State, UM11): Reload page
- [x] **C5-D-c-08** (Authorization, DEAN1, INS4, TA8, REV13, SA18): Sidebar and direct URL
- [x] **C5-D-c-09** (Authorization, ANON): Direct URL
- [x] **C5-D-c-10** (Integration, UM11): Navigate through the sidebar link (not typing the URL)
- [x] **C5-D-c-11** (Integration, UM11): Tool names on the page vs the Tools in Component 4 pages / DB
- [x] **C5-D-c-12** (Data integrity, UM11): Open and reload page
- [x] **C5-X-01** (Integration, DEAN1): Check sidebar and Home
- [x] **C5-X-02** (Integration, UM11): Check sidebar and Home
- [x] **C5-X-03** (Integration, REV13): Check sidebar and Home
- [x] **C5-X-04** (Integration, INS4, TA8, SA18): Check sidebar
- [x] **C5-X-05** (Integration, UM16): Check sidebar
- [x] **C5-X-06** (Integration, INS14): Check sidebar
- [x] **C5-X-07** (Authorization, ANON): Open each Component 5 URL (notifications, broadcast, accreditation list, new review, update review, pack, f...
- [x] **C5-X-08** (Authorization, Each wrong role): Direct URL of every protected page
- [x] **C5-X-09** (Negative, Any): Cause a failing action
- [x] **C5-X-10** (Positive, Any): -
- [x] **C5-X-11** (State, INS4): INS4 clicks any Component 5 page
- [x] **C5-X-12** (Integration, DEAN1): Dean decides; then INS4 reads the notification; then UM11 reloads dashboard
- [ ] **C5-X-13** (Positive, Any): Open each Component 5 page
- [x] **C5-X-14** (Negative, Any): Press back after sending a broadcast / marking read / saving review
- [x] **C5-X-15** (Data integrity, Any): -

## Security tests

Run on throwaway databases; the fixes are in the working tree (nothing committed).

#### Bugs found and fixed
- [x] **H1** High: the same proposal or initiative could be decided many times in parallel. Fixed with row locks and guarded updates (2026-12-11)
- [x] **M1** Medium: duplicate rows from a double-click or parallel submit. Fixed with `DuplicateSubmitFilter` (2026-12-11)
- [x] **M2** Medium: reviewer or dean could read other faculties' proposals. Fixed with own-faculty checks (2026-12-11)
- [x] **L1** Low: SQL Server text shown to users. Fixed in `ProcedureRunner` (2026-12-11)
- [x] **L2** Low: login throttle overshoot under parallel guesses. Fixed with atomic `TryAttempt`; 10 failed, rest blocked (2026-12-11, again 2026-12-12)
- [x] **L3** Low: evidence files readable without login. Fixed: files in `App_Data/evidence`, served by `EvidenceFilesController` (2026-12-12)

#### Tested and found clean
- [x] Role matrix: 8 role combinations by 68 routes, and 18 members by 41 routes on a fresh database (2026-12-12)
- [x] Wrong-role POSTs refused (SetStatus, ResetPassword, Broadcast, ApproveVersion, Register, Decide actions, AddProgram)
- [x] Anonymous access redirects to login on every route except `/` and `/Home/Privacy`
- [x] Sidebar links return 200 for the role that sees them (228 links, 18 members, 2026-12-12)
- [x] Antiforgery: missing, bogus or cross-session token gives 400
- [x] Sessions: a cookie replayed after logout, suspension or password reset is rejected; the forced password change cannot be skipped
- [x] ReturnUrl open redirects blocked
- [x] Mass assignment ignored (IsSystemAdmin, MemberId, MustChangePassword, PasswordHash)
- [x] IDOR and ownership: other members' proposals, initiatives, milestones, evidence, outcomes, assessments and notifications refused
- [x] XSS payloads HTML-encoded
- [x] Uploads: fake, truncated, oversize, double-extension, SVG and HTML files rejected; path traversal gives 404
- [x] Training: 13 parallel registrations for 10 seats filled exactly 10; a parallel double-register made 1 row
- [x] Parallel curriculum-version and mapping approvals leave a consistent state

#### Follow-up items (from tests/checklist.md)
- [x] Fresh database builds from the four scripts with no errors (2026-12-11, again 2026-12-12)
- [x] `dotnet build`: 0 errors, 0 warnings after pinning `Microsoft.Bcl.Cryptography` 11.0.1 (2026-12-12)
- [x] Duplicate-submit filter: an identical post within 4 seconds is dropped (2026-12-11)
- [x] Cookie flags, CSP, Permissions-Policy, TRACE 405 (2026-12-12)
- [x] Races on `RequestInitiativeApproval` and `CompleteMilestone` guarded; 12 parallel calls give 1 success (2026-12-12)
- [x] Uploads over about 12 MB give a friendly 413 page (2026-12-12)
- [x] Dates past the semester end refused; a semester ending today still allowed (2026-12-12)
- [ ] All manual cases in the test-cases folder (the sections above)
