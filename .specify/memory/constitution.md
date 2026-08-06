<!--
SYNC IMPACT REPORT
==================
Version change: 4.1.0 -> 5.0.0
Bump rationale: MAJOR. A new principle is added, and it redefines the project's only existing
testing-related gate in a backward-incompatible way, directed by the maintainer on
2026-07-30:
  1. Test-first / TDD is removed as a practice. Nothing may block or gate implementation on
     writing or passing a test.
  2. The prior permissive rule ("tests are written when the maintainer requests them", with no
     restriction on how or when) is replaced by a strict regime: one end-to-end suite per
     feature, authored last, run only against a mocked database double.
  3. Agents and automated tooling are now categorically forbidden from executing any test
     command. This inverts the working practice established earlier in this project's own
     implementation history, where `dotnet test` was run by the agent after every batch of
     changes — that practice is now a constitutional violation going forward.
  4. A new deliverable is introduced: every feature ships a manual drill guide (Postman/
     Insomnia request steps for REST endpoints, numbered UI steps for frontend features)
     alongside its implementation, for the maintainer to execute by hand.

Added principles:
  XIV. End-to-End Verification Over Test-First (NON-NEGOTIABLE)

Modified sections:
  - Development Workflow & Quality Gates -> testing gate rewritten to reference Principle XIV

Templates requiring updates:
  - .specify/templates/tasks-template.md .............. UPDATED (removed test-first per-story
      blocks; added manual drill guide and a final end-to-end phase)
  - .specify/templates/plan-template.md ................ UPDATED (Testing Context field and a
      new cross-cutting Constitution Check gate)
  - .specify/templates/spec-template.md ................ NO CHANGE REQUIRED
  - .specify/templates/checklist-template.md ........... NO CHANGE REQUIRED
  - .claude/skills/speckit-tasks/SKILL.md .............. PENDING (vendor text at line 145
      still frames tests as optional-if-requested rather than end-to-end-and-last; Principle
      XIV supersedes it per Governance)
  - .claude/skills/speckit-implement/SKILL.md .......... PENDING (vendor text at line 155
      still instructs a TDD execution order; Principle XIV supersedes it per Governance)

Dependent artifacts flagged for maintainer decision (not rewritten in this pass — each
touches an in-progress, partially executed task list and the maintainer should decide the
rework, not have it guessed):
  - specs/001-training-backend-foundation/spec.md ...... PENDING (testing scope line)
  - specs/001-training-backend-foundation/plan.md ...... PENDING (Testing Context, Complexity
      Tracking test-library entry)
  - specs/001-training-backend-foundation/tasks.md ..... PENDING (per-story unit-test tasks
      across Phases 5-9, and T169's `dotnet test` execution task, conflict with Principle
      XIV)
  - specs/001-training-backend-foundation/quickstart.md  PENDING (Section 4 has the agent run
      `dotnet test`)

Deferred TODOs: none

---
PREVIOUS RELEASE
================
Version change: 4.0.0 -> 4.1.0
Bump rationale: MINOR. Guidance is materially expanded, not redefined: the entity base
contract and Principle XII gain an explicit carve-out for the audit trail itself, which is
append-only and therefore cannot carry an active state or a concurrency token. The rule was
previously absolute and the v4.0.0 design already depended on the exception without any
normative text authorizing it. Nothing else changes and no existing rule is narrowed.

Modified principles:
  XII. Compliance-Grade Auditability ............. EXPANDED (audit-trail carve-out)

Modified sections:
  - Backend Standards -> "Entity base contract" (carve-out stated)

Templates requiring updates: none

Dependent artifacts updated:
  - specs/001-training-backend-foundation/spec.md .......... FR-003 carve-out stated

Deferred TODOs: none

---
PREVIOUS RELEASE
================
Version change: 3.0.0 -> 4.0.0
Bump rationale: MAJOR. Principle XII is redefined in a backward-incompatible way, directed
by the maintainer on 2026-07-28 during planning of the training backend feature:
  1. Per-record audit columns are REMOVED. Actor, timestamp, and before/after values move to
     a single audit trail table. Any prior reading of "every mutating operation MUST record
     who performed it" as an entity-level column is invalidated.
  2. Hard delete, previously forbidden outright for certification and training records and
     effectively discouraged everywhere, is now explicitly PERMITTED for non-regulated
     catalog records that have no dependents, and explicitly FORBIDDEN for regulated records
     regardless of dependents.
  3. A system-wide date/time rule and a soft-delete state rule are added, and the
     deactivation operation is fixed as a POST rather than a DELETE.

