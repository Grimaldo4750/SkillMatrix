# Phase 0 Research: Gatekeeper IdP Authorization & Tenant Isolation

**Feature**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md) | **Date**: 2026-08-05

The Technical Context carries no unresolved value. Every question that arose during
specification was put to the maintainer and answered before the spec was written; this
document records the technical decisions that follow from those answers, and the reasoning
behind each, so that review can challenge the reasoning rather than reconstruct it.

---

## 1. Token validation

**Decision**: Validate access tokens with `Microsoft.AspNetCore.Authentication.JwtBearer`,
configured with `Authority` set to the Gatekeeper issuer and `Audience` set to SkillMatrix's
configured audience value. Signing keys are discovered from the issuer's
`/.well-known/openid-configuration` and cached by the handler, refreshed on its own schedule.
`MapInboundClaims` is set to `false`.

**Rationale**: FR-011 requires validation against keys discovered from the issuer, and
FR-014 forbids a per-request call to the identity provider. The JWT bearer handler does
exactly this: it fetches issuer metadata once, caches the key set, and validates locally.
Writing this by hand would mean implementing RS256 verification, key-set caching, and key
rotation — bespoke session handling, which Principle X forbids outright.

`MapInboundClaims = false` matters more than it looks. The default inbound claim mapping
rewrites `sub` to the long WS-Federation `nameidentifier` URI and renames several others,
which would leave the code reading claim names that do not appear in the token Gatekeeper
actually issues. Turning it off keeps `sub`, `scope`, `tenant_id`, `super_admin`, `email`,
and `name` addressable by the names the Gatekeeper documentation uses.

**Alternatives considered**:

- *Introspection against the identity provider per request*. Rejected: violates FR-014, adds
  a network round trip to every request, and makes SkillMatrix unavailable whenever Gatekeeper
  is.
- *Hand-rolled JWT validation*. Rejected on Principle X and on the general rule that
  cryptographic verification should not be written where a maintained platform component
  exists.

---

## 2. Reading capabilities out of the `scope` claim

**Decision**: Define a `CapabilityRequirement` and a matching authorization handler that
splits every `scope` claim value on spaces and tests for the required capability among the
resulting segments. Register one policy per capability, named by the capability itself, so
that controller attributes keep their present shape.

**Rationale**: This is the single most likely source of a silent failure in the whole
feature. The existing code registers `policy.RequireClaim(scopeClaimType, scope)`, which
performs an **exact string match on the whole claim value**. The simulated scaffold emitted
one claim per scope, so exact matching worked. OAuth2 does not work that way: RFC 6749 defines
`scope` as a single space-delimited string, and Gatekeeper's own sample token shows
`"scope": "openid profile email roles offline_access"` — one claim holding five values.

Carried over unchanged, `RequireClaim("scope", "org.read")` would match only a token whose
entire scope string is exactly `org.read`, and would refuse every realistic token. The failure
mode is a uniform 403 across the whole API, which looks like a permissions misconfiguration
rather than a parsing bug, so it is worth naming here rather than discovering during the
drill.

Splitting on spaces also satisfies FR-017 for free: a segment the application does not
recognize simply never matches a registered policy, so unknown scopes cannot widen access.

**Alternatives considered**:

- *Flatten the scope claim into one claim per value during token validation, then keep
  `RequireClaim`.* Workable and slightly less code, but it hides the transformation inside
  authentication configuration where a reader looking at the authorization policy sees a claim
  shape that does not exist on the wire. Rejected for legibility.
- *Keep exact matching and require Gatekeeper to emit one claim per scope*. Rejected: it
  modifies the identity provider's behaviour, which the maintainer excluded.

**Note on the combined policy**: the present `PeopleReadOrSelf` policy is preserved in
meaning, reimplemented over the same requirement so that it too handles space-delimited
values. It remains a policy name rather than a capability, and is never published in the
catalog.

---

## 3. Tenant resolution

**Decision**: A scoped `TenantContext` implementing an `ITenantContext` abstraction
(`TenantId`, `IsResolved`), populated by a `TenantResolutionMiddleware` that runs after
authentication and before the endpoint executes. Resolution order mirrors Gatekeeper's own,
per Confirmed Decision 5:

1. Caller carries `super_admin=true` — read `X-Tenant-ID`. Present and well-formed, scope to
   it; present and malformed, reject as a validation failure; absent, leave unresolved for
   cross-tenant visibility.
