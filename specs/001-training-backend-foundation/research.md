# Phase 0 Research: Training Backend Foundation

**Date**: 2026-07-28 | **Plan**: [plan.md](./plan.md)

Principle I forbids unresolved questions. Every item below is a decision already taken —
either fixed by the constitution or confirmed by the maintainer on 2026-07-28. Nothing here is
open.

---

## 1. Primary key strategy

**Decision**: Sequential GUID (UUIDv7) for every entity, generated in the application before
the entity reaches the database.

**Rationale**: Identifiers appear in routes, so they must not be guessable or enumerable — a
sequential integer at `/employees/1832` discloses workforce size. UUIDv7 is time-ordered, so
inserts append to the end of the clustered index instead of fragmenting it the way UUIDv4
does. Generating the value in the handler means an aggregate and its children can be
constructed in memory and saved in one transaction without a round trip for identity values.
.NET 10 provides `Guid.CreateVersion7()`, so no dependency is required. The 12 extra bytes per
row are irrelevant at this data volume.

**Alternatives considered**: Identity integers — rejected for the disclosure problem and
because merging into a larger corporate database, which Principle VIII anticipates, would
collide on ranges. GUID plus a separate human-readable business code — deferred rather than
rejected: catalog entities already carry a unique `Code` within their parent scope, which
serves the readability need without a second identifier scheme.

## 2. Database and schema layout

**Decision**: Database `SkillMatrix`; six schemas — `Organization`, `People`, `Competency`,
`Compliance`, `Risk`, `Evidence`. Every object is schema-qualified. Entity classes are
singular, tables plural, everything PascalCase.

**Rationale**: Principle VIII anticipates this database being absorbed into a larger
multi-system database, so `dbo` is exactly the namespace that will already be occupied.
Subdomain schemas also make 47 tables navigable and make a cross-subdomain query visually
obvious in review. The folder structure under `Domain/Entities/` mirrors the schemas one to
one, which removes a class of configuration mistake.

**Alternatives considered**: A single `SkillMatrix` schema — satisfies the qualification rule
but leaves 47 tables in one namespace. `dbo` — rejected outright as contrary to the principle's
intent.

## 3. Audit trail mechanism

**Decision**: One `AuditEntry` table in the `Evidence` schema. One row per mutating operation,
carrying entity type, entity identifier, action, acting user identifier, acting user display
name, UTC instant, reason where the operation requires one, and the before and after states as
JSON. Written by a single mediator pipeline behavior; never written by a handler; never updated
or deleted.

**Rationale**: The maintainer directed that no entity carry audit columns. A pipeline behavior
is the only placement consistent with Principle VII's rule that cross-cutting behaviour never
be repeated inside handlers, and it guarantees no mutating path can forget to audit. JSON
snapshots keep the write to a single row regardless of how many fields changed, and SQL Server
can query inside the document when an auditor asks a field-level question. The behavior obtains
the before state from the change tracker and the after state from the saved entity, so handlers
stay unaware of it.

**Before-state capture**: the behavior lives in Application, which may not reference the ORM,
while the only source of the pre-change state is the change tracker in Persistence. Application
therefore declares a narrow abstraction that returns the before and after snapshots of the
pending changes, and Persistence implements it over the change tracker. Confirmed by the
maintainer on 2026-07-28. The behavior stays a mediator pipeline behavior, as Principle VII
requires, and the layering rule of Principle II is untouched.

**Alternatives considered**: One row per changed field — rejected because a create of an entity
with forty properties would write forty rows, and the maintainer chose the snapshot form.
After-state-only snapshots — rejected because answering "what changed" would require fetching
and diffing the adjacent row. A save-changes interceptor instead of a behavior — rejected
because the acting user and the reason belong to the application request rather than to the
persistence session, and because it would move auditing out of the pipeline the constitution
names. Repositories capturing the snapshot themselves — rejected because Principle IV limits a
repository to data operations, and the obligation would have to be remembered in every new
repository.

