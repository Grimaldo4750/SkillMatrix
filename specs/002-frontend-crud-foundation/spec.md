# Feature Specification: Frontend CRUD Foundation

**Feature Branch**: `002-frontend-crud-foundation`

**Created**: 2026-08-01

**Status**: Draft

**Input**: User description: "Ahora codifica el front end necesito que cubra todos los crud que ya manejamos, recuerda que el login temporalmente sera apuntando a los tokens simulados para posteriormente conectarlo"

> **Principle I (Never Assume) — BLOCKING**: this specification MUST NOT contain an
> assumption, a best-guess default, a placeholder value, or a `[NEEDS CLARIFICATION]`
> marker. The moment a doubt arises while writing it, STOP and ask the maintainer. A spec
> with an open question is not a draft — it is incomplete work that must not proceed.

## Scope Statement

This feature delivers the **React frontend** covering **every catalog resource that already
has a working backend endpoint** in `001-training-backend-foundation`, plus a **temporary
simulated-role sign-in screen** that authenticates against the existing bearer-token
scaffold described in `contracts/identity.md` of that feature. No new backend endpoint,
entity, or business rule is introduced by this feature — it is screens over the API that
already exists.

The catalog resources covered, grouped exactly as the backend feature grouped them:

- **Organizational backbone**: Plants, Areas, Departments, Production Lines, Shifts, Job
  Positions, Job Position Levels.
- **Employee master**: Employees, and each employee's assignment history.
- **Competency and training catalogs**: Skill Categories, Skills, Skill Coverage
  Requirements, Courses, Course Skills, Certification Types, Training Agents, Awareness
  Topics, Job Position Requirements.
- **STPS compliance catalogs**: Thematic Areas, Specific Occupations, Document Types, Mixed
  Commissions, Mixed Commission Members.
- **Risk configuration**: Risk Probability Levels, Risk Impact Levels, Risk Thresholds.

Screens for **process entities** — evaluations, course sessions, certificate issuance,
promotions, psychosocial campaigns, risk assessments, regulatory submissions — are **out of
scope**, for the same reason the backend feature excluded their endpoints: they do not exist
yet. This feature's boundary follows the backend's boundary exactly.

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Sign in with a simulated role (Priority: P1)

A developer or demonstrator opens the application, is presented with a sign-in screen, picks
one of the configured roles (Employee, Supervisor, Evaluator, Training Administrator, System
Administrator), and is signed in as that role for the rest of the browser session. The
application never asks for a password or a pasted token; it holds the role-to-token mapping
internally and presents the matching bearer token to the API on every request.

**Why this priority**: No other screen can be reached, tested, or demonstrated without a
signed-in session, since every catalog endpoint requires a scope-carrying token.

**Independent Test**: Sign in as each of the five roles in turn and confirm that the
application reaches its main screen, that a reload keeps the same role signed in, and that
signing out returns to the sign-in screen.

**Acceptance Scenarios**:

1. **Given** the sign-in screen, **When** the user selects a role and confirms, **Then** the
   application is signed in as that role and routes to the main screen.
2. **Given** a signed-in session, **When** the browser tab is reloaded, **Then** the same role
   remains signed in without returning to the sign-in screen.
3. **Given** a signed-in session, **When** the user chooses to sign out, **Then** the session
   is cleared and the sign-in screen is shown again.
4. **Given** a signed-in session whose token the API no longer accepts, **When** any request
   returns an unauthenticated outcome, **Then** the user is signed out and returned to the
   sign-in screen.

---

### User Story 2 - Manage the organizational backbone (Priority: P1)

An administrator builds and maintains the plant hierarchy: plants, the areas within a plant,
the departments within an area, the production lines within a department, the shifts at a
plant, the job positions within a department, and the levels within a job position. Each
screen lists, creates (where the resource permits it), edits, and deactivates/reactivates its
records; a record with no dependents and no regulatory protection can also be permanently
removed.

**Why this priority**: Every other screen in this feature — employees, coverage
requirements, mixed commissions — references this hierarchy, so it must exist first.

**Independent Test**: Create one plant, one area under it, one department under that area,
one production line under that department, one shift at the plant, one job position under
the department, and one level under that job position; edit one of them; deactivate and
reactivate one; permanently delete a leaf record with no dependents; confirm a record with
dependents refuses permanent deletion and names what depends on it.

