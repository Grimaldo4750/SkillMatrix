# Feature Specification: Training Backend Foundation

**Feature Branch**: `001-training-backend-foundation`

**Created**: 2026-07-28

**Status**: Draft

**Input**: User description: "Sistema de entrenamiento para manufactura: control de usuarios, certificaciones, matriz de habilidades, niveles, habilidades críticas, riesgo y lo requerido para reportes ante la Ley Federal del Trabajo. Esta primera spec define los features exclusivamente del back-end: entidades completas y, al menos, los endpoints CRUD de los catálogos principales. Los procesos siguen en una spec posterior."

> **Principle I (Never Assume) — BLOCKING**: this specification MUST NOT contain an
> assumption, a best-guess default, a placeholder value, or a `[NEEDS CLARIFICATION]`
> marker. The moment a doubt arises while writing it, STOP and ask the maintainer. A spec
> with an open question is not a draft — it is incomplete work that must not proceed.

## Scope Statement

This feature delivers the **complete backend domain model** for the training and
workforce-qualification system, plus **fully working CRUD endpoints for the catalog
entities only**. Entities that exist to record a *process* — evaluations, course sessions,
certificate issuance, promotions, psychosocial campaigns, risk assessments, regulatory
submissions — are modelled here in full, including their attributes, relationships,
lifecycle states, and audit obligations, but they receive **no endpoints** in this feature.
Their endpoints and business rules are the subject of the follow-up process specifications.

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Establish the organizational backbone (Priority: P1)

A system administrator sets up the company structure before any training data can exist:
plants, areas, departments, production lines, shifts, job positions, and the internal
levels each job position has (for example Assembly Operator level A, B, and C). Every other
catalog in the system attaches to this structure, and coverage and risk are later measured
against it.

**Why this priority**: Nothing else in the system can be created without it. A skill with no
job position to require it, and an employee with no line and shift, produce no compliance
value. This is also the smallest slice that proves the layering, the response envelope, the
soft-delete semantics, and the simulated authorization all work end to end.

**Independent Test**: Create a plant, nest an area, department, production line, and shift
under it, define a job position with three levels, then list, filter, page, update, and
deactivate each one. The structure can be walked top to bottom and no record can be
hard-deleted.

**Acceptance Scenarios**:

1. **Given** an authenticated caller holding the system-administration scopes, **When** they
   create a plant with a name, code, legal name, RFC, and time zone, **Then** the plant is
   persisted, the response carries the `Created` code, and the audit trail holds one entry
   naming the caller, the action, the instant, and the resulting state.
2. **Given** an existing plant, **When** a caller creates an area referencing a plant that
   does not exist, **Then** the response carries `ValidationFailed` with a field-level error
   naming the plant reference, and nothing is persisted.
3. **Given** a department that has active production lines, **When** a caller deactivates
   the department, **Then** the response carries `BusinessRuleViolation` and states that
   dependent active children exist.
4. **Given** a job position, **When** a caller adds levels A, B, and C with ordinals 1, 2,
   and 3, **Then** the levels are ordered by ordinal and two levels of the same job position
   cannot share an ordinal or a code.
5. **Given** any catalog record, **When** a caller deactivates it with a reason, **Then** the
   row remains in place, the record stays retrievable by identifier, and the audit trail holds
   the actor, instant, reason, and before and after states.
6. **Given** a caller whose simulated token lacks the system-administration scopes, **When**
   they attempt to create a plant, **Then** the response carries `Forbidden` and nothing is
   persisted.
7. **Given** an area that no record references, **When** a caller hard-deletes it, **Then** the
   row is removed and the audit trail retains the deletion entry with the final state; **and
   given** an employee with no dependents, the same request is rejected because employees are
   regulated records.
8. **Given** a record read at one row version, **When** two callers update it concurrently,
   **Then** the second update responds `Conflict` and the first caller's change survives.

---

### User Story 2 - Maintain the employee master (Priority: P1)

A training administrator registers and maintains the workforce: employee number, legal name,
CURP, RFC, social security number, hire date, and the current assignment to a job position
level, production line, and shift. SkillMatrix is the system of record for this data.

**Why this priority**: The employee is the subject of every training record, every
certificate, and every legal report. The DC-3 constancia cannot be produced without CURP,
and the DC-4 report cannot be produced without a stable employee identity.

**Independent Test**: Create employees, validate CURP and RFC structure, reassign one to a
different job position level and line, and confirm the previous assignment is preserved as
history rather than overwritten.

**Acceptance Scenarios**:

1. **Given** a valid employee payload, **When** it is submitted, **Then** the employee is
   created with an active assignment to the supplied job position level, production line,
   and shift.
2. **Given** an employee number that already exists in the same plant, **When** a second
   employee is submitted with it, **Then** the response carries `Conflict`.
3. **Given** a CURP that does not satisfy the official 18-character structure, **When** it is
   submitted, **Then** the response carries `ValidationFailed` naming the CURP field.
4. **Given** an active employee, **When** their job position level is changed, **Then** the
   prior assignment is closed with an end date and a new assignment is opened, and the
   change is retrievable as assignment history.
5. **Given** an employee, **When** a caller attempts to delete them, **Then** the employee is
   deactivated with a reason and remains linked to all historical training records.
6. **Given** a plant whose active headcount crosses 50, **When** the plant's obligations are
   queried, **Then** the response reports that the Mixed Commission and the full NOM-035
   obligation set apply to it.

---

### User Story 3 - Define the competency and training catalogs (Priority: P1)

