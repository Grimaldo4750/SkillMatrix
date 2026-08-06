# Feature Specification: Gatekeeper IdP Authorization & Tenant Isolation

**Feature Branch**: `003-idp-scope-authorization`

**Created**: 2026-08-05

**Status**: Draft

**Input**: User description: "Remove all current auth and use the Gatekeeper IdP to determine permissions. The IdP is scope-based, so permissions are scopes rather than roles. Determine the list of scopes the system requires so they can be registered in the IdP."

> **Principle I (Never Assume) — BLOCKING**: this specification MUST NOT contain an
> assumption, a best-guess default, a placeholder value, or a `[NEEDS CLARIFICATION]`
> marker. The moment a doubt arises while writing it, STOP and ask the maintainer. A spec
> with an open question is not a draft — it is incomplete work that must not proceed.

## Overview

SkillMatrix currently authenticates callers against a statically configured set of bearer
tokens — the simulated identity scaffold that Principle X authorized as a temporary,
time-boxed deviation. This feature is the sunset of that scaffold. Every element of it is
removed and replaced by the Gatekeeper identity server, which becomes the sole authority
on who the caller is, which tenant they belong to, and what they are permitted to do.

Three things change together, and they are inseparable: authentication moves to a
browser-based sign-in against Gatekeeper; authorization moves from configured token scopes
to the scopes Gatekeeper places in the access token; and the data itself becomes
partitioned by tenant, because Gatekeeper is multi-tenant and every caller now arrives
carrying a tenant identity that the system must honour.

SkillMatrix does not gain a users table, a roles table, a permissions table, or a tenants
table. It publishes the list of capabilities its own code enforces, Gatekeeper imports that
list, and an administrator assigns those capabilities to roles inside Gatekeeper. At
runtime SkillMatrix reads what the token grants and enforces it.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Sign in through the identity provider (Priority: P1)

A plant training administrator opens SkillMatrix. Instead of choosing a role from a
development sign-in screen, the browser sends them to the Gatekeeper login page, where they
enter the credentials they already use for other applications in the suite. Gatekeeper
returns them to SkillMatrix signed in, and the application shows only the areas their
permissions allow.

**Why this priority**: Nothing else in this feature can be exercised until a real token can
be obtained. It is also the change that removes the scaffold whose continued existence is a
standing constitutional deviation.

**Independent Test**: Can be fully tested by opening the application while signed out,
completing the Gatekeeper login, and confirming arrival back in SkillMatrix with the
caller's real name displayed. Delivers the whole of the authentication change on its own.

**Acceptance Scenarios**:

1. **Given** a signed-out visitor, **When** they open any application route, **Then** the
   browser is redirected to the Gatekeeper authorization endpoint and no SkillMatrix screen
   renders until sign-in completes.
2. **Given** a visitor who has completed sign-in at Gatekeeper, **When** they are returned
   to the application callback route, **Then** the session is established and they land on
   the route they originally requested.
3. **Given** a signed-in user whose access token has expired, **When** they perform any
   action, **Then** the session renews silently and the action completes without the user
   being sent back to the login page.
4. **Given** a signed-in user whose refresh token has also expired, **When** they perform
   any action, **Then** they are returned to the Gatekeeper login page and, after signing
   in, resume where they left off.
5. **Given** a signed-in user, **When** they sign out, **Then** the local session is
   cleared, the Gatekeeper session is ended, and returning to the application requires a
   fresh sign-in.
6. **Given** a request carrying no token, a malformed token, a token signed by another
   issuer, or a token naming a different audience, **When** it reaches any protected
   endpoint, **Then** the response is the standard envelope with `Unauthenticated` and no
   data is disclosed.

---

### User Story 2 - Permissions decide what each caller may do (Priority: P1)

A supervisor and a training administrator sign in to the same application. The supervisor
can read the organization catalogs and their own record but cannot change a course; the
training administrator can create and edit courses but cannot alter risk thresholds. Each
sees only the navigation entries and actions their permissions allow, and the API refuses
anything beyond them regardless of what the interface offered.

**Why this priority**: This is the substance of the request. Without it every signed-in user
would reach every endpoint.

