---
description: "Task list for Gatekeeper IdP Authorization & Tenant Isolation"
---

# Tasks: Gatekeeper IdP Authorization & Tenant Isolation

**Input**: Design documents from `/specs/003-idp-scope-authorization/`

**Prerequisites**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md),
[data-model.md](data-model.md), [contracts/](contracts/)

**Testing**: No test-first / TDD. All implementation runs to completion first. Each user story
ships a manual drill guide alongside its implementation. The single end-to-end automated suite
is authored last, as Phase 11, against a mocked database double — never interleaved, and
**never executed by an agent** (Principle XIV).

**Organization**: Grouped by user story so each is independently implementable and testable.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependency on incomplete work)
- **[Story]**: Which user story the task serves (US1–US7)
- Every task carries an exact file path

## Path Conventions

Web application per [plan.md](plan.md): `backend/src/SkillMatrix.{Domain,Application,Persistence,Api}/`
and `frontend/src/`.

---

## Configuration Reference

Everything the maintainer configures, in one place. Tasks below implement the code that reads
these values; the values themselves are yours to set.

### A. In Gatekeeper — the SkillMatrix SPA client

Applications page, or `POST https://<gatekeeper-identity>:5002/api/v1/applications` with a
SuperAdmin token.

| Setting | Value | Notes |
|---|---|---|
| `clientId` | `skillmatrix-spa` | Any stable identifier; it must match the frontend's `VITE_OIDC_CLIENT_ID` |
| `type` | `public` | |
| `clientSecret` | **omitted** | See the note below — a public client must not have one |
| `redirectUris` | `http://localhost:5173/callback` (dev), plus one per deployed environment | Must match the frontend's redirect URI **exactly**, including scheme, port, and path |
| `postLogoutRedirectUris` | `http://localhost:5173` (dev), plus one per environment | |
| `grantTypes` | `authorization_code`, `refresh_token` | `refresh_token` is what makes silent renewal possible |
| `scopes` | `openid`, `email`, `profile`, `roles`, `offline_access` | The registrable set. Capability scopes are not registered here — they arrive via the catalog sync |
| `requirePkce` | `true` | Mandatory for a public client using the authorization code flow |
| `requireAppRoles` | `false` | Setting `true` would deny sign-in to any user with no role scoped to this app |
| `tenantId` | **omitted** | Omit to make the application global, so users of every tenant can sign in |

> **On the client secret you asked about: there isn't one, and there must not be.**
> A SPA runs entirely in the browser, so any secret shipped to it is readable by anyone who
> opens developer tools — it is not a secret. That is precisely the problem PKCE exists to
> solve, and Gatekeeper enforces it: its own validation rejects a `clientSecret` on a `public`
> client and requires `requirePkce: true`. A secret enters the picture in exactly one place in
> this system, and it is not ours: Gatekeeper's `gatekeeper-catalog-sync` client uses one to
> mint the machine token for the catalog sync. That secret is configured in Gatekeeper's
> Management API (`CatalogSync:ClientSecret`), never in SkillMatrix.

### B. In Gatekeeper — the SkillMatrix application's custom properties

Same Applications screen, at the bottom of the edit form (SuperAdmin only).

| Property | Value | Why |
|---|---|---|
| `catalog_source_url` | `https://<skillmatrix-api-host>/api/v1/capabilities` | Where Sync reads our 11 capabilities. Must be reachable **from wherever the Management API runs** — inside Docker that is `host.docker.internal:<port>`, not `localhost` |
| `catalog_target_audience` | `skillmatrix` | Two effects: the sync requests its machine token for this audience, **and** user tokens issued to our client get stamped with it. This is what makes `aud` validation possible |

Then: press **Sync** on the Permissions page → expect **11** capabilities → assign them to
roles → assign roles to users.

### C. In Gatekeeper — the Identity API's own settings

| Setting | Value |
|---|---|
| `Cors:AllowedOrigins` | Add `http://localhost:5173` and each deployed frontend origin. No wildcards — Gatekeeper allows credentials, so explicit origins are required |

### D. In SkillMatrix backend — `appsettings.json` / `appsettings.Development.json`

```json
{
  "Gatekeeper": {
    "Authority": "https://srv-qa-01.taild5cd67.ts.net",
    "Audience": "skillmatrix",
    "ValidateAudience": false,
    "RequireHttpsMetadata": true
  },
  "Tenancy": {
    "InitialTenantId": "00000000-0000-0000-0000-000000000000"
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"]
  }
}
```

