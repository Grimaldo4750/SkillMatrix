# Implementation Plan: Gatekeeper IdP Authorization & Tenant Isolation

**Branch**: `003-idp-scope-authorization` | **Date**: 2026-08-05 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/003-idp-scope-authorization/spec.md`

## Summary

Sunset the simulated identity scaffold and make Gatekeeper the sole authority on identity,
capability, and tenancy.

The backend stops being an authentication server of any kind and becomes a resource server:
it validates RS256 access tokens against Gatekeeper's published signing keys, reads granted
capabilities out of the space-delimited `scope` claim, resolves the caller's tenant from the
`tenant_id` claim, and partitions every query and every write by that tenant. The frontend
stops choosing a role from configuration and performs a real Authorization Code + PKCE
sign-in, renewing silently and hiding what the session cannot reach.

Two things are added that did not exist: an `EmployeeIdentity` record associating one
employee with one Gatekeeper user, which is what lets a caller read their own record; and a
capability catalog endpoint that publishes the eleven permissions the code enforces so
Gatekeeper's sync can import them.

The work is dominated not by the authentication swap — which is a few hundred lines — but by
tenancy, which reaches 46 entities, 48 entity configurations, 33 unique indexes, and every
repository.

## Technical Context

**Language/Version**: C# / .NET 10 (backend); TypeScript 5.9 / React 19 / Vite 8 (frontend)

**Primary Dependencies**: Mediator 3.0.2 (source-generated), Mapster 10, Serilog 10, EF Core
10 (SQL Server), FluentValidation 12, Asp.Versioning 10. Three additions are required by this
feature and are listed under *New Dependencies* below.

**Storage**: Microsoft SQL Server, code-first, six schemas (`Organization`, `People`,
`Competency`, `Compliance`, `Risk`, `Evidence`), all objects schema-qualified

**Testing**: end-to-end suite only, authored last, against the existing in-memory/mocked
database double used by `SkillMatrix.IntegrationTests` — no test-first, no agent-run tests
(Principle XIV)

**Target Platform**: ASP.NET Core web API behind HTTPS; browser SPA (desktop and tablet on
the plant floor, responsive to 375px)

**Project Type**: Web application — .NET REST API backend plus React frontend

**Performance Goals**: No per-request call to the identity provider; token validation against
cached issuer metadata only. Tenant filtering must not change the query shape enough to
require new indexes beyond re-keying the existing unique ones.

**Constraints**: Gatekeeper is not modified, only configured. No migration is created or
applied by tooling. No user, role, permission, or tenant table is persisted. Published v1
contracts may not break, except where this feature deliberately replaces the identity
contract — recorded under *Contract Decisions*.

**Scale/Scope**: 47 existing entities, of which 45 become tenant-scoped and 2 stay global;
1 new entity; 48 EF configurations; 33 unique indexes re-keyed; 26 controllers carrying 89
authorization attributes; 11 published capabilities.

### New Dependencies

Principle IX requires maintainer approval for any third-party dependency, with the license
stated. Three are required. **All three approved by the maintainer** (Confirmed Decision 12):
adopt the libraries Gatekeeper's own Integration Guide documents rather than substituting
alternatives. None replaces an approved library.

| Package | Layer | License | Why an approved library cannot serve |
|---|---|---|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | Api | MIT (Microsoft, part of the ASP.NET Core platform) | FR-011 requires validating an RS256 token against keys discovered from the issuer. The alternative is hand-written signature verification and key rotation, which Principle X forbids as bespoke session handling. |
| `oidc-client-ts` | Frontend | Apache-2.0 | FR-005 requires Authorization Code + PKCE with silent renewal. This is the library Gatekeeper's own Integration Guide documents, and the one its Admin UI uses. |
| `react-oidc-context` | Frontend | MIT | React bindings over `oidc-client-ts`; likewise the documented and in-use choice in the suite. |

### Contract Decisions

Principle X freezes published v1 contracts. Per Confirmed Decision 13, **nothing is broken —
the one changed shape is versioned** (FR-060, FR-061, FR-062).

- **`GET /api/v2/me` is added** carrying `email`, `tenantId`, and `isGlobalAdministrator`,
  dropping `isSimulated`, and treating `department` as explicitly nullable. The frontend
  targets v2.
- **`GET /api/v1/me` keeps its exact field set** and is served alongside. It survives intact
  with no field removed and no type narrowed:

  | v1 field | After the cutover |
  |---|---|
  | `userId` | the `sub` claim |
  | `displayName` | the `name` claim |
  | `department` (non-null string) | the associated employee's department, or the empty string when there is no association — which is what the scaffold already returned for a caller with no department claim, so the semantic is unchanged |
  | `employeeId` (nullable) | resolved through the association; **already nullable in v1**, so nothing narrows |
  | `scopes` | the split `scope` claim |
  | `isSimulated` | `false` — accurate, and the in-contract way to signal the identity provider has arrived without removing the field |

  Only `MeController` gains a v2. Asp.Versioning is already configured for per-controller
  versions, so the other 88 endpoints stay on v1 untouched.

- **One behavioural change inside v1's unchanged shape, stated rather than glossed**: the
  values in `scopes` move from the scaffold's colon form (`org:read`) to the published
  capability names (`org.read`), because SkillMatrix no longer mints them — Gatekeeper does.
  The field, its name, and its type are unchanged; the domain of its values follows the new
  authority, and there is no alternative short of translating names SkillMatrix does not own.
- **No `ResponseCode` value changes.** `Unauthenticated` (101) and `Forbidden` (102) keep
  their meanings and their numbers; only the mechanism producing them changes.
- **Additive changes stay on v1** (FR-062): `identityUserId` on the employee response, the
  capability catalog endpoint, and the two association endpoints. Adding a field or a route
  breaks no consumer, so forcing one to v2 would be version churn.
- **Tenant isolation narrows what a v1 caller sees.** That is a change in data, not in
  contract, and it is the point of the feature; it cannot be versioned away.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

**Pillar gate — BLOCKING, evaluate first**

- [x] **Never Assume** — every open question was put to the maintainer across two rounds and
      answered before this plan was written; the ten answers are recorded in the spec's
      *Confirmed Decisions*. This plan contains no placeholder and no deferral marker. One
      external behaviour is unverified and is recorded as a *dependency with a verification
      step scheduled first*, not as an assumption — see *Blocking Dependency* below.

**Backend gates**

- [x] **Layering** — `ITenantContext` is declared in `Application/Common/Abstractions`
      alongside `ICurrentUser` and implemented in `Api`; Persistence consumes the abstraction.
      No outward reference is introduced.
- [x] **Feature slices** — the two association use cases and the capability catalog query go
      to `Application/Features/EmployeeIdentities/` and `Application/Features/Capabilities/`
      in the mandated `Command`/`Handler`/`Validation` shape.
- [x] **Logic placement** — tenant filtering is a persistence concern applied as a global
      query filter, not a business rule; the conflict rules for association are handler logic.
      No `IQueryable` leaves Persistence.
- [x] **One public type per file**, file name equals type name.
- [x] **Thin controllers** — the new controllers bind primitives or an Api request contract
      and dispatch through the mediator.
- [x] **Response envelope** — every new response is wrapped; `ResponseCode` values unchanged;
      messages are translation keys. The JWT middleware's 401 and 403 are written as the
      envelope by the same mechanism the scaffold used, preserved from
      `SimulatedTokenAuthenticationHandler`.
- [x] **Provider isolation** — the tenant column is provider-neutral; nothing provider-specific
      is added outside `Persistence/Providers/SqlServer/`.
- [x] **Migration safety** — this plan creates and applies NO migration. The required
      migration is surfaced as PowerShell commands in [quickstart.md](quickstart.md) for the
      maintainer to run.
- [x] **Approved stack** — no MediatR, no AutoMapper. Three additions declared above with
      licenses, pending maintainer approval.
- [x] **Versioning** — all routes stay under `/api/v1/`; the caller is reached only through
      `ICurrentUser`, which gains `Email`, `TenantId`, and `IsGlobalAdministrator` and loses
      nothing.

**Frontend gates**

- [x] **No top bar** — no navigation chrome is added. The tenant selector for global
      administrators is placed in the sidebar drawer footer, beside the existing account
      block, never at the top of the viewport.
- [x] **Token-only styling** — the sign-in redirect screen, the no-capability screen, the
      no-employee-record screen, and the tenant selector build from existing tokens; no new
      token is required and no arbitrary value is introduced.
- [x] **Both color schemes** — no new color token; existing semantic tokens are already
      defined for both schemes.
- [x] **i18n complete** — every new string resolves through `page.*` keys added to both
      `en-US` and `es-MX`.

**Cross-cutting gates**

- [x] **Auditability** — the audit trail gains the tenant of each operation (FR-036) and
      continues to record actor identifier and display name, now sourced from the token
      (FR-053). Establishing and removing an association is audited like any other mutation
      (FR-048), which is what makes the association record itself need no creator column.
- [x] **Comment hygiene** — XML summaries on all new public members; no reference to specs,
      branches, agents, or process. Existing comments that name the simulated scaffold are
      removed with it.
- [x] **Testing discipline** — no test is scheduled before or interleaved with implementation.
      The end-to-end suite is the final phase and runs only against the mocked double. No task
      instructs an agent to run a test command. Each of the seven user stories ships its own
      manual drill guide with its implementation tasks.

**Result**: PASS. No violation requires justification, so *Complexity Tracking* is empty.

### Blocking Dependency

One external behaviour must be verified before implementation begins, and it is scheduled as
the first task rather than assumed:

**Gatekeeper must emit SkillMatrix capability names in the `scope` claim.** All three
supplied Gatekeeper documents enumerate token claims and registrable application scopes as
closed sets containing no capability entry. The maintainer has confirmed the documentation is
mistaken and that the `scope` claim carries the intersection of the caller's scopes and the
resource's published scopes. Verification is a single decode of one real access token issued
to a user whose role holds SkillMatrix capabilities.

If verification fails, User Story 2 has no mechanism and the spec returns for revision before
any code is written. Nothing else in the feature is blocked by it — Stories 1, 3, 4, 5, 6,
and 7 stand regardless — so the remaining work proceeds while it is confirmed.

## Project Structure

### Documentation (this feature)

```text
specs/003-idp-scope-authorization/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output
│   ├── README.md
│   ├── identity.md      # Token contract, capability enforcement, /me
│   ├── tenancy.md       # Tenant resolution, isolation guarantees, cross-tenant rules
│   ├── capabilities.md  # The published catalog and its endpoint
│   └── session.md       # Frontend session, PKCE flow, guards
├── drills/              # Manual drill guides, one per user story (Principle XIV)
└── tasks.md             # Phase 2 output (/speckit-tasks — NOT created here)
```

### Source Code (repository root)

```text
backend/
├── src/
│   ├── SkillMatrix.Domain/
│   │   ├── Common/
│   │   │   ├── Entity.cs                     # unchanged
│   │   │   └── ITenantScoped.cs              # NEW marker carrying TenantId
│   │   ├── Entities/
│   │   │   ├── People/EmployeeIdentity.cs    # NEW
│   │   │   └── ...                           # 45 entities gain ITenantScoped
│   │   └── Repositories/People/
│   │       └── IEmployeeIdentityRepository.cs # NEW
│   ├── SkillMatrix.Application/
│   │   ├── Common/
│   │   │   ├── Abstractions/
│   │   │   │   ├── ICurrentUser.cs           # gains Email, TenantId, IsGlobalAdministrator
│   │   │   │   └── ITenantContext.cs         # NEW
│   │   │   └── Behaviors/
│   │   │       └── TenantValidationBehavior.cs # NEW
│   │   └── Features/
│   │       ├── Capabilities/                 # NEW  catalog query
│   │       ├── EmployeeIdentities/           # NEW  link + unlink + read
│   │       └── Identity/                     # /me rewritten
│   ├── SkillMatrix.Persistence/
│   │   ├── Configurations/                   # 48 files: tenant column, filter, re-keyed indexes
│   │   ├── Repositories/People/
│   │   │   └── EmployeeIdentityRepository.cs # NEW
│   │   ├── TenantQueryFilters.cs             # NEW  central filter application
│   │   └── SkillMatrixDbContext.cs           # tenant context injected
│   └── SkillMatrix.Api/
│       ├── Authentication/
│       │   ├── Capabilities.cs               # REPLACES Scopes.cs
│       │   ├── CapabilityRequirement.cs      # NEW  space-delimited scope handling
│       │   ├── CapabilityHandler.cs          # NEW
│       │   ├── CurrentUser.cs                # rewritten over JWT claims
│       │   ├── GatekeeperOptions.cs          # NEW
│       │   ├── EnvelopeAuthenticationEvents.cs # NEW  401/403 as the envelope
│       │   └── [7 simulated identity files]  # DELETED
│       ├── Tenancy/
│       │   ├── TenantContext.cs              # NEW
│       │   └── TenantResolutionMiddleware.cs # NEW
│       ├── Controllers/V1/
│       │   ├── CapabilitiesController.cs     # NEW
│       │   ├── EmployeeIdentitiesController.cs # NEW
│       │   ├── MeController.cs               # v1 shape preserved
│       │   └── ...                           # 26 controllers: attribute rename only
│       └── Controllers/V2/
│           └── MeController.cs               # NEW  v2 shape (FR-061)
└── tests/
    └── SkillMatrix.IntegrationTests/         # end-to-end suite, final phase