**Acceptance Scenarios**:

1. **Given** the organizational screens, **When** a plant, area, department, production
   line, shift, job position, and job position level are each created in turn, **Then** every
   child correctly references its chosen parent and appears under it.
2. **Given** an existing record, **When** its fields are edited and saved, **Then** the
   updated values are shown without needing a page reload.
3. **Given** an active record, **When** it is deactivated with a reason, **Then** it shows as
   inactive and is excluded from pickers used to create new child records, until reactivated.
4. **Given** a record with no dependents, **When** permanent deletion is chosen, **Then** the
   record is removed from the list.
5. **Given** a record with dependents, **When** permanent deletion is attempted, **Then** the
   action is refused and the dependents blocking it are named.
6. **Given** a plant's detail view, **When** it is opened, **Then** the plant's current legal
   obligation set (for example a Mixed Commission or NOM-035 obligation) is shown alongside
   it.
7. **Given** the signed-in role lacks the scope to write to this area, **When** its screens
   are viewed, **Then** create, edit, deactivate, activate, and delete controls are not
   rendered; only reading is available.

---

### User Story 3 - Manage the employee master (Priority: P1)

A training administrator registers a worker, assigns them to a job position level,
production line, and shift, and maintains that record over time: editing personal and
assignment data, deactivating and reactivating the record, and formally ending the
employment relationship. Every employee's assignment history — the sequence of positions,
lines, and shifts they have held — is viewable. A worker signed in with only their own
read scope can view their own record and their own assignment history, even without the
broader people-read scope.

**Why this priority**: The employee record is the subject of every certification, training,
and compliance screen that follows.

**Independent Test**: Register one employee against an existing job position level,
production line, and shift; confirm their first assignment opens automatically; change their
job position level and confirm the assignment history shows the prior assignment closed and
a new one opened; deactivate and reactivate the record; terminate the employment and confirm
the record shows as ended; sign in as the Employee role linked to a specific worker and
confirm only that worker's own record and history are reachable.

**Acceptance Scenarios**:

1. **Given** the employee creation screen, **When** a new worker is registered against a job
   position level, production line, and shift, **Then** the worker appears in the employee
   list and their assignment history shows one open assignment.
2. **Given** an existing employee, **When** their job position level, production line, or
   shift is changed and a reason is given, **Then** the previous assignment is closed and a
   new one is opened, both visible in the assignment history.
3. **Given** an active employee, **When** they are deactivated with a reason, **Then** they
   show as inactive; reactivating with a reason restores them to active.
4. **Given** an active employee, **When** the employment is terminated with a termination
   date and a reason, **Then** the employee shows as terminated and deactivated, and their
   open assignment is closed.
5. **Given** a session signed in with only `self:read` and linked to one specific employee,
   **When** the employee list is viewed, **Then** no list is shown and only that worker's own
   record and assignment history are reachable.
6. **Given** a session holding the broader read scope, **When** the employee list is viewed,
   **Then** every employee is listed, searchable, and filterable by active/inactive status.

---

### User Story 4 - Manage competency and training catalogs (Priority: P2)

A training administrator defines the skill taxonomy and the training catalog: skill
categories, skills (including which skills are critical and require a documented minimum
coverage per production line and shift), courses, which skills a course covers, the types of
certification the organization recognizes, the external and internal training agents allowed
to deliver courses, the awareness topics required for specific job positions, and each job
position's required skill set.

**Why this priority**: These catalogs are the foundation the compliance and risk features
build on, but they can be maintained once the organizational backbone and employee master
exist.

**Independent Test**: Create a skill category, then attempt to create a critical skill with
no coverage requirement and confirm it is refused; create the same skill with at least one
coverage requirement and confirm it succeeds; link that skill to a course; confirm a job
position's required skill set and an awareness topic's required job positions can each be
maintained from their own screen.

**Acceptance Scenarios**:

1. **Given** the skill creation screen, **When** a skill is marked critical and saved with no
   coverage requirement, **Then** the save is refused and the missing requirement is named.
2. **Given** the same skill, **When** at least one coverage requirement (production line,
   shift, minimum proficiency, minimum qualified headcount) is added, **Then** the save
   succeeds.
3. **Given** an existing course and an existing skill, **When** the skill is linked to the
   course, **Then** the course's skill list and the skill's course list both reflect the
   link, and removing the link is available from either side.