Modified principles:
  XII. Compliance-Grade Auditability ............. REDEFINED (audit trail table, delete
         semantics, date/time storage)

Added sections:
  - Backend Standards -> "Entity base contract"
  - Backend Standards -> "Audit trail"
  - Backend Standards -> "Date and time"
  - Backend Standards -> "Deactivation and deletion endpoints"

Removed sections: none

Templates requiring updates:
  - .specify/templates/plan-template.md .............. NO CHANGE REQUIRED
  - .specify/templates/spec-template.md .............. NO CHANGE REQUIRED
  - .specify/templates/tasks-template.md ............. NO CHANGE REQUIRED
  - .specify/templates/checklist-template.md ......... NO CHANGE REQUIRED
  - specs/001-training-backend-foundation/spec.md .... UPDATED (FR-003, FR-004, FR-045,
      endpoint table, Plant and AuditEntry entities, Confirmed Decisions)

Deferred TODOs: none

---
PREVIOUS RELEASE
================
Version change: 2.0.0 -> 3.0.0
Bump rationale: MAJOR. Two backward-incompatible changes, both maintainer-directed on
2026-07-28 during specification of the training backend feature:
  1. Principle X is redefined. It previously required only that authentication be
     "designed for" a future IdP. It now states that users, roles, and permissions are
     owned exclusively by the IdP and MUST NOT be persisted by SkillMatrix, and it adds
     a sunset provision permitting a statically configured simulated-identity scaffold
     that the prior text forbade. Any prior reading of Principle X is invalidated.
  2. The ratified `es-MX` default locale is reversed to `en-US`, and a system-wide
     language rule is added: all persisted data, seed data, log messages, and
     translation keys are authored in English. This overturns a decision that Governance
     recorded as ratified and binding.

Modified principles:
  X.  API Versioning & Forward Compatibility ..... REDEFINED (IdP ownership + sunset
        provision for simulated identity)
  XI. Frontend Design System Discipline .......... AMENDED (default locale en-US)

Added sections:
  - Backend Standards -> "Language of persisted data and system text"

Removed sections: none

Templates requiring updates:
  - .specify/templates/plan-template.md .............. NO CHANGE REQUIRED
  - .specify/templates/spec-template.md .............. NO CHANGE REQUIRED
  - .specify/templates/tasks-template.md ............. NO CHANGE REQUIRED
  - .specify/templates/checklist-template.md ......... NO CHANGE REQUIRED
  - .claude/skills/speckit-specify/SKILL.md .......... PENDING (vendor tooling still
      instructs writing [NEEDS CLARIFICATION] markers; Principle I supersedes it)
  - .claude/skills/speckit-plan/SKILL.md ............. PENDING (same conflict)
  - README.md / docs/quickstart.md / CLAUDE.md ....... NOT PRESENT (no action)

Deferred TODOs: none
-->

# SkillMatrix Constitution

SkillMatrix is an HR training and workforce-qualification system for manufacturing
operations. It manages employee training, job positions, levels, promotions, and the
certification records required by Mexican labor law and by ISO/automotive
quality-management standards. It is delivered as two projects: a .NET REST API backend
and a React frontend.

## Core Principles

### I. Never Assume, Ask First (NON-NEGOTIABLE, PILLAR)

This is the pillar of this constitution. It outranks every other principle in this
document. Where obeying another principle would require an assumption, this one governs.

- No agent and no contributor may resolve a doubt by guessing, inferring intent, or
  selecting a "reasonable default" on the maintainer's behalf.
- **Enforcement is blocking and immediate.** The moment a doubt arises — an ambiguous
  requirement, a missing detail, two defensible options, a conflicting instruction, an
  unclear regulatory expectation, an undefined edge case — work STOPS at that point and the
  question goes to the maintainer before anything further is produced.
- **Deferral markers are forbidden.** `[NEEDS CLARIFICATION]`, TODO-as-question,
  "assuming X for now", placeholder values, and speculative implementations MUST NOT appear
  in specs, plans, task lists, code, comments, or commit messages. The `Assumptions` section
  is removed from the specification template; a spec records **Confirmed Decisions**
  — answers already given — and nothing else.
