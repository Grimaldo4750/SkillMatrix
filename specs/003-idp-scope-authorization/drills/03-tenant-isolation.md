# Drill 3 — Tenant isolation

**Covers**: User Story 3. This is the drill that matters most — a leak here is a disclosure of one
organization's records to another.
**Prerequisite**: Drill 2, and the plant it created.

You need **two tenants in Gatekeeper**, each with a user holding `skillmatrix.admin`.

```bash
A='<token for admin in tenant A>'
B='<token for admin in tenant B>'
API='https://localhost:7290/api/v1'
```

Confirm they really are different organizations before starting:

```bash
for t in "$A" "$B"; do echo "$t" | cut -d. -f2 | base64 -d 2>/dev/null | jq -r '.tenant_id'; done
```

**Expect two different GUIDs.** If they match, the rest of this drill proves nothing.

---

## Step 1 — A list shows only your own organization

```bash
curl -sk -H "Authorization: Bearer $A" $API/plants | jq '.data.items[].code'
curl -sk -H "Authorization: Bearer $B" $API/plants | jq '.data.items[].code'
```

**Expect** `PLT-900` (from Drill 2) in A's list and **absent** from B's.

## Step 2 — The count agrees with the list

```bash
curl -sk -H "Authorization: Bearer $B" $API/plants | jq '.data.totalCount'
```

**Expect `0`** if tenant B has no plants. A list that filters while the count does not is a leak
through pagination.

## Step 3 — Retrieval by identifier — *the one most likely to leak*

Take the plant id from Drill 2 and fetch it as tenant **B**:

```bash
curl -sko /dev/null -w '%{http_code}\n' -H "Authorization: Bearer $B" $API/plants/<plant-id>
```

**Expect `404` — not `403`.**

A `403` would confirm the record exists, which lets one organization enumerate another's
identifiers. A list that filters correctly while `GET /{id}` does not is the classic way isolation
appears to work and does not: the list is what you look at, the identifier is what leaks.

## Step 4 — A write lands in your own organization, whatever you claim

Create a plant as **B**, and try to claim tenant A in the body:

```bash
curl -sk -X POST -H "Authorization: Bearer $B" -H "Content-Type: application/json" \
  -d '{"code":"PLT-901","name":"Tenant B Plant","legalName":"B S.A.","rfc":"ABC010101AB1","address":"Km 2","timeZoneId":"America/Mexico_City","tenantId":"<tenant A guid>"}' \
  $API/plants | jq '.responseCode'
```

**Expect** `1` (Created). Then confirm it did **not** land in A:

```bash
curl -sk -H "Authorization: Bearer $A" "$API/plants?search=PLT-901" | jq '.data.totalCount'
```

**Expect `0`.** The `tenantId` in the body must be ignored entirely.

## Step 5 — The same code is free in both organizations

As **B**, create a plant with the code A already used:

```bash
curl -sk -X POST -H "Authorization: Bearer $B" -H "Content-Type: application/json" \
  -d '{"code":"PLT-900","name":"B Also Has 900","legalName":"B S.A.","rfc":"ABC010101AB1","address":"Km 3","timeZoneId":"America/Mexico_City"}' \
  $API/plants | jq '.responseCode'
```

**Expect** `1` (Created), **not** `104` (Conflict). Uniqueness holds within an organization, never
across the deployment. A conflict here means an index was not re-keyed — and worse, it tells B that
A uses that code.

## Step 6 — Relating across the boundary fails

As **B**, create an area under **A's** plant id:

```bash
curl -sk -X POST -H "Authorization: Bearer $B" -H "Content-Type: application/json" \
  -d '{"plantId":"<A plant id>","code":"AR-900","name":"Cross Tenant Area"}' \
  $API/areas | jq '{responseCode, message}'
```

**Expect** a refusal — `103` (NotFound) or `100` (ValidationFailed). **Never** `1`.

## Step 7 — The audit trail is partitioned

Confirm directly in SQL that every row written above carries the right owner:

```sql
SELECT TenantId, COUNT(*) FROM Evidence.AuditEntries GROUP BY TenantId;
```

**Expect** one row per tenant, and **no** row with an empty GUID. An empty tenant means something
was written with no organization resolved.

---

## Pass criteria

- [ ] Lists show only your own organization's records
- [ ] Counts agree with lists
- [ ] **A foreign record answers 404, not 403**
- [ ] A client-supplied `tenantId` is ignored
- [ ] The same code is usable in both organizations
- [ ] Cross-organization relating is refused
- [ ] No audit row has an empty tenant