4. **Given** a job position, **When** its required skill set is edited, **Then** the change
   is reflected on both the job position's screen and the skill's list of positions that
   require it.
5. **Given** an awareness topic, **When** the job positions required to complete it are
   edited, **Then** the change is reflected on both the topic's screen and the affected job
   positions.
6. **Given** the signed-in role lacks the write scope for this area, **When** its screens are
   viewed, **Then** create, edit, deactivate, activate, and delete controls are not rendered.

---

### User Story 5 - Manage STPS compliance catalogs (Priority: P2)

A compliance administrator maintains the records Mexican labor law requires: the document
types the organization tracks (for example a signed constancia), the official thematic-area
and specific-occupation catalogs printed on the DC-3 (whose wording is fixed by STPS and can
only be relabeled for internal display, never rewritten, and can never be created or
permanently deleted since the official list is closed), and each plant's Mixed Commission —
its members, their roles, and the balanced-representation rule that must hold before a
commission can be formally activated.

**Why this priority**: Depends on the organizational backbone and, for Mixed Commission
membership, on the employee master.

**Independent Test**: Confirm the thematic-area and specific-occupation screens offer only
editing of the internal label and deactivate/reactivate, never creation or permanent
deletion; create a document type; create a Mixed Commission for a plant, add members until
representation is balanced, and confirm it can then be formally activated; confirm a second
commission cannot be formally activated for a plant that already has one active.

**Acceptance Scenarios**:

1. **Given** the thematic-area or specific-occupation screen, **When** it is viewed, **Then**
   no control to create a new entry or to permanently delete an existing one is offered;
   only editing the internal label and deactivating/reactivating are available.
2. **Given** a new Mixed Commission for a plant, **When** members are added without balanced
   worker/employer representation or without both a president and a secretary, **Then**
   formally activating the commission is refused and the missing condition is named.
3. **Given** a Mixed Commission with balanced representation and both required officers,
   **When** it is formally activated, **Then** it shows as the plant's active commission.
4. **Given** a plant that already has one active commission, **When** a second commission for
   that same plant is formally activated, **Then** the action is refused.
5. **Given** the signed-in role lacks the compliance-write scope, **When** these screens are
   viewed, **Then** create, edit, deactivate, activate, and formal-activation controls are
   not rendered.

---

### User Story 6 - Configure risk scales (Priority: P3)

A risk administrator maintains the two fixed rating scales — probability and impact — whose
step count and identity are fixed, editing only their labels and descriptive attributes, and
maintains the risk-level threshold table as one complete, contiguous set covering every
possible score, replaced in a single save.

**Why this priority**: The risk scales are configuration for a future risk-assessment
process that is out of scope for this feature; they can be the last screens built.

**Independent Test**: Edit a probability level's label and confirm the change is saved;
attempt to save a threshold set that skips a score and confirm it is refused; save a
complete, contiguous threshold set covering the full score range and confirm it replaces the
prior set entirely.

**Acceptance Scenarios**:

1. **Given** the probability or impact level screen, **When** it is viewed, **Then** no
   control to create a new level or to remove an existing one is offered; only editing is
   available.
2. **Given** the threshold screen, **When** a set is saved that leaves a gap in the score
   range, **Then** the save is refused and the gap is named.
3. **Given** the threshold screen, **When** a complete, contiguous set covering the full score
   range is saved, **Then** it replaces the previous set in full.
4. **Given** the signed-in role lacks the risk-write scope, **When** these screens are
   viewed, **Then** editing controls are not rendered; only reading is available.

---

### Edge Cases

- A session's role has no scope at all for an area (for example the Employee role has no
  organization-read scope): the corresponding sidebar section is not shown, and navigating to
  one of its URLs directly is blocked the same as if the section did not exist.
- A record is edited in two browser sessions at once: the second save is refused because the
  version it read is stale, and the user is prompted to reload the current version before
  retrying, without silently overwriting the first save.
- A permanent-delete action is attempted on a record that other records depend on: the action
  is refused and the specific dependents blocking it are named, matching the backend's
  response.
- A form is submitted with an invalid field (for example a malformed CURP): the field-level
  error returned by the API is shown next to that field, not as a generic banner.

## Requirements *(mandatory)*

### Functional Requirements — Simulated sign-in