| Key | Meaning | Guidance |
|---|---|---|
| `Gatekeeper:Authority` | **The issuer.** Base URL of the Identity API. The JWT handler appends `/.well-known/openid-configuration` itself — do not include the path | Must match the `iss` claim in issued tokens **exactly**, trailing slash included. A mismatch here rejects every token with no useful message |
| `Gatekeeper:Audience` | Expected `aud` claim | Must equal the `catalog_target_audience` from §B |
| `Gatekeeper:ValidateAudience` | Whether `aud` is enforced | **Start `false`.** Flip to `true` only after decoding a real token and seeing the audience. Gatekeeper's docs warn that enabling enforcement before stamping rejects every token, interactive sign-ins included |
| `Gatekeeper:RequireHttpsMetadata` | Whether metadata discovery demands HTTPS | `true` everywhere. Set `false` only against a plain-HTTP local server |
| `Tenancy:InitialTenantId` | Tenant that existing rows are backfilled to | Read once by the migration's data step. Get it from Gatekeeper's Tenants page |
| `Cors:AllowedOrigins` | Frontend origins allowed to call this API | Already present; add each environment's origin |

**Secrets**: none of the above is a secret. SkillMatrix stores no client secret, no signing
key, and no credential — signing keys are fetched from the issuer at runtime. Nothing here
needs user-secrets or a vault.

**Delete**: the whole `SimulatedIdentity` section and
`backend/src/SkillMatrix.Api/appsettings.SimulatedIdentity.sample.json`.

### E. In SkillMatrix frontend — `.env.development` / `.env.production`

```text
VITE_API_BASE_URL=https://localhost:7290
VITE_OIDC_AUTHORITY=https://srv-qa-01.taild5cd67.ts.net
VITE_OIDC_CLIENT_ID=skillmatrix-spa
VITE_OIDC_REDIRECT_URI=http://localhost:5173/callback
VITE_OIDC_POST_LOGOUT_REDIRECT_URI=http://localhost:5173
VITE_GATEKEEPER_MANAGEMENT_URL=https://srv-qa-01.taild5cd67.ts.net:5002
```

| Variable | Notes |
|---|---|
| `VITE_OIDC_AUTHORITY` | Same value as the backend's `Gatekeeper:Authority` |
| `VITE_OIDC_CLIENT_ID` | Must equal §A's `clientId` |
| `VITE_OIDC_REDIRECT_URI` | Must be **byte-identical** to a registered redirect URI. The most common sign-in failure is a trailing-slash difference |
| `VITE_GATEKEEPER_MANAGEMENT_URL` | Only used to list tenants for the global-administrator selector (US6) |

**Delete**: `VITE_SIMULATED_TOKEN_EMPLOYEE`, `_SUPERVISOR`, `_EVALUATOR`, `_TRAININGADMIN`,
`_SYSTEMADMIN`.

### F. Ordering that matters

1. §A and §B before anything can sign in or sync.
2. §D `ValidateAudience: false` until a real token is confirmed to carry `aud`.
3. Migration (reported by T066) after `Tenancy:InitialTenantId` is set — the data step reads it.
4. §B's Sync after T045 deploys the catalog endpoint.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Dependencies and configuration binding. No behaviour changes yet.

- [X] T001 [P] Add `Microsoft.AspNetCore.Authentication.JwtBearer` (version aligned to .NET 10) to `backend/src/SkillMatrix.Api/SkillMatrix.Api.csproj`
- [X] T002 [P] Add `oidc-client-ts` and `react-oidc-context` to `frontend/package.json` dependencies
- [X] T003 [P] Create `GatekeeperOptions` (Authority, Audience, ValidateAudience, RequireHttpsMetadata) with a `SectionName` constant in `backend/src/SkillMatrix.Api/Authentication/GatekeeperOptions.cs`
- [X] T004 [P] Create `GatekeeperOptionsValidator` in `backend/src/SkillMatrix.Api/Authentication/GatekeeperOptionsValidator.cs`, refusing startup when Authority or Audience is empty, or Authority is not an absolute URI
- [X] T005 [P] Create `TenancyOptions` (InitialTenantId) with a `SectionName` constant in `backend/src/SkillMatrix.Api/Tenancy/TenancyOptions.cs`
- [X] T006 Add the `Gatekeeper` and `Tenancy` sections per Configuration Reference §D to `backend/src/SkillMatrix.Api/appsettings.json` and `backend/src/SkillMatrix.Api/appsettings.Development.json`, and remove the `SimulatedIdentity` section from both
- [X] T007 [P] Create `frontend/.env.development` per Configuration Reference §E, removing the five `VITE_SIMULATED_TOKEN_*` variables

**Checkpoint**: Solution builds; configuration binds; nothing behavioural has changed yet.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: The abstractions and pipeline every user story depends on.

**⚠️ CRITICAL**: No user story work begins until this phase completes.