A training administrator defines skill categories, skills, courses, certification types, and
training agents. Each skill declares whether it is critical, whether it expires, and how long
it stays valid. Each course declares its duration in hours, its official STPS thematic area
and specific occupation, and the skills it grants. Each job position level declares which
skills it requires and at what ILUO proficiency.

**Why this priority**: This is the substance of the system. Together with User Stories 1 and
2 it makes the skills matrix expressible, which is the product's reason to exist.

**Independent Test**: Create a skill category, a critical skill with a 12-month validity, a
course of 8 hours mapped to a thematic area and an occupation, link the course to the skill
at proficiency U, and define a job position level requirement demanding that skill at
proficiency U.

**Acceptance Scenarios**:

1. **Given** a skill marked as critical, **When** it is created without a coverage
   requirement, **Then** the response carries `ValidationFailed` stating that a critical
   skill requires at least one coverage requirement.
2. **Given** a skill that expires, **When** it is created, **Then** its validity is expressed
   in whole months and must be greater than zero.
3. **Given** a course, **When** it is created without a duration in hours, an official
   thematic area, and an official specific occupation, **Then** the response carries
   `ValidationFailed`, because those three fields are mandatory on the DC-3 constancia.
4. **Given** a course linked to two skills, **When** the link is created, **Then** each link
   declares the proficiency the course grants, and the same skill cannot be linked twice to
   the same course.
5. **Given** an external training agent, **When** it is created without an STPS registration
   number and a registration validity date, **Then** the response carries
   `ValidationFailed`; internal training agents do not require them.
6. **Given** a job position level, **When** the same skill is added twice to its requirement
   profile, **Then** the response carries `Conflict`.

---

### User Story 4 - Maintain the STPS compliance catalogs (Priority: P2)

A compliance officer maintains the artifacts Mexican labor law requires: the official STPS
thematic-area and specific-occupation catalogs used by the DC-3, the document types used to
classify evidence, and the Mixed Training, Instruction and Productivity Commission with its
employer-side and worker-side members.

**Why this priority**: These catalogs are prerequisites for the DC-3 and DC-4 documents, but
those documents are issued by the process specification, so the catalogs can be built and
verified before the issuance flow exists.

**Independent Test**: Load the official thematic-area and specific-occupation catalogs,
create a Mixed Commission for a plant, add an equal number of employer and worker
representatives, and confirm the commission cannot be activated with an unequal split.

**Acceptance Scenarios**:

1. **Given** the official STPS catalogs, **When** they are read, **Then** each record exposes
   the official Spanish text unchanged plus an English label for internal display.
2. **Given** an official catalog record, **When** a caller attempts to modify its official
   code or official text, **Then** the response carries `Forbidden`; only the English label
   and the active flag may be edited.
3. **Given** a Mixed Commission with three employer representatives and two worker
   representatives, **When** it is activated, **Then** the response carries
   `BusinessRuleViolation` stating that representation must be equal.
4. **Given** a Mixed Commission, **When** it is activated without exactly one president and
   exactly one secretary, **Then** the response carries `BusinessRuleViolation`.
5. **Given** a plant with 50 or fewer active employees, **When** a Mixed Commission is
   created for it, **Then** the record is accepted and marked as voluntary rather than
   legally required.

---

### User Story 5 - Configure the risk scales (Priority: P2)

A system administrator configures the 5×5 risk matrix: five probability levels, five impact
levels, and the thresholds that translate the resulting score into a named risk level. Job
position risk assessments performed in a later specification consume this configuration.

**Why this priority**: The scales are catalogs, they are cheap to build, and having them
configurable rather than compiled means an automotive customer can align them to its own
corporate risk criteria without a release.

**Independent Test**: Confirm the seeded five probability levels and five impact levels, edit
one of them, define thresholds covering scores 1 through 25 with no gap and no overlap, and
confirm a gap or an overlap is rejected.

**Acceptance Scenarios**:

1. **Given** the seeded probability and impact scales, **When** they are listed, **Then** each
   returns exactly five levels valued 1 through 5, and no operation exists that could add a
   sixth or remove one — only name, description, and color token can be updated.
2. **Given** thresholds that leave score 13 uncovered, **When** they are saved, **Then** the
   response carries `ValidationFailed` naming the uncovered score range.
3. **Given** thresholds that overlap on scores 9 through 11, **When** they are saved, **Then**
   the response carries `ValidationFailed` naming the overlapping ranges.
4. **Given** a complete threshold set, **When** a probability of 4 and an impact of 5 are
   supplied, **Then** the resulting score of 20 resolves to exactly one named risk level.

---

### User Story 6 - Sign in as a simulated role (Priority: P3)

Until the identity provider exists, a developer or demonstrator obtains access by presenting
one of five statically configured bearer tokens, each representing a role as a bundle of
scopes. The API validates the token, mocks the display name and department, and exposes the
caller through the current-user abstraction so that every mutating operation is attributed.

**Why this priority**: Without it no endpoint can declare or enforce authorization, and no
record can carry an actor. It is deliberately third because the catalogs can be built while
authorization is still permissive in a development environment.

**Independent Test**: Present each of the five tokens in turn and confirm the scope set, the
mocked profile, and the resulting allow or deny decision on a representative endpoint of each
catalog group.

**Acceptance Scenarios**:

1. **Given** a configured token, **When** it is presented, **Then** the caller is exposed with
   a user identifier, a mocked display name, a mocked department, and the token's scope set.