**Independent Test**: Can be fully tested by signing in as two users holding different
permission sets and confirming that each is granted and refused the correct operations,
both through the interface and by calling the API directly.

**Acceptance Scenarios**:

1. **Given** a caller whose token grants `org.read` but not `org.write`, **When** they
   request the list of plants, **Then** the request succeeds.
2. **Given** that same caller, **When** they attempt to create, update, deactivate,
   activate, or delete a plant, **Then** the response is the standard envelope with
   `Forbidden` and nothing is written.
3. **Given** a caller whose token grants no SkillMatrix permission at all, **When** they
   reach any protected endpoint, **Then** the response is `Forbidden`, and the interface
   presents an explanatory screen rather than an empty application.
4. **Given** a caller lacking `competency.write`, **When** the interface renders a course
   list, **Then** the create, edit, and delete affordances are absent — not merely disabled.
5. **Given** an administrator who revokes a permission from a role in Gatekeeper, **When**
   an affected user's session next renews, **Then** the narrowed permission set takes effect
   without that user having to sign out and back in.

---

### User Story 3 - Each tenant sees only its own records (Priority: P1)

Two manufacturing organizations use the same SkillMatrix deployment. A user of the first
lists employees, plants, and courses and sees only their own organization's records. A
record belonging to the second organization is not merely hidden from the list — it cannot
be reached by identifier, cannot be edited, and does not appear in any count or report.

**Why this priority**: Gatekeeper is multi-tenant and every token now carries a tenant. The
moment real tokens are accepted, data belonging to different organizations shares one
database. Isolation cannot follow the cutover; it must arrive with it.

**Independent Test**: Can be fully tested by seeding records under two tenants, signing in
as a user of each, and confirming that neither can observe or affect the other's data
through any route, including direct access by identifier.

**Acceptance Scenarios**:

1. **Given** a caller bound to one tenant, **When** they list any tenant-scoped resource,
   **Then** only records belonging to their tenant are returned, and pagination totals count
   only those records.
2. **Given** that caller, **When** they request a record belonging to another tenant by its
   identifier, **Then** the response is `NotFound` — the same response as for an identifier
   that does not exist, so that existence in another tenant is not disclosed.
3. **Given** that caller, **When** they create any tenant-scoped record, **Then** the record
   is stored under their tenant, and a tenant supplied in the request body is ignored rather
   than honoured.
4. **Given** that caller, **When** they reference a related record belonging to another
   tenant — for example assigning an employee to a foreign department — **Then** the
   operation fails validation and nothing is written.
5. **Given** two tenants, **When** each creates a record whose code or name must be unique,
   **Then** both succeed, because uniqueness holds within a tenant and not across the
   deployment.
6. **Given** a caller whose token carries no tenant, **When** they reach any tenant-scoped
   endpoint, **Then** the request is refused rather than served without a partition.

---

### User Story 4 - Employees see their own record (Priority: P2)

A machine operator signs in to check the courses they have completed and the certifications
that are approaching expiry. They can see their own record and nothing about anyone else.
A colleague from the same plant who has an account but whose personnel record has not yet
been linked signs in and finds a clear explanation rather than an error.

**Why this priority**: It is the employee-facing reason the system exists, and it is the
only place where the link between an identity-provider user and a personnel record has
runtime consequence. It sits below the isolation stories because a broken link must degrade
gracefully rather than break the system.

**Independent Test**: Can be fully tested by signing in as a linked user and reading their
own record, then as an unlinked user and confirming the explanatory outcome.

**Acceptance Scenarios**:

1. **Given** a caller granted `self.read` whose identity-provider user is linked to an
   employee, **When** they request their own record, **Then** it is returned.
2. **Given** that same caller, **When** they request another employee's record by
   identifier, **Then** the response is `Forbidden`.
3. **Given** a caller granted `self.read` whose user is not linked to any employee,
   **When** they request their own record, **Then** the response reports that no personnel
   record is associated with the account, and the interface explains this rather than
   presenting a failure.
4. **Given** a caller granted `people.read`, **When** they request any employee record in
   their tenant, **Then** it is returned, whether or not that employee is linked to a user.