- [X] T008 [P] Create `ITenantScoped` marker declaring `Guid TenantId { get; }` in `backend/src/SkillMatrix.Domain/Common/ITenantScoped.cs`
- [X] T009 [P] Create `ITenantContext` (`Guid TenantId`, `bool IsResolved`) in `backend/src/SkillMatrix.Application/Common/Abstractions/ITenantContext.cs`
- [X] T010 Rewrite `ICurrentUser` in `backend/src/SkillMatrix.Application/Common/Abstractions/ICurrentUser.cs` per [data-model.md §3](data-model.md#3-abstractions) — add `Email`, `TenantId`, `IsGlobalAdministrator`; remove `Department` and `EmployeeId`
- [X] T011 Create `Capabilities.cs` in `backend/src/SkillMatrix.Api/Authentication/Capabilities.cs` holding the 11 names, descriptions, and groups from [contracts/capabilities.md](contracts/capabilities.md), plus the `PeopleReadOrSelf` policy name and an `All` collection with stable ordering; delete `backend/src/SkillMatrix.Api/Authentication/Scopes.cs`
- [X] T012 [P] Create `CapabilityRequirement` in `backend/src/SkillMatrix.Api/Authentication/CapabilityRequirement.cs` carrying one or more acceptable capability names
- [X] T013 Create `CapabilityAuthorizationHandler` in `backend/src/SkillMatrix.Api/Authentication/CapabilityAuthorizationHandler.cs` that reads **every** `scope` claim, splits each value on spaces, and succeeds when any segment matches any acceptable name (see [research.md §2](research.md) — an exact-match policy refuses every real token)
- [X] T014 [P] Create `EnvelopeAuthenticationEvents` in `backend/src/SkillMatrix.Api/Authentication/EnvelopeAuthenticationEvents.cs` writing 401 as `Unauthenticated`/`error.identity.unauthenticated` and 403 as `Forbidden`/`error.identity.forbidden`, preserving the shape `SimulatedTokenAuthenticationHandler` produced
- [X] T015 Create `TenantContext` (scoped, with a `Set(Guid)` method) in `backend/src/SkillMatrix.Api/Tenancy/TenantContext.cs`, and a `NullTenantContext` fallback with `IsResolved = false` for design-time model building
- [X] T016 Create `TenantResolutionMiddleware` in `backend/src/SkillMatrix.Api/Tenancy/TenantResolutionMiddleware.cs` implementing the resolution order in [contracts/tenancy.md §1](contracts/tenancy.md) — global administrators read `X-Tenant-ID`; everyone else takes the signed `tenant_id` claim and the header is **ignored**; a malformed header returns 400 `ValidationFailed`/`error.tenant.invalid`
- [X] T017 [P] Create `ITenantScopedRequest` marker in `backend/src/SkillMatrix.Application/Common/Abstractions/ITenantScopedRequest.cs`
- [X] T018 Create `TenantValidationBehavior` in `backend/src/SkillMatrix.Application/Common/Behaviors/TenantValidationBehavior.cs` refusing any `ITenantScopedRequest` when the tenant is unresolved, with `Forbidden`/`error.tenant.unresolved`
- [X] T019 Rewrite `CurrentUser` in `backend/src/SkillMatrix.Api/Authentication/CurrentUser.cs` over JWT claims (`sub`, `name`, `email`, `super_admin`, split `scope`) and `ITenantContext`; delete `backend/src/SkillMatrix.Api/Authentication/SimulatedIdentityClaimTypes.cs`
- [X] T020 Delete the remaining scaffold files: `SimulatedIdentityOptions.cs`, `SimulatedIdentityOptionsValidator.cs`, `SimulatedIdentityToken.cs`, `SimulatedTokenAuthenticationHandler.cs` in `backend/src/SkillMatrix.Api/Authentication/`, and `backend/src/SkillMatrix.Api/appsettings.SimulatedIdentity.sample.json`
- [X] T021 Rewrite authentication and authorization registration in `backend/src/SkillMatrix.Api/Program.cs` — `AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)` with `Authority`, `Audience`, `TokenValidationParameters.ValidateAudience` from options, `MapInboundClaims = false`, and the envelope events; register one policy per capability over `CapabilityRequirement`, plus `PeopleReadOrSelf` accepting either `people.read` or `self.read`
- [X] T022 Register `ITenantContext`/`TenantContext` (scoped, dual registration) and add `UseMiddleware<TenantResolutionMiddleware>()` **after** `UseAuthentication()` and before `UseAuthorization()` in `backend/src/SkillMatrix.Api/Program.cs`

**Checkpoint**: The API validates real Gatekeeper tokens, enforces capabilities from the
`scope` claim, and resolves a tenant per request. Endpoints still carry old attribute names
until Phase 4.

---

## Phase 3: User Story 1 — Sign in through the identity provider (Priority: P1) 🎯 MVP

**Goal**: A user signs in with their Gatekeeper credentials via Authorization Code + PKCE and
lands back in SkillMatrix, session established.

**Independent Test**: Open the app signed out, complete the Gatekeeper login, confirm arrival
back in SkillMatrix with the caller's real name shown.

### Implementation

- [ ] T023 [P] [US1] Create `frontend/src/auth/oidcConfig.ts` reading the `VITE_OIDC_*` variables, with `response_type: "code"`, the scope list from [contracts/session.md §1](contracts/session.md), `automaticSilentRenew: true`, and `userStore: new WebStorageStateStore({ store: window.sessionStorage })`
- [ ] T024 [US1] Rewrite `frontend/src/auth/SessionContext.tsx` over `react-oidc-context` — expose `session`, `signIn`, `signOut`, `hasCapabilities`; remove all token-from-environment logic
- [ ] T025 [P] [US1] Create `frontend/src/auth/CallbackScreen.tsx` rendering a progress state while the code exchange completes, and restoring the originally requested route (FR-010)
- [ ] T026 [P] [US1] Create `frontend/src/auth/ProviderUnavailableScreen.tsx` for the case where sign-in cannot start
- [ ] T027 [US1] Update `frontend/src/auth/ScopeGuard.tsx` — `RequireSession` begins sign-in preserving the target route instead of redirecting to `/sign-in`
- [ ] T028 [US1] Add the `/callback` route and wrap the app in `AuthProvider` in `frontend/src/App.tsx` and `frontend/src/main.tsx`; remove the `/sign-in` route
- [ ] T029 [US1] Update `frontend/src/api/client.ts` to take the bearer token from the OIDC user rather than module state, and to attempt one silent renewal and retry on a 401 before signing out
- [ ] T030 [US1] Delete `frontend/src/auth/SignInScreen.tsx` and `frontend/src/auth/roles.ts`
- [ ] T031 [P] [US1] Add `page.auth.*` keys for the callback, sign-out, and provider-unavailable strings to both `frontend/src/i18n/locales/en-US.json` and `frontend/src/i18n/locales/es-MX.json`

### Manual Drill Guide

- [ ] T032 [P] [US1] Write `specs/003-idp-scope-authorization/drills/sign-in.md` — numbered UI steps for the PKCE round trip, deep-link preservation, silent renewal, sign-out, and the four rejection cases (no token, malformed, wrong issuer, expired)

**Checkpoint**: US1 fully functional. A real user can sign in and out.

---

## Phase 4: User Story 2 — Permissions decide what each caller may do (Priority: P1)

**Goal**: Every endpoint and every interface affordance is gated on a capability from the token.

**Independent Test**: Sign in as two users with different capability sets; confirm each is
granted and refused correctly, both in the UI and by calling the API directly.

### Implementation

- [X] T033 [P] [US2] Rename authorization attributes to `Capabilities.*` across the 7 organization controllers in `backend/src/SkillMatrix.Api/Controllers/V1/` (Plants, Areas, Departments, ProductionLines, Shifts, JobPositions, JobPositionLevels) — 21 attributes
- [X] T034 [P] [US2] Rename authorization attributes across the competency controllers in `backend/src/SkillMatrix.Api/Controllers/V1/` (Skills, SkillCategories, SkillCoverageRequirements, JobPositionRequirements, Courses, CourseSkills, TrainingAgents, CertificationTypes, AwarenessTopics) — 28 attributes
- [X] T035 [P] [US2] Rename authorization attributes across the compliance controllers in `backend/src/SkillMatrix.Api/Controllers/V1/` (DocumentTypes, ThematicAreas, SpecificOccupations, MixedCommissions, MixedCommissionMembers) — 23 attributes
- [X] T036 [P] [US2] Rename authorization attributes across the risk controllers in `backend/src/SkillMatrix.Api/Controllers/V1/` (RiskImpactLevels, RiskProbabilityLevels, RiskThresholds) — 9 attributes
- [X] T037 [P] [US2] Rename authorization attributes in `backend/src/SkillMatrix.Api/Controllers/V1/EmployeesController.cs` and `MeController.cs` — 8 attributes, preserving `PeopleReadOrSelf` on the by-identifier read
- [ ] T038 [US2] Rename `hasScopes`→`hasCapabilities` and `RequireScopes`→`RequireCapabilities` and update every call site across `frontend/src/auth/`, `frontend/src/routes/sidebarSections.ts`, and `frontend/src/features/`
- [ ] T039 [US2] Replace every colon-form capability literal (`org:read`) with its dot form (`org.read`) across `frontend/src/routes/sidebarSections.ts` and `frontend/src/features/`
- [ ] T040 [P] [US2] Create `frontend/src/auth/NoCapabilitiesScreen.tsx` explaining that the account has no SkillMatrix access (FR-022), with `page.auth.noCapabilities.*` keys in both locale files
- [ ] T041 [US2] Render `NoCapabilitiesScreen` from `frontend/src/App.tsx` when the session holds zero capabilities

### Manual Drill Guide

- [ ] T042 [P] [US2] Write `specs/003-idp-scope-authorization/drills/capabilities.md` — Postman steps proving each of the 11 capabilities grants and refuses correctly, plus UI steps proving affordances are **omitted** rather than disabled

**Checkpoint**: US1 and US2 both work. Authorization is fully IdP-driven.

---

## Phase 5: User Story 7 — Publishing the capability catalog (Priority: P3, scheduled early)

**Goal**: Gatekeeper can sync the 11 capabilities so roles can be configured.

**Scheduled here, out of priority order**, because every later drill needs capabilities
assigned to roles in Gatekeeper, and that cannot happen until the catalog is syncable.

**Independent Test**: `curl` the endpoint anonymously and confirm 11 entries; press Sync twice
and confirm the second reports zero added and zero removed.

### Implementation

- [X] T043 [P] [US7] Create `CapabilityResult` record (`Name`, `Description`, `Group`) in `backend/src/SkillMatrix.Application/Features/Capabilities/CapabilityResult.cs`
- [X] T044 [US7] Create `GetCapabilityCatalogQuery`, `GetCapabilityCatalogHandler`, and `GetCapabilityCatalogValidation` in `backend/src/SkillMatrix.Application/Features/Capabilities/`, projecting from a catalog abstraction with stable ordering (FR-058) and **not** marked `ITenantScopedRequest`
- [X] T045 [US7] Create `CapabilitiesController` in `backend/src/SkillMatrix.Api/Controllers/V1/CapabilitiesController.cs` — `[AllowAnonymous]`, returning the **raw array** rather than the envelope, per [contracts/capabilities.md §2](contracts/capabilities.md)

### Manual Drill Guide

- [X] T046 [P] [US7] Write `specs/003-idp-scope-authorization/drills/capability-catalog.md` — anonymous fetch, exact-count check, repeated-sync stability check, and the Gatekeeper configuration steps from Configuration Reference §B

**Checkpoint**: The maintainer can now sync and assign capabilities, unblocking every
remaining drill.

---

## Phase 6: User Story 3 — Each tenant sees only its own records (Priority: P1)

**Goal**: All operational data is partitioned by tenant; the STPS legal catalogs stay global.

**Independent Test**: Seed records under two tenants; confirm neither caller can observe or
affect the other's data by listing, by identifier, by count, or by relating.

### Implementation

- [X] T047 [P] [US3] Apply `ITenantScoped` to the 7 entities in `backend/src/SkillMatrix.Domain/Entities/Organization/`
- [X] T048 [P] [US3] Apply `ITenantScoped` to the 3 entities in `backend/src/SkillMatrix.Domain/Entities/People/`
- [X] T049 [P] [US3] Apply `ITenantScoped` to the 15 entities in `backend/src/SkillMatrix.Domain/Entities/Competency/`
- [X] T050 [P] [US3] Apply `ITenantScoped` to the 13 tenant-scoped entities in `backend/src/SkillMatrix.Domain/Entities/Compliance/` — **excluding `ThematicArea.cs` and `SpecificOccupation.cs`**, which stay global (FR-027)
- [X] T051 [P] [US3] Apply `ITenantScoped` to the 4 entities in `backend/src/SkillMatrix.Domain/Entities/Risk/`
- [X] T052 [P] [US3] Apply `ITenantScoped` to the 3 entities in `backend/src/SkillMatrix.Domain/Entities/Evidence/`, including `AuditEntry` (FR-036), which remains exempt from the entity base contract
- [X] T053 [US3] Map the `TenantId` column and its index for any `ITenantScoped` entity in the shared base `backend/src/SkillMatrix.Persistence/Configurations/EntityConfiguration.cs`, so the column is declared once rather than in 48 files
- [X] T054 [US3] Create `TenantQueryFilters` in `backend/src/SkillMatrix.Persistence/TenantQueryFilters.cs` applying the short-circuit filter (`!IsResolved || TenantId == resolved`) to every `ITenantScoped` entity type by walking the model
- [X] T055 [US3] Inject `ITenantContext` into `SkillMatrixDbContext` and call `TenantQueryFilters` from `OnModelCreating` in `backend/src/SkillMatrix.Persistence/SkillMatrixDbContext.cs`; add the `AuditEntry` configuration's tenant column separately, since it does not derive from `EntityConfiguration<T>`
- [X] T056 [US3] Stamp `TenantId` from `ITenantContext` on every added `ITenantScoped` entity in `backend/src/SkillMatrix.Persistence/UnitOfWork.cs`, beside the existing `StampCreation` call (FR-029)
- [X] T057 [P] [US3] Re-key the unique indexes to lead with `TenantId` in the 7 files under `backend/src/SkillMatrix.Persistence/Configurations/Organization/`
- [X] T058 [P] [US3] Re-key the unique indexes to lead with `TenantId` in the 3 files under `backend/src/SkillMatrix.Persistence/Configurations/People/`
- [X] T059 [P] [US3] Re-key the unique indexes to lead with `TenantId` in the 15 files under `backend/src/SkillMatrix.Persistence/Configurations/Competency/`
- [X] T060 [P] [US3] Re-key the unique indexes to lead with `TenantId` in the tenant-scoped files under `backend/src/SkillMatrix.Persistence/Configurations/Compliance/`, leaving `ThematicAreaConfiguration` and `SpecificOccupationConfiguration` unchanged
- [X] T061 [P] [US3] Re-key the unique indexes to lead with `TenantId` in the 4 files under `backend/src/SkillMatrix.Persistence/Configurations/Risk/` and the 3 under `Evidence/`
- [X] T062 [US3] Mark every command and query touching a tenant-scoped entity with `ITenantScopedRequest` across `backend/src/SkillMatrix.Application/Features/`, excluding the capability catalog query
- [X] T063 [US3] Add the tenant to each written row in `backend/src/SkillMatrix.Application/Common/Behaviors/AuditBehavior.cs` and to `AuditEntry` in `backend/src/SkillMatrix.Domain/Entities/Evidence/AuditEntry.cs` (FR-036)
- [ ] T064 [US3] Validate that related records share a tenant in the cross-entity validators under `backend/src/SkillMatrix.Application/Features/`, failing validation when they do not (FR-035)
- [X] T065 [US3] Set the tenant on seeded rows from `Tenancy:InitialTenantId` in `backend/src/SkillMatrix.Persistence/Seed/`, leaving the two global STPS catalogs without one
- [X] T066 [US3] **Report the required migration — do NOT create or apply it.** Write the exact PowerShell commands and the backfill-before-reindex ordering warning into `specs/003-idp-scope-authorization/quickstart.md` Step 3, for the maintainer to run manually (Principle VIII)

### Manual Drill Guide

- [X] T067 [P] [US3] Write `specs/003-idp-scope-authorization/drills/tenant-isolation.md` — the six acceptance scenarios, leading with the **retrieval-by-identifier** case, which is the most likely way isolation looks correct while leaking

**Checkpoint**: Data is partitioned. Requires the maintainer's migration before it can run.

---

## Phase 7: User Story 5 — Administering the link between people and accounts (Priority: P2)

**Goal**: An administrator can link and unlink an employee to a Gatekeeper user.

**Scheduled before US4** because self-service cannot be demonstrated until an association can
exist.

**Independent Test**: Link an employee to a user identifier, confirm both conflict cases are
refused, unlink, and confirm the employee record survives.

### Implementation

- [X] T068 [P] [US5] Create `EmployeeIdentity` entity per [data-model.md §1](data-model.md#1-new-entity--employeeidentity) in `backend/src/SkillMatrix.Domain/Entities/People/EmployeeIdentity.cs`
- [X] T069 [P] [US5] Create `IEmployeeIdentityRepository` (`GetByUserIdAsync`, `GetByEmployeeIdAsync`, `ExistsForUserAsync`, `Add`, `Remove`) in `backend/src/SkillMatrix.Domain/Repositories/People/IEmployeeIdentityRepository.cs`
- [X] T070 [US5] Create `EmployeeIdentityConfiguration` in `backend/src/SkillMatrix.Persistence/Configurations/People/EmployeeIdentityConfiguration.cs` — shared primary key on `EmployeeId`, `Restrict` delete, unique index on (`TenantId`, `UserId`)
- [X] T071 [US5] Create `EmployeeIdentityRepository` in `backend/src/SkillMatrix.Persistence/Repositories/People/EmployeeIdentityRepository.cs` and register it in `backend/src/SkillMatrix.Persistence/PersistenceServiceCollectionExtensions.cs`
- [X] T072 [US5] Create `LinkEmployeeIdentityCommand`, `Handler`, and `Validation` in `backend/src/SkillMatrix.Application/Features/EmployeeIdentities/`, refusing both conflict cases as `Conflict` (FR-046)
- [X] T073 [US5] Create `UnlinkEmployeeIdentityCommand`, `Handler`, and `Validation` in `backend/src/SkillMatrix.Application/Features/EmployeeIdentities/`, removing the association and leaving the employee untouched (FR-047)
- [X] T074 [US5] Create `EmployeeIdentitiesController` in `backend/src/SkillMatrix.Api/Controllers/V1/EmployeeIdentitiesController.cs` — `PUT` and `DELETE` on `/api/v1/employees/{employeeId}/identity`, both under `people.write`
- [X] T075 [US5] Add `identityUserId` to the employee detail response in `backend/src/SkillMatrix.Application/Features/Employees/` (FR-049) — additive, stays on v1
- [X] T076 [P] [US5] Add link and unlink actions to the employee detail screen in `frontend/src/features/people/`, guarded by `Can` on `people.write`, with `page.employees.identity.*` keys in both locale files

### Manual Drill Guide

- [X] T077 [P] [US5] Write `specs/003-idp-scope-authorization/drills/employee-identity.md` — link, both conflict cases, unlink, and the cross-tenant refusal

**Checkpoint**: Associations can be administered.

---

## Phase 8: User Story 4 — Employees see their own record (Priority: P2)

**Goal**: A linked employee reads their own record; an unlinked account gets an explanation.

**Independent Test**: Sign in as a linked user and read your own record; as an unlinked user,
confirm the explanatory outcome and that nothing errors.

### Implementation

- [X] T078 [P] [US4] Create `CurrentUserV2Result` (`UserId`, `DisplayName`, `Email`, `TenantId`, `EmployeeId`, `Department`, `Capabilities`, `IsGlobalAdministrator`) in `backend/src/SkillMatrix.Application/Features/Identity/CurrentUserV2Result.cs`
- [X] T079 [US4] Rewrite `GetCurrentUserHandler` in `backend/src/SkillMatrix.Application/Features/Identity/GetCurrentUserHandler.cs` to resolve the employee through `IEmployeeIdentityRepository`, read the department from that employee, and return **null** for both when no association exists (FR-043, FR-044)
- [X] T080 [US4] Preserve the v1 shape in `backend/src/SkillMatrix.Application/Features/Identity/CurrentUserResult.cs` — same six fields, `department` as `""` when unlinked, `isSimulated` as `false` (FR-061)
- [X] T081 [US4] Keep `backend/src/SkillMatrix.Api/Controllers/V1/MeController.cs` serving the v1 shape, mapped from the same handler
- [X] T082 [US4] Create `backend/src/SkillMatrix.Api/Controllers/V2/MeController.cs` with `[ApiVersion("2.0")]` serving `CurrentUserV2Result` (FR-061)
- [X] T083 [US4] Narrow a `self.read`-only caller to their associated employee in `backend/src/SkillMatrix.Application/Features/Employees/`, refusing any other identifier as `Forbidden` (FR-020)
- [ ] T084 [US4] Point `frontend/src/auth/SessionContext.tsx` at `/api/v2/me` and carry the new fields on the session
- [ ] T085 [P] [US4] Create `frontend/src/auth/NoEmployeeRecordScreen.tsx` explaining that no personnel record is associated, with `page.auth.noEmployeeRecord.*` keys in both locale files

### Manual Drill Guide

- [ ] T086 [P] [US4] Write `specs/003-idp-scope-authorization/drills/self-service.md` — the five acceptance scenarios plus the **v1 regression check** confirming `/api/v1/me` still returns exactly its six original keys

**Checkpoint**: Self-service works, and v1 is provably unbroken.

---

## Phase 9: User Story 6 — Global administration across tenants (Priority: P3)

**Goal**: A global administrator selects a tenant, or works across all of them.

**Independent Test**: Sign in with a global account, select each tenant and confirm the data
changes, clear the selection and confirm cross-tenant visibility, then confirm a write is
refused with no tenant selected.

### Implementation

- [ ] T087 [US6] Refuse any write by a global administrator with no tenant resolved, in `backend/src/SkillMatrix.Application/Common/Behaviors/TenantValidationBehavior.cs` (FR-031)
- [ ] T088 [P] [US6] Create `frontend/src/auth/tenantStore.ts` holding the selected tenant in `sessionStorage`
- [ ] T089 [US6] Send `X-Tenant-ID` only when a global administrator has selected a tenant, in `frontend/src/api/client.ts`
- [ ] T090 [P] [US6] Create `frontend/src/api/gatekeeperClient.ts` listing tenants from the Gatekeeper Management API using the session's access token (FR-038)
- [ ] T091 [US6] Create `frontend/src/auth/TenantSelector.tsx` and mount it in the **sidebar drawer footer** in `frontend/src/components/layout/` — never a top bar (Principle XI) — with `page.tenant.*` keys in both locale files
- [ ] T092 [US6] Refetch all cached queries when the selected tenant changes, in `frontend/src/App.tsx`, so no record of the previous tenant remains on screen (SC-010)

### Manual Drill Guide

- [ ] T093 [P] [US6] Write `specs/003-idp-scope-authorization/drills/cross-tenant.md` — the five acceptance scenarios, including a non-global caller's header being disregarded

**Checkpoint**: All seven user stories are functional.

---

## Phase 10: Polish & Cross-Cutting Concerns

- [ ] T094 [P] Remove every reference to the simulated scaffold from XML summaries and inline comments across `backend/src/`, per Principle XIII
- [ ] T095 [P] Update `specs/001-training-backend-foundation/contracts/identity.md` with a pointer to this feature's superseding contract
- [ ] T096 [P] Verify every new user-facing string exists in **both** `frontend/src/i18n/locales/en-US.json` and `es-MX.json`, with no key present in only one
- [ ] T097 Add structured Serilog context for the resolved tenant and the acting user in `backend/src/SkillMatrix.Api/Program.cs`, carrying no personal data beyond the identifiers needed to trace an operation (Principle XII)
- [ ] T098 Confirm no arbitrary Tailwind value and no inline hex entered the four new screens or the tenant selector under `frontend/src/auth/`
- [ ] T099 Walk `specs/003-idp-scope-authorization/quickstart.md` end to end and correct anything that drifted during implementation

---

## Phase 11: End-to-End Verification (Final)

**Purpose**: The feature's single automated suite, written only now that every story is
complete. Exercises full flows against a mocked database double — never the real database.

> **No agent executes any of this.** Writing the test code is permitted; running
> `dotnet test`, `npm test`, or any equivalent is not. The maintainer runs it and reports the
> outcome (Principle XIV).

- [ ] T100 Extend the mocked database double and add a fake token issuer to `backend/tests/SkillMatrix.IntegrationTests/`, so the suite can mint principals without contacting Gatekeeper
- [ ] T101 [P] End-to-end test for US1 — authenticated request accepted; missing, malformed, wrong-issuer, wrong-audience, and expired tokens each refused as `Unauthenticated`
- [ ] T102 [P] End-to-end test for US2 — a capability grants its endpoints and refuses the others, **including a space-delimited multi-value `scope` claim**, which is the case an exact-match policy would fail
- [ ] T103 [P] End-to-end test for US3 — list, get-by-identifier, count, create, and cross-tenant relate, all across two tenants
- [ ] T104 [P] End-to-end test for US4 — own record readable, another refused, unlinked account returns null without error, and `/api/v1/me` returns exactly its six original keys
- [ ] T105 [P] End-to-end test for US5 — link, both conflict cases, unlink leaves the employee intact
- [ ] T106 [P] End-to-end test for US6 — tenant selection, cross-tenant read, write refused with none resolved, non-global caller's header disregarded
- [ ] T107 [P] End-to-end test for US7 — catalog returns 11 entries anonymously, in stable order across repeated calls

> Report the suite as ready. Do not run it.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)** — no dependencies
- **Phase 2 (Foundational)** — depends on Phase 1; **blocks every user story**
- **Phase 3 (US1)** → **Phase 4 (US2)** → **Phase 5 (US7)** → **Phase 6 (US3)** → **Phase 7 (US5)** → **Phase 8 (US4)** → **Phase 9 (US6)**
- **Phase 10 (Polish)** — depends on all stories
- **Phase 11 (End-to-End)** — depends on Phase 10; written last, never interleaved

### Deviations from spec priority, and why

- **US7 (P3) runs third.** Every later drill needs capabilities assigned to roles in
  Gatekeeper, which is impossible until the catalog is syncable. It is small and additive.
- **US5 (P2) runs before US4 (P2).** Self-service cannot be demonstrated until an association
  can exist.

### External blockers

- **T033–T042 (US2)** are gated on quickstart **Step 0** — confirming Gatekeeper emits
  capability names in the `scope` claim. If it does not, this phase has no mechanism and the
  spec returns for revision. Every other phase proceeds regardless.
- **Phase 6 cannot run** until the maintainer applies the migration reported by T066.
- **Phase 5's Sync** and the assignment of capabilities to roles are maintainer steps between
  Phase 5 and Phase 6.

### Parallel Opportunities

- T001–T005, T007 (Setup)
- T008, T009, T012, T014, T017 (Foundational abstractions)
- T033–T037 — five controller groups, disjoint files
- T047–T052 — six entity groups, disjoint directories
- T057–T061 — five configuration groups, disjoint directories
- T101–T107 — all seven end-to-end tests
- Every drill guide is `[P]` against its own story's code

---

## Parallel Example: Phase 6 entity marking

```bash
Task: "Apply ITenantScoped to the 7 entities in backend/src/SkillMatrix.Domain/Entities/Organization/"
Task: "Apply ITenantScoped to the 3 entities in backend/src/SkillMatrix.Domain/Entities/People/"
Task: "Apply ITenantScoped to the 15 entities in backend/src/SkillMatrix.Domain/Entities/Competency/"
Task: "Apply ITenantScoped to the 13 tenant-scoped entities in backend/src/SkillMatrix.Domain/Entities/Compliance/"
Task: "Apply ITenantScoped to the 4 entities in backend/src/SkillMatrix.Domain/Entities/Risk/"
Task: "Apply ITenantScoped to the 3 entities in backend/src/SkillMatrix.Domain/Entities/Evidence/"
```

---

## Implementation Strategy

### MVP (Phases 1–4)

Setup, Foundational, US1, US2 — 42 tasks. This is the whole point of the feature: the scaffold
is gone, real users sign in, and permissions come from Gatekeeper. Shippable on its own if
tenancy is deferred to a follow-up spec.

### Incremental delivery

1. Phases 1–2 → foundation, nothing user-visible
2. Phase 3 → real sign-in works
3. Phase 4 → **MVP**: the scaffold is fully retired
4. Phase 5 → maintainer can configure roles in Gatekeeper
5. Phase 6 → tenant isolation (needs the migration)
6. Phases 7–8 → associations and self-service
7. Phase 9 → cross-tenant administration
8. Phases 10–11 → polish, then the suite

### A note on sizing

Phase 6 is 21 of the 107 tasks and touches more files than every other phase combined. If
schedule pressure appears, splitting tenancy into its own spec after Phase 5 is the clean cut
line — Phases 1–5 stand alone and deliver the IdP cutover in full.
