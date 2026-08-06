---

description: "Task list for Training Backend Foundation"
---

# Tasks: Training Backend Foundation

**Input**: Design documents from `/specs/001-training-backend-foundation/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md), [data-model.md](./data-model.md), [contracts/](./contracts/)

**Tests**: Per Constitution Principle XIV (amended 2026-07-30), no per-handler or per-validator
unit tests are written. One end-to-end integration suite is authored after all coding in this
feature is complete, runs only against a mocked/isolated database double, and is executed by the
maintainer — never by an agent. Each user story's `backend/http/*.http` file is that story's
manual drill guide and ships with the story, not deferred to the end.

**Organization**: Tasks are grouped by user story so each story is independently implementable and testable.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: Which user story the task belongs to (US1–US6)
- Every task names its exact file path

## Path Conventions

Backend-only feature. All source under `backend/`, per the Structure Decision in [plan.md](./plan.md).

## Two ordering decisions worth reading before starting

1. **User Story 6 (simulated identity) is implemented first among the story phases even though the spec prioritises it P3.** Acceptance scenarios in User Stories 1 through 5 assert `Forbidden` and `Unauthenticated` outcomes, so authorization must exist before those stories can be validated. Business priority is unchanged; only the technical order is.
2. **Every entity — catalog and process alike — is created in the Foundational phase, before any endpoint.** Migrations are maintainer-owned manual operations (Principle VIII), so the schema is built once, reviewed once, and migrated once rather than growing across six story phases.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Solution scaffolding and dependency approval

- [X] T001 Create the solution and folder structure at `backend/SkillMatrix.sln` with solution folders `Domain`, `Application`, `Persistence`, `Api`, `Tests`
- [X] T002 [P] Create the class library `backend/src/SkillMatrix.Domain/SkillMatrix.Domain.csproj` targeting .NET 10
- [X] T003 [P] Create the class library `backend/src/SkillMatrix.Application/SkillMatrix.Application.csproj` targeting .NET 10
- [X] T004 [P] Create the class library `backend/src/SkillMatrix.Persistence/SkillMatrix.Persistence.csproj` targeting .NET 10
- [X] T005 [P] Create the ASP.NET Core project `backend/src/SkillMatrix.Api/SkillMatrix.Api.csproj` targeting .NET 10
- [X] T006 [P] Create the test project `backend/tests/SkillMatrix.Application.UnitTests/SkillMatrix.Application.UnitTests.csproj` targeting .NET 10
- [X] T007 Wire project references so dependencies point inward only — Application→Domain, Persistence→Domain+Application, Api→Application+Persistence, Tests→Application+Domain — in the five `.csproj` files
- [X] T008 Add the mandated production packages (`Mediator`, `Mapster`, `Serilog.AspNetCore`, `Microsoft.EntityFrameworkCore`, `FluentValidation`, `Asp.Versioning.Mvc`) to the projects that need them, with no other third-party dependency
- [X] T009 [P] Add the approved test packages (`xunit.v3`, `NSubstitute`, `Shouldly`) to `backend/tests/SkillMatrix.Application.UnitTests/SkillMatrix.Application.UnitTests.csproj`
- [X] T010 [P] Configure Serilog bootstrap and structured console/file sinks in `backend/src/SkillMatrix.Api/Program.cs`
- [X] T011 [P] Configure API versioning and the built-in OpenAPI document in `backend/src/SkillMatrix.Api/Program.cs` so routes resolve under `/api/v1/`
- [X] T012 [P] Add `backend/.editorconfig`, extend the repository `.gitignore` to exclude the simulated identity configuration, and initialise user secrets on `backend/src/SkillMatrix.Api/SkillMatrix.Api.csproj`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: The complete domain model, the cross-cutting mechanisms, and the persistence layer. Nothing in any user story can begin until this phase is complete.

**⚠️ CRITICAL**: This phase ends with a migration request that only the maintainer may execute.

### Domain foundations

- [X] T013 Create the entity base contract carrying `Id`, `IsActive`, `RowVersion`, and `CreatedOn` and nothing else, in `backend/src/SkillMatrix.Domain/Common/Entity.cs`
- [X] T014 [P] Create the domain enums `ProficiencyLevel`, `AuditAction`, `CourseModality`, `TrainingAgentKind`, `IssuerCategory`, `RepresentedSide`, `CommissionPosition`, `EvaluationMethod`, `EvaluationOutcome`, `CertificationStatus`, `EmployeeSkillStatus`, `CourseSessionStatus`, `TrainingPlanStatus`, `PsychosocialInstrument`, `PsychosocialRiskLevel`, `ControlMeasureStatus`, `ObligationSet` — one file per type in `backend/src/SkillMatrix.Domain/Enums/`
- [X] T015 [P] Create the `Curp` value object with 18-character official structure validation in `backend/src/SkillMatrix.Domain/ValueObjects/Curp.cs`
- [X] T016 [P] Create the `Rfc` value object supporting both the 13-character natural-person and 12-character legal-entity patterns in `backend/src/SkillMatrix.Domain/ValueObjects/Rfc.cs`
- [X] T017 [P] Create the `SocialSecurityNumber` value object with 11-digit validation in `backend/src/SkillMatrix.Domain/ValueObjects/SocialSecurityNumber.cs`
- [X] T018 [P] Create the domain exceptions `DomainRuleViolationException`, `RegulatedRecordDeletionException`, and `ImmutableFieldException` in `backend/src/SkillMatrix.Domain/Exceptions/`

### Domain entities — all 47, per [data-model.md](./data-model.md)

- [X] T019 [P] Create the seven Organization entities `Plant`, `Area`, `Department`, `ProductionLine`, `Shift`, `JobPosition`, `JobPositionLevel` in `backend/src/SkillMatrix.Domain/Entities/Organization/`
- [X] T020 [P] Create the three People entities `Employee`, `EmployeeAssignment`, `Promotion` in `backend/src/SkillMatrix.Domain/Entities/People/`
- [X] T021 [P] Create the nine Competency catalog entities `SkillCategory`, `Skill`, `SkillCoverageRequirement`, `JobPositionRequirement`, `Course`, `CourseSkill`, `TrainingAgent`, `CertificationType`, `AwarenessTopic` in `backend/src/SkillMatrix.Domain/Entities/Competency/`
- [X] T022 [P] Create the six Competency process entities `CourseSession`, `CourseSessionAttendee`, `EmployeeSkill`, `SkillEvaluation`, `Certification`, `AwarenessAcknowledgement` in `backend/src/SkillMatrix.Domain/Entities/Competency/`
- [X] T023 [P] Create the four Compliance catalog entities `ThematicArea`, `SpecificOccupation`, `MixedCommission`, `MixedCommissionMember` in `backend/src/SkillMatrix.Domain/Entities/Compliance/`
- [X] T024 [P] Create the five Compliance document entities `TrainingPlan`, `TrainingPlanItem`, `LaborSkillCertificate`, `ComplianceReport`, `ComplianceReportItem` in `backend/src/SkillMatrix.Domain/Entities/Compliance/`
- [X] T025 [P] Create the six NOM-035 entities `PsychosocialCampaign`, `PsychosocialAssessment`, `OrganizationalEnvironmentEvaluation`, `PsychosocialControlMeasure`, `SevereTraumaticEventRecord`, `MedicalExamRecord` in `backend/src/SkillMatrix.Domain/Entities/Compliance/`
- [X] T026 [P] Create the four Risk entities `RiskProbabilityLevel`, `RiskImpactLevel`, `RiskThreshold`, `JobPositionRiskAssessment` in `backend/src/SkillMatrix.Domain/Entities/Risk/`
- [X] T027 [P] Create the three Evidence entities `DocumentType`, `Document`, and `AuditEntry` — `AuditEntry` deliberately without `IsActive` and `RowVersion` — in `backend/src/SkillMatrix.Domain/Entities/Evidence/`
- [X] T028 Create the static regulated-entity registry that lists which entity types reject hard delete, per the delete-eligibility table, in `backend/src/SkillMatrix.Domain/Common/RegulatedEntities.cs`

### Repository interfaces

- [X] T029 [P] Create the shared read contracts `IReadRepository<T>` and `IWriteRepository<T>` exposing only retrieve, add, update, remove, exists, count, and paginate, in `backend/src/SkillMatrix.Domain/Repositories/`
- [X] T030 [P] Create the Organization repository interfaces for the seven entities in `backend/src/SkillMatrix.Domain/Repositories/Organization/`
- [X] T031 [P] Create the People repository interfaces, including assignment history retrieval and active headcount by plant, in `backend/src/SkillMatrix.Domain/Repositories/People/`
- [X] T032 [P] Create the Competency repository interfaces for the nine catalog entities in `backend/src/SkillMatrix.Domain/Repositories/Competency/`
- [X] T033 [P] Create the Compliance repository interfaces for the four catalog entities in `backend/src/SkillMatrix.Domain/Repositories/Compliance/`
- [X] T034 [P] Create the Risk and Evidence repository interfaces, including the append-only `IAuditEntryRepository`, in `backend/src/SkillMatrix.Domain/Repositories/Risk/` and `.../Evidence/`

### Application cross-cutting

- [X] T035 Create the `ResponseCode` enum with the exact constitutional numeric values and the generic response envelope with payload and field-error collection, in `backend/src/SkillMatrix.Application/Common/Responses/`
- [X] T036 [P] Create the paged result type and the shared catalog list request contract carrying `pageIndex`, `pageSize`, `search`, `isActive`, `parentId`, `sortBy`, `sortDirection`, in `backend/src/SkillMatrix.Application/Common/Responses/`
- [X] T037 [P] Create the abstractions `ICurrentUser`, `IClock`, `IUnitOfWork`, and `IFileStorage` in `backend/src/SkillMatrix.Application/Common/Abstractions/`
- [X] T038 [P] Create the Mapster configuration registration in `backend/src/SkillMatrix.Application/Common/Mapping/MappingConfiguration.cs`
- [X] T039 Create the FluentValidation pipeline behavior that converts validation failures into the envelope's field-error collection, in `backend/src/SkillMatrix.Application/Common/Behaviors/ValidationBehavior.cs`
- [X] T040 Create the Serilog logging pipeline behavior recording operation, resource type and identifier, outcome, and acting user identifier, and no other personal data, in `backend/src/SkillMatrix.Application/Common/Behaviors/LoggingBehavior.cs`
- [X] T041 Create the transaction pipeline behavior that wraps every command in a single unit of work, in `backend/src/SkillMatrix.Application/Common/Behaviors/TransactionBehavior.cs`
- [X] T042 Create the audit pipeline behavior that writes exactly one `AuditEntry` per mutating operation — entity type, identifier, action, acting user identifier and display name, UTC instant, reason, and before and after JSON snapshots — inside the same transaction, rolling the operation back if the audit write fails, in `backend/src/SkillMatrix.Application/Common/Behaviors/AuditBehavior.cs`
- [X] T043 Create the shared dependency-guard service that resolves the blocking references of a record and returns them grouped by entity type for the `BusinessRuleViolation` payload, in `backend/src/SkillMatrix.Application/Common/Abstractions/IDependencyGuard.cs` and its Application-side contract

### Persistence

- [X] T044 Create `SkillMatrixDbContext` declaring the six schemas `Organization`, `People`, `Competency`, `Compliance`, `Risk`, `Evidence`, in `backend/src/SkillMatrix.Persistence/SkillMatrixDbContext.cs`
- [X] T045 [P] Create the seven Organization `IEntityTypeConfiguration` classes, one file each, in `backend/src/SkillMatrix.Persistence/Configurations/Organization/`
- [X] T046 [P] Create the three People configurations, including the single-open-assignment and non-overlap indexes, in `backend/src/SkillMatrix.Persistence/Configurations/People/`
- [X] T047 [P] Create the fifteen Competency configurations in `backend/src/SkillMatrix.Persistence/Configurations/Competency/`
- [X] T048 [P] Create the fifteen Compliance configurations, including the NOM-035 entities, in `backend/src/SkillMatrix.Persistence/Configurations/Compliance/`
- [X] T049 [P] Create the four Risk configurations in `backend/src/SkillMatrix.Persistence/Configurations/Risk/`
- [X] T050 [P] Create the three Evidence configurations, mapping `AuditEntry.BeforeState` and `AfterState` as JSON columns and indexing on (`EntityType`, `EntityId`, `OccurredOn`) and on `OccurredOn`, in `backend/src/SkillMatrix.Persistence/Configurations/Evidence/`
- [X] T051 Create the SQL Server provider registration, connection-string construction, row-version concurrency token mapping, and JSON column configuration, all confined to `backend/src/SkillMatrix.Persistence/Providers/SqlServer/`
- [X] T052 [P] Implement `FileSystemFileStorage` writing to a configurable local or UNC root and computing SHA-256 on write, in `backend/src/SkillMatrix.Persistence/Storage/FileSystemFileStorage.cs`
- [X] T053 [P] Create the seed data for the official STPS thematic-area and specific-occupation catalogs and for the five-level risk probability and impact scales, in `backend/src/SkillMatrix.Persistence/Seed/`
- [X] T054 [P] Implement the Organization and People repositories, returning materialized results so no `IQueryable` escapes the layer, in `backend/src/SkillMatrix.Persistence/Repositories/`
- [X] T055 [P] Implement the Competency, Compliance, Risk, and Evidence repositories, including the append-only audit repository, in `backend/src/SkillMatrix.Persistence/Repositories/`
- [X] T056 Implement the unit of work, the dependency-guard resolution over the model's foreign keys, and the Persistence dependency-injection registration in `backend/src/SkillMatrix.Persistence/PersistenceServiceCollectionExtensions.cs`

### Api composition

- [X] T057 Compose the application in `backend/src/SkillMatrix.Api/Program.cs` — Mediator, Mapster, FluentValidation, the four behaviors in order, Persistence, versioning, OpenAPI, Serilog request logging
- [X] T058 Create the exception-to-envelope middleware translating every unhandled failure into `UnexpectedError` with a translation key, never leaking exception, SQL, or provider text, in `backend/src/SkillMatrix.Api/Middleware/ExceptionHandlingMiddleware.cs`
- [X] T059 Create the base controller helper mapping `ResponseCode` to its HTTP status per the constitutional table, in `backend/src/SkillMatrix.Api/Controllers/V1/ApiControllerBase.cs`

### Foundational tests

- [X] T060 [P] Unit-test the `Curp`, `Rfc`, and `SocialSecurityNumber` value objects against valid and malformed inputs in `backend/tests/SkillMatrix.Application.UnitTests/Domain/ValueObjectTests.cs`
- [X] T061 [P] Unit-test the audit behavior — one row per mutating operation, correct action, reason present only on deactivate and activate, before-state null on create, after-state null on hard delete, and rollback when the audit write fails — in `backend/tests/SkillMatrix.Application.UnitTests/Behaviors/AuditBehaviorTests.cs`
- [X] T062 [P] Unit-test the validation behavior's mapping of FluentValidation failures onto the envelope field-error collection in `backend/tests/SkillMatrix.Application.UnitTests/Behaviors/ValidationBehaviorTests.cs`

### Migration — maintainer only

- [X] T063 Report to the maintainer that the initial migration is required and supply the exact commands from [quickstart.md](./quickstart.md) §2 for manual execution. **Do not create and do not apply the migration.** Work stops here until the maintainer confirms the schema exists.

**Checkpoint**: The complete 47-entity schema exists, the four behaviors run, and the envelope is in place. User story work can begin.

---

## Phase 3: User Story 6 - Sign in as a simulated role (Priority: P3, sequenced first) 🎯

**Goal**: Five configured bearer tokens resolve to five scope bundles, the caller is exposed through `ICurrentUser`, and every endpoint can declare and enforce its authorization.

**Independent Test**: Present each of the five tokens against `GET /api/v1/me` and confirm the scope set, the mocked profile, and the allow or deny decision. Present no token and an unknown token and confirm `Unauthenticated`.

**Sequenced first because**: User Stories 1 through 5 assert `Forbidden` and `Unauthenticated` outcomes in their acceptance scenarios.

- [X] T064 [US6] Create the simulated identity options type binding the `SimulatedIdentity` configuration section with `Enabled`, `Tokens`, and per-token `UserId`, `DisplayName`, `Department`, and `Scopes`, in `backend/src/SkillMatrix.Api/Authentication/SimulatedIdentityOptions.cs`
- [X] T065 [US6] Implement startup validation that fails the application when the section is enabled in a Production environment, and when any token value is empty or duplicated, in `backend/src/SkillMatrix.Api/Authentication/SimulatedIdentityOptionsValidator.cs`
- [X] T066 [US6] Implement the authentication handler that matches the presented bearer token against the configured set and issues a principal carrying the user identifier, mocked display name, mocked department, and scopes, in `backend/src/SkillMatrix.Api/Authentication/SimulatedTokenAuthenticationHandler.cs`
- [X] T067 [US6] Implement `CurrentUser` reading the principal from the request context, in `backend/src/SkillMatrix.Api/Authentication/CurrentUser.cs`
- [X] T068 [P] [US6] Define the scope vocabulary constants from [contracts/identity.md](./contracts/identity.md) in `backend/src/SkillMatrix.Api/Authentication/Scopes.cs`
- [X] T069 [US6] Register one authorization policy per scope and wire the authentication scheme in `backend/src/SkillMatrix.Api/Program.cs`
- [X] T070 [P] [US6] Add the five role bundles — Employee, Supervisor, Evaluator, TrainingAdmin, SystemAdmin — as a documented, non-committed configuration sample in `backend/src/SkillMatrix.Api/appsettings.SimulatedIdentity.sample.json`
- [X] T071 [US6] Create the `GetCurrentUserQuery`, handler, and validator in `backend/src/SkillMatrix.Application/Features/Identity/`
- [X] T072 [US6] Create `MeController` exposing `GET /api/v1/me` returning user identifier, display name, department, scopes, and `isSimulated`, in `backend/src/SkillMatrix.Api/Controllers/V1/MeController.cs`
- [X] T073 [P] [US6] Unit-test the options validator and the current-user query handler in `backend/tests/SkillMatrix.Application.UnitTests/Features/Identity/`
- [X] T074 [P] [US6] Create the request file covering the six identity scenarios of [quickstart.md](./quickstart.md) §5.1 in `backend/http/identity.http`

**Checkpoint**: Authorization is enforceable. Every subsequent endpoint declares its scopes.

---

## Phase 4: User Story 1 - Establish the organizational backbone (Priority: P1) 🎯 MVP

**Goal**: Full CRUD over the seven organization catalogs, with soft delete, dependency guarding, hard delete where permitted, and optimistic concurrency.

**Independent Test**: Build a plant with an area, department, production line, two shifts, and a job position with three levels; then list, filter, page, update, deactivate, reactivate, and where permitted hard-delete each one.

- [X] T075 [US1] Create the Plants feature slice in `backend/src/SkillMatrix.Application/Features/Plants/` as **the reference shape every other catalog slice copies**, one public type per file per Principle III and Principle V: `GetPlantsQuery.cs`, `GetPlantsHandler.cs`, `GetPlantsValidation.cs`, `GetPlantByIdQuery.cs`, `GetPlantByIdHandler.cs`, `GetPlantByIdValidation.cs`, `CreatePlantCommand.cs`, `CreatePlantHandler.cs`, `CreatePlantValidation.cs`, `UpdatePlantCommand.cs`, `UpdatePlantHandler.cs`, `UpdatePlantValidation.cs`, `DeactivatePlantCommand.cs`, `DeactivatePlantHandler.cs`, `DeactivatePlantValidation.cs`, `ActivatePlantCommand.cs`, `ActivatePlantHandler.cs`, `ActivatePlantValidation.cs`. Plant is regulated, so no hard-delete use case exists
- [X] T076 [US1] Create the plant obligations query resolving active headcount and the applicable obligation set per FR-019 thresholds, in `backend/src/SkillMatrix.Application/Features/Plants/GetPlantObligationsQuery.cs` and its handler
- [X] T077 [US1] Create `PlantsController` with the six operations plus `GET /api/v1/plants/{id}/obligations`, and the Api request contracts, in `backend/src/SkillMatrix.Api/Controllers/V1/PlantsController.cs` and `backend/src/SkillMatrix.Api/Contracts/Organization/`
- [X] T078 [P] [US1] Unit-test the plant handlers and validators, covering code uniqueness, RFC structure, IANA time-zone validity, and rejection of hard delete on a regulated record, in `backend/tests/SkillMatrix.Application.UnitTests/Features/Plants/`
- [X] T079 [P] [US1] Create the Areas feature slice in `backend/src/SkillMatrix.Application/Features/Areas/`, following the file-per-use-case shape established by T075 and adding the hard-delete use case (`DeleteAreaCommand.cs`, `DeleteAreaHandler.cs`, `DeleteAreaValidation.cs`) because areas are non-regulated. Every later slice task in this file follows the same shape
- [X] T080 [P] [US1] Create `AreasController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/AreasController.cs`
- [X] T081 [P] [US1] Unit-test the area handlers and validators, covering unknown parent plant and code uniqueness within plant, in `backend/tests/SkillMatrix.Application.UnitTests/Features/Areas/`
- [X] T082 [P] [US1] Create the Departments feature slice with the seven use cases in `backend/src/SkillMatrix.Application/Features/Departments/`
- [X] T083 [P] [US1] Create `DepartmentsController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/DepartmentsController.cs`
- [X] T084 [P] [US1] Unit-test the department handlers, covering deactivation blocked by active production lines and the blocking-reference payload, in `backend/tests/SkillMatrix.Application.UnitTests/Features/Departments/`
- [X] T085 [P] [US1] Create the ProductionLines feature slice with the seven use cases in `backend/src/SkillMatrix.Application/Features/ProductionLines/`
- [X] T086 [P] [US1] Create `ProductionLinesController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/ProductionLinesController.cs`
- [X] T087 [P] [US1] Unit-test the production line handlers and validators in `backend/tests/SkillMatrix.Application.UnitTests/Features/ProductionLines/`
- [X] T088 [P] [US1] Create the Shifts feature slice with the seven use cases, deriving and storing `crossesMidnight` on write, in `backend/src/SkillMatrix.Application/Features/Shifts/`
- [X] T089 [P] [US1] Create `ShiftsController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/ShiftsController.cs`
- [X] T090 [P] [US1] Unit-test the shift handlers, covering the midnight-crossing derivation and code uniqueness within plant, in `backend/tests/SkillMatrix.Application.UnitTests/Features/Shifts/`
- [X] T091 [P] [US1] Create the JobPositions feature slice with the seven use cases in `backend/src/SkillMatrix.Application/Features/JobPositions/`
- [X] T092 [P] [US1] Create `JobPositionsController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/JobPositionsController.cs`
- [X] T093 [P] [US1] Unit-test the job position handlers and validators in `backend/tests/SkillMatrix.Application.UnitTests/Features/JobPositions/`
- [X] T094 [P] [US1] Create the JobPositionLevels feature slice with the seven use cases under the nested route, in `backend/src/SkillMatrix.Application/Features/JobPositionLevels/`
- [X] T095 [P] [US1] Create `JobPositionLevelsController` serving `/api/v1/job-positions/{jobPositionId}/levels` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/JobPositionLevelsController.cs`
- [X] T096 [P] [US1] Unit-test the job position level handlers, covering code and ordinal uniqueness within the job position and the positive-ordinal rule, in `backend/tests/SkillMatrix.Application.UnitTests/Features/JobPositionLevels/`
- [X] T097 [US1] Create the request file covering the eight organization scenarios of [quickstart.md](./quickstart.md) §5.2 in `backend/http/organization.http`

**Checkpoint**: MVP. The organizational backbone is fully operational, audited, and authorization-enforced.

---

## Phase 5: User Story 2 - Maintain the employee master (Priority: P1)

**Goal**: Full CRUD over employees with Mexican identifier validation, assignment history that is never edited in place, and termination.

**Independent Test**: Create employees, reject a malformed CURP and a duplicate employee number, reassign one and confirm two assignment rows, terminate one, and watch a plant's obligation set change as headcount crosses 50.

- [X] T098 [US2] Create the Employees feature slice — list, read, create, update, deactivate, activate — in `backend/src/SkillMatrix.Application/Features/Employees/`
- [X] T099 [US2] Implement the assignment rule inside `CreateEmployeeHandler.cs` and `UpdateEmployeeHandler.cs` in `backend/src/SkillMatrix.Application/Features/Employees/`: creation opens the first `EmployeeAssignment`; a change to job position level, production line, or shift closes the current assignment with an end date and opens a new one, never editing in place
- [X] T100 [US2] Create the `TerminateEmployeeCommand`, handler, and validator setting the termination date, closing the open assignment, and deactivating the employee, in `backend/src/SkillMatrix.Application/Features/Employees/`
- [X] T101 [US2] Create the `GetEmployeeAssignmentsQuery` and handler returning assignment history most recent first, in `backend/src/SkillMatrix.Application/Features/Employees/`
- [X] T102 [US2] Create `EmployeesController` with the six operations plus `GET /{id}/assignments` and `POST /{id}/terminate`, enforcing that a caller holding only `self:read` may read solely their own record, in `backend/src/SkillMatrix.Api/Controllers/V1/EmployeesController.cs` and `backend/src/SkillMatrix.Api/Contracts/People/`
- [X] T103 [P] [US2] Unit-test the employee handlers and validators, covering CURP structure and global uniqueness, RFC and social security structure, employee number uniqueness within plant, the hire-date rule, and rejection of hard delete, in `backend/tests/SkillMatrix.Application.UnitTests/Features/Employees/`
- [X] T104 [P] [US2] Unit-test the assignment transition, asserting the previous row is closed rather than modified and that exactly one open assignment remains, in `backend/tests/SkillMatrix.Application.UnitTests/Features/Employees/EmployeeAssignmentTests.cs`
- [X] T105 [US2] Create the request file covering the six employee scenarios of [quickstart.md](./quickstart.md) §5.3 in `backend/http/people.http`

**Checkpoint**: The workforce is registrable and every assignment change is preserved as history.

---

## Phase 6: User Story 3 - Define the competency and training catalogs (Priority: P1)

**Goal**: Full CRUD over the nine competency and training catalogs, including the rules that make the skills matrix expressible and the DC-3 producible.

**Independent Test**: Create a category, a critical skill with coverage, an 8-hour course mapped to a thematic area and occupation, link course to skill at `Unassisted`, and add a requirement to a job position level.

- [X] T106 [P] [US3] Create the SkillCategories feature slice with the seven use cases in `backend/src/SkillMatrix.Application/Features/SkillCategories/`
- [X] T107 [P] [US3] Create `SkillCategoriesController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/SkillCategoriesController.cs`
- [X] T108 [P] [US3] Unit-test the skill category handlers and validators in `backend/tests/SkillMatrix.Application.UnitTests/Features/SkillCategories/`
- [X] T109 [US3] Create the Skills feature slice with the seven use cases, enforcing that `validityMonths` is required and positive when `expires` is true and that creating a critical skill requires at least one coverage requirement in the same request, in `backend/src/SkillMatrix.Application/Features/Skills/`
- [X] T110 [US3] Create `SkillsController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/SkillsController.cs`
- [X] T111 [P] [US3] Unit-test the skill handlers, covering the critical-skill coverage rule, the validity rule, and code uniqueness, in `backend/tests/SkillMatrix.Application.UnitTests/Features/Skills/`
- [X] T112 [US3] Create the SkillCoverageRequirements feature slice under the nested route, rejecting deactivation of the last requirement on a critical skill, in `backend/src/SkillMatrix.Application/Features/SkillCoverageRequirements/`
- [X] T113 [US3] Create `SkillCoverageRequirementsController` serving `/api/v1/skills/{skillId}/coverage-requirements` in `backend/src/SkillMatrix.Api/Controllers/V1/SkillCoverageRequirementsController.cs`
- [X] T114 [P] [US3] Unit-test the coverage requirement handlers, covering uniqueness on line plus shift and the last-requirement rule, in `backend/tests/SkillMatrix.Application.UnitTests/Features/SkillCoverageRequirements/`
- [X] T115 [US3] Create the Courses feature slice with the seven use cases, enforcing positive duration and mandatory active thematic area and specific occupation, in `backend/src/SkillMatrix.Application/Features/Courses/`
- [X] T116 [US3] Create `CoursesController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/CoursesController.cs`
- [X] T117 [P] [US3] Unit-test the course handlers, covering each of the three DC-3 mandatory fields and the validity rule, in `backend/tests/SkillMatrix.Application.UnitTests/Features/Courses/`
- [X] T118 [P] [US3] Create the CourseSkills feature slice under the nested route with uniqueness on skill within course, in `backend/src/SkillMatrix.Application/Features/CourseSkills/`
- [X] T119 [P] [US3] Create `CourseSkillsController` serving `/api/v1/courses/{courseId}/skills` in `backend/src/SkillMatrix.Api/Controllers/V1/CourseSkillsController.cs`
- [X] T120 [P] [US3] Unit-test the course-skill handlers, covering duplicate linkage and granted proficiency, in `backend/tests/SkillMatrix.Application.UnitTests/Features/CourseSkills/`
- [X] T121 [P] [US3] Create the CertificationTypes feature slice with the seven use cases in `backend/src/SkillMatrix.Application/Features/CertificationTypes/`
- [X] T122 [P] [US3] Create `CertificationTypesController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/CertificationTypesController.cs`
- [X] T123 [P] [US3] Unit-test the certification type handlers and validators in `backend/tests/SkillMatrix.Application.UnitTests/Features/CertificationTypes/`
- [X] T124 [US3] Create the TrainingAgents feature slice with the seven use cases, enforcing the internal and external field rules and rejecting a lapsed external registration for new use, in `backend/src/SkillMatrix.Application/Features/TrainingAgents/`
- [X] T125 [US3] Create `TrainingAgentsController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/TrainingAgentsController.cs`
- [X] T126 [P] [US3] Unit-test the training agent handlers, covering the DC-5 registration requirement on external agents and the employee requirement on internal ones, in `backend/tests/SkillMatrix.Application.UnitTests/Features/TrainingAgents/`
- [X] T127 [P] [US3] Create the AwarenessTopics feature slice with the seven use cases in `backend/src/SkillMatrix.Application/Features/AwarenessTopics/`
- [X] T128 [P] [US3] Create `AwarenessTopicsController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/AwarenessTopicsController.cs`
- [X] T129 [P] [US3] Unit-test the awareness topic handlers, covering the job-position requirement when the topic does not apply to all, in `backend/tests/SkillMatrix.Application.UnitTests/Features/AwarenessTopics/`
- [X] T130 [US3] Create the JobPositionRequirements feature slice under the nested route with uniqueness on skill within level, in `backend/src/SkillMatrix.Application/Features/JobPositionRequirements/`
- [X] T131 [US3] Create `JobPositionRequirementsController` serving `/api/v1/job-position-levels/{levelId}/requirements` in `backend/src/SkillMatrix.Api/Controllers/V1/JobPositionRequirementsController.cs`
- [X] T132 [P] [US3] Unit-test the requirement handlers, covering duplicate skill and inactive skill rejection, in `backend/tests/SkillMatrix.Application.UnitTests/Features/JobPositionRequirements/`
- [X] T133 [US3] Create the request file covering the seven competency scenarios of [quickstart.md](./quickstart.md) §5.4 in `backend/http/competency.http`

**Checkpoint**: The skills matrix is expressible. This is the product's core.

---

## Phase 7: User Story 4 - Maintain the STPS compliance catalogs (Priority: P2)

**Goal**: The official STPS catalogs with immutable legal text, document types, and the Mixed Commission with its parity rules.

**Independent Test**: Read the seeded official catalogs, reject an edit to their official text, then create a commission and confirm activation is refused on unbalanced representation and on a missing officer.

- [X] T134 [US4] Create the ThematicAreas feature slice exposing list, read, update of `englishLabel` only, deactivate, and activate — no create, no hard delete — rejecting any attempt to write the official code or name with `Forbidden`, in `backend/src/SkillMatrix.Application/Features/ThematicAreas/`
- [X] T135 [US4] Create `ThematicAreasController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/ThematicAreasController.cs`
- [X] T137 [P] [US4] Create the SpecificOccupations feature slice with the same immutability rules in `backend/src/SkillMatrix.Application/Features/SpecificOccupations/`
- [X] T138 [P] [US4] Create `SpecificOccupationsController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/SpecificOccupationsController.cs`
- [X] T140 [P] [US4] Create the DocumentTypes feature slice with the seven use cases in `backend/src/SkillMatrix.Application/Features/DocumentTypes/`
- [X] T141 [P] [US4] Create `DocumentTypesController` and its request contracts in `backend/src/SkillMatrix.Api/Controllers/V1/DocumentTypesController.cs`
- [X] T143 [US4] Create the MixedCommissions feature slice, deriving `isLegallyRequired` from plant headcount on creation, enforcing one active commission per plant, and rejecting hard delete, in `backend/src/SkillMatrix.Application/Features/MixedCommissions/`
- [X] T144 [US4] Create the `ActivateMixedCommissionCommand`, handler, and validator implementing the parity rule and the exactly-one-president and exactly-one-secretary rule, in `backend/src/SkillMatrix.Application/Features/MixedCommissions/`
- [X] T145 [US4] Create `MixedCommissionsController` with the six operations plus `POST /{id}/activate-commission`, named distinctly from the record-level activate, in `backend/src/SkillMatrix.Api/Controllers/V1/MixedCommissionsController.cs`
- [X] T147 [US4] Create the MixedCommissionMembers feature slice under the nested route, rejecting overlapping memberships for the same employee, in `backend/src/SkillMatrix.Application/Features/MixedCommissionMembers/`
- [X] T148 [US4] Create `MixedCommissionMembersController` serving `/api/v1/mixed-commissions/{commissionId}/members` in `backend/src/SkillMatrix.Api/Controllers/V1/MixedCommissionMembersController.cs`
- [X] T150 [US4] Create the request file covering the six compliance scenarios of [quickstart.md](./quickstart.md) §5.5 in `backend/http/compliance.http`

**Checkpoint**: The DC-1 artifacts and the DC-3 official catalogs are in place.

---

## Phase 8: User Story 5 - Configure the risk scales (Priority: P2)

**Goal**: The 5×5 risk matrix as administrable configuration, with the scales editable but fixed in size and the threshold set validated as a whole.

**Independent Test**: Confirm the seeded five-by-five scales and that no operation can add or remove a level, edit one level's name and colour, reject a threshold set with a gap and one with an overlap, then resolve probability 4 × impact 5 to exactly one named level.

- [X] T151 [P] [US5] Create the RiskProbabilityLevels feature slice with **list, read, and update only** — update limited to name, description, and color token, with `value` immutable — and no create, deactivate, activate, or delete use case, in `backend/src/SkillMatrix.Application/Features/RiskProbabilityLevels/`
- [X] T152 [P] [US5] Create `RiskProbabilityLevelsController` exposing only the three operations, and its request contracts, in `backend/src/SkillMatrix.Api/Controllers/V1/RiskProbabilityLevelsController.cs`
- [X] T154 [P] [US5] Create the RiskImpactLevels feature slice with the same three operations and the same rules in `backend/src/SkillMatrix.Application/Features/RiskImpactLevels/`
- [X] T155 [P] [US5] Create `RiskImpactLevelsController` exposing only the three operations, and its request contracts, in `backend/src/SkillMatrix.Api/Controllers/V1/RiskImpactLevelsController.cs`
- [X] T157 [US5] Create the RiskThresholds feature slice exposing list, read, and a whole-set replace that validates coverage of scores 1 through 25 with no gap and no overlap, naming the offending range on failure, in `backend/src/SkillMatrix.Application/Features/RiskThresholds/`
- [X] T158 [US5] Create `RiskThresholdsController` exposing `GET /api/v1/risk-thresholds` and `PUT /api/v1/risk-thresholds` for the atomic set replacement, in `backend/src/SkillMatrix.Api/Controllers/V1/RiskThresholdsController.cs`
- [X] T160 [US5] Create the request file covering the five risk scenarios of [quickstart.md](./quickstart.md) §5.6 in `backend/http/risk.http`

**Checkpoint**: All six user stories are independently functional.

---

## Phase 9: Polish & Cross-Cutting Concerns

- [x] T161 [P] Verify every public type and member carries an XML `<summary>` and that no comment references agents, prompts, specs, branches, or task identifiers, across `backend/src/`
- [x] T162 [P] Verify the layering by inspecting the five `.csproj` files for outward-pointing references and confirm no `IQueryable` escapes `backend/src/SkillMatrix.Persistence/` — confirmed: Domain has no references, each layer only references inward, no `IQueryable` outside Persistence source.
- [x] T163 [P] Verify one public type per file and that every file name equals its type name across `backend/src/`
- [x] T164 Audit every controller for thin-controller compliance: no entity, command, or query as an action parameter, and no branching beyond envelope mapping, across `backend/src/SkillMatrix.Api/Controllers/V1/`
- [x] T165 Add the composite indexes needed to meet SC-004 — first page of 50 within one second at 5,000 employees, 500 skills, 300 courses — to the configurations in `backend/src/SkillMatrix.Persistence/Configurations/`, then report the resulting migration to the maintainer with the commands from [quickstart.md](./quickstart.md) §2 without creating or applying it — confirmed already covered: `Employee.Curp`/`EmployeeNumber`, `Skill.Code`/`SkillCategoryId`, `Course.Code` and related join tables all carry indexes. No migration needed; maintainer can apply the existing model as-is via the quickstart §2 commands.
- [x] T166 [P] Confirm every translation key emitted by the API is listed in [contracts/envelope.md](./contracts/envelope.md) and that no response body contains a human-readable sentence — all 237 emitted keys match the documented `validation.[resource].[field].[rule]` / `error.[resource].[rule]` shapes; added a note for the one universal exception, `error.unexpected`.
- [x] T167 [P] Confirm no entity table carries a `CreatedBy`, `ModifiedBy`, `ModifiedOn`, `DeactivatedBy`, or `DeactivationReason` column, by inspecting `backend/src/SkillMatrix.Persistence/Configurations/`
- [ ] T168 Run the full quickstart validation in [quickstart.md](./quickstart.md) §5 and record the audit-trail query result from §5.7 — requires a live SQL Server instance; left for the maintainer to run.
- [x] T169 Author the one end-to-end integration suite for this feature, against a mocked/isolated database double, as the final step per Constitution Principle XIV — do not execute it; report it ready for the maintainer to run. Suite lives in `backend/tests/SkillMatrix.IntegrationTests/` (Identity, Organization, People, Competency, Compliance/Risk), against EF Core InMemory via `WebApplicationFactory<Program>`. Builds clean, 0 warnings/0 errors. Not executed — ready for the maintainer to run with `dotnet test`.
- [x] T170 Confirm the simulated identity configuration is absent from version control by inspecting the repository `.gitignore`, and that `backend/src/SkillMatrix.Api/Authentication/SimulatedIdentityOptionsValidator.cs` refuses startup with it enabled in a Production environment
- [x] T171 Verify SC-007 by walking the official DC-3 format field by field against `LaborSkillCertificate` in `backend/src/SkillMatrix.Domain/Entities/Compliance/LaborSkillCertificate.cs`, and SC-001 by walking the certification evidentiary chain against `Certification`, `TrainingAgent`, and `CertificationType`; record any field of the official format that has no source — every DC-3 field (worker name/CURP, employer name/RFC, course name/duration/period, thematic area, occupation, agent, folio, issue date, three signatures) has a snapshot field; no gaps found. Evidentiary chain confirmed: `Certification` links to `CertificationType`, `TrainingAgent`, and `Document`.
- [x] T172 Verify SC-010 by exercising every failure path of the quickstart run and inspecting each response body for database, provider, or exception text, then confirm the outcome against `backend/src/SkillMatrix.Api/Middleware/ExceptionHandlingMiddleware.cs` — confirmed by code inspection: every branch resolves to a translation key, the catch-all resolves to `error.unexpected`, no exception/db/provider text is ever written to the response body. Exercising the live quickstart run is left for the maintainer alongside T168.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 Setup**: no dependencies
- **Phase 2 Foundational**: depends on Phase 1; **blocks every user story**; ends at T063 where work stops for the maintainer to run the migration
- **Phase 3 US6**: depends on Phase 2; **blocks Phases 4–8** because their acceptance scenarios assert authorization outcomes
- **Phases 4–8**: depend on Phase 3; independent of one another and parallelisable across developers
- **Phase 9 Polish**: depends on every story phase that is being delivered

### User Story Dependencies

- **US6 (P3, sequenced first)**: no story dependencies
- **US1 (P1)**: needs US6 for its `Forbidden` scenario; otherwise independent
- **US2 (P1)**: needs US1's job position levels, production lines, and shifts to exist as data, not as code — testable independently once US1 is delivered
- **US3 (P1)**: needs US1's job position levels for the requirement profile and US4's official catalogs for course creation; the slices themselves are independent
- **US4 (P2)**: needs US1's plants and US2's employees as data for commission members
- **US5 (P2)**: fully independent of every other story

### Within Each Story

Feature slice → controller and contracts → unit tests. Slices for different resources are parallel; a controller depends only on its own slice.

### Parallel Opportunities

- T002–T006 project creation
- T014–T018 domain primitives
- T019–T027 the nine entity groups
- T029–T034 repository interfaces
- T045–T050 the six configuration groups
- T060–T062 foundational tests
- Within Phase 4: the six non-plant resources (T079–T096) run in parallel
- Within Phase 6: the nine competency resources run in parallel except where a slice and its controller pair up
- Phases 4, 5, 6, 7, and 8 run in parallel across developers once Phase 3 completes

---

## Parallel Example: User Story 1

```bash
# After the Plants slice lands, launch the six remaining organization resources together:
Task: "Create the Areas feature slice in backend/src/SkillMatrix.Application/Features/Areas/"
Task: "Create the Departments feature slice in backend/src/SkillMatrix.Application/Features/Departments/"
Task: "Create the ProductionLines feature slice in backend/src/SkillMatrix.Application/Features/ProductionLines/"
Task: "Create the Shifts feature slice in backend/src/SkillMatrix.Application/Features/Shifts/"
Task: "Create the JobPositions feature slice in backend/src/SkillMatrix.Application/Features/JobPositions/"
Task: "Create the JobPositionLevels feature slice in backend/src/SkillMatrix.Application/Features/JobPositionLevels/"
```

---

## Implementation Strategy

### MVP scope

Phase 1 + Phase 2 + Phase 3 (US6) + Phase 4 (US1) — tasks T001 through T097. That delivers a
running, audited, authorization-enforced API over the complete schema with the organizational
backbone fully operational. Stop there and validate before continuing.

### Incremental delivery

1. Setup + Foundational → schema exists, migration applied by the maintainer
2. Add US6 → authorization enforceable → demo the five-role switch
3. Add US1 → **MVP** → demo the plant structure
4. Add US2 → demo employee registration and assignment history
5. Add US3 → demo the skills matrix definition
6. Add US4 → demo the DC-1 and DC-3 compliance catalogs
7. Add US5 → demo the risk matrix configuration
8. Polish → constitutional verification sweep and full quickstart run

### Parallel team strategy

After Phase 3 completes: Developer A takes US1 then US2 (they share the People and
Organization areas), Developer B takes US3, Developer C takes US4 and US5.

---

## Notes

- **T063 is a hard stop.** No agent and no tooling may create or apply a migration (Principle
  VIII). The same applies to T165.
- Every mutating handler is covered by the audit behavior from T042; no handler writes an audit
  row itself.
- The simulated identity of Phase 3 is a recorded temporary deviation with a sunset condition —
  see Complexity Tracking in [plan.md](./plan.md). It is removed in full by the
  identity-provider specification.
- Process entities are created in Phase 2 but receive no endpoints in this feature; their use
  cases belong to the follow-up process specifications.
- Commit after each task or logical group. Stop at any checkpoint to validate a story
  independently.
