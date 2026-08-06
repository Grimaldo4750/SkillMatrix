# Continuation Notes: Training Backend Foundation

**Written**: 2026-07-30, for whichever model picks up this implementation next.

**Read this file first, then `tasks.md`.** This file explains *how* to keep going and *why*
the code looks the way it does. `tasks.md` is the authoritative source of truth for *what* is
done — its checkboxes are accurate as of this writing (verified against the actual file tree,
not just trusted).

## Status snapshot

- **105 of 172 tasks complete.** Phases 1–5 fully done: Setup, Foundational (domain + EF Core +
  DI), the simulated identity scaffold (US6), the complete organizational backbone (US1), and
  Employees (US2) — full CRUD, the assignment-history transition rule, terminate, assignment
  history, controller, tests, and `people.http`.
- **Build: 0 errors. 10 pre-existing CS8625 warnings, all inside the maintainer-generated
  migration file** (`Providers/SqlServer/Migrations/20260730014354_InitialTrainingBackendFoundation.cs`,
  the `InsertData` seed calls for `RiskProbabilityLevels`/`RiskImpactLevels` passing `null` for
  `Description`). Confirmed with `dotnet build --no-incremental` and grepping every warning
  outside that one file — there are none. Migrations are maintainer-owned (Principle VIII); do
  not edit this file to silence it. `dotnet build backend\SkillMatrix.sln`
- **Tests: 86/86 passing.** `dotnet test backend\tests\SkillMatrix.Application.UnitTests\SkillMatrix.Application.UnitTests.csproj`
- **Database migration has been applied by the maintainer** (T063's stop condition is satisfied
  — confirmed 2026-07-30). The migration files exist under
  `backend/src/SkillMatrix.Persistence/Providers/SqlServer/Migrations/`.
- **Systemic validation-message bug found and retrofitted, maintainer-directed 2026-07-30**: across
  every already-built resource, `RuleFor(x => x.Code).NotEmpty().MaximumLength(32)` chains lacked
  a `.WithMessage()` per validator — `.WithMessage()` only binds to the validator it immediately
  follows, so a bare `NotEmpty()` failure was leaking FluentValidation's own default English
  sentence into the envelope, violating "translation key only, never a sentence." Retrofitted
  every validator across every resource (old and new) with explicit per-validator messages; added
  a small set of flat `validation.catalog.*` keys for structural fields that mean the same thing
  everywhere (`id`, `rowVersion`, `reason`, `pageIndex`, `pageSize`, nested-list `parentId`). See
  `contracts/envelope.md`'s new section on this. **When you add any new `RuleFor` chain, give
  every validator call in it its own `.WithMessage(...)` — do not assume one call covers the
  chain.**
- **Design gap resolved, maintainer-directed 2026-07-30**: `self:read` needed a way to resolve
  "the caller's own employee record" and there was no link between a simulated token's `UserId`
  and an `Employee.Id`. Resolved by adding an optional `EmployeeId` to `SimulatedIdentityToken` /
  `ICurrentUser` / the auth claims, plus a combined `Scopes.PeopleReadOrSelf` authorization
  policy; `EmployeesController` narrows a self-only caller to that id. See `contracts/identity.md`
  and `contracts/catalog-resources.md` for the updated contract text.
- **Nothing is committed since `1cd9155`.** Everything from T013 onward is uncommitted working
  tree changes — the user was asked and explicitly chose to keep working uncommitted rather than
  checkpoint. Run `git status` before anything destructive; re-raise the commit question if the
  tree keeps growing.
- **Next task**: `T106` — Competency catalogs, start of Phase 6 (User Story 3), the largest
  phase (28 tasks, 9 resources).

## How to verify the state before touching anything

```powershell
dotnet build backend\SkillMatrix.sln --no-incremental
dotnet test backend\tests\SkillMatrix.Application.UnitTests\SkillMatrix.Application.UnitTests.csproj
```

Both must stay clean before and after every change. This project has held a strict "0 warnings,
all tests green" bar since T001 — do not relax it.

## The pattern every catalog slice follows

`Plant` (Phase 4, first resource) is the annotated reference shape; `Area` is the reference
shape for a resource that also supports hard delete. Read
`backend/src/SkillMatrix.Application/Features/Plants/` and `.../Areas/` before writing a new
slice — copying the shape is faster and safer than re-deriving it. The shape, summarized:

- **File-per-use-case**, one public type per file (Principle V): `[UseCase]Query.cs` /
  `Command.cs`, `Handler.cs`, `Validation.cs`. Six or seven use cases per catalog resource: List,
  GetById, Create, Update, Deactivate, Activate, and — only for non-regulated resources —
  Delete.
- **`Result` record** per resource (e.g. `PlantResult`), mapped from the entity via Mapster's
  `.Adapt<T>()`. Only add an `IRegister` mapping config class (see `PlantMappingConfig.cs`) when
  a field needs unwrapping (value objects like `Rfc`/`Curp`); plain field-for-field resources
  need no mapping config at all.