2. **Given** no token or an unrecognized token, **When** a protected endpoint is called,
   **Then** the response carries `Unauthenticated`.
3. **Given** a token whose scopes do not cover the endpoint's declared requirement, **When**
   the endpoint is called, **Then** the response carries `Forbidden`.
4. **Given** the simulated identity configuration is enabled, **When** the application starts
   in a production environment, **Then** startup fails with an explicit configuration error.
5. **Given** a mutating call by a valid token, **When** the record is persisted, **Then** the
   audit trail entry for that operation holds the token's user identifier and the display name
   observed at that moment.

---

### Edge Cases

- A plant crosses and later falls back below the 50-active-employee line: the obligation flags
  reflect current headcount at query time, and any Mixed Commission or NOM-035 record already
  created remains valid and untouched.
- A skill's validity period is shortened after employees already hold it: existing skill
  records keep their original expiry, because recalculating them would rewrite a competency
  record. The new period applies only to records created afterwards.
- An employee is transferred to a plant belonging to a different legal entity: employee number
  is unique per plant, so the transfer opens a new assignment while the historical assignment
  keeps pointing at the previous plant.
- A course's thematic area is corrected after DC-3 constancias were issued from it: the
  constancias keep the values captured at issuance, because a constancia is a legal snapshot.
- A training agent's STPS registration expires: the agent stays retrievable and linked to
  historic constancias, but is rejected as the agent of any new course session.
- A catalog record is deactivated while referenced by an active requirement: the deactivation
  is rejected with the list of blocking references rather than cascaded.
- Two callers deactivate the same record concurrently: the second call finds the record
  already inactive and responds `Conflict` rather than overwriting the first reason.
- An employee record predates the CURP requirement: CURP is mandatory on creation, so such an
  employee cannot be created; a data-import path is out of scope for this feature.
- A production line is measured for coverage on a shift with no employees assigned: coverage
  reports zero qualified against the required minimum rather than omitting the row.
- A simulated token's user identifier coincides with an employee number: they are separate
  identifier spaces and the system never joins them.

---

## Requirements *(mandatory)*

### Functional Requirements — Cross-cutting

- **FR-001**: The system MUST expose every operation under a versioned route of the form
  `/api/v1/[resource]` and MUST wrap every response, successful or failed, in the uniform
  response envelope carrying a response code, a translation key, the payload, and field-level
  errors.
- **FR-002**: Every collection endpoint MUST support pagination, free-text search over the
  resource's name and code, filtering by active state, filtering by parent identifier where a
  parent exists, and sorting by at least name, code, and creation date. Every paged response
  MUST report the total count, the page index, and the page size.
- **FR-003**: Every entity MUST carry exactly three infrastructural fields — an active state
  flag, a row-version concurrency token, and a creation instant — and MUST NOT carry any other
  audit column. Every mutating operation MUST instead write one row to the single system-wide
  audit trail, recording the entity type, entity identifier, action, acting user identifier and
  display name, instant, reason where the operation requires one, and the before and after
  states of the record. The audit trail is append-only and MUST NOT be updated or deleted. The
  audit trail itself is the single exemption from the three-field contract: being append-only it
  carries neither an active state nor a concurrency token, and it carries its own occurrence
  instant instead of a creation instant.
- **FR-004**: The system MUST deactivate rather than delete. Deactivation MUST require a reason
  supplied by the caller, MUST leave the row in place, and MUST leave the record retrievable by
  identifier and linked to its historical references.
- **FR-005**: The system MUST permit hard delete in exactly one case: a non-regulated catalog
  record that no other record references. It MUST reject hard delete of any employee, training,
  certification, labor skill certificate, evaluation, promotion, mixed commission,
  psychosocial, risk assessment, or evidence record, whether or not dependents exist.
- **FR-006**: The system MUST reject deactivation of a record referenced by active dependents,
  and MUST return the blocking references rather than cascading the deactivation. It MUST expose
  an activation operation that restores a deactivated record with a reason, and MUST reject
  activation when the record's parent is inactive.
- **FR-007**: Training, certification, job position, level, and promotion records MUST be
  append-only from an auditor's perspective: a correction MUST create a new version that
  references the record it supersedes and states the reason, and MUST NOT overwrite the prior
  version. This feature delivers the fields that carry the supersede chain; the behaviour that
  writes a correction belongs to the process specifications, because none of those records has
  an endpoint here.
- **FR-008**: The system MUST NOT return exception text, stack traces, database error strings,
  or provider messages in any response body.
- **FR-009**: All mutating operations MUST emit structured logs containing the operation, the
  affected resource type and identifier, the outcome, and the acting user identifier, and MUST
  NOT log personal data beyond those identifiers.
- **FR-010**: All persisted catalog text MUST be stored in English, except official STPS
  catalog values, which MUST be stored verbatim in their official Spanish wording and MUST
  additionally carry an English label for internal display.
- **FR-047**: The system MUST apply optimistic concurrency to every entity except the audit
  trail. A caller updating, deactivating, activating, or hard-deleting a record MUST supply the
  row version it read, and a mismatch MUST resolve to `Conflict` rather than a silent overwrite.
- **FR-048**: The system MUST store and return every instant in UTC and MUST perform no
  time-zone conversion. Every plant MUST record its time zone so that the presentation layer can
  render a record's dates in the time zone of the plant the record belongs to.

### Functional Requirements — Simulated identity and authorization

- **FR-011**: The system MUST NOT persist users, roles, permissions, or scopes. Identity is
  owned by the future identity provider.
