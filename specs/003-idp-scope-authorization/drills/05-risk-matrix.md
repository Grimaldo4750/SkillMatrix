# Drill 5 — Provisioning an organization's risk matrix

**Covers**: the risk matrix under tenancy. Its rows are no longer baked into a migration, because
a seeded row's identifier must be fixed and a fixed identifier can belong to only one
organization — every organization after the first would have received an empty scale.
**Prerequisite**: Drill 3 (two tenants).

```bash
A='<admin token, tenant A>'
B='<admin token, tenant B>'
API='https://localhost:7290/api/v1'
```

---

## Step 1 — A new organization starts with nothing

```bash
curl -sk -H "Authorization: Bearer $A" $API/risk-probability-levels | jq '.data | length'
curl -sk -H "Authorization: Bearer $A" $API/risk-impact-levels | jq '.data | length'
curl -sk -H "Authorization: Bearer $A" $API/risk-thresholds | jq '.data | length'
```

**Expect `0`, `0`, `0`.** That is the correct starting state, and it is why this endpoint exists:
the scales are fixed-size with no per-row create endpoint, so an empty matrix cannot be filled any
other way.

## Step 2 — Provision the matrix

```bash
curl -ksi -X POST -H "Authorization: Bearer $A" $API/risk-matrix | head -1
```

**Expect** `HTTP/1.1 201` and:

```json
{ "responseCode": 1, "data": { "probabilityLevels": 5, "impactLevels": 5, "thresholds": 5 } }
```

## Step 3 — Confirm the shape

```bash
curl -sk -H "Authorization: Bearer $A" $API/risk-probability-levels \
  | jq -r '.data[] | "\(.value)  \(.name)  \(.colorToken)"'
```

**Expect exactly:**

```text
1  Very Low   success
2  Low        success
3  Medium     warning
4  High       warning
5  Very High  danger
```

Impact levels are identical. Bands:

```bash
curl -sk -H "Authorization: Bearer $A" $API/risk-thresholds \
  | jq -r '.data[] | "\(.minimumScore)-\(.maximumScore)  \(.riskLevelName)"'
```

**Expect:**

```text
1-5    Very Low
6-10   Low
11-15  Medium
16-20  High
21-25  Very High
```

Score is probability × impact, so 1–25 — covered with no gap and no overlap.

## Step 4 — It cannot be run twice

```bash
curl -sko /dev/null -w '%{http_code}\n' -X POST -H "Authorization: Bearer $A" $API/risk-matrix
```

**Expect `409`.** This is what keeps the matrix fixed at five by five: the endpoint creates the
set whole or refuses, and there is no endpoint at all that adds a single level or band.

## Step 5 — Each organization has its own

```bash
curl -sk -H "Authorization: Bearer $B" $API/risk-probability-levels | jq '.data | length'
```

**Expect `0`** — tenant A's matrix is invisible to B. Provision B's:

```bash
curl -sko /dev/null -w '%{http_code}\n' -X POST -H "Authorization: Bearer $B" $API/risk-matrix
curl -sk -H "Authorization: Bearer $B" $API/risk-probability-levels | jq '.data | length'
```

**Expect `201` then `5`.** Both organizations now have independent matrices with the same shape
and different rows.

## Step 6 — Rows remain editable

Take a level id from A and rename it:

```bash
curl -sko /dev/null -w '%{http_code}\n' -X PUT -H "Authorization: Bearer $A" \
  -H "Content-Type: application/json" \
  -d '{"name":"Remote","description":"Renamed in drill","colorToken":"success","rowVersion":"<row version>"}' \
  $API/risk-probability-levels/<level id>
```

**Expect `200`**, and B's level 1 is still `Very Low` — editing is per organization.

## Step 7 — Read capability alone cannot provision

```bash
curl -sko /dev/null -w '%{http_code}\n' -X POST -H "Authorization: Bearer $SUP" $API/risk-matrix
```

**Expect `403`.** Provisioning is a `risk.write` operation.

---

## Pass criteria

- [ ] A fresh organization has zero levels and zero bands
- [ ] Provisioning creates 5 + 5 + 5 and returns 201
- [ ] The values match the standard shape exactly
- [ ] A second attempt returns 409
- [ ] Each organization's matrix is independent
- [ ] Individual rows remain editable per organization
- [ ] `risk.read` alone cannot provision