5. **Given** a caller granted both `self.read` and `people.read`, **When** they request any
   employee record in their tenant, **Then** the broader permission applies and the record
   is returned.

---

### User Story 5 - Administering the link between people and accounts (Priority: P2)

An HR administrator hires an employee and creates their personnel record. Separately, that
person receives an account in the identity provider. The administrator links the two so the
employee can sign in and see their own record. When the person leaves, the administrator
removes the link while the personnel record remains intact for its legally required
retention.

**Why this priority**: Without it, User Story 4 has no way to come into existence. It is
below it because the link can be established directly in the database during initial
rollout, whereas the reading of one's own record cannot be worked around.

**Independent Test**: Can be fully tested by linking an employee to a user identifier,
confirming self-service then works, unlinking, and confirming it stops.

**Acceptance Scenarios**:

1. **Given** an employee with no linked account, **When** an administrator links an
   identity-provider user identifier to them, **Then** the link is recorded and the audit
   trail captures who established it.
2. **Given** an employee who already has a linked account, **When** an administrator links
   a second user identifier to them, **Then** the operation is refused as a conflict.
3. **Given** a user identifier already linked to one employee, **When** an administrator
   links it to a second employee, **Then** the operation is refused as a conflict.
4. **Given** a linked employee, **When** an administrator removes the link, **Then** the
   personnel record is untouched, the employee can no longer see their own record, and the
   audit trail captures who removed it.
5. **Given** an employee record in one tenant, **When** an administrator attempts to link it
   from another tenant, **Then** the operation fails as though the employee did not exist.

---

### User Story 6 - Global administration across tenants (Priority: P3)

A member of the platform team investigates a support request from one organization, then
another. Rather than holding an account in each, they sign in once with a global account and
select which organization they are working in. With no organization selected, they can see
across all of them for support and reporting purposes.

**Why this priority**: It is operationally valuable but not required for either organization
to use the system. It also carries the highest risk of any story here, so it is scheduled
where it can be reviewed on its own.

**Independent Test**: Can be fully tested by signing in with a global account, selecting each
tenant in turn and confirming the data changes, then clearing the selection and confirming
cross-tenant visibility.

**Acceptance Scenarios**:

1. **Given** a caller whose token marks them a global administrator, **When** they nominate
   a tenant, **Then** every request is served within that tenant exactly as a member of it
   would experience.
2. **Given** that caller, **When** they nominate no tenant, **Then** requests are served
   across all tenants.
3. **Given** a caller who is not a global administrator, **When** they nominate a tenant
   other than their own, **Then** the nomination is disregarded entirely and their own
   tenant continues to apply.
4. **Given** any caller, **When** they nominate a tenant in a malformed way, **Then** the
   request is rejected as a validation failure before any handler executes.
5. **Given** a global administrator with no tenant nominated, **When** they create any
   tenant-scoped record, **Then** the operation is refused, because a record cannot be
   written without knowing which organization owns it.

---

### User Story 7 - Publishing the capability catalog (Priority: P3)

An identity administrator opens Gatekeeper's Permissions page for SkillMatrix and presses
Sync. Gatekeeper reads the list of capabilities SkillMatrix enforces and refreshes its copy,
so the permission matrix offers exactly those capabilities — no stale entries, no invented
ones — for assignment to roles.

**Why this priority**: It is what makes permission administration possible without hand-
maintaining a parallel list, but the system authorizes correctly whether or not a sync has
been run.

**Independent Test**: Can be fully tested by requesting the catalog endpoint directly and
confirming the returned list matches the capabilities the code enforces, then running the
sync in Gatekeeper and confirming the matrix reflects it.

**Acceptance Scenarios**:

1. **Given** the running API, **When** the catalog endpoint is requested without any
   credentials, **Then** the list of capabilities is returned in the shape Gatekeeper's sync
   consumes.
2. **Given** the catalog endpoint, **When** it is requested, **Then** the list contains every
   capability the code enforces and no capability the code does not enforce.
3. **Given** the catalog endpoint, **When** it is requested twice without an intervening
   deployment, **Then** the same list is returned, so a sync is never spuriously reported as
   having added or removed entries.