- **FR-012**: The system MUST accept bearer tokens defined in a single, clearly named
  configuration section. Each configured token MUST supply a user identifier and a set of
  scopes, and the system MUST mock the display name and department of the authenticated
  caller.
- **FR-013**: The system MUST expose the authenticated caller through a current-user
  abstraction providing the user identifier, display name, department, and scope set, and all
  actor attribution MUST read from that abstraction.
- **FR-014**: The system MUST define exactly five role bundles, each a named set of scopes:
  Employee, Supervisor, Evaluator, TrainingAdmin, and SystemAdmin. A role MUST be expressed
  purely as a bundle of scopes, so that the future scope-based identity provider can recompose
  it and a customer can define its own bundle — for example merging TrainingAdmin with
  Evaluator — without a code change.
- **FR-015**: Every endpoint MUST declare the scopes it requires. A caller lacking a required
  scope MUST receive `Forbidden`; a caller presenting no token or an unrecognized token MUST
  receive `Unauthenticated`.
- **FR-016**: The simulated identity configuration MUST be excluded from version control, and
  the application MUST refuse to start when the simulated identity is enabled in a production
  environment.

### Functional Requirements — Organizational structure

- **FR-017**: The system MUST provide full CRUD for plants, areas, departments, production
  lines, shifts, job positions, and job position levels, arranged as the strict hierarchy
  plant → area → department → production line, with job position belonging to a department and
  job position level belonging to a job position.
- **FR-018**: A plant MUST record its name, code, legal name, RFC, address, and time zone, and
  MUST expose its current active headcount as a derived value.
- **FR-019**: The system MUST report, per plant, which legal obligations currently apply based
  on active headcount: the Mixed Commission obligation and the full NOM-035 obligation set
  apply above 50 active employees; the intermediate NOM-035 obligation set applies from 16 to
  50; the basic set applies at 15 or fewer.
- **FR-020**: A shift MUST record its name, code, start time, end time, and plant, and MUST
  tolerate a shift that crosses midnight.
- **FR-021**: A job position level MUST record a code, a display name, and an ordinal that
  establishes progression order. Code and ordinal MUST each be unique within their job
  position.
- **FR-022**: Codes MUST be unique within their parent scope: area code within plant,
  department code within area, production line code within department, job position code within
  department, shift code within plant.

### Functional Requirements — Employee master

- **FR-023**: The system MUST provide full CRUD for employees and MUST be the system of record
  for employee data. No external synchronization is part of this feature.
- **FR-024**: An employee MUST record employee number, first name, paternal surname, maternal
  surname, CURP, RFC, social security number, birth date, hire date, corporate email, and the
  current assignment to a job position level, production line, and shift.
- **FR-025**: The system MUST validate CURP as 18 characters conforming to the official
  structure, RFC as the 13-character natural-person structure, and the social security number
  as 11 digits, and MUST reject values that do not conform.
- **FR-026**: Employee number MUST be unique within a plant. CURP MUST be unique across the
  entire system.
- **FR-027**: Changing an employee's job position level, production line, or shift MUST close
  the current assignment with an end date and open a new one, preserving full assignment
  history. An assignment MUST never be edited in place.
- **FR-028**: Terminating an employee MUST record a termination date and deactivate the
  employee while preserving every training, skill, and certification record attached to them.

### Functional Requirements — Competency and training catalogs

- **FR-029**: The system MUST provide full CRUD for skill categories, skills, skill coverage
  requirements, courses, course-to-skill links, certification types, training agents, awareness
  topics, and job position requirement profiles.
- **FR-030**: Proficiency MUST be expressed on the fixed four-level ILUO scale — `InTraining`
  (I), `Limited` (L), `Unassisted` (U), `Owner` (O) — in that ascending order. The scale MUST
  NOT be configurable, and every comparison between proficiencies MUST use that order.
- **FR-031**: A skill MUST record a code, name, description, category, whether it is critical,
  whether it expires, its validity period in whole months when it expires, and whether
  achieving it requires a certification document.
- **FR-032**: A skill marked as critical MUST have at least one coverage requirement stating
  the production line, the shift, the minimum proficiency, and the minimum number of employees
  that must hold it. The system MUST reject a critical skill without one.
- **FR-033**: A course MUST record a code, name, description, duration in whole hours,
  modality, an official STPS thematic area, an official STPS specific occupation, whether it is
  legally mandatory, and its validity period in whole months when the resulting qualification
  expires. Duration, thematic area, and specific occupation are mandatory because the DC-3
  constancia requires them.
- **FR-034**: A course MUST be linkable to one or more skills, each link stating the proficiency
  the course grants. The same skill MUST NOT be linked twice to the same course.
- **FR-035**: A certification type MUST record a code, name, the issuer category (internal,
  CONOCER, or other external body), its validity period in whole months, and whether an evidence
  document is mandatory.
- **FR-036**: A training agent MUST record whether it is internal or external. An internal agent
  MUST reference an employee. An external agent MUST record its legal name, RFC, its STPS
  registration number, and the registration validity date, and the system MUST reject an
  external agent missing any of them.
- **FR-037**: The system MUST provide CRUD for the requirement profile of a job position level:
  the set of skills required, each with its minimum ILUO proficiency and whether it is mandatory
  or desirable. A skill MUST NOT appear twice in the same profile.

### Functional Requirements — STPS compliance catalogs