- **FR-001**: The system MUST present a sign-in screen offering exactly the roles configured
  in the simulated-identity scaffold (Employee, Supervisor, Evaluator, Training
  Administrator, System Administrator), and MUST NOT request a password or a pasted token
  value from the user.
- **FR-002**: Upon selecting a role, the system MUST present that role's mapped bearer token
  on every subsequent request until the user signs out or the token is rejected.
- **FR-003**: The system MUST keep the signed-in role active across a page reload within the
  same browser session, and MUST clear it when the user signs out.
- **FR-004**: When any request returns an unauthenticated outcome, the system MUST sign the
  user out and return them to the sign-in screen.

### Functional Requirements — Navigation and permissions

- **FR-005**: The system MUST show, in its sidebar, only the sections whose required scope
  the signed-in role holds; a section the role has no scope for MUST NOT appear.
- **FR-006**: Within a section the signed-in role can view, the system MUST NOT render a
  create, edit, deactivate, activate, delete, or formal-activation control unless the
  signed-in role holds the scope that control's action requires.
- **FR-007**: The system MUST block direct navigation to a screen the signed-in role has no
  read scope for, identically to that screen not existing in the sidebar.

### Functional Requirements — Organizational structure

- **FR-008**: The system MUST provide list, detail, create, edit, deactivate, and activate
  screens for Plants, Areas, Departments, Production Lines, Shifts, Job Positions, and Job
  Position Levels.
- **FR-009**: The system MUST additionally provide a permanent-delete action for Areas,
  Departments, Production Lines, Shifts, Job Positions, and Job Position Levels, but not for
  Plants.
- **FR-010**: A create or edit screen for a child record (Area, Department, Production Line,
  Shift, Job Position, Job Position Level) MUST let the user choose its parent from the
  active records of the correct parent type.
- **FR-011**: The Plant detail screen MUST show the plant's current legal obligation set as
  reported by the backend.

### Functional Requirements — Employee master

- **FR-012**: The system MUST provide list, detail, create, edit, deactivate, activate, and
  terminate screens for Employees, and a read-only assignment-history view for each employee.
- **FR-013**: The employee create and edit screens MUST let the user choose the employee's
  job position level, production line, and shift from the active records of each type.
- **FR-014**: The terminate action MUST require a termination date and a reason, distinct
  from the deactivate action's reason-only requirement.
- **FR-015**: A session holding only the self-read scope MUST see its own employee record and
  assignment history, without an employee list, and MUST NOT be able to reach any other
  employee's record.

### Functional Requirements — Competency and training catalogs

- **FR-016**: The system MUST provide list, detail, create, edit, deactivate, activate, and
  permanent-delete screens for Skill Categories, Skills, Courses, Certification Types,
  Training Agents, and Awareness Topics.
- **FR-017**: The system MUST provide create, edit, deactivate, activate, and permanent-delete
  management, from the relevant parent screen, for Skill Coverage Requirements (from a
  Skill), Course Skills (from a Course or a Skill), and Job Position Requirements (from a Job
  Position or a Skill).
- **FR-018**: The skill create and edit screens MUST require at least one coverage
  requirement when the skill is marked critical, and MUST show the backend's refusal when
  that condition is not met.

### Functional Requirements — STPS compliance catalogs

- **FR-019**: The system MUST provide list, detail, edit, deactivate, and activate screens
  for Thematic Areas and Specific Occupations, without a create or a permanent-delete
  control, and the edit screen MUST only allow changing the internal display label, never the
  official text.
- **FR-020**: The system MUST provide list, detail, create, edit, deactivate, activate, and
  permanent-delete screens for Document Types.
- **FR-021**: The system MUST provide list, detail, create, edit, deactivate, and activate
  screens for Mixed Commissions and their Members, plus the formal commission-activation
  action distinct from the record-level activate action.
- **FR-022**: The Mixed Commission screen MUST show the backend's refusal reason when formal
  activation is attempted without balanced representation, without both required officers, or
  for a plant that already holds one active commission.

### Functional Requirements — Risk configuration

- **FR-023**: The system MUST provide list, detail, and edit screens for Risk Probability
  Levels and Risk Impact Levels, without a create, deactivate, or permanent-delete control.
- **FR-024**: The system MUST provide a single screen that lists the current Risk Threshold
  set and saves a replacement set in one action, and MUST show the backend's refusal when the
  submitted set leaves a gap in the score range.

### Functional Requirements — Cross-cutting

