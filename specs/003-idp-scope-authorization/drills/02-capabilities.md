# Drill 2 — Capability enforcement

**Covers**: User Story 2 — every endpoint refuses a caller who lacks its capability.
**Prerequisite**: Drill 1, and the two tokens it produced.

Throughout, `$SUP` is the supervisor token (read-only) and `$ADM` the admin token (all eleven).

```bash
SUP='<supervisor access token>'
ADM='<admin access token>'
API='https://localhost:7290/api/v1'
```

---

## Step 1 — No token is refused

```bash
curl -ki $API/plants | head -1
```

**Expect** `HTTP/1.1 401`.

Body — note it is the standard envelope, not an empty response:

```json
{ "responseCode": 101, "message": "error.identity.unauthenticated", "data": null, "errors": null }
```

## Step 2 — A malformed token is refused the same way

```bash
curl -ki -H "Authorization: Bearer not-a-real-token" $API/plants | head -1
```

**Expect** `HTTP/1.1 401` and the same body. It must **not** say why — distinguishing "expired"
from "wrong issuer" tells an unauthenticated caller about your deployment.

## Step 3 — A read capability grants reads

```bash
curl -ksi -H "Authorization: Bearer $SUP" $API/plants | head -1
```

**Expect** `HTTP/1.1 200`.

## Step 4 — A read capability does not grant writes

```bash
curl -ksi -X POST -H "Authorization: Bearer $SUP" -H "Content-Type: application/json" \
  -d '{"code":"PLT-900","name":"Should Fail","legalName":"N/A","rfc":"ABC010101AB1","address":"N/A","timeZoneId":"America/Mexico_City"}' \
  $API/plants | head -1
```

**Expect** `HTTP/1.1 403`, body `{ "responseCode": 102, "message": "error.identity.forbidden", ... }`.

**Then confirm nothing was written:**

```bash
curl -sk -H "Authorization: Bearer $SUP" "$API/plants?search=PLT-900" | jq '.data.totalCount'
```

**Expect `0`.** A 403 that still wrote the row would be the worst possible outcome.

## Step 5 — The write capability grants the write

```bash
curl -ksi -X POST -H "Authorization: Bearer $ADM" -H "Content-Type: application/json" \
  -d '{"code":"PLT-900","name":"Drill Plant","legalName":"Drill S.A. de C.V.","rfc":"ABC010101AB1","address":"Km 1","timeZoneId":"America/Mexico_City"}' \
  $API/plants | head -1
```

**Expect** `HTTP/1.1 201`. Keep the returned `id` — Drill 3 uses it.

## Step 6 — Each group is independent

With the **supervisor** token, every one of these must be `403`:

| Method | Path | Capability it needs |
|---|---|---|
| POST | `/api/v1/skill-categories` | `competency.write` |
| POST | `/api/v1/document-types` | `compliance.write` |
| POST | `/api/v1/risk-matrix` | `risk.write` |
| POST | `/api/v1/employees` | `people.write` |

```bash
for p in skill-categories document-types risk-matrix employees; do
  printf '%-20s ' "$p"
  curl -sko /dev/null -w '%{http_code}\n' -X POST -H "Authorization: Bearer $SUP" \
    -H "Content-Type: application/json" -d '{}' $API/$p
done
```

**Expect `403` on all four.** A `400` instead means the capability check passed and validation
refused it — the capability is wrong on that endpoint.

## Step 7 — An unknown capability grants nothing

If you can, add a made-up capability such as `plant.destroy` to a role in Gatekeeper, re-issue the
token, and repeat Step 4.

**Expect** still `403`. Unknown names must never widen access.

---

## Pass criteria

- [ ] 401 with envelope for no token and for a bad token, with no reason disclosed
- [ ] 200 for a read with the read capability
- [ ] 403 for a write with only the read capability, **and nothing written**
- [ ] 201 for the same write with the write capability
- [ ] All four cross-group writes refused for the supervisor
- [ ] An unrecognized capability changes nothing