- **Silence is not consent.** An unanswered question blocks the work. It never licenses a
  default.
- Questions MUST be decision-shaped: state the doubt, the options, the trade-off, and a
  recommendation. "What do you want here?" is not an acceptable question.
- When doubt surfaces mid-implementation, the work is left in a consistent, compiling state
  at the point of doubt and the question is asked. Surrounding work MUST NOT be completed
  speculatively "to be adjusted later".
- Progress MUST be reported honestly against this rule: a step that was blocked is reported
  as blocked, never as done.

**Rationale**: This system produces records that are inspected under Mexican labor law and
by ISO/automotive auditors. An assumption that reaches production is not a bug — it is a
compliance defect in a legal record, and it may be discovered years later by an auditor
rather than by a test. The cost of asking a question is always lower than the cost of
rework, and far lower than the cost of an incorrect certification record.

### II. Clean Architecture Layering (NON-NEGOTIABLE)

The backend solution MUST be organized into four layers, each a separate project, grouped
by solution folders that mirror the layering:

- **Domain** — entities, value objects, enums, domain exceptions, and repository
  interfaces. Depends on nothing.
- **Application** — CQRS commands, queries, handlers, validators, DTOs, mapping
  configuration, and abstractions for infrastructure concerns. Depends only on Domain.
- **Persistence** — EF Core `DbContext`, entity configurations, and repository
  implementations. Depends on Domain (and on Application only for the abstractions it
  implements).
- **Api** — controllers, middleware, composition root, and hosting. Depends on
  Application; it MUST NOT reference Persistence types other than for dependency-injection
  registration.

Dependencies point inward only. A reference that points outward is a build-breaking
violation, not a style preference.

**Rationale**: The persistence provider is expected to change (SQL Server to PostgreSQL)
and the system may later be absorbed into a larger platform. Inward-only dependencies are
what make those changes single-spec changes instead of rewrites.

### III. CQRS Vertical Feature Slices

Commands and queries MUST be separated, and every use case MUST live in its own vertical
slice at a fixed path:

```text
Application/Features/[Feature]/[UseCase]Command.cs
Application/Features/[Feature]/[UseCase]Handler.cs
Application/Features/[Feature]/[UseCase]Validation.cs
```

Queries follow the same shape with `[UseCase]Query.cs`. A slice MUST NOT reach into
another slice's types; shared behaviour is promoted to Domain or to an Application-level
abstraction instead.

**Rationale**: A fixed, predictable path per use case keeps feature work additive and makes
review, navigation, and generated task lists deterministic.

### IV. Handlers Own Business Logic, Repositories Own Data Access (NON-NEGOTIABLE)

- Handlers MUST contain all business logic: rule evaluation, eligibility, promotion and
  certification decisions, orchestration, and transaction intent.
- Repositories MUST contain only data operations: retrieve, add, update, remove, exists,
  count, paginate. A repository method MUST NOT branch on a business rule, compute a
  business outcome, or decide whether an operation is permitted.
- Repository interfaces live in Domain; implementations live in Persistence.
- `IQueryable` MUST NOT escape the Persistence layer. Repositories return entities,
  projections, or materialized collections.

**Rationale**: Business rules in this domain are legally auditable. They must sit in one
reviewable place, and they must be testable without a database.

### V. One Public Type Per File

Each file MUST declare exactly one public type — class, interface, record, enum, or
delegate — and the file name MUST equal the type name. Nested types and local functions
are permitted ONLY where they are the established best practice for the construct (for
example a private nested builder used solely by its enclosing type, or a local function
used to avoid closure allocation in a hot path). Any nesting MUST be defensible on those
grounds during review.

**Rationale**: One type per file makes ownership, diffs, and merge conflicts legible.

### VI. Thin Controllers

Controllers MUST NOT accept domain entities, command types, or query types as action
parameters. Controllers accept route parameters, query-string parameters, and dedicated
API request contracts (DTOs owned by the Api layer). A controller action MUST:

1. Bind primitives or an API request contract.
2. Construct the command or query itself.
3. Send it through the mediator.
4. Return the resulting envelope with the mapped HTTP status code.

Controllers MUST NOT contain business logic, validation logic, data access, or conditional
branching beyond mapping the response.

