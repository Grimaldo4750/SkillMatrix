# Drill 1 — The capability catalog and the token

**Covers**: User Story 7, plus the one thing about your identity provider this feature depends on.
**Prerequisite**: Drill 0.

---

## Step 1 — The catalog answers without a token

```bash
curl -k https://localhost:7290/api/v1/capabilities
```

**Expect** HTTP 200 and a **plain array** — not the response envelope. This is the only endpoint
that answers outside the envelope, because its consumer is Gatekeeper's synchronizer rather than
this system's own client.

```json
[
  { "name": "self.read", "description": "Read one's own profile and one's own employee record", "group": "Self" },
  { "name": "org.read",  "description": "Read plants, areas, departments, job positions, levels, shifts, and production lines", "group": "Organization" }
]
```

**Count check:**

```bash
curl -sk https://localhost:7290/api/v1/capabilities | jq 'length'
```

**Expect exactly `11`.**

## Step 2 — The order is stable

Run it twice and compare:

```bash
curl -sk https://localhost:7290/api/v1/capabilities | jq -r '.[].name' > /tmp/cap1.txt
curl -sk https://localhost:7290/api/v1/capabilities | jq -r '.[].name' > /tmp/cap2.txt
diff /tmp/cap1.txt /tmp/cap2.txt && echo "STABLE"
```

**Expect** `STABLE`. If the order varies, every Gatekeeper sync will report phantom additions and
removals.

The eleven, in order: `self.read`, `org.read`, `org.write`, `people.read`, `people.write`,
`competency.read`, `competency.write`, `compliance.read`, `compliance.write`, `risk.read`,
`risk.write`.

## Step 3 — Sync in Gatekeeper

Permissions page → the SkillMatrix application → **Sync**.

**Expect** 11 total, 11 added on the first run.

Press **Sync again** with nothing redeployed.

**Expect 0 added, 0 removed.** Anything else means Step 2 is lying.

## Step 4 — Assign capabilities to a role, and the role to a user

In Gatekeeper, create two roles scoped to the SkillMatrix application:

| Role | Capabilities |
|---|---|
| `skillmatrix.supervisor` | `self.read`, `org.read`, `people.read`, `competency.read`, `compliance.read`, `risk.read` |
| `skillmatrix.admin` | all eleven |

Assign `skillmatrix.supervisor` to one test user and `skillmatrix.admin` to another.

## Step 5 — Confirm the token carries what the API reads *(the important one)*

Sign the supervisor user in through any registered SkillMatrix client, capture the access token,
and decode it:

```bash
echo '<access-token>' | cut -d. -f2 | base64 -d 2>/dev/null | jq '{aud, tenant_id, scope, permission, super_admin}'
```

**Expect:**

```json
{
  "aud": "skillmatrix",
  "tenant_id": "<a real tenant GUID>",
  "scope": "openid email profile roles offline_access",
  "permission": ["self.read", "org.read", "people.read", "competency.read", "compliance.read", "risk.read"],
  "super_admin": null
}
```

**What each line proves:**

- `permission` present and populated → the API can authorize. **This is the whole feature.** If it
  is absent, the role has no capabilities assigned, or the client did not request `roles`.
- `scope` holding only the five standard values → correct, and deliberately ignored by the API.
- `aud` present → you may set `Gatekeeper:ValidateAudience` to `true` and restart. Sessions issued
  before the audience was configured will need a fresh sign-in.
- `tenant_id` present → tenant isolation has something to resolve.

Keep this token. Drills 2–5 use it.

---

## Pass criteria

- [ ] Catalog returns 11 entries anonymously, as a plain array
- [ ] Repeated sync reports 0 added, 0 removed
- [ ] A user's token carries a populated `permission` array
- [ ] `scope` holds only the five OIDC values
- [ ] `aud` is `skillmatrix`