- **FR-025**: Every list screen MUST support pagination, a text search, and filtering by
  active/inactive status, matching the query parameters the corresponding backend endpoint
  accepts.
- **FR-026**: Every error the API returns MUST be displayed by resolving its translation key
  through the frontend's i18n layer; no raw API message, database text, or exception text may
  ever be shown to the user.
- **FR-027**: A save that fails because the record's version is stale MUST tell the user the
  record changed elsewhere and MUST require reloading the current version before allowing a
  retry.
- **FR-028**: Every screen and every string MUST be available in both `en-US` and `es-MX`
  with no missing translation key in either locale file.
- **FR-029**: Every screen MUST render correctly in both the light and dark color schemes
  using only the design system's token set, with no top bar, header bar, or app bar at any
  point.
- **FR-030**: Every date belonging to a record MUST be displayed in the time zone of the
  plant that record belongs to, never the viewer's browser time zone.

### Key Entities

- **Session**: the client-side representation of the signed-in role for the current browser
  session — which of the five configured roles is active and the token presented on its
  behalf. It is held only in the browser and is never persisted by the backend beyond the
  existing simulated-identity scaffold.
- All other data this feature displays and edits is the existing set of domain entities
  already defined in `001-training-backend-foundation` (Plant, Area, Department, Production
  Line, Shift, Job Position, Job Position Level, Employee, Employee Assignment, Skill
  Category, Skill, Skill Coverage Requirement, Course, Course Skill, Certification Type,
  Training Agent, Awareness Topic, Job Position Requirement, Thematic Area, Specific
  Occupation, Document Type, Mixed Commission, Mixed Commission Member, Risk Probability
  Level, Risk Impact Level, Risk Threshold). This feature introduces no new persisted data.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A user can sign in with any of the five simulated roles and reach the main
  screen without entering a password or a token value.
- **SC-002**: Every one of the 25 catalog resource groups enumerated in the Scope Statement
  has a working list and detail screen reachable from the sidebar for a role holding the
  required read scope.
- **SC-003**: For every one of the 25 resource groups, a role lacking the scope a given action
  requires never sees a control for that action.
- **SC-004**: A first-time user can create one full organizational chain (plant through job
  position level) and one employee assigned to it, end to end through the UI, using only
  on-screen labels, without external instructions.
- **SC-005**: Every stale-save conflict is surfaced to the user with the specific recovery
  path (reload, then retry), in place of a silent failure or a silent overwrite.
- **SC-006**: Every screen and message displays correctly in both `en-US` and `es-MX` with no
  missing or fallback-to-key text visible to the user.
- **SC-007**: Every screen meets WCAG AA text contrast in both the light and dark color
  schemes.

## Confirmed Decisions

| Question asked | Maintainer's answer | Date |
|---|---|---|
| How should the user interact with the temporary simulated-login screen: a role picker mapped internally to a token, or a field where the user pastes the literal token value? | Role picker: the user selects one of the five configured roles and the application holds the mapped token internally. | 2026-08-01 |
| When the signed-in role lacks the scope an action requires, should the control be hidden, shown disabled, or shown and left to the API's rejection? | Hide the control entirely; it is not rendered. | 2026-08-01 |

### Out of Scope

- Any screen for process entities — evaluations, course sessions, certificate issuance,
  promotions, psychosocial campaigns, risk assessments, regulatory submissions — since no
  backend endpoint exists for them yet.
- Real identity-provider integration, credential-based login, password reset, or session
  refresh/expiry handling. The sign-in screen is a temporary scaffold over the existing
  simulated-token configuration and is replaced in full by the future IdP feature.
- Computing, displaying, or recording a resolved risk score or level for an actual
  assessment. This feature only lets a user configure the two rating scales and the
  threshold table that a future risk-assessment process will consult.
- Any reporting, export, chart, or dashboard beyond the CRUD screens themselves.

### Dependencies

- `001-training-backend-foundation`: the 25 catalog endpoint groups and the simulated-identity
  scaffold this feature builds screens against, including the `contracts/envelope.md`,
  `contracts/identity.md`, and `contracts/catalog-resources.md` contracts already published
  by that feature.
- The five simulated role tokens (Employee, Supervisor, Evaluator, Training Administrator,
  System Administrator) already configured per `contracts/identity.md`, including the
  `EmployeeId` link used to resolve the Employee role's own record.