**Rationale**: Keeping the transport contract separate from the application contract lets
the API surface evolve independently of the internals, and keeps the mediator the single
entry point to behaviour.

### VII. Uniform Response Envelope

Every API response — success and failure alike — MUST be wrapped in a single generic
envelope carrying:

- a `ResponseCode` enum value with a stable, never-renumbered integer value;
- a `Message` that is a **translation key**, never a human-readable sentence;
- the payload, when present;
- a structured collection of field-level errors, when validation failed.

The HTTP status code MUST be mapped from the `ResponseCode` according to the canonical
mapping in *Backend Standards*. Raw exceptions, stack traces, SQL text, and provider error
strings MUST NEVER reach a response body.

**Rationale**: The frontend owns all user-facing wording so that Spanish and English stay
consistent and translatable without redeploying the API.

### VIII. Persistence Provider Isolation & Migration Safety (NON-NEGOTIABLE)

- The database is Microsoft SQL Server today and is expected to move to PostgreSQL in a
  future dedicated spec. All provider-specific concerns — provider NuGet package,
  connection-string construction, provider-specific column types, value converters,
  sequences, collations, and any raw SQL — MUST be confined to
  `Persistence/Providers/[Provider]/`. No provider-specific API, attribute, or SQL dialect
  may appear in Domain, Application, or Api.
- The schema is code-first.
- **Migrations MUST NEVER be created or applied by an agent or by automated tooling.**
  When a change requires a migration, the work stops, the need is reported, and the exact
  PowerShell commands are provided for the maintainer to run manually.
- `Database.EnsureCreated`, `Database.Migrate`, and automatic migration on startup are
  forbidden.
- The database is isolated today but may later join a larger multi-system database.
  Therefore every object MUST be schema-qualified, no code may assume exclusive ownership
  of the database, and no cross-database or cross-schema query may be written outside a
  spec that explicitly authorizes it.

**Rationale**: Schema changes on an HR system holding legally required records are
maintainer-owned operations. Provider isolation is what keeps the eventual PostgreSQL move
to a single reviewable change.

### IX. License-Safe Approved Stack (NON-NEGOTIABLE)

The following libraries are mandated:

| Concern | Library |
|---|---|
| Mediator / dispatch | `Mediator` (source-generated) |
| Object mapping | `Mapster` |
| Logging | `Serilog` |
| ORM | `Entity Framework Core` |
| Validation | `FluentValidation` |
| API versioning | `Asp.Versioning` |

`MediatR` and `AutoMapper` are **forbidden** on licensing grounds. Introducing any
additional third-party dependency requires maintainer approval under Principle I, and the
request MUST state the license and why an approved library cannot serve.

**Rationale**: Commercial licensing changes in the .NET ecosystem are a real project risk;
the stack is pinned deliberately, not by habit.

### X. API Versioning & Forward Compatibility

- All routes MUST be versioned as `/api/v{version}/[resource]`.
- A published version's contracts are frozen: no removed fields, no renamed fields, no
  narrowed types, no changed `ResponseCode` numeric values. Breaking changes require a new
  version.
- **Identity is owned by the identity provider, never by SkillMatrix.** Users, roles,
  permissions, and scopes belong to a future scope-based IdP. SkillMatrix MUST NOT persist
  user, role, permission, or scope tables, and MUST NOT administer them through its API.
  All access to the calling user goes through an `ICurrentUser` abstraction, and every
  endpoint declares its authorization intent as the set of scopes it requires.
- **Simulated identity — temporary, sunset on IdP connection.** Until the IdP is
  connected, the API accepts statically configured bearer tokens that carry a user
  identifier and a set of scopes; the remaining profile data (display name, department) is
  mocked. This scaffold is an explicit, time-boxed deviation and MUST: live behind a single
  clearly named configuration section, keep its token values out of version control, and
  cause the application to refuse to start when it is enabled in a production environment.
  It is removed in full by the IdP spec.
- Custom password storage, credential verification, token issuance, and bespoke session
  handling MUST NOT be built at any point. The simulated tokens are read and validated
  against configuration; they are never minted from user credentials.

**Rationale**: HR clients are long-lived and the IdP is a known future arrival. Building
identity twice is waste, and an identity store that outlives its purpose becomes a second
source of truth for who did what. A configuration-only scaffold keeps development unblocked
while leaving nothing to migrate.