- **FR-038**: The system MUST provide the official STPS thematic-area and specific-occupation
  catalogs as seeded reference data. Their official code and official Spanish text MUST be
  immutable through the API; only the English display label and the active flag may be edited.
- **FR-039**: The system MUST provide full CRUD for document types used to classify evidence
  documents.
- **FR-040**: The system MUST provide full CRUD for the Mixed Training, Instruction and
  Productivity Commission per plant, recording its establishment date, registration identifier,
  validity period, and status.
- **FR-041**: A Mixed Commission MUST have members, each recording the employee, the side
  represented (employer or worker), the position held (president, secretary, or member), and the
  membership period. Activation MUST be rejected unless the number of employer representatives
  equals the number of worker representatives and there is exactly one president and exactly one
  secretary.
- **FR-042**: A Mixed Commission created for a plant with 50 or fewer active employees MUST be
  accepted and marked as voluntary rather than legally required.

### Functional Requirements — Risk configuration

- **FR-043**: The system MUST seed the risk probability scale and the risk impact scale at
  exactly five levels each, with values 1 through 5, and MUST expose only list, read, and update
  over them — update being limited to name, description, and color token. Create, deactivate,
  activate, and hard delete MUST NOT be exposed, so the 5×5 matrix can never be left incomplete.
- **FR-044**: The system MUST expose list, read, and whole-set replacement for risk thresholds,
  each threshold mapping a contiguous score range to a named risk level and a color token. The
  replacement MUST be atomic and MUST be rejected unless the resulting set covers every score
  from 1 to 25 with no gap and no overlap. Per-record create, update, deactivate, and delete
  MUST NOT be exposed, because a single-row change can never leave the set valid.

### Functional Requirements — Evidence documents

- **FR-045**: The system MUST model the evidence document — original file name, content type,
  size in bytes, SHA-256 hash, document type, the record it evidences, and the document it
  supersedes — and MUST provide a storage abstraction for the binary rather than a directly
  addressed file system path. Who uploaded it and when is answered by the audit trail. Upload,
  download, and the rejection of a duplicate hash are behaviours of the process specifications,
  because no record that carries evidence has an endpoint in this feature.

### Key Entities

Entities marked **Catalog** receive CRUD endpoints in this feature. Entities marked **Process**
are fully modelled here — attributes, relationships, states, and audit obligations — but their
endpoints belong to the follow-up process specifications.

#### Organization

- **Plant** *(Catalog)*: A physical manufacturing site and legal work centre. Name, code, legal
  name, RFC, address, time zone, active headcount (derived), applicable obligation set
  (derived).
- **Area** *(Catalog)*: A major division of a plant. Belongs to Plant.
- **Department** *(Catalog)*: An organizational unit within an area. Belongs to Area.
- **ProductionLine** *(Catalog)*: A line or cell where work is performed. Belongs to Department.
  It is the unit at which critical-skill coverage is measured.
- **Shift** *(Catalog)*: A working schedule within a plant. Name, code, start time, end time,
  midnight-crossing flag.
- **JobPosition** *(Catalog)*: A role definition. Belongs to Department. Code, name, description.
- **JobPositionLevel** *(Catalog)*: An internal grade of a job position (for example A, B, C).
  Code, name, ordinal. Carries the skill requirement profile and is the target of a promotion.

#### People

- **Employee** *(Catalog)*: A worker. Employee number, names, CURP, RFC, social security number,
  birth date, hire date, termination date, corporate email, active state.
- **EmployeeAssignment** *(Process)*: A dated assignment of an employee to a job position level,
  production line, and shift. Append-only; a change supersedes rather than edits.
- **Promotion** *(Process)*: A move from one job position level to a higher one. Employee, source
  level, target level, effective date, justification, approving actor, and the requirement
  profile evaluation that supported it.

#### Competency and training

- **SkillCategory** *(Catalog)*: A grouping of skills. Code, name, description.
- **Skill** *(Catalog)*: A competency held at an ILUO proficiency. Code, name, description,
  category, critical flag, expiry flag, validity months, certification-required flag.
- **ProficiencyLevel**: The fixed ILUO scale — `InTraining`, `Limited`, `Unassisted`, `Owner` —
  as an ordered domain value, not a stored catalog.
- **SkillCoverageRequirement** *(Catalog)*: The minimum number of employees that must hold a
  given skill at a given minimum proficiency on a given production line and shift. Mandatory for
  every critical skill; the basis of coverage risk.
- **JobPositionRequirement** *(Catalog)*: A skill required by a job position level, at a minimum
  proficiency, mandatory or desirable. The profile that defines a competency gap and gates a
  promotion.
- **Course** *(Catalog)*: A training offering. Code, name, description, duration hours, modality,
  thematic area, specific occupation, legally-mandatory flag, validity months.
- **CourseSkill** *(Catalog)*: The link between a course and a skill it grants, stating the
  granted proficiency.
- **TrainingAgent** *(Catalog)*: Whoever delivers training. Internal (referencing an employee) or
  external (legal name, RFC, STPS registration number and its validity date, per DC-5).
- **CertificationType** *(Catalog)*: A kind of certification. Code, name, issuer category
  (internal, CONOCER, other external), validity months, document-required flag.
- **AwarenessTopic** *(Catalog)*: A topic every employee — or every employee in given job
  positions — must be made aware of, per the awareness requirement of the automotive quality
  standard.
- **CourseSession** *(Process)*: A delivered instance of a course. Course, start and end dates,
  instructor, training agent, location, status.