4. **Given** a capability entry, **When** it is read, **Then** it carries a stable name, a
   description an administrator can act on, and a group that keeps the matrix navigable.

---

### Edge Cases

- A token is signed by Gatekeeper and names the correct audience, but grants no SkillMatrix
  capability. The caller is authenticated and refused everywhere; the interface explains
  this rather than presenting an empty shell.
- A token carries a capability name SkillMatrix does not recognize — for example one left
  over from a previous catalog. It is disregarded; unknown names never widen access.
- A user's role changes while they are working. Their permissions change when the session
  next renews, and any request made with the still-valid prior token continues to reflect the
  prior permissions until then.
- A user is deactivated or locked out in Gatekeeper while holding a valid access token. They
  retain access until that token expires, at which point renewal is refused and they are
  signed out.
- A user's tenant is deactivated in Gatekeeper. Their next sign-in fails at the identity
  provider; a token already issued continues to be honoured by SkillMatrix until it expires.
- An employee is linked to a user account and later moves to a different tenant. The link is
  invalid from that moment and self-service returns nothing rather than data from the former
  tenant.
- The identity provider is unreachable. Signed-in users continue to work until their tokens
  expire; signing in is unavailable, and the interface says so rather than failing silently.
- Gatekeeper's catalog sync runs while SkillMatrix is being deployed and the catalog endpoint
  is briefly unavailable. The previously stored catalog remains in place and the failure is
  visible in Gatekeeper.
- A record is referenced across the tenant boundary through a relationship — a course
  assigned to a skill in another tenant. It is unreachable, and the operation that attempted
  it fails validation.
- A global administrator with no tenant selected reads a list. Records from every tenant
  appear, and each is identifiable as belonging to its own organization.
- The legally fixed STPS catalogs are read by users of every tenant simultaneously. They are
  shared and identical, and no tenant can alter them.

## Requirements *(mandatory)*

Every requirement below is fully specified. Where a detail was unknown it was settled with
the maintainer before the requirement was written, and the answer is recorded under
*Confirmed Decisions*.

### Removal of the simulated identity scaffold

- **FR-001**: The system MUST remove the simulated identity scaffold in full: the
  configured token set, its options and validation, the authentication handler that reads
  it, its claim type definitions, its sample configuration file, and its startup guard.
- **FR-002**: The system MUST remove the frontend's role-selection sign-in screen and the
  environment variables that carried per-role tokens.
- **FR-003**: The system MUST NOT retain any code path that accepts a bearer token
  validated against local configuration.
- **FR-004**: The system MUST NOT introduce password storage, credential verification,
  token issuance, or bespoke session handling, in keeping with Principle X.

### Authentication against the identity provider

- **FR-005**: The frontend MUST authenticate users through the Authorization Code flow with
  PKCE against Gatekeeper, as a public client holding no secret.
- **FR-006**: The frontend MUST request the `openid`, `profile`, `email`, `roles`, and
  `offline_access` scopes, and MUST additionally request the SkillMatrix capability scopes so
  that the granted set is the intersection of the caller's own scopes with those SkillMatrix
  publishes.
- **FR-007**: The frontend MUST renew the session silently before the access token expires,
  and MUST return the user to sign-in only when renewal is no longer possible.
- **FR-008**: The frontend MUST hold tokens in storage scoped to the browsing session, never
  in storage that persists across sessions.
- **FR-009**: The frontend MUST end both the local session and the Gatekeeper session on
  sign-out.
- **FR-010**: The frontend MUST preserve the originally requested route across sign-in and
  return the user to it afterwards.
- **FR-011**: The API MUST validate every presented token as a signed token issued by the
  configured Gatekeeper issuer, discovering the signing keys from the issuer's published
  configuration rather than holding them locally.
- **FR-012**: The API MUST reject a token whose audience is not SkillMatrix's own, once
  audience stamping is confirmed to be in place on issued tokens.
- **FR-013**: The API MUST express authentication and authorization failures as the standard
  response envelope carrying `Unauthenticated` and `Forbidden` respectively, preserving the
  behaviour the scaffold established.