2. Otherwise — the signed `tenant_id` claim wins absolutely, and any `X-Tenant-ID` header is
   ignored.
3. Neither — leave unresolved and let the pipeline refuse anything that requires a tenant.

**Rationale**: Mirroring gives the deployment one tenancy model to reason about instead of
two, and the maintainer chose it explicitly. The critical detail is step 2: the header is
**never** consulted for an ordinary authenticated caller, so a header cannot be used to escape
one's own tenant. That is FR-025, and it is the property that makes the header safe to accept
at all.

Unlike Gatekeeper, SkillMatrix has no unauthenticated tenant-scoped endpoint — there is no
register or forgot-password path here — so the header has no legitimate use outside the
super-admin case.

**Alternatives considered**:

- *Resolve the tenant inside each handler from `ICurrentUser`*. Rejected: it is exactly the
  "a query written without regard for tenancy" case FR-028 exists to prevent, and one
  forgotten handler is a cross-tenant leak.
- *A dedicated `tenant.switch` capability instead of honouring `super_admin`*. Considered and
  put to the maintainer, who chose to mirror Gatekeeper.

---

## 4. Enforcing isolation in the data layer

**Decision**: An `ITenantScoped` marker interface on the 46 tenant-scoped entities, carrying
`TenantId`. `OnModelCreating` walks the model and applies a global query filter to every
entity type implementing it, centrally, rather than repeating the filter across 48
configuration files. The filter follows Gatekeeper's short-circuit form:

> pass when the tenant is unresolved, otherwise require the row's tenant to match.

`SaveChanges` stamps `TenantId` from `ITenantContext` on every added tenant-scoped entity, so
a handler cannot set it and a client cannot supply it (FR-029).

**Rationale**: Centralising the filter is what makes FR-028's guarantee real. A filter added
per configuration file is a filter that the 49th entity, added by a future feature, will
silently not have — and the failure is invisible until it becomes a cross-tenant disclosure.
Applying it by marker interface means the compiler and the model builder, not a reviewer's
memory, decide which entities are covered.

Stamping the tenant in `SaveChanges` rather than in handlers follows the pattern
`StampCreation` already established for `CreatedOn`: infrastructural values are applied once,
by the persistence layer, on insert.

The short-circuit form is what allows a global administrator with no tenant nominated to read
across tenants without a second code path, which is FR-030.

**Alternatives considered**:

- *Filter in each repository*. Rejected: 40-plus repositories, each an opportunity to forget,
  and no compile-time signal when one does.
- *A separate database or schema per tenant*. Rejected: the constitution already anticipates
  this database joining a larger multi-system database, per-tenant schemas multiply the
  migration surface by the tenant count, and the maintainer asked to follow Gatekeeper's
  logical-isolation model.

**Known sharp edge, to be handled explicitly**: `Database.EnsureCreated`/design-time
operations run with no HTTP context and therefore no resolved tenant. Gatekeeper solves this
with a null tenant context whose `IsResolved` is false, which the short-circuit form turns
into a pass-through. SkillMatrix needs the same fallback so that design-time model building
does not fail, and the plan places it alongside the context registration.

---

## 5. Refusing operations that require a tenant

**Decision**: A `TenantValidationBehavior` in the mediator pipeline, ahead of validation and
the handler, refusing any command or query marked `ITenantScopedRequest` when the tenant is
unresolved. Every command touching a tenant-scoped entity carries the marker; the capability
catalog query does not.

**Rationale**: FR-031 and FR-032 require a refusal, not a pass-through. Without this, a global
administrator with no tenant nominated would create records with an empty tenant identifier —
rows belonging to no organization, which is a data-integrity defect that a query filter cannot
catch afterward because such rows match no tenant and simply disappear.

Placing it in the pipeline rather than in handlers follows the constitution's cross-cutting
rule, and mirrors Gatekeeper's own `TenantValidationBehavior` for the same reason.

**Alternatives considered**: A guard clause in each handler — rejected on the same
one-forgotten-handler grounds as above.

---

## 6. Uniqueness under tenancy

**Decision**: All 33 existing unique indexes are re-keyed to lead with `TenantId`. Indexes on
the two global catalogs are left alone.

