# Drill 0 — Setup: database, Gatekeeper, and first run

**Run this before any other drill.** Every later drill assumes it has passed.

Per Principle VIII, no agent creates or applies a migration. Every command below is yours to
run.

---

## 1. Recreate the database

The schema change is large — a tenant column on 46 tables, 31 unique indexes re-keyed, one new
table, and the removal of the seeded risk rows. Because development data is disposable, a single
clean initial migration is far easier to review than a diff migration that drops and recreates
half the schema.

**Drop the database.** This uses the application's own connection string, so it needs no
credentials and no transport-security flags of its own:

```powershell
dotnet ef database drop --force `
  --project backend/src/SkillMatrix.Persistence `
  --startup-project backend/src/SkillMatrix.Api
```

> **If you prefer `sqlcmd`**, add `-C`. ODBC Driver 18 defaults to `Encrypt=yes`, and a local
> SQL Server presents a self-signed certificate, so without it the connection fails with
> *"The certificate chain was issued by an authority that is not trusted"*:
>
> ```powershell
> sqlcmd -S localhost -C -Q "IF DB_ID('SkillMatrix') IS NOT NULL BEGIN ALTER DATABASE SkillMatrix SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE SkillMatrix; END"
> ```

**Delete the old migration and its snapshot:**

```powershell
Remove-Item -Recurse -Force backend/src/SkillMatrix.Persistence/Providers/SqlServer/Migrations
```

**Create one fresh migration:**

```powershell
dotnet ef migrations add InitialSchema `
  --project backend/src/SkillMatrix.Persistence `
  --startup-project backend/src/SkillMatrix.Api `
  --output-dir Providers/SqlServer/Migrations
```

**Review it before applying.** Confirm: every table except `ThematicAreas` and
`SpecificOccupations` has a `TenantId` column; every unique index leads with `TenantId`;
`EmployeeIdentities` exists with `EmployeeId` as its primary key; and there are **no** `InsertData`
calls for risk levels or thresholds.

**Apply it:**

```powershell
dotnet ef database update `
  --project backend/src/SkillMatrix.Persistence `
  --startup-project backend/src/SkillMatrix.Api
```

> **If you would rather keep the existing migration history**, add a second migration instead of
> deleting the first. It will emit `DELETE` statements for the previously seeded risk rows —
> harmless on a disposable database, but the reason the clean path is recommended.

---

## 2. Configure Gatekeeper

**Register the SkillMatrix SPA** (Applications page, or the Management API with a SuperAdmin
token). Public client, **no secret** — a browser cannot hold one.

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

`roles` is the one that matters most: it is what releases the `permission` claims the API
authorizes on.

**Set the application's custom properties:**

| Property | Value |
|---|---|
| `catalog_source_url` | `https://<host-reachable-from-the-management-api>/api/v1/capabilities` |
| `catalog_target_audience` | `skillmatrix` |

**Add the frontend origin** `http://localhost:5173` to the Identity API's `Cors:AllowedOrigins`.

---

## 3. Configure SkillMatrix

`backend/src/SkillMatrix.Api/appsettings.Development.json` — already set, confirm it matches your
server:

```json
{
  "Gatekeeper": {
    "Authority": "https://srv-qa-01.taild5cd67.ts.net",
    "Audience": "skillmatrix",
    "ValidateAudience": false,
    "RequireHttpsMetadata": true
  }
}
```

`Authority` must match the `iss` claim of issued tokens **exactly**, trailing slash included.
Leave `ValidateAudience` false until Drill 1 confirms tokens carry `aud`.

---

## 4. Run

```powershell
dotnet run --project backend/src/SkillMatrix.Api --launch-profile https
```

**Expected**: the API starts on `https://localhost:7290`. If it exits at startup complaining
about `Gatekeeper:Authority`, the options validator is doing its job — the value is missing or is
not an absolute URI.

---

## Pass criteria

- [ ] Old database dropped and migration folder deleted
- [ ] Database created, migration applied without error
- [ ] `EmployeeIdentities` table exists
- [ ] `Risk.RiskImpactLevels` is **empty** — that is correct, Drill 5 fills it
- [ ] `Compliance.ThematicAreas` has **no** `TenantId` column
- [ ] `Organization.Plants` has a `TenantId` column and its unique index leads with it
- [ ] API starts