## 4. Concurrency control

**Decision**: A row-version token on every entity except the audit trail, which is append-only
and therefore never updated. Update, deactivate, activate, and hard delete all require the
caller to supply the version it read; a mismatch resolves to `Conflict`.

**Rationale**: A silent lost update in this system is not an inconvenience, it is an incorrect
legal record that nobody notices. SQL Server's native row version is maintained by the engine,
costs nothing to maintain, and EF Core maps it as a concurrency token without provider-specific
code leaking outside `Providers/SqlServer/`.

**Alternatives considered**: Concurrency only on process entities — rejected because a catalog
change, such as shortening a skill's validity, propagates to every employee holding that skill.
No concurrency control — rejected as a compliance risk.

**Implementation detail discovered during Phase 4**: EF Core's optimistic-concurrency check
compares the database row against the *original value* the change tracker captured when the
entity was loaded — not against whatever a caller claims to have read. Because a handler always
loads the current row before mutating it, that original value is always the latest state, which
would make every conflict check trivially pass. `IWriteRepository<TEntity>` therefore gained
`SetExpectedVersion(entity, expectedRowVersion)`, implemented in `Repository<TEntity>` as
`Context.Entry(entity).Property(nameof(Entity.RowVersion)).OriginalValue = expectedRowVersion`,
which every Update, Deactivate, Activate, and hard-delete handler calls with the row version the
caller supplied before staging its change. This keeps the EF Core-specific mechanism inside
Persistence while giving handlers a provider-neutral call.

## 5. Date and time

**Decision**: Every instant is stored and returned in UTC. The backend performs no conversion.
`Plant` carries a time-zone identifier, and the presentation layer renders a record's dates in
the time zone of the plant that record belongs to.

**Rationale**: The maintainer chose UTC in the backend with local rendering in the frontend, and
chose the plant's zone rather than the viewer's as the conversion target. That combination is
what keeps a legally dated document — a DC-3 issued in Ciudad Juárez — displaying the date
printed on the paper no matter where it is read from, which the viewer's-browser-zone
alternative would not.

**Recorded consequence**: because legal dates are stored as instants rather than as dates
without time, the conversion at the edge is what protects the displayed date. The frontend
specification must therefore treat plant time zone as required data on every dated view, not as
an optional refinement.

**Alternatives considered**: Storing legal dates as dates without time — rejected by the
maintainer in favour of a single uniform instant type. A single system-wide configured zone —
rejected because it fails as soon as plants span zones, which is the stated situation.

## 6. Simulated identity

**Decision**: A configuration section defines a set of bearer tokens, each carrying a user
identifier and a list of scopes. An authentication handler validates the presented token against
that set, mocks the display name and department, and populates `ICurrentUser`. Five role bundles
— Employee, Supervisor, Evaluator, TrainingAdmin, SystemAdmin — are expressed purely as sets of
scopes. Endpoints declare required scopes through authorization policies. The application refuses
to start when the section is enabled in a production environment, and the section is excluded
from version control.

**Rationale**: The future identity provider is scope-based, so modelling roles as scope bundles
means the switch changes only where the scope list comes from. Nothing is persisted, so nothing
has to be migrated away. Mocking the profile keeps the scaffold honest: it cannot be mistaken for
a user store because it has no storage.

**Alternatives considered**: Persisting users, roles, and permissions — rejected by Principle X
as amended. No authentication at all until the identity provider arrives — rejected because the
audit trail requires an actor on every mutating operation.

## 7. Evidence file storage

**Decision**: An `IFileStorage` abstraction in the Application layer with a single
implementation in Persistence that writes to a configurable local disk or UNC root. Content is
addressed by its SHA-256 hash, which the storage implementation computes on write and the
document metadata records.

**Scope**: this feature delivers the abstraction, the implementation, and the `Document` entity.
Upload, download, and the rejection of a duplicate hash on the same record are behaviours of the
process specifications, confirmed by the maintainer on 2026-07-28, because every record that
carries evidence is a process record with no endpoint here.