**Rationale**: FR-033. Today's `Plants.Code` unique index would make a plant code claimed by
one organization unavailable to every other, and worse, would let one tenant infer another's
data by probing which codes are refused. Leading with `TenantId` scopes uniqueness correctly
and keeps the index useful for the tenant-filtered queries that now dominate.

This is the largest mechanical part of the migration and the part most likely to surface
existing seed data conflicts, which is why the quickstart schedules a data audit before the
migration is applied.

**Alternatives considered**: Application-level uniqueness checks — rejected: they race, and
the database is the only place a uniqueness guarantee actually holds.

---

## 7. The employee association

**Decision**: `EmployeeIdentity` as its own entity, with `EmployeeId` as both primary key and
foreign key to `Employee` — a one-to-zero-or-one shared-key relationship — and a `UserId`
holding the Gatekeeper `sub`, uniquely indexed together with `TenantId`. It carries the
standard entity contract and no creator column.

**Rationale**: The shared primary key is what enforces FR-040 structurally: an employee cannot
have two associations because the key would collide, so the rule needs no handler check and
cannot be violated by a race. FR-041 is enforced by the unique index on the user identifier.
Both conflicts surface as database constraint violations, which the existing exception
middleware already maps to `Conflict` (104 → 409).

Keeping it a separate entity rather than a column on `Employee` follows the maintainer's
sketch and has a real benefit: an employee record is regulated and may never be hard-deleted,
whereas an association is administrative bookkeeping that is removed when someone leaves.
Separating them lets FR-047 hold without qualification.

The absent creator column is Confirmed Decision 6: Principle XII puts actor attribution in the
audit trail, the `AuditBehavior` already writes it for every mutation, and duplicating it on
the row would create a second place to look and a second place to be wrong.

**Alternatives considered**:

- *A nullable `IdentitySubject` column on `Employee`*. Rejected by the maintainer in favour of
  a relation; it would also mean touching a regulated entity to record a non-regulated fact.
- *Matching on email*. Rejected by the maintainer; it also breaks silently whenever an address
  changes in one system and not the other.

---

## 8. Resolving the caller's own employee

**Decision**: `ICurrentUser` exposes the Gatekeeper `sub`; the employee it maps to is resolved
by the handler that needs it, through `IEmployeeIdentityRepository`, and is permitted to come
back empty.

**Rationale**: FR-043 and FR-044. The association is data, not a claim, so it cannot live on
`ICurrentUser` without a database read on every request — including the great majority of
requests that never need it. Resolving it at the point of use keeps the cost where the benefit
is.

"Permitted to come back empty" is the load-bearing part. A user with an account and no
personnel record is a normal state — the maintainer said so explicitly — and it must produce
an explanatory outcome, never a 404 dressed as an error or a null-reference failure. The
`/me` response carries a null employee identifier and the frontend renders an explanation.

**Alternatives considered**: Resolving the employee during authentication and adding it as a
claim — rejected: a database read on every authenticated request, and a stale value for the
lifetime of a token whenever an association changes.

---

## 9. Frontend sign-in

**Decision**: `react-oidc-context` over `oidc-client-ts`, configured against the Gatekeeper
authority with `response_type=code`, PKCE, `automaticSilentRenew`, and a
`WebStorageStateStore` backed by `sessionStorage`.

**Rationale**: This is the combination Gatekeeper's Integration Guide documents and its own
Admin UI uses, so the suite has one client pattern rather than two. `sessionStorage` is the
Integration Guide's own recommendation for SPAs and satisfies FR-008: tokens do not survive
the browsing session, which bounds the exposure of an XSS to the current tab.

Silent renewal satisfies FR-007 and SC-006 together — a 60-minute access token with a 14-day
refresh token means a full shift without interruption, provided renewal happens before
expiry rather than after a 401.

**Alternatives considered**:

- *In-memory token storage*, which the Integration Guide rates more secure. Rejected because
  it loses the session on every page refresh, which on a shared plant-floor terminal means
  re-authenticating constantly; `sessionStorage` is the guide's own "acceptable" middle and
  the one its Admin UI ships.
- *Hand-rolled PKCE*. Rejected: code verifier generation, state validation, and rotation
  handling are exactly the bespoke session handling Principle X forbids.

---

## 10. Capability names and the published catalog

**Decision**: Eleven capabilities, coarse, bare and dot-separated (`org.read`,
`competency.write`), defined once in `Capabilities.cs` and projected into the catalog
endpoint from those same definitions.

