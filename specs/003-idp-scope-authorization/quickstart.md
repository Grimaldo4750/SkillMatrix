# Quickstart: Gatekeeper IdP Authorization & Tenant Isolation

**Feature**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md) | **Date**: 2026-08-05

How to configure, migrate, run, and validate this feature. Every step here is performed by the
maintainer. Per Principles VIII and XIV, no agent creates or applies a migration, and no agent
runs a test command.

---

## Step 0 — Verify the blocking dependency *(do this first)*

Everything in User Story 2 rests on Gatekeeper emitting SkillMatrix capability names in the
`scope` claim. All three Gatekeeper documents supplied enumerate token claims and registrable
application scopes as closed sets containing no capability entry. You have confirmed the
documentation is mistaken. This step confirms it against the running server.

1. In Gatekeeper, assign at least one SkillMatrix capability (for example `org.read`) to a
   role, and that role to a test user.
2. Sign that user in through any registered SkillMatrix client and capture the access token.
3. Decode it at `jwt.io`, or:

```bash
echo '<access-token>' | cut -d. -f2 | base64 -d 2>/dev/null | jq '{scope, tenant_id, super_admin, aud}'
```

**Expected**: `scope` contains `org.read` alongside the OIDC scopes.

**If it does not**: stop. User Story 2 has no mechanism, and the spec returns for revision
before any code is written. Stories 1, 3, 4, 5, 6, and 7 are unaffected.

---

## Step 1 — Register SkillMatrix in Gatekeeper

Applications page, or the Management API. Public client, no secret.

```json
{
  "clientId": "skillmatrix-spa",
  "displayName": "SkillMatrix",
  "type": "public",
  "redirectUris": ["http://localhost:5173/callback"],
  "postLogoutRedirectUris": ["http://localhost:5173"],
  "grantTypes": ["authorization_code", "refresh_token"],
  "scopes": ["openid", "email", "profile", "roles", "offline_access"],
  "requirePkce": true
}
```

Then set the application's custom properties:

| Property | Value |
|---|---|
| `catalog_source_url` | `https://<skillmatrix-api-host>/api/v1/capabilities` — reachable from wherever the Management API runs |
| `catalog_target_audience` | `skillmatrix` |

Add the SkillMatrix frontend origin to the Identity API's `Cors:AllowedOrigins`.

> **Networking**: inside a container, `localhost` is that container. Use compose service DNS
> for container-to-container, and `host.docker.internal:<port>` when the Management API must
> reach an API running on the host.

---

## Step 2 — Configure SkillMatrix

**Backend** — `appsettings.Development.json`:

```json
{
  "Gatekeeper": {
    "Authority": "https://srv-qa-01.taild5cd67.ts.net",
    "Audience": "skillmatrix",
    "ValidateAudience": false
  },
  "Tenancy": {
    "InitialTenantId": "<the tenant existing records belong to>"
  }
}
```

`ValidateAudience` stays **false** until Step 6. Gatekeeper's own documentation warns that
audience enforcement is all-or-nothing: enabling it before stamping is confirmed rejects every
token, interactive sign-ins included.

**Frontend** — `.env.development`:

```text
VITE_API_BASE_URL=https://localhost:7290
VITE_OIDC_AUTHORITY=https://srv-qa-01.taild5cd67.ts.net
VITE_OIDC_CLIENT_ID=skillmatrix-spa
VITE_OIDC_REDIRECT_URI=http://localhost:5173/callback
VITE_OIDC_POST_LOGOUT_REDIRECT_URI=http://localhost:5173
```

Delete the five `VITE_SIMULATED_TOKEN_*` variables and `appsettings.SimulatedIdentity.sample.json`.

---

## Step 3 — Audit the data, then migrate

**Audit first.** The migration re-keys 33 unique indexes to lead with `TenantId` and backfills
every existing row to `Tenancy:InitialTenantId`. Confirm before applying:

```sql
SELECT COUNT(*) FROM People.Employees;          -- expect all rows to belong to one organization
SELECT Code, COUNT(*) FROM Organization.Plants GROUP BY Code HAVING COUNT(*) > 1;  -- expect empty
```

Existing rows all land in one tenant, so no re-keyed index can newly conflict. The audit
confirms rather than assumes it.

**Then create and apply the migration.** These commands are for you to run; the agent does not
run them (Principle VIII).

```powershell
dotnet ef migrations add AddTenantIsolationAndEmployeeIdentity `
  --project src/SkillMatrix.Persistence `
  --startup-project src/SkillMatrix.Api `
  --output-dir Providers/SqlServer/Migrations