- **CourseSessionAttendee** *(Process)*: An employee's participation in a session. Attendance,
  score, pass or fail outcome.
- **EmployeeSkill** *(Process)*: A cell of the skills matrix. Employee, skill, current
  proficiency, date achieved, expiry date, evaluating employee, status.
- **SkillEvaluation** *(Process)*: An append-only record of a proficiency assessment. Employee,
  skill, proficiency before and after, evaluation date, evaluating employee, method (including
  on-the-job training), outcome, comments, evidence document, and the record it supersedes when
  it is a correction.
- **Certification** *(Process)*: A certification held by an employee. Type, folio number, issue
  date, expiry date, issuing training agent or external body, status, evidence document, and the
  certification it supersedes on renewal.
- **AwarenessAcknowledgement** *(Process)*: An employee's dated acknowledgement of an awareness
  topic, with evidence document.

#### STPS compliance

- **ThematicArea** *(Catalog, official)*: Official STPS thematic area used on the DC-3. Official
  code and official Spanish text, immutable; English label editable.
- **SpecificOccupation** *(Catalog, official)*: Official STPS specific occupation used on the
  DC-3. Same immutability rule.
- **MixedCommission** *(Catalog)*: The Mixed Training, Instruction and Productivity Commission of
  a plant, per DC-1. Establishment date, registration identifier, validity period, status, and
  whether it is voluntary or legally required.
- **MixedCommissionMember** *(Catalog)*: A member of the commission. Employee, represented side,
  position held, membership period.
- **TrainingPlan** *(Process)*: The plan and programs submitted to the labour authority, per
  DC-2. Plant, name, period start and end, status, submission date, and the commission that
  endorsed it. Its period must not exceed two years.
- **TrainingPlanItem** *(Process)*: A planned course within a plan. Course, target job position
  level or department, planned headcount, scheduled window.
- **LaborSkillCertificate** *(Process)*: The DC-3 constancia. Employee, originating course
  session, and a legal snapshot of course name, duration hours, execution period, thematic area,
  specific occupation, training agent and its registration, folio number, issue date, and the
  three signing parties (instructor, employer representative, worker representative). Immutable
  once issued.
- **ComplianceReport** *(Process)*: The DC-4 report of constancias issued. Plant, period, status,
  submission date, total constancias.
- **ComplianceReportItem** *(Process)*: The inclusion of one DC-3 constancia in a DC-4 report.

#### NOM-035 psychosocial risk

- **PsychosocialCampaign** *(Process)*: An identification and analysis exercise for a plant.
  Instrument used, period, status, scope.
- **PsychosocialAssessment** *(Process)*: An individual result within a campaign. Employee, risk
  level, recorded date. Confidential.
- **OrganizationalEnvironmentEvaluation** *(Process)*: The evaluation of the organizational
  environment required above 50 employees. Campaign, scope, result.
- **PsychosocialControlMeasure** *(Process)*: A control measure adopted in response. Description,
  responsible employee, due date, status, evidence.
- **SevereTraumaticEventRecord** *(Process)*: A record of a severe traumatic event affecting an
  employee, the referral made, and its follow-up. Confidential.
- **MedicalExamRecord** *(Process)*: A medical examination performed on an employee in connection
  with psychosocial risk. Type, date, result summary, evidence document. Confidential.

#### Risk

- **RiskProbabilityLevel** *(Catalog)*: One of exactly five probability levels. Value 1–5, name,
  description, color token.
- **RiskImpactLevel** *(Catalog)*: One of exactly five impact levels. Value 1–5, name,
  description, color token.
- **RiskThreshold** *(Catalog)*: A contiguous score range mapped to a named risk level and color
  token. The set must cover 1 through 25 exactly once.
- **JobPositionRiskAssessment** *(Process)*: A risk assessment of a job position level.
  Probability, impact, resulting score and threshold, assessment date, assessing employee,
  justification, next review date.

#### Evidence

- **DocumentType** *(Catalog)*: A classification of evidence documents. Code, name, and whether
  the document it classifies is legally required.
- **Document** *(Process)*: An evidence file. Original file name, content type, size, SHA-256
  hash, document type, the record it evidences, and the document it supersedes. Who uploaded it
  and when is answered by the audit trail, not by columns on this entity.
- **AuditEntry** *(Process)*: The single system-wide audit trail. One row per mutating
  operation: entity type, entity identifier, action, acting user identifier, acting user
  display name, instant in UTC, reason where the operation requires one, and the before and
  after states of the record as JSON documents. Append-only; never updated, never deleted, and
  never written directly by a handler.

### Catalog Endpoints

Every catalog resource below exposes the same seven operations, all under `/api/v1`, except
where the resource's row states otherwise:

| Operation | Route shape | Response code on success |
|---|---|---|
| List | `GET /{resource}` | `Success` |
| Read | `GET /{resource}/{id}` | `Success` |
| Create | `POST /{resource}` | `Created` |
| Update | `PUT /{resource}/{id}` | `Success` |
| Deactivate | `POST /{resource}/{id}/deactivate` | `Success` |
| Activate | `POST /{resource}/{id}/activate` | `Success` |
| Hard delete | `DELETE /{resource}/{id}` | `NoContent` |

Deactivation and activation carry their reason in the request body, never in the URL, because
a reason is free text that may contain personal data. Hard delete is exposed only on
non-regulated catalog resources and rejects any record that has dependents.