**Rationale**: Confirmed Decisions 7 and 9. Deriving the published catalog from the same
constants the authorization attributes use is FR-057, and it is what prevents the catalog and
the enforcement from drifting — the failure mode otherwise is an administrator granting a
permission that no longer exists, or an endpoint requiring one that was never published.

`evaluation.write` and `audit.read` are dropped because no endpoint enforces them. Gatekeeper's
sync documentation is explicit that an application's catalog names what its code enforces;
publishing an inert permission means an administrator can assign it, see it in the matrix, and
reasonably conclude it does something.

**Alternatives considered**:

- *Per-resource capabilities* (~52 entries). Genuinely better granularity, and put to the
  maintainer, who chose coarse. Coarsening later is easy; splitting later invalidates every
  role assignment already made.
- *Namespacing every name with the application*. Considered, and dropped once the suite's own
  convention turned out to be bare names, with Gatekeeper storing each application's catalog
  separately and stamping tokens with an audience.

---

## 11. Sequencing the audience switch

**Decision**: Ship audience *validation* (FR-012) behind configuration, and enable it only
after decoding one issued token confirms the audience is being stamped.

**Rationale**: Gatekeeper's own documentation warns that audience enforcement is
all-or-nothing and that enabling it before stamping is configured rejects every token,
interactive sign-ins included. Ordering it after verification turns a potential total outage
into a configuration step. It also means sessions issued before the audience was configured
must sign in again, which the quickstart states so it is expected rather than reported as a
defect.

---

## 12. Versioning the changed response

**Decision**: Add `GET /api/v2/me` with the new shape; keep `GET /api/v1/me` serving its
original field set. Only `MeController` gains a v2. Every additive change — the new
`identityUserId` field, the capability catalog endpoint, the two association endpoints — stays
on v1.

**Rationale**: Confirmed Decision 13. The earlier draft argued for changing v1 in place on the
grounds that its only consumer is this repository's own frontend. That reasoning was wrong in a
way worth naming: a published contract's protection does not depend on who is currently
consuming it, and the moment an exception is made for a known consumer, the freeze stops being
a rule and becomes a judgement call made under deadline pressure.

Versioning turned out to cost almost nothing, because v1 survives the cutover intact:

| v1 field | Preserved by |
|---|---|
| `department` (non-null) | the associated employee's department, or `""` when there is no association — the scaffold already returned `""` for an absent department claim, so no narrowing occurs |
| `employeeId` | already nullable in v1; only its resolution path changes |
| `isSimulated` | `false`, which is accurate and is the in-contract way to signal the identity provider arrived |
| `userId`, `displayName`, `scopes` | direct claim reads |

Both versions resolve from one handler with two response contracts, so there is no duplicated
logic to drift.

Additive changes stay on v1 deliberately: adding a field or a route breaks no consumer, and
minting a version for each one produces version churn that makes the version number stop
meaning "a breaking change happened here".

**Alternatives considered**:

- *Change v1 in place.* Rejected above.
- *Move the whole API to v2.* Rejected: 88 endpoints whose contracts are unchanged would gain
  a second route and a second set of documentation, for one changed response.
- *Retire v1 `/me` after the frontend migrates.* Not scheduled here. Retirement is a decision
  with its own consumers to notify, and it is cheap to leave a preserved endpoint standing.

**One honest caveat**: v1's *shape* is preserved, but the values inside `scopes` change from
`org:read` to `org.read`, because SkillMatrix no longer mints scope names. Field, name, and
type are unchanged, so no schema break occurs, and the alternative would be translating names
SkillMatrix does not own. It is stated in the contract rather than left to be discovered.

---

## 13. What is deliberately not researched

- **Whether Gatekeeper emits capabilities in the `scope` claim.** This is not a research
  question; it is a factual property of a running system that the maintainer has confirmed and
  that is verified by decoding one token. It is recorded in the plan as a blocking dependency
  with a verification step scheduled first, precisely so that it is not resolved by reasoning.
- **How Gatekeeper computes the intersection.** Out of scope. SkillMatrix consumes the
  `scope` claim it receives and does not model the derivation.
- **Migrating existing records into tenants.** The spec places this out of scope beyond
  assigning existing rows to a single initial tenant, which the migration does as a data step.