- **FR-014**: The API MUST NOT call the identity provider on a per-request basis; validation
  is performed against cached issuer metadata.

### Capability-based authorization

- **FR-015**: The API MUST derive the caller's granted capabilities exclusively from the
  scope claim of the presented access token.
- **FR-016**: The API MUST NOT grant access on the basis of a role claim, a tenant
  administrator claim, or any claim other than the scope claim, with the single exception of
  the global administrator claim governed by FR-030.
- **FR-017**: The API MUST disregard any scope value it does not recognize.
- **FR-018**: Every protected endpoint MUST declare the single capability it requires, and
  MUST refuse the request when the token does not carry it.
- **FR-019**: The capability each existing endpoint requires MUST be preserved exactly as it
  is enforced today, so that this feature changes where capabilities come from and not what
  they permit.
- **FR-020**: The API MUST authorize the reading of an individual employee record under
  either `people.read` or `self.read`, narrowing a caller who holds only `self.read` to the
  employee their account is linked to.
- **FR-021**: The frontend MUST render navigation entries, screens, and actions only when the
  session carries the capability the corresponding endpoint requires, and MUST omit rather
  than disable what is not permitted.
- **FR-022**: The frontend MUST present an explanatory screen, rather than an empty
  application, to a caller authenticated with no SkillMatrix capability at all.

### Tenant isolation

- **FR-023**: The API MUST resolve the caller's tenant on every request, from the tenant
  claim of the access token for an ordinary caller and from the nominated tenant for a global
  administrator.
- **FR-024**: The API MUST reject a nominated tenant that is not a well-formed identifier as
  a validation failure, before any handler executes.
- **FR-025**: The API MUST disregard a nominated tenant presented by a caller who is not a
  global administrator, and MUST continue to apply that caller's own tenant.
- **FR-026**: Every entity except those named in FR-027 MUST carry the identifier of the
  tenant that owns it.
- **FR-027**: The catalogs whose text is fixed by Mexican law — *área temática* and
  *ocupación específica* — MUST be global, shared by every tenant, and readable but not
  writable through the API.
- **FR-028**: Every read of a tenant-scoped entity MUST be restricted to the resolved tenant
  automatically, without each query having to filter for itself, so that a query written
  without regard for tenancy cannot leak across the boundary.
- **FR-029**: Every write of a tenant-scoped entity MUST record the resolved tenant, and MUST
  ignore any tenant supplied by the client.
- **FR-030**: The API MUST treat a caller carrying the global administrator claim as
  authorized to nominate any tenant, and as operating across all tenants when none is
  nominated.
- **FR-031**: The API MUST refuse a write performed by a global administrator who has
  nominated no tenant.
- **FR-032**: An operation that requires a tenant MUST be refused when none has been
  resolved, rather than executed without a partition.
- **FR-033**: Uniqueness constraints on tenant-scoped entities MUST hold within a tenant and
  MUST NOT hold across the deployment.
- **FR-034**: A request for a tenant-scoped record belonging to another tenant MUST be
  answered as though the record did not exist, so that its existence is not disclosed.
- **FR-035**: An operation that relates two tenant-scoped records MUST fail validation when
  they belong to different tenants.
- **FR-036**: The audit trail MUST record the tenant each audited operation belongs to.
- **FR-037**: The system MUST NOT persist a tenant catalog, a user record, a role record, or
  a permission record; the tenant identifier is stored as a reference to a tenant the identity
  provider owns.
- **FR-038**: The frontend MUST offer a global administrator a means of selecting the tenant
  they are working in, and of clearing that selection, sourcing the list of tenants from the
  identity provider rather than from SkillMatrix.

### Linking employees to accounts

- **FR-039**: The system MUST record the association between an employee and an identity-
  provider user as a dedicated record, distinct from the employee record itself.
- **FR-040**: An employee MUST be associated with at most one identity-provider user.
- **FR-041**: An identity-provider user MUST be associated with at most one employee.
- **FR-042**: An identity-provider user MUST be permitted to exist with no associated
  employee, and an employee MUST be permitted to exist with no associated user.
- **FR-043**: The API MUST resolve the caller's employee record by looking up the caller's
  user identifier in the association, and MUST behave correctly when no association exists.