### XI. Frontend Design System Discipline

- Stack: React + Vite + Tailwind CSS.
- **There MUST be no top bar, header bar, app bar, or navigation bar at the top of the
  viewport — under any circumstance.** Navigation is exclusively a sidebar drawer.
  Page-level titles and actions belong to the page content or the hero card.
- All spacing, sizing, radii, typography, colors, and shadows MUST come from the design
  tokens defined in *Frontend Standards*. Arbitrary Tailwind values (for example
  `p-[13px]`, `text-[#1a1a1a]`) and inline hex colors are forbidden.
- Light and dark schemes MUST both be defined for every color token. A token that exists in
  one scheme only is an incomplete token.
- One mandated font family and one mandated icon set. Mixing icon sets is forbidden.
- Visual language follows Apple Human Interface Guidelines conventions: generous
  whitespace, grouped inset lists, continuous-feel corner radii, restrained accent color,
  content-first layouts, motion that is short and easing-based.
- No user-facing string may be hardcoded in a component; every string resolves through i18n.
  `en-US` is the default locale and `es-MX` is a required complete translation.

**Rationale**: The interface is used daily on the plant floor by non-technical staff. A
single enforced visual system is what makes it learnable, and a forced token set is what
keeps it from drifting feature by feature.

### XII. Compliance-Grade Auditability

The system holds records that are subject to inspection under Mexican labor law and
ISO/automotive quality audits. Therefore:

- Training, certification, position, level, and promotion records MUST be
  **append-only from the auditor's perspective**: corrections create a new versioned record
  with a reason, and never silently overwrite history.
- **Every entity carries an active/inactive state and is soft-deleted.** Deactivation never
  removes the row.
- **Hard delete is permitted in exactly one case**: a non-regulated catalog record that no
  other record references. Regulated records — employee, training, certification, labor skill
  certificate, evaluation, promotion, mixed commission, psychosocial, risk assessment, and
  evidence records — MUST NEVER be hard-deleted, whether or not they have dependents.
- **Auditing lives in one table, never in entity columns.** Entities MUST NOT carry
  `CreatedBy`, `ModifiedBy`, `ModifiedOn`, `DeactivatedBy`, or `DeactivationReason` columns.
  Every mutating operation writes one row to the single audit trail: entity type, entity
  identifier, action, acting user identifier and display name from `ICurrentUser`, timestamp,
  reason where one applies, and the before and after states of the record. The audit trail is
  append-only and MUST NOT be updated or deleted by any code path.
- **The audit trail is exempt from the entity base contract.** Being append-only, it carries
  neither an active state nor a concurrency token: it is never deactivated and never updated,
  so both would be meaningless. It carries its own occurrence instant rather than a creation
  instant. This is the only entity exempt, and the exemption MUST NOT be extended to any
  other type.
- Every certification record MUST be able to produce its full evidentiary chain: subject,
  competency, instructor or issuer, issue date, expiry date, and approving authority.
- Structured logging via Serilog is mandatory for all mutating handlers. Logs MUST NOT
  contain personal data beyond the identifiers required to trace the operation.
- Concrete regulatory artifacts — including STPS **DC-3** constancia data, Federal Labor Law
  training obligations, NOM-035-STPS where applicable, and ISO 9001 / IATF 16949 competence
  records — are settled per feature spec by asking the maintainer under Principle I. No
  regulatory requirement may be inferred, and no spec may weaken the guarantees above.

**Rationale**: A record that cannot be reconstructed for an auditor is a liability, not
data. Retrofitting auditability after the fact is not possible.

### XIII. Comment & Code Hygiene

- Public types and public members MUST carry an XML `/// <summary>` describing the process
  the member performs or the meaning of the property.
- Inline `//` comments are permitted only to explain non-obvious logic or a deliberate
  trade-off.
- Comments MUST NOT reference Claude, AI assistance, agents, prompts, spec identifiers,
  branch names, task IDs, or the development process in any form. Comments describe the
  functionality and nothing outside of it.
- Commented-out code, changelog comments, banner comments, decorative separators, and
  unresolved-question comments are forbidden.

**Rationale**: The codebase is the deliverable and may be read by auditors and by future
maintainers who have no access to this project's process history.

### XIV. End-to-End Verification Over Test-First (NON-NEGOTIABLE)