| Group | Resources | Write access |
|---|---|---|
| Organization | `plants`, `areas`, `departments`, `production-lines`, `shifts`, `job-positions`, `job-positions/{id}/levels` | SystemAdmin |
| People | `employees` | TrainingAdmin, SystemAdmin |
| Competency | `skill-categories`, `skills`, `skills/{id}/coverage-requirements`, `courses`, `courses/{id}/skills`, `certification-types`, `training-agents`, `job-position-levels/{id}/requirements`, `awareness-topics` | TrainingAdmin, SystemAdmin |
| STPS compliance | `thematic-areas`, `specific-occupations`, `document-types`, `mixed-commissions`, `mixed-commissions/{id}/members` | TrainingAdmin, SystemAdmin — official catalogs reject writes to official code and text |
| Risk configuration | `risk-probability-levels` and `risk-impact-levels` — list, read, and update only; `risk-thresholds` — list, read, and atomic whole-set replacement only | SystemAdmin |

Read access to every catalog is granted to the Supervisor, Evaluator, TrainingAdmin, and
SystemAdmin roles. The Employee role holds no catalog read access at all: it may read only its
own employee record, its own assignment history, and `/me`.

Additional endpoints in scope:

| Endpoint | Purpose |
|---|---|
| `GET /api/v1/plants/{id}/obligations` | Reports the legal obligation set that currently applies to the plant, derived from active headcount. |
| `GET /api/v1/employees/{id}/assignments` | Returns the employee's assignment history. |
| `POST /api/v1/employees/{id}/terminate` | Records a termination date, closes the open assignment, and deactivates the employee. |
| `POST /api/v1/mixed-commissions/{id}/activate-commission` | Transitions a commission from draft to active, enforcing the representation-parity and officer rules. Named distinctly from the record-level activate so the two are never confused. |
| `GET /api/v1/me` | Returns the authenticated caller as resolved by the simulated identity: user identifier, mocked display name, mocked department, and scope set. Requires the `self:read` scope, which every role bundle holds. |

---

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: The data model can express, for any employee, the complete evidentiary chain of a
  certification — subject, competency, instructor or issuing body, issue date, expiry date, and
  approving authority — with no element of that chain missing a field to hold it. Verified by
  walking the chain element by element against the model. Producing the chain through the API is
  a process-specification outcome, because certification records have no endpoint here.
- **SC-002**: 100% of records a labour inspector may request are reconstructible to their state
  on any past date, because no record is ever hard-deleted or overwritten in place.
- **SC-003**: An administrator can stand up a complete plant structure — plant, area,
  department, two production lines, three shifts, and one job position with three levels — in
  under 15 minutes without assistance.
- **SC-004**: Every catalog list returns its first page of 50 records within one second for a
  data set of 5,000 employees, 500 skills, and 300 courses.
- **SC-005**: 100% of mutating operations are attributable to a named actor with a timestamp,
  verifiable by inspecting any record created during a test run.
- **SC-006**: Every critical skill in the system has at least one coverage requirement, enforced
  at creation, so the coverage-risk calculation in the follow-up specification has complete
  input on day one.
- **SC-007**: A DC-3 constancia can be assembled entirely from data already held in the system —
  no field of the official format lacks a source — verified by walking the official format field
  by field against the model.
- **SC-008**: Switching from one simulated role to another changes the set of permitted
  operations with no restart and no data change, demonstrable across all five roles.
- **SC-009**: The system rejects 100% of attempts to store a CURP, RFC, or social security
  number that does not conform to its official structure.
- **SC-010**: No response body produced during a failure test run contains database, provider,
  or exception text.

---

## Confirmed Decisions