```

Review the generated migration before applying — in particular that the `TenantId` backfill
precedes the unique-index re-key, or index creation fails on a column full of empty GUIDs.

```powershell
dotnet ef database update `
  --project src/SkillMatrix.Persistence `
  --startup-project src/SkillMatrix.Api
```

---

## Step 4 — Run

```powershell
dotnet run --project backend/src/SkillMatrix.Api --launch-profile https
```

```bash
npm --prefix frontend run dev
```

---

## Step 5 — Sync the capability catalog

Confirm the endpoint first — it is anonymous, so no token is needed:

```bash
curl -k https://localhost:7290/api/v1/capabilities | jq 'length'
```

**Expected**: `11`.

Then press **Sync** on Gatekeeper's Permissions page for the SkillMatrix application. It should
report 11 total. Press it again with nothing redeployed: it must report **0 added, 0 removed**
(SC-008). Anything else means the catalog is not stably ordered.

Assign capabilities to roles in the matrix, and roles to users.

---

## Step 6 — Enable audience validation

Only after confirming a real user token carries `"aud": "skillmatrix"` (the Step 0 decode
already shows it).

Set `Gatekeeper:ValidateAudience` to `true` and restart the API.

**Expected**: tokens naming the audience succeed; tokens without it are refused. **Sessions
established before the audience was configured must sign in again.** This is expected, not a
defect.

---

## Step 7 — Validation drills

Manual drill guides ship with each user story under `drills/`, per Principle XIV. Run them in
this order — each assumes the previous has passed.

| Order | Drill | Story | Proves |
|---|---|---|---|
| 1 | `drills/sign-in.md` | US1 | PKCE round trip, silent renewal, sign-out, rejection of bad tokens |
| 2 | `drills/capabilities.md` | US2 | Each capability grants and refuses correctly, at the API and in the interface |
| 3 | `drills/capability-catalog.md` | US7 | The catalog is complete, exact, and stable across syncs |
| 4 | `drills/tenant-isolation.md` | US3 | Listing, retrieval by identifier, counting, uniqueness, and cross-tenant relating |
| 5 | `drills/employee-identity.md` | US5 | Link, both conflict cases, unlink, cross-tenant refusal |
| 6 | `drills/self-service.md` | US4 | Own record readable; another refused; unlinked account explained; **v1 `/me` still serves its original field set** |
| 7 | `drills/cross-tenant.md` | US6 | Tenant selection, cross-tenant read, write refused with none selected |

**v1 regression check**, part of drill 6 — confirm the preserved contract has not drifted:

```bash
curl -k -H "Authorization: Bearer <token>" https://localhost:7290/api/v1/me \
  | jq '.data | keys'
```

**Expected exactly**: `["department","displayName","employeeId","isSimulated","scopes","userId"]`
— six keys, no more and no fewer, with `isSimulated` now `false`.

**The single most important drill step** is `tenant-isolation.md`'s retrieval-by-identifier
case. A list that filters correctly while `GET /{id}` does not is the most likely way isolation
appears to work and does not — the list is what you look at, and the identifier is what leaks.

---

## Step 8 — End-to-end suite

Authored last, after all seven stories are implemented, against the mocked database double in
`SkillMatrix.IntegrationTests`. Per Principle XIV **no agent executes it**. You run it:

```powershell
dotnet test backend/SkillMatrix.sln
```

---

## Troubleshooting

| Symptom | Cause |
|---|---|
| Every request 403, valid token, correct capabilities | The `scope` claim is space-delimited in one claim value. An exact-match policy refuses every realistic token. See [research.md §2](research.md). |
| Every request 401 immediately after Step 6 | Audience enforcement enabled before stamping was confirmed, or existing sessions predate the audience. Re-sign-in; if it persists, set `ValidateAudience` false and redo Step 0. |
| Sign-in loops between app and Gatekeeper | `redirect_uri` does not exactly match a registered value, or the frontend origin is missing from `Cors:AllowedOrigins`. |
| Lists are empty for every caller | Tenant unresolved, or existing rows were not backfilled to `Tenancy:InitialTenantId`. |
| A global administrator sees nothing anywhere | Expected when no tenant is nominated **and** the filter's unresolved branch is wrong — unresolved must pass through, not match an empty GUID. |
| Sync reports additions and removals every time | The catalog is not stably ordered (FR-058). |
| `/me` returns null `employeeId` | Normal for an account with no association. Not an error (FR-044). |