- **FR-044**: The absence of an association MUST NOT cause an error response, a failed
  request, or a broken screen; it means only that the caller has no own record to show.
- **FR-045**: The API MUST expose operations to establish and to remove an association,
  authorized under `people.write`.
- **FR-046**: Establishing an association that would violate FR-040 or FR-041 MUST be refused
  as a conflict.
- **FR-047**: Removing an association MUST leave the employee record intact.
- **FR-048**: Establishing and removing an association MUST be recorded in the audit trail
  with the acting user, in keeping with Principle XII.
- **FR-049**: The API MUST expose, for an employee the caller is permitted to read, whether an
  account is associated with them.

### The caller's own profile

- **FR-050**: The API MUST expose the current caller as their user identifier, display name,
  email, tenant, associated employee identifier where one exists, granted capabilities, and
  whether they are a global administrator.
- **FR-051**: The caller's display name MUST be taken from the access token, because the
  identity provider owns it.
- **FR-052**: The caller's department MUST be taken from the associated employee record, and
  MUST be absent when no association exists.
- **FR-053**: The audit trail MUST record the acting user's identifier and display name as
  observed on the token at the time of the operation.

### API versioning

- **FR-060**: The system MUST NOT break any published v1 contract. Where this feature changes
  a response shape, the changed shape MUST be published as a new version and the v1 shape MUST
  continue to be served.
- **FR-061**: The caller-profile endpoint MUST be published at version 2 carrying the fields
  FR-050 requires, while version 1 continues to serve its original field set unchanged.
- **FR-062**: Additive changes — a new field on an existing response, or an entirely new
  endpoint — MUST remain on version 1 rather than forcing consumers to a new version.

### Publishing the capability catalog

- **FR-054**: The API MUST publish the list of capabilities it enforces at a dedicated
  endpoint, in the shape Gatekeeper's catalog sync consumes: a name, a description, and a
  group for each entry.
- **FR-055**: The catalog endpoint MUST be reachable without authentication.
- **FR-056**: The catalog MUST contain every capability the code enforces and no capability
  the code does not enforce.
- **FR-057**: The catalog MUST be derived from the same definitions the endpoints authorize
  against, so the two cannot drift apart.
- **FR-058**: The catalog MUST be identical across repeated requests to the same deployment.
- **FR-059**: The catalog endpoint MUST NOT be tenant-scoped; it is reference data about the
  application rather than about any organization's records.

### Key Entities

- **EmployeeIdentity**: The association between one employee and one identity-provider user.
  Holds the employee it belongs to as both its own identifier and its reference to that
  employee, and the identity-provider user identifier, which is unique across the tenant. It
  carries the standard entity contract — an active state, a concurrency token, and a creation
  instant — and nothing more; who established or removed it is recorded in the audit trail
  rather than on the record, per Principle XII.

- **Tenant reference**: Not an entity. Every tenant-scoped entity carries the identifier of
  the organization that owns it, as a reference to a tenant the identity provider owns.
  SkillMatrix stores no tenant record, holds no tenant name, and enforces no foreign key
  against a tenant table.

- **Capability**: Not persisted. A named unit of permission the code enforces, carrying a
  stable name, an administrator-facing description, and a group. Capabilities exist in the
  application's own definitions, are published for the identity provider to import, and are
  observed at runtime in the token's scope claim.

- **Existing entities**: All entities other than *ThematicArea* and *SpecificOccupation*
  gain a tenant identifier. *ThematicArea* and *SpecificOccupation* remain global for the
  reason given in FR-027. *AuditEntry* gains a tenant identifier while remaining exempt from
  the entity base contract, as Principle XII provides.

## Capability Catalog *(the deliverable)*

These are the capabilities SkillMatrix publishes for Gatekeeper to import. Names follow the
convention already established by the other applications in the suite — lowercase,
dot-separated, resource group first. Eleven entries, each one enforced by code today.