frontend/
└── src/
    ├── auth/
    │   ├── oidcConfig.ts                     # NEW
    │   ├── SessionContext.tsx                # rewritten over react-oidc-context
    │   ├── CallbackScreen.tsx                # NEW
    │   ├── NoCapabilitiesScreen.tsx          # NEW
    │   ├── ScopeGuard.tsx                    # retained, reads capabilities
    │   ├── TenantSelector.tsx                # NEW  sidebar drawer footer
    │   ├── roles.ts                          # DELETED
    │   └── SignInScreen.tsx                  # DELETED
    ├── api/client.ts                          # token from OIDC user, X-Tenant-ID header
    └── i18n/locales/{en-US,es-MX}.json        # new keys in both
```

**Structure Decision**: The existing four-project backend and single frontend are unchanged.
No project is added. The two new backend concerns are placed where the constitution's layout
already puts their kind: authentication and tenancy resolution are hosting concerns and live
in `Api`, their abstractions live in `Application/Common/Abstractions`, and the query filter
that enforces isolation lives in `Persistence` because it is a data-access concern that must
apply whether or not a handler remembers it.

## Implementation Sequence

Ordered so that each step leaves the solution compiling and each user story is demonstrable
on its own, per Principle XIV's drill requirement.

1. **Verify the blocking dependency** — decode one real token. Gate on the result.
2. **Authentication cutover** (US1) — JWT bearer validation, envelope 401/403, delete the
   seven scaffold files, rewrite `CurrentUser`. Frontend PKCE, callback, silent renewal,
   sign-out. Drill: `drills/sign-in.md`.
3. **Capability authorization** (US2) — `Capabilities.cs` replaces `Scopes.cs`, the
   space-delimited scope requirement and handler, rename 89 attributes, frontend guards read
   capabilities. Drill: `drills/capabilities.md`.
4. **Capability catalog** (US7) — pulled ahead of tenancy because it is small, additive, and
   unblocks the maintainer's Gatekeeper configuration and role assignment, which every
   subsequent drill needs. Drill: `drills/capability-catalog.md`.
5. **Tenancy foundation** (US3) — `ITenantScoped`, `ITenantContext`, resolution middleware,
   validation behavior, central query filter, 48 configurations, 33 re-keyed indexes.
   Migration surfaced, not run. Drill: `drills/tenant-isolation.md`.
6. **Association record** (US5) — `EmployeeIdentity`, repository, link and unlink use cases.
   Drill: `drills/employee-identity.md`.
7. **Self-service** (US4) — `/api/v2/me` added and `/api/v1/me` preserved over the same
   handler, `people.read`-or-`self.read` narrowing through the association, no-employee-record
   screen. Drill: `drills/self-service.md`.
8. **Cross-tenant administration** (US6) — global administrator handling, tenant selector in
   the drawer footer. Drill: `drills/cross-tenant.md`.
9. **End-to-end suite** — authored last, against the mocked double, never executed by an
   agent (Principle XIV).

Steps 6 and 7 are ordered against the spec's own priorities — US5 is P2 and US4 is P2, but
US4 cannot be demonstrated until an association exists, so the record precedes the reading of
it.

## Constitution Re-Check (post-Phase 1 design)

Re-evaluated after `research.md`, `data-model.md`, and the four contracts were written. Four
points that the pre-design check could not yet see:

- **Hard delete of an association (data-model R3) — PASS, and it is the permitted case.**
  Principle XII allows hard delete for a non-regulated catalog record with no dependents, and
  forbids it for regulated records. An `EmployeeIdentity` is administrative bookkeeping with
  nothing referencing it; the `Employee` it points at is regulated and is untouched (FR-047).
  Soft-deleting the association instead would leave a departed employee's account still
  resolving to a personnel record, which is the outcome the rule exists to prevent.
- **`EmployeeIdentity` keys on `EmployeeId` rather than the base class's own `Id` — PASS with
  a note for review.** The three infrastructural members the entity base contract mandates are
  all present. The inherited identifier maps to the same column rather than adding a second
  key, which is what makes "one association per employee" a structural guarantee instead of a
  handler check. Called out in [data-model.md](data-model.md#1-new-entity--employeeidentity)
  so review examines it deliberately.
- **Contract gate — SATISFIED.** The one changed response shape is versioned to v2 with v1
  preserved, and the decision is recorded above under *Contract Decisions*, as the gate
  requires. No published field is removed, no type narrowed, no `ResponseCode` value changed,
  and no envelope shape altered.
- **Audit gate — SATISFIED.** Actor attribution survives the scaffold's removal by moving to
  the token (FR-053), the trail gains the tenant (FR-036), and the two new mutations are
  audited by the existing pipeline behavior rather than by new code (FR-048).

- **Versioning gate — SATISFIED.** Only `MeController` gains a v2; the other 88 endpoints stay
  on v1. Asp.Versioning is already registered with per-controller versions and
  `SubstituteApiVersionInUrl`, so serving both requires no host reconfiguration.

**Nothing outstanding.** The three new dependencies are approved (Confirmed Decision 12).

**Result**: PASS. No new violation surfaced in design.

## Complexity Tracking

No constitutional violation requires justification. This table is intentionally empty.