- **Where each rule lives** (this is the part that is easy to get backwards):
  - *Dangling parent reference* (e.g. `AreaId` on a `CreateDepartmentCommand` pointing at a
    department that doesn't exist) → **FluentValidation `MustAsync`**, injecting the parent's
    repository into the constructor → `ValidationFailed` (400). See `CreateAreaValidation.cs`.
  - *Code/ordinal uniqueness* → **the handler**, via `ICatalogRepository<T>.CodeExistsAsync` (or
    the bespoke `OrdinalExistsAsync` added for `JobPositionLevel`) → `Conflict` (409).
  - *Already inactive / already active* → the handler, checked before touching state →
    `Conflict` (409), keys `error.catalog.recordAlreadyInactive` /
    `error.catalog.recordAlreadyActive`.
  - *Active dependents block a deactivate/delete* → the handler, via
    `IDependencyGuard.FindActiveReferencesAsync<TEntity>()` → `BusinessRuleViolation` (422) with
    the blocking references attached.
  - *Parent is inactive, blocking an activate* → the handler, by loading the parent and checking
    `IsActive` → `BusinessRuleViolation` (422), key `error.catalog.parentIsInactive`. Only
    applies to entities that have a parent — `Plant` doesn't, so `ActivatePlantHandler` skips
    this check entirely (see its doc comment).
  - *Row-version conflict* → **`IWriteRepository<T>.SetExpectedVersion(entity, rowVersion)`**,
    called before `Update`/`Remove`. This is not optional and not obvious — see "Concurrency"
    below.
- **List queries carry primitive fields directly** (`PageIndex`, `PageSize`, `Search`,
  `IsActive`, a parent-id filter, `SortBy` as a plain `string?`, `SortDescending`) — they do
  **not** wrap a shared request DTO. `SortBy` is validated with
  `Application.Common.Responses.CatalogSortFields.IsKnown` and converted with `.Parse()` inside
  the handler. This shape exists because ASP.NET Core's automatic 400 for a bad bound enum
  bypasses the response envelope; keeping sort-by as a caller-facing string sidesteps that. See
  `research.md` and `GetPlantsValidation.cs`/`GetPlantsHandler.cs`.
- **Hard delete uses `DELETE /{resource}/{id}`** with the row version in an **`If-Match`**
  header (base64), read via `Api/Common/IfMatchRowVersion.cs`. It returns `Mediator.Unit`, not a
  payload. Only non-regulated entities get this use case —
  `SkillMatrix.Domain.Common.RegulatedEntities.AllowsHardDelete(typeof(T))` is the source of
  truth for which ones.
- **Deactivate/Activate use `POST .../deactivate` and `.../activate`** with a shared
  `Api/Contracts/ReasonedRequest.cs` body (`{ reason, rowVersion }`). Commands implement
  `IReasonedCommand` so `AuditBehavior` picks up the reason automatically — nothing else needs to
  pass it through.
- **Controllers are thin**: bind → construct command/query → `sender.Send(...)` → wrap via
  `SuccessResponse`/`CreatedResponse`/`NoContentResponse` from `ApiControllerBase`. They never
  construct an error envelope themselves — every failure path is an exception, caught once in
  `Api/Middleware/ExceptionHandlingMiddleware.cs`.

## Architectural pieces added mid-flight that aren't in the original plan.md/data-model.md prose

These were real gaps discovered while implementing the first slices, not optional
embellishments. If you're implementing Phase 5+ you'll lean on all of them:

1. **`IWriteRepository<T>.SetExpectedVersion(TEntity, byte[])`** — EF Core's optimistic
   concurrency check compares the database row against the change tracker's *original* value,
   which is always fresh because handlers always load the row right before mutating it. Without
   this call, a row-version conflict can never actually be detected. Implemented in
   `Repository<T>` as `Context.Entry(entity).Property(nameof(Entity.RowVersion)).OriginalValue =
   expectedRowVersion`. Call it on every Update/Deactivate/Activate/Delete, right after loading
   the entity and right before mutating it.
2. **`CreatedOn` stamping** — nothing calls `Entity.StampCreation()` directly. It happens inside
   `AuditSnapshotSource.CapturePendingChanges(DateTimeOffset occurredOn)`, which stamps every
   newly-`Added` tracked entity with the same instant the audit entry gets, right before
   building the snapshot. This is why `IAuditSnapshotSource.CapturePendingChanges` takes a
   `DateTimeOffset` parameter — don't "simplify" that signature back to parameterless.
3. **`Mediator.ICommand` (bare, no type parameter) is an unrelated marker interface** — it does
   *not* relate to `ICommand<TResponse>`. The check that actually matches our commands is
   `message is IBaseCommand`. This was a real, silent bug (`AuditBehavior`/`TransactionBehavior`
   both checked the wrong type, so nothing was ever audited or committed) caught only because
   unit tests exercised the actual pipeline behavior, not just its shape. If you add a new
   pipeline behavior that branches on command-vs-query, use `IBaseCommand`.
4. **`ValidationContext<T>` must be constructed fresh per validator**, never shared across a
   loop of multiple `IValidator<T>` instances for the same message —
   `ValidationBehavior.Handle` creates one per iteration. A shared context leaks one validator's
   failures into the next one's result (confirmed by a failing test before the fix).
5. **`HasData` seed rows need fixed, hand-picked GUIDs**, never `Guid.CreateVersion7()` called at
   model-configuration time — EF compares seed data by value across migrations, so a
   freshly-generated id on every design-time build looks like changed data forever after. See
   `Persistence/Seed/RiskScaleSeedData.cs` for the fixed-GUID pattern (`00000000-0000-0000-000N-00000000000M`).
6. **`Application.Common.Responses.CatalogListRequest` was deleted.** It existed briefly (an
   early T036 artifact) before the list-query shape above replaced it. If you see it referenced
   in an old note, it's gone — don't recreate it.
7. **The `SimulatedTokenAuthenticationHandler` writes the response envelope directly** for 401/403
   (`HandleChallengeAsync`/`HandleForbiddenAsync`), because auth failures happen before the
   mediator pipeline or the exception middleware ever run. If the shape of `Envelope<T>` changes,
   update the serializer options there too (currently a local `JsonSerializerOptions` with
   camelCase, kept independent from `ExceptionHandlingMiddleware`'s copy — consider whether that
   duplication is worth centralizing when you next touch either file).
8. **`ApiBehaviorOptions.SuppressModelStateInvalidFilter = true`** is set in `Program.cs`
   specifically so a malformed JSON body (e.g. an unrecognized enum string, which Phase 6's
   `ProficiencyLevel` fields will introduce) doesn't short-circuit to ASP.NET Core's own
   ProblemDetails 400 before reaching the envelope. Don't remove it.

## Constitution amendments already applied (v2.0.0 → v4.1.0)

Read `.specify/memory/constitution.md`'s Sync Impact Report at the top before assuming a
principle says what you remember — it was amended twice during this feature (identity scaffold
+ language, then audit-trail-as-single-table + hard-delete carve-out + UTC dates), both times at
the maintainer's explicit direction. `spec.md`'s **Confirmed Decisions** table has the full
question/answer history — 30 rounds, every one answered before code was written, per Principle I.

## What's next: Phase 6 (T106–T133), Competency — the largest phase, 28 tasks, 9 resources

- Includes the `ILUO`/`ProficiencyLevel` enum surfacing in request contracts, which is exactly
  the case `SuppressModelStateInvalidFilter` (`Program.cs`) was set up for. Send it as a plain
  string on the wire and parse it in the handler/validator, the same way `SortBy` is handled —
  don't bind it as a native enum parameter.
- `Skill` creation with `isCritical: true` requires at least one `SkillCoverageRequirement` in
  the *same request* (FR-032) — this is a cross-aggregate rule the handler enforces by accepting
  the coverage requirements inline on `CreateSkillCommand`, not a separate follow-up call.
- `Course` requires `durationHours > 0`, an active `ThematicAreaId`, and an active
  `SpecificOccupationId` — all three are mandatory because the DC-3 constancia requires them.
  Thematic areas / specific occupations are Phase 7 catalogs seeded empty (see
  `Persistence/Seed/OfficialCatalogs/README.md` if it exists) — Course's validator only needs
  existence + active-state checks against those repositories, not their content.
- `TrainingAgent`: `Internal` requires `EmployeeId` and forbids the four external fields;
  `External` requires all four and forbids `EmployeeId` — same shape as `MixedCommissionMember`'s
  represented-side rule, conditional-required via FluentValidation `.When()`.
- See `contracts/catalog-resources.md` for the exact body-field shape of every one of the nine
  resources — it was written by the previous session specifically to remove ambiguity here.

After Phase 6: Phase 7 (STPS compliance — official catalogs are seeded *empty*, do not invent
their content), Phase 8 (Risk — the 5×5 scales are `HasData`-seeded and now expose only
list/read/update, no create/delete, per a maintainer-directed spec correction), Phase 9 (Polish
— constitutional compliance sweep, SC-007/SC-010 verification tasks T171/T172 were added during
`/speckit-analyze` and are not in the original tasks-template shape).

## Housekeeping the next session should do early

1. Re-run the two verification commands above before trusting this document's "0/0, 86/86"
   claim — it could be stale by the time you read it.
2. The tree has been uncommitted since before Phase 5 and the user chose to keep it that way as
   of 2026-07-30 — don't assume that preference still holds if a lot more has piled up since.