| Name | Group | Description | Endpoints |
|---|---|---|---|
| `self.read` | Self | Read one's own profile and one's own employee record | 2 |
| `org.read` | Organization | Read plants, areas, departments, job positions, levels, shifts, and production lines | 7 |
| `org.write` | Organization | Create, update, deactivate, activate, and delete organization catalogs | 14 |
| `people.read` | People | Read any employee record and assignment history | 1 |
| `people.write` | People | Create, update, deactivate, and activate employees, and link accounts to them | 5 |
| `competency.read` | Competency | Read skills, categories, courses, certification types, awareness topics, and requirements | 8 |
| `competency.write` | Competency | Create, update, deactivate, activate, and delete competency and training catalogs | 20 |
| `compliance.read` | Compliance | Read STPS compliance catalogs, mixed commissions, and document types | 8 |
| `compliance.write` | Compliance | Create, update, deactivate, activate, and delete compliance records | 15 |
| `risk.read` | Risk | Read risk impact levels, probability levels, and thresholds | 6 |
| `risk.write` | Risk | Create, update, deactivate, activate, and delete risk configuration | 3 |

Two capabilities that exist in today's vocabulary are deliberately **not** published:
`evaluation.write` and `audit.read`. No endpoint enforces either. Gatekeeper's own guidance
is that an application's catalog names the capabilities its code actually enforces, and
publishing a capability that grants nothing would let an administrator assign a permission
with no effect. Each is added to the catalog by the feature that introduces its endpoints.

## Identity Provider Configuration *(what the maintainer performs in Gatekeeper)*

1. **Register the SkillMatrix SPA** as a public client, through the Applications page or the
   Management API: a client identifier for SkillMatrix; type `public` with no secret; the
   application's callback and post-logout URIs for each environment; the
   `authorization_code` and `refresh_token` grants; the `openid`, `email`, `profile`,
   `roles`, and `offline_access` scopes; PKCE required.
2. **Set the application's catalog source URL** to the SkillMatrix API's capability catalog
   endpoint, reachable from wherever the Management API runs.
3. **Set the application's catalog target audience** to SkillMatrix's audience value. This
   both scopes the sync's machine token and stamps the audience on user tokens issued to the
   SkillMatrix client.
4. **Press Sync** on the Permissions page for the SkillMatrix application, and confirm eleven
   capabilities are imported.
5. **Assign capabilities to roles** in the permission matrix, and assign those roles to
   users.
6. **Add the SkillMatrix frontend origin** to the Identity API's allowed CORS origins, for
   each environment.
7. **Verify audience stamping** by decoding one issued user token before FR-012 is switched
   on, since enabling audience enforcement ahead of stamping rejects every token including
   interactive sign-ins.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A user signs in with their existing organizational credentials and reaches
  their landing screen in under 15 seconds, with no SkillMatrix-specific credential to
  remember.
- **SC-002**: No configured credential, token value, or role-to-token mapping remains
  anywhere in the codebase or in any configuration file the application reads.
- **SC-003**: 100% of protected endpoints refuse a request whose token lacks the required
  capability, verified endpoint by endpoint.
- **SC-004**: 100% of tenant-scoped resources return nothing belonging to another tenant,
  verified across listing, retrieval by identifier, counting, and relating.
- **SC-005**: A permission change made in the identity provider takes effect for an affected
  user within one token lifetime, without that user signing out.
- **SC-006**: A user works continuously for a full shift without being interrupted to sign
  in again.
- **SC-007**: An administrator can grant a new user every capability they need without
  editing SkillMatrix configuration or deploying SkillMatrix.
- **SC-008**: A catalog sync in the identity provider reports the eleven capabilities and
  reports no additions or removals when repeated against an unchanged deployment.
- **SC-009**: An employee with no associated account signs in and reaches an explanatory
  screen, with no failed request recorded and no error surfaced.
- **SC-010**: A global administrator switches between organizations and the visible data
  changes completely, with no record of the previous organization remaining on screen.

## Confirmed Decisions

Answers given by the maintainer during specification. Recorded here in place of assumptions,
per Principle I.

1. **Employee-to-account association is a dedicated record.** An `EmployeeIdentity` relating
   an employee to an identity-provider user identifier, consulted by SkillMatrix. One
   employee has at most one user; a user may exist with no employee. The identity provider is
   never modified — only configured.
