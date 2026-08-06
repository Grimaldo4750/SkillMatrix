# Drill 4 — Linking employees to accounts, and self-service

**Covers**: User Stories 4 and 5 (the API side; the screens come with the frontend).
**Prerequisite**: Drill 3.

```bash
ADM='<admin token, tenant A>'
EMP='<token for a user holding only self.read, tenant A>'
API='https://localhost:7290/api/v1'
```

Create the `skillmatrix.employee` role in Gatekeeper with **only** `self.read`, assign it to a
test user, and sign in as them to get `$EMP`.

---

## Step 1 — An unlinked account is a normal state, not an error

```bash
curl -sk -H "Authorization: Bearer $EMP" $API/../v2/me | jq '{responseCode, employeeId: .data.employeeId, department: .data.department}'
```

**Expect:**

```json
{ "responseCode": 0, "employeeId": null, "department": null }
```

**`responseCode` must be `0` (Success), not an error.** The caller has an account and no personnel
record — that is an explanation to show, never a failure.

## Step 2 — Version 1 of the same endpoint is unchanged

```bash
curl -sk -H "Authorization: Bearer $EMP" $API/me | jq '.data | keys'
```

**Expect exactly six keys:**

```json
["department","displayName","employeeId","isSimulated","scopes","userId"]
```

and `isSimulated` is `false`, `department` is `""`. No field removed, no type narrowed — a
consumer written against version 1 still works.

## Step 3 — Create an employee to link to

```bash
curl -sk -X POST -H "Authorization: Bearer $ADM" -H "Content-Type: application/json" \
  -d '{"employeeNumber":"E-900","firstName":"Drill","paternalSurname":"Subject","curp":"XEXX010101HNEXXXA4","rfc":"XEXX010101000","socialSecurityNumber":"12345678901","birthDate":"1990-01-01","hireDate":"2020-01-01", ...}' \
  $API/employees | jq '.data.id'
```

> Fill the remaining required fields from the employee contract; the drill only needs the id.

Call it `$EMPLOYEE_ID`. Take the employee user's `sub` from their token:

```bash
echo "$EMP" | cut -d. -f2 | base64 -d 2>/dev/null | jq -r '.sub'
```

Call it `$USER_ID`.

## Step 4 — Link them

```bash
curl -ksi -X PUT -H "Authorization: Bearer $ADM" -H "Content-Type: application/json" \
  -d "{\"userId\":\"$USER_ID\"}" $API/employees/$EMPLOYEE_ID/identity | head -1
```

**Expect** `HTTP/1.1 201`.

## Step 5 — Self-service now resolves

```bash
curl -sk -H "Authorization: Bearer $EMP" $API/../v2/me | jq '{employeeId: .data.employeeId, department: .data.department}'
```

**Expect** `employeeId` equal to `$EMPLOYEE_ID`, and `department` populated from the employee's
record rather than from the token.

```bash
curl -sko /dev/null -w '%{http_code}\n' -H "Authorization: Bearer $EMP" $API/employees/$EMPLOYEE_ID
```

**Expect `200`** — reading one's own record under `self.read` alone.

## Step 6 — Another employee's record is refused

```bash
curl -sko /dev/null -w '%{http_code}\n' -H "Authorization: Bearer $EMP" $API/employees/<some other employee id>
```

**Expect `403`.** The caller reached the endpoint (the policy admits `self.read`) and the handler
narrowed them to their own record.

## Step 7 — Both conflicts are refused

**A second account for the same employee:**

```bash
curl -sko /dev/null -w '%{http_code}\n' -X PUT -H "Authorization: Bearer $ADM" \
  -H "Content-Type: application/json" -d '{"userId":"99999999-9999-9999-9999-999999999999"}' \
  $API/employees/$EMPLOYEE_ID/identity
```

**Expect `409`.**

**The same account on a second employee** — create another employee, then:

```bash
curl -sko /dev/null -w '%{http_code}\n' -X PUT -H "Authorization: Bearer $ADM" \
  -H "Content-Type: application/json" -d "{\"userId\":\"$USER_ID\"}" \
  $API/employees/<second employee id>/identity
```

**Expect `409`.**

## Step 8 — Cross-organization linking fails as though absent

As the **tenant B** admin, try to link A's employee:

```bash
curl -sko /dev/null -w '%{http_code}\n' -X PUT -H "Authorization: Bearer $B" \
  -H "Content-Type: application/json" -d '{"userId":"88888888-8888-8888-8888-888888888888"}' \
  $API/employees/$EMPLOYEE_ID/identity
```

**Expect `404`**, not `403` — same reasoning as Drill 3 Step 3.

## Step 9 — Unlinking leaves the employee intact

```bash
curl -sko /dev/null -w '%{http_code}\n' -X DELETE -H "Authorization: Bearer $ADM" \
  $API/employees/$EMPLOYEE_ID/identity
```

**Expect `204`.** Then:

```bash
curl -sko /dev/null -w '%{http_code}\n' -H "Authorization: Bearer $ADM" $API/employees/$EMPLOYEE_ID
curl -sk -H "Authorization: Bearer $EMP" $API/../v2/me | jq '.data.employeeId'
```

**Expect** `200` for the employee — the personnel record survives, as a regulated record must —
and `null` for the caller's own record.

## Step 10 — The audit trail recorded both operations

```sql
SELECT EntityType, Action, ActingUserId, OccurredOn
FROM Evidence.AuditEntries
WHERE EntityType = 'EmployeeIdentity'
ORDER BY OccurredOn;
```

**Expect** a Created row and a HardDeleted row, each naming the administrator who acted. This is
why the association carries no creator column of its own.

---

## Pass criteria

- [ ] Unlinked account returns Success with nulls, never an error
- [ ] Version 1 of `/me` still returns exactly its six original keys
- [ ] Link returns 201; self-service then resolves
- [ ] Own record readable under `self.read`; another's refused with 403
- [ ] Both conflict cases return 409
- [ ] Cross-organization link returns 404
- [ ] Unlink returns 204 and the employee record survives
- [ ] Both operations appear in the audit trail with the acting user