| Question asked | Maintainer's answer | Date |
|---|---|---|
| Which regulatory artifacts must the backend support natively? | All four: DC-3 and DC-4; DC-1 and DC-2; NOM-035 records; IATF 16949 / ISO 9001 competence. | 2026-07-28 |
| What is the depth of the organizational structure to model? | Plant → Area → Department → Production line → Job position. | 2026-07-28 |
| How is "user control" reconciled with Principle X, given no identity provider exists? | Simulate it. Generate fake tokens carrying a user identifier and permissions, keep them in application configuration, and treat the whole scaffold as an explicit temporary deviation removed when the real identity provider is connected. | 2026-07-28 |
| Which proficiency scale is the domain scale? | Fixed ILUO, four levels. | 2026-07-28 |
| Which types of risk must the system calculate? | All four: critical-skill coverage, expiry, job-position probability × impact, and key-person dependency. | 2026-07-28 |
| Is SkillMatrix the system of record for employees? | Yes. Full employee CRUD, no external synchronization. | 2026-07-28 |
| Are skill, course, and certification one entity or several? | Three separate entities: Skill, Course, Certification. | 2026-07-28 |
| How do job position, level, and requirement profile relate? | A job position has internal levels; the skill requirement profile is defined per job position level, and a promotion is defined as meeting the next level's profile. | 2026-07-28 |
| Must catalog data be bilingual in the database? | No. The database carries a single language and the frontend decides presentation. The constitution is amended: English is the default and the language of the system. | 2026-07-28 |
| What is the exact scope of the language amendment? | The whole system in English — data, default locale, translation keys, log messages, and seed data — with official STPS catalog text kept verbatim in Spanish as the sole exception. | 2026-07-28 |
| What does the backend do with evidence files? | Store metadata including a SHA-256 hash, and hold the binary behind a storage abstraction. | 2026-07-28 |
| Which catalog groups get CRUD endpoints in this feature? | Organization, People, Competency and training, and STPS compliance. | 2026-07-28 |
| Do User, Role, and Permission tables exist in the database? | No. There is no identity-provider database, no users, no roles, and no permissions in SkillMatrix. All of it is simulated until the identity provider is connected; the token carries the user identifier and permissions, and the display name and department are mocked at validation time. | 2026-07-28 |
| How many simulated roles are needed, and how are they expressed? | Five: Employee, Supervisor, Evaluator, TrainingAdmin, SystemAdmin. The identity provider is scope-based, so a role is a bundle of scopes and the scopes define the permissions; a customer may later merge TrainingAdmin with Evaluator into its own bundle. | 2026-07-28 |
| What is stored as the actor on an auditable record? | The token's user identifier plus the display name observed at that moment, with no foreign key, marked as a temporary deviation. The instructor or evaluator of the evidentiary chain is separately a real entity — Employee or Training Agent — with a foreign key. | 2026-07-28 |
| How is the job-position risk scale modelled? | A 5×5 matrix with administrable probability and impact level catalogs and a threshold table translating the score into a named risk level. | 2026-07-28 |
| Are tests written for this feature? | Yes — unit tests over handlers and validators. | 2026-07-28 |
| What primary key strategy do the entities use? | Sequential GUID (UUIDv7). | 2026-07-28 |
| How are the database and schemas named? | Database `SkillMatrix`, one schema per subdomain: Organization, People, Competency, Compliance, Risk, Evidence. | 2026-07-28 |
| Where does the API run and where do evidence binaries live? | Windows Server behind IIS; binaries on a configurable local disk or UNC path. | 2026-07-28 |
| How does the deactivation reason travel, given DELETE has no reliable body? | `POST /{resource}/{id}/deactivate` with the reason in the body. Additionally: every entity carries an active/inactive state and is soft-deleted, and hard delete exists only for entities with no dependencies. Recorded in the constitution. | 2026-07-28 |
| Does the hard-delete allowance extend to regulated records? | No. Never for regulated records, even without dependents; only for non-regulated catalog records that nothing references. | 2026-07-28 |
| What is the date and time strategy? | UTC in the backend with no conversion; the frontend renders local. Recorded in the constitution. | 2026-07-28 |
| Which time zone does the frontend convert to, given multiple plants? | The time zone of the plant the record belongs to, so a legal date always matches the physical document. Plant records its time zone. | 2026-07-28 |
| Is optimistic concurrency applied? | Yes — a row version on every entity, with `Conflict` on mismatch. | 2026-07-28 |
| What is the scope of the audit trail? | No audit columns on entities. One single audit table records every movement: entity type, action, old values, new values, actor, and instant. Recorded in the constitution. | 2026-07-28 |
| Which columns does an entity keep, then? | Active state, row version, and creation instant. Everything else lives in the audit trail. | 2026-07-28 |
| How are before and after values stored in the audit trail? | One row per operation with the states as JSON snapshots. | 2026-07-28 |
| Does the audit trail itself carry the three-field entity base contract? | No. It is append-only, so an active state and a concurrency token are meaningless on it. Recorded as the single exemption in constitution v4.1.0. | 2026-07-28 |
| Do the evidence-document upload requirements belong to this feature? | No. FR-045 is reduced to modelling plus the storage abstraction; upload, download, and duplicate-hash rejection move to the process specifications. | 2026-07-28 |
| Can the Employee role read the catalogs? | No. Employee holds only `self:read` — its own record, its own assignment history, and `/me`. Catalog read belongs to Supervisor and above. | 2026-07-28 |
| What operations do the risk probability and impact scales expose? | List, read, and update only. No create, deactivate, activate, or delete, so the 5×5 matrix can never be left incomplete. | 2026-07-28 |
| What are the seeded risk level names and score-to-level thresholds? | Five equal bands, standard for a 5×5 matrix: Very Low, Low, Medium, High, Very High, each spanning five consecutive scores from 1–5 through 21–25. | 2026-07-28 |
| How does the audit behavior obtain the pre-change state without the Application layer referencing the ORM? | Application declares a narrow abstraction for the before and after snapshots; Persistence implements it over the change tracker. The behavior stays a mediator pipeline behavior. | 2026-07-28 |

### Out of Scope

- Endpoints and business rules for every entity marked *Process*: skill evaluations, course
  sessions and attendance, certification issuance and renewal, promotions, training plans, DC-3
  constancia issuance, DC-4 report generation, NOM-035 campaigns, awareness acknowledgements,
  and job position risk assessments. These are the subject of the follow-up process
  specifications.
- Evidence document upload and download, and the rejection of an upload whose hash already
  exists on the same record. This feature delivers the document entity and the storage
  abstraction; the operations that attach evidence belong to the process specifications, since
  every record that carries evidence is a process record.
- Calculation and reporting of the four risk types. This feature delivers the configuration and
  the data model they consume, not the calculations.
- Any frontend work.
- A real identity provider, real authentication, token issuance, password handling, and session
  management.
- Employee import or synchronization from an ERP or payroll system.
- Creating or applying database migrations, which the maintainer performs manually.
- Notifications, scheduled jobs, and email delivery.

### Dependencies

- The official STPS thematic-area and specific-occupation catalogs must be obtained as seed data
  before the STPS compliance catalogs are usable.
- The simulated identity configuration section must exist before any endpoint can enforce
  authorization.
- Constitution v3.0.0, which redefines Principle X to forbid persisted identity and to permit the
  temporary simulated-identity scaffold, and which establishes English as the language of the
  system.