2. **Self-service depends on both capability and association.** The caller's user identifier
   resolves to an employee through the association. The employee may not exist, and that
   outcome must not break anything.
3. **Full tenant isolation**, following Gatekeeper's own tenant isolation design: automatic
   query restriction, an explicit refusal when a tenant is required but unresolved, and
   uniqueness within a tenant.
4. **All operational data is tenant-scoped**; the STPS legal catalogs remain global.
5. **Global administrators mirror Gatekeeper exactly**: the global administrator claim is
   honoured, a nominated tenant scopes the caller into it, and nominating none grants
   cross-tenant visibility.
6. **The association record follows the constitution, not the original sketch.** Actor
   attribution lives in the audit trail; the record carries no creator column. Principle XII
   needs no amendment.
7. **Capabilities are coarse** — one read and one write per resource group, matching what the
   code enforces today, rather than one pair per resource.
8. **The capability catalog endpoint is anonymous to begin with.** Whether it should require
   a machine token is under investigation by the maintainer and is a configuration change, not
   a redesign.
9. **Capability names are bare and dot-separated**, matching the convention the other
   applications in the suite already use, rather than prefixed with the application name.
   Gatekeeper stores each application's catalog separately and stamps tokens with an audience,
   so a prefix would add length without adding distinction.
10. **The scope claim carries the intersection of the caller's scopes and the resource's
    published scopes.** The identity provider's current documentation describes its scope list
    as a closed set of five OIDC scopes and does not document capability delivery to resource
    applications; the maintainer has confirmed that documentation is mistaken and that the
    scope claim is the carrier. This is the single external behaviour the feature depends on,
    and it is verified first — see *Dependencies*.
11. **Follow the identity provider's formats, and make whatever changes that requires.** Where
    SkillMatrix's existing shape disagrees with what Gatekeeper issues, Gatekeeper wins. This
    settles the scope claim as a single space-delimited string rather than one claim per value,
    and it settles the capability naming convention.
12. **The identity provider's own client libraries are approved.** The packages Gatekeeper's
    Integration Guide documents and its Admin UI uses are adopted rather than substituted.
13. **Version the API rather than break it.** The changed caller-profile shape is published as
    version 2 and version 1 keeps serving its original field set. Additive changes stay on
    version 1.
14. **The risk matrix stays per-organization.** Its five probability levels, five impact levels,
    and score bands are no longer baked into a migration, because a seeded row's identifier must
    be fixed and a fixed identifier can belong to only one organization — every organization
    after the first would have received an empty scale it has no use case to populate. They are
    created when an organization is provisioned instead, which brings a limited form of
    provisioning into scope; see *Out of Scope*.

## Dependencies

- **Gatekeeper emits SkillMatrix capabilities in the scope claim.** Everything in User Story 2
  rests on this. It is confirmed by the maintainer but contradicts the current published
  documentation, so it is verified before implementation proceeds, by decoding one access
  token issued to a user holding a role with SkillMatrix capabilities assigned.
- **Gatekeeper stamps the configured audience on user tokens**, required before FR-012 is
  enforced.
- **Gatekeeper's Management API exposes the tenant list** to a global administrator, required
  by FR-038.
- **A database migration** adding the tenant identifier across the schema and creating the
  association record. Per Principle VIII this is authored as commands for the maintainer to
  execute and is never applied by tooling.

## Out of Scope

- Administering users, roles, tenants, or permission assignments from within SkillMatrix.
  All of it belongs to Gatekeeper.
- Machine-to-machine access to the SkillMatrix API. No confidential client is registered and
  no client-credentials path is built.
- Provisioning identity-provider accounts when an employee is hired. The association is
  established against an account that already exists.
- Migrating existing records into tenants beyond assigning them to a single initial tenant.
- Tenant provisioning in general — creating an organization, its plants, or its catalogs.
  **One exception, added by Confirmed Decision 14**: an organization's risk matrix must be
  created for it, because the matrix is fixed-size and has no create use case, so an
  organization without one cannot perform a risk assessment and cannot fix that itself.
- Changing which capability any existing endpoint requires. FR-019 fixes them as they are.