This project does not practice test-first or test-driven development. The following rules
govern all automated and manual verification and supersede any contrary default in vendor
tooling or templates:

- **No test-first, no red-green-refactor.** Implementation MUST NOT be blocked, paused, or
  gated on writing or passing a test. Coding proceeds to completion without stopping to author
  tests along the way.
- **One automated suite, and it is end-to-end.** The project's only automated test suite
  exercises complete flows — a full API request through to its response envelope, or a
  complete user journey through the frontend — never an isolated unit or a single handler in
  isolation. It is authored as one set per feature, not accumulated test-by-test alongside
  implementation.
- **The suite runs against a mocked or otherwise isolated database double, never against the
  real configured database.** Running it MUST NEVER be able to create, corrupt, or otherwise
  mutate real data.
- **The suite is written last.** It is authored only after a feature's implementation is
  otherwise complete, as the final step, not interleaved with feature work.
- **No agent or automated tooling may execute the test suite, or any test command, at any
  point.** Writing test code is permitted; running `dotnet test`, `npm test`, or any
  equivalent is not. The maintainer runs tests manually and reports the outcome back.
- **Every feature additionally ships a manual drill guide, delivered with that feature's
  implementation rather than deferred to the end.** For a REST endpoint, the guide is a
  numbered sequence of requests — method, URL, headers, body, and expected status/response —
  executable by hand in Postman or Insomnia. For a frontend feature, the guide is a numbered
  sequence of UI steps — navigate, act, expect — executable by hand in the running
  application. The maintainer performs these drills; no agent executes them as a substitute
  for the maintainer's own verification.

**Rationale**: Test-first slows delivery on a solo-maintained project without a second
reviewer to value the red-green discipline, and a test suite the agent itself runs against a
real database is a live risk to legally significant records. A single end-to-end pass proves
the system works as assembled; a manual drill guide gives the maintainer a fast, concrete way
to confirm each feature by hand without waiting for the final pass.

## Backend Standards

**Runtime and framework**: .NET 10, ASP.NET Core REST API.

**Solution layout**:

```text
backend/
├── SkillMatrix.sln
├── src/
│   ├── SkillMatrix.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── ValueObjects/
│   │   ├── Exceptions/
│   │   └── Repositories/
│   ├── SkillMatrix.Application/
│   │   ├── Common/
│   │   │   ├── Abstractions/
│   │   │   ├── Behaviors/
│   │   │   ├── Mapping/
│   │   │   └── Responses/
│   │   └── Features/
│   │       └── [Feature]/
│   ├── SkillMatrix.Persistence/
│   │   ├── Configurations/
│   │   ├── Providers/
│   │   │   └── SqlServer/
│   │   ├── Repositories/
│   │   └── SkillMatrixDbContext.cs
│   └── SkillMatrix.Api/
│       ├── Controllers/V1/
│       ├── Contracts/
│       └── Middleware/
└── tests/
```

Solution folders MUST group projects as `Domain`, `Application`, `Persistence`, `Api`, and
`Tests`.

**Database naming**: PascalCase throughout — database name, schema names, table names,
column names, keys, and indexes. Entity class names are **singular**
(`Employee`, `Certification`); table names are **plural** (`Employees`,
`Certifications`). All entities live in `Domain/Entities/`. All EF configuration lives in
`Persistence/Configurations/` as one `IEntityTypeConfiguration<T>` per entity, one file
each. Data-annotation-based mapping is not used.

**Entity base contract**: every entity carries exactly three infrastructural columns beyond
its own data — an `IsActive` state flag, a row-version concurrency token, and a `CreatedOn`
instant. Nothing else infrastructural belongs on an entity. Concurrency is optimistic: a
client supplies the row version it read, and a mismatch resolves to `Conflict` rather than a
silent overwrite. The audit trail is the single exemption, for the reason stated in
Principle XII.

**Audit trail**: one table records every mutating operation across the whole system, with one
row per operation carrying the entity type, the entity identifier, the action, the acting
user identifier and display name, the instant, the reason where the operation requires one,
and the before and after states of the record as JSON documents. It is append-only. Handlers
never write it directly; it is produced by a single cross-cutting mechanism.

