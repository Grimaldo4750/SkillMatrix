# Contract: Tenancy

New contract. Mirrors Gatekeeper's tenant isolation design, per Confirmed Decisions 3 and 5,
so the deployment has one tenancy model rather than two.

## 1. Resolution order

Runs after authentication, before the endpoint.

```text
Is the caller a global administrator (super_admin = "true")?
├── YES ── X-Tenant-ID header present?
│          ├── present, well-formed  → resolve to it
│          ├── present, malformed    → 400 ValidationFailed
│          └── absent                → UNRESOLVED (cross-tenant)
└── NO  ── tenant_id claim present and well-formed?
           ├── YES → resolve to it; any X-Tenant-ID header is IGNORED
           └── NO  → UNRESOLVED
```

**The header is never honoured for an ordinary caller** (FR-025). The signed `tenant_id` claim
wins absolutely. This is the property that makes accepting the header safe at all — without
it, any user could reach any tenant by setting one.

SkillMatrix has no unauthenticated tenant-scoped endpoint, so the header has no legitimate use
outside the global-administrator case.

## 2. Isolation guarantees

| # | Guarantee | Requirement |
|---|---|---|
| G1 | A read returns only rows of the resolved tenant, enforced by a filter applied to every tenant-scoped entity centrally — not by each query | FR-028 |
| G2 | A write records the resolved tenant; a client-supplied tenant is ignored | FR-029 |
| G3 | Uniqueness holds within a tenant, never across the deployment | FR-033 |
| G4 | A record of another tenant answers `NotFound`, identically to one that does not exist | FR-034 |
| G5 | Relating two records across a tenant boundary fails validation | FR-035 |
| G6 | An operation requiring a tenant is refused when none is resolved, never served unpartitioned | FR-032 |
| G7 | A write by a global administrator with no tenant nominated is refused | FR-031 |
| G8 | The audit trail records the tenant of each operation | FR-036 |

**On G4** — returning `NotFound` rather than `Forbidden` is deliberate. `Forbidden` confirms
the record exists, which lets one tenant enumerate another's identifiers. Both answers are
wrong for the caller; only one leaks.

**On G6** — a refusal, not a pass-through. Serving a write with no tenant would create rows
belonging to no organization, which the query filter then hides from everyone, making them
invisible rather than obviously wrong.

## 3. Coverage

46 tenant-scoped entities; 2 global. Full table in [data-model.md](../data-model.md#2-tenant-column-across-the-model).

**Global**: `ThematicArea` and `SpecificOccupation` — STPS catalogs whose Spanish text is
fixed by law and appears verbatim on the DC-3. Shared by every tenant, readable by all,
writable by none through the API (FR-027).

**Included**: `AuditEntry`, so one organization's trail can be produced for inspection without
another's operations in it.

## 4. Cross-tenant administration

Available only to a caller carrying `super_admin="true"` (FR-030).

| Action | Behaviour |
|---|---|
| Nominate a tenant via `X-Tenant-ID` | Every request behaves exactly as a member of that tenant's would |
| Nominate none | Reads span all tenants; **writes are refused** (G7) |
| Nominated by a non-global caller | Header disregarded entirely; own tenant applies |
| Malformed nomination | 400 before any handler runs (FR-024) |

**Tenant list.** The frontend's selector reads the tenant list from Gatekeeper's Management
API, not from SkillMatrix (FR-038). SkillMatrix holds no tenant record and cannot name one —
it stores only identifiers.

## 5. Storage

`TenantId` is a bare `Guid` on each tenant-scoped row. No foreign key, no local tenant table,
no tenant name (FR-037). Gatekeeper owns tenants; a local table would be the second source of
truth Principle X exists to prevent.

## 6. Known sharp edges

- **Design-time model building** runs with no request and therefore no resolved tenant. The
  filter's unresolved branch passes through, so migrations and scaffolding see all rows. This
  is the same fallback Gatekeeper uses.
- **A filter bypass** — raw SQL, or explicitly ignoring query filters — defeats isolation
  entirely. Neither is used by this feature; any future use requires its own authorization
  and its own justification.
- **Navigation across a tenant boundary** returns null rather than the row, because the filter
  applies to the navigation too. That is the intended behaviour, and G5 makes the operation
  that attempted it fail rather than proceed with a null.