**Rationale**: Principle VIII's isolation reasoning applies to file storage as much as to the
database — a move to object storage should be one implementation change. Hashing gives the
integrity link an auditor needs to assert that the stored file is the file that was uploaded.

**Alternatives considered**: Storing binaries in the database — rejected for backup size and
restore time on a system that will accumulate scanned constancias. Storing only an external URL
— rejected by the maintainer, who chose metadata plus a storage abstraction.

## 8. Official STPS catalog seed data

**Decision**: `ThematicArea` and `SpecificOccupation` are seeded reference data. Their official
code and official Spanish text are immutable through the API; only the English display label and
the active flag are editable. Seed data lives in `Persistence/Seed/` and is applied by the
maintainer as part of the manual migration step.

**Rationale**: These catalogs are defined by the STPS instrument that governs the DC-3. Editing
the official text would invalidate the constancia, which is why the constitution's language rule
carves them out as the single Spanish exception.

**Dependency**: the official catalog contents must be obtained from the STPS instrument before
the compliance catalogs are usable. The schema and endpoints do not depend on having the data.

## 9. Mexican identifier validation

**Decision**: `Curp`, `Rfc`, and `SocialSecurityNumber` are value objects in the Domain layer
with structural validation: CURP as 18 characters in the official pattern including its check
digit position, RFC as the 13-character natural-person pattern, and the social security number
as 11 digits. Validation failures surface as field-level errors in the envelope.

**Rationale**: These identifiers appear on the DC-3 and on the DC-4. A structurally invalid CURP
produces an invalid legal document, so the check belongs in the Domain where it cannot be
bypassed, not in a validator that a future code path might not run.

**Alternatives considered**: Plain strings with FluentValidation rules only — rejected because
the rule would have to be repeated in every command that touches the field.

## 10. Proficiency scale representation

**Decision**: `ProficiencyLevel` is a Domain enum with four members — `InTraining` = 1,
`Limited` = 2, `Unassisted` = 3, `Owner` = 4 — persisted as its integer value.

**Rationale**: The maintainer fixed ILUO as a non-configurable four-level scale. An enum makes
the ordering comparison intrinsic, which is what every gap and coverage rule depends on, and it
cannot drift the way a lookup table can. Persisting the integer keeps the ordering meaningful in
a database query.

## 11. Uniform catalog operation shape

**Decision**: The catalog resources expose the same seven operations with the same request and
response shapes, the same paging and filtering contract, and the same envelope. Each operation
is still an individual vertical slice per Principle III — no generic base handler is introduced.

Three resources deliberately expose fewer operations, confirmed by the maintainer on
2026-07-28: `risk-probability-levels` and `risk-impact-levels` expose only list, read, and
update, because the 5×5 matrix is fixed and any create or delete could leave it incomplete; and
`risk-thresholds` exposes list, read, and an atomic whole-set replacement, because a single-row
change can never leave the set valid. Two more, `thematic-areas` and `specific-occupations`,
expose no create and no hard delete because they are official STPS reference data.

**Rationale**: Uniformity is what makes the endpoint count tractable and the eventual task list
mechanical. Resisting a generic base class is deliberate: Principle III's value comes from every
use case being independently readable and modifiable, and catalog rules already diverge —
critical skills require a coverage requirement, official catalogs reject edits to official text,
mixed commissions enforce parity on activation.

**Alternatives considered**: A generic `CrudHandler<TEntity>` — rejected because the divergent
rules would immediately be expressed as conditionals inside a shared type, which Principle IV
forbids.

## 12. API documentation

**Decision**: The OpenAPI document generated by .NET 10's built-in support, plus checked-in
`.http` request files per catalog group for manual validation.

**Rationale**: No third-party dependency to approve, and the `.http` files leave a reproducible
validation artifact in the repository that the quickstart can point at.

**Alternatives considered**: Adding a documentation UI — rejected for this feature to keep the
dependency list at the six mandated libraries.