**Date and time**: all instants are stored in UTC and returned in UTC. The backend performs
no time-zone conversion. Every plant records its time zone, and the frontend renders a
record's dates in the time zone of the plant that record belongs to, so that a legally dated
document always displays the date printed on the physical document regardless of where it is
viewed.

**Deactivation and deletion endpoints**: deactivation is `POST /{resource}/{id}/deactivate`
and reactivation is `POST /{resource}/{id}/activate`, both carrying a reason in the request
body. `DELETE` is reserved for the hard-delete case permitted by Principle XII and carries no
body. A reason is free text and MUST NEVER travel in a URL or query string.

**Language of persisted data and system text**: English is the language of the system. Type
names, member names, database objects, catalog records, seed data, log messages,
`ResponseCode` translation keys, and i18n key paths are authored in English. The database
stores a single language; it does not carry per-locale columns or a translation table, and
presentation in another language is the frontend's responsibility.

One exception exists and MUST NOT be generalized: catalog values whose text is fixed by
Mexican law or by an official STPS instrument — including the *área temática* and
*ocupación específica* catalogs used by the DC-3 constancia — are stored verbatim in their
official Spanish wording, because altering that text invalidates the legal document. Such
catalogs carry an English label alongside the official text for internal display; the
official text is never translated, edited, or normalized.

**Canonical `ResponseCode` to HTTP mapping**: numeric values are a public contract and MUST
NOT change once released.

| ResponseCode | Value | HTTP |
|---|---|---|
| `Success` | 0 | 200 |
| `Created` | 1 | 201 |
| `Accepted` | 2 | 202 |
| `NoContent` | 3 | 204 |
| `ValidationFailed` | 100 | 400 |
| `Unauthenticated` | 101 | 401 |
| `Forbidden` | 102 | 403 |
| `NotFound` | 103 | 404 |
| `Conflict` | 104 | 409 |
| `BusinessRuleViolation` | 105 | 422 |
| `RateLimited` | 106 | 429 |
| `UnexpectedError` | 500 | 500 |
| `DependencyUnavailable` | 501 | 503 |

New codes are appended with new values; existing codes are never renumbered or repurposed.

**Cross-cutting behaviour**: validation, logging, and exception-to-envelope translation run
as mediator pipeline behaviors and as API middleware — never as repeated code inside
handlers.

**Migration protocol**: when a model change requires a migration, report it and emit the
commands for manual execution, for example:

```powershell
dotnet ef migrations add <MigrationName> `
  --project src/SkillMatrix.Persistence `
  --startup-project src/SkillMatrix.Api `
  --output-dir Providers/SqlServer/Migrations

dotnet ef database update `
  --project src/SkillMatrix.Persistence `
  --startup-project src/SkillMatrix.Api
```

## Frontend Standards

**Stack**: React + Vite + Tailwind CSS + TypeScript.

**Typography**: the mandated family is **Inter** (variable), with fallback
`-apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif`. No other family may be used.
SF Pro is deliberately not used because it is not licensed for redistribution outside
Apple platforms; Inter is the closest metrically-neutral open substitute.

The type scale is derived from Apple HIG:

| Token | Size / weight |
|---|---|
| `display` | 34 / bold |
| `title-1` | 28 / bold |
| `title-2` | 22 / semibold |
| `title-3` | 20 / semibold |
| `headline` | 17 / semibold |
| `body` | 17 / regular |
| `callout` | 16 / regular |
| `subhead` | 15 / medium |
| `footnote` | 13 / regular |
| `caption` | 12 / regular |

**Spacing**: base unit 4px; layout rhythm on 8px multiples. Only the token scale
(`1,2,3,4,6,8,10,12,16,20,24`) may be used for padding, margin, and gap.

**Radii**: `sm 8`, `md 12`, `lg 16`, `xl 20`, `2xl 28`, `full`. Cards use `lg` or larger.

**Icon set**: `lucide-react`, exclusively. Default stroke width 1.75. Icon sizes are
`16 / 20 / 24` only.

**Color**: semantic CSS-variable tokens only, each defined for both schemes —
`bg-canvas`, `bg-surface`, `bg-elevated`, `border-subtle`, `border-strong`,
`text-primary`, `text-secondary`, `text-tertiary`, `accent`, `accent-contrast`,
`success`, `warning`, `danger`, `info`. Components reference tokens, never literals. Text
on any surface MUST meet WCAG AA contrast in both schemes.

**Layout**: a persistent sidebar drawer is the only navigation chrome — expanded or
collapsed to icons on desktop, an overlay drawer on mobile. No top bar, ever.

**Hero card**: one shared, reusable component; at most one instance per view. It MUST
present, in this order of prominence: identity (avatar or initials, full name, employee
number), role context (position, level, department, plant), a compliance/status indicator,
a compact metrics row, and contextual actions. It MUST be responsive down to 375px wide,
build only from design tokens, and degrade gracefully when optional data is absent.

**Internationalization**: one file per language at `src/i18n/locales/[lang].json`,
structured strictly as:

```json
{
  "page": {
    "feature": {
      "key": "value"
    }
  }
}
```

`en-US` is the default locale; `es-MX` is required. Every key MUST exist in every locale
file. Dates, numbers, and durations are formatted through the locale layer, never
hand-formatted. The API returns instants in UTC; the frontend converts each one to the time
zone of the plant the record belongs to, never to the viewer's browser zone.

## Development Workflow & Quality Gates

- **Clarification gate (blocking, precedes all others)**: no spec, plan, task list, or code
  change may be declared complete while an unanswered question exists. No
  `[NEEDS CLARIFICATION]` marker, assumption, or placeholder value may be introduced in
  order to move past a doubt. Every question is put to the maintainer at the moment it
  arises (Principle I).
- **Constitution gate**: `/speckit-plan` MUST evaluate every principle before Phase 0 and
  again after Phase 1 design. Violations are either removed or recorded in the plan's
  Complexity Tracking table with a justification.
- **Migration gate**: no plan, task, or implementation step may create or apply a
  migration. Any such need is surfaced to the maintainer with PowerShell commands.
- **Layering gate**: project references are inspected on review; an outward-pointing
  reference blocks the change.
- **Contract gate**: any change touching `ResponseCode`, an envelope shape, or a published
  route requires an explicit versioning decision recorded in the plan.
- **Design gate**: any new screen or component is checked for token-only styling, both
  color schemes, complete i18n keys, and absence of a top bar.
- **Audit gate**: any feature touching training, certification, position, level, or
  promotion data is checked for actor attribution, soft-delete semantics, and evidentiary
  completeness.
- **Testing gate**: no task list schedules test-writing before or interleaved with
  implementation as a blocking dependency; a feature's end-to-end suite is scheduled as its
  final phase, runs only against a mocked database double, and is never executed by an agent;
  each user story's manual drill guide (Postman/Insomnia steps for REST, UI steps for
  frontend) ships with that story's implementation tasks, not the final phase (Principle
  XIV).

## Governance

This constitution supersedes all other development practices, conventions, and habits for
SkillMatrix. Where a tool default, template sample, vendor skill instruction, or prior code
pattern conflicts with it, this document wins. In particular, Spec Kit tooling that
instructs the author to record `[NEEDS CLARIFICATION]` markers or assumptions is overridden
by Principle I.

**Ratified decisions**: the concrete technical choices recorded in *Backend Standards* and
*Frontend Standards* — the Inter font family, the `lucide-react` icon set, the
`ResponseCode` numeric values, the `en-US` default locale, English as the language of
persisted data, the 4px/8px spacing scale, and the `FluentValidation` and `Asp.Versioning`
selections — were reviewed and ratified by the maintainer on 2026-07-28. They are binding
decisions, not assumptions. Principle I governs every decision from this point forward.

**Amendment procedure**: amendments are proposed as a change to this file, must state the
motivating problem, must list every dependent artifact affected, and take effect only once
the maintainer approves them. Principles marked NON-NEGOTIABLE may be amended but never
waived case by case.

**Versioning policy** — semantic versioning of this document:

- **MAJOR**: a principle is removed or redefined in a backward-incompatible way, including
  renumbering that invalidates existing principle references.
- **MINOR**: a principle or section is added, or guidance is materially expanded.
- **PATCH**: clarifications, wording, and non-semantic refinements.

**Compliance review**: every plan and every implementation review verifies compliance
against the gates above. Complexity that violates a principle must be justified in writing
or removed. Repeated justifications for the same violation are a signal to amend the
constitution rather than to keep granting exceptions.

**Version**: 5.0.0 | **Ratified**: 2026-07-28 | **Last Amended**: 2026-07-30
