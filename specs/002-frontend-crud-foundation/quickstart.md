# Quickstart: Frontend CRUD Foundation

How to run and validate this feature end to end. Implementation detail belongs in `tasks.md`;
this document is the run-and-verify guide. Each user story's own numbered manual UI drill guide
ships alongside that story's implementation tasks (Principle XIV) rather than living here — this
document only gets the application running and points at where those drills apply.

## Prerequisites

- Node.js 24.x and npm 11.x (or newer)
- The `001-training-backend-foundation` backend running locally per that feature's own
  `quickstart.md`, including a database that has run its migration and the simulated identity
  section configured with five tokens (one per role)

## 1. Configure

Copy the example environment file and fill in the same five token values already configured on
the backend side — see [contracts/session.md](./contracts/session.md) for the exact variable
names and [identity.md](../001-training-backend-foundation/contracts/identity.md) for where
those values are configured on the backend.

```bash
cp frontend/.env.local.example frontend/.env.local
```

`frontend/.env.local` (git-ignored) also carries the backend's base URL:

```text
VITE_API_BASE_URL=https://localhost:5001
VITE_SIMULATED_TOKEN_EMPLOYEE=
VITE_SIMULATED_TOKEN_SUPERVISOR=
VITE_SIMULATED_TOKEN_EVALUATOR=
VITE_SIMULATED_TOKEN_TRAININGADMIN=
VITE_SIMULATED_TOKEN_SYSTEMADMIN=
```

## 2. Install and run

```bash
npm install --prefix frontend
```

```bash
npm run dev --prefix frontend
```

## 3. Validate the sign-in screen (User Story 1)

1. Open the running application. Confirm the sign-in screen offers exactly five roles and no
   password or token field.
2. Sign in as `Employee`. Confirm the sidebar shows no catalog sections (only a personal
   profile view is reachable, per FR-015).
3. Reload the page. Confirm the session survives and the sign-in screen is not shown again.
4. Sign out. Confirm the sign-in screen returns and the sidebar is no longer reachable.
5. Sign in as `SystemAdmin`. Confirm every sidebar section is visible.

## 4. Validate one full catalog chain (User Stories 2 and 3)

Signed in as `SystemAdmin` or `TrainingAdmin`:

1. Create one Plant, one Area under it, one Department under that Area, one Production Line
   under that Department, one Shift at the Plant, one Job Position under the Department, and
   one Job Position Level under that Job Position.
2. Open the Plant's detail view and confirm its obligation set is shown (FR-011).
3. Create one Employee against the Job Position Level, Production Line, and Shift created
   above. Confirm the employee's assignment history shows one open assignment.
4. Edit the employee's Job Position Level. Confirm the assignment history shows the prior
   assignment closed and a new one opened.
5. Deactivate, then reactivate, the employee. Then terminate the employee with a termination
   date and reason, and confirm the record shows as ended.

## 5. Validate scope-driven visibility (cross-cutting)

1. Sign in as `Supervisor`. Confirm every section from step 4 is visible read-only: no create,
   edit, deactivate, activate, delete, terminate, or formal-activation control is rendered
   anywhere.
2. Attempt to navigate directly to a write-only URL (for example an employee's edit route)
   while signed in as `Supervisor`. Confirm the same block applies as if the link did not
   exist (FR-007).

## 6. Validate the remaining catalog groups (User Stories 4, 5, 6)

Signed in as `TrainingAdmin` (competency, compliance) and `SystemAdmin` (risk, since
`TrainingAdmin` holds no `risk:write`):

1. Create a Skill Category, then attempt to save a critical Skill with no coverage requirement
   and confirm it is refused; add one coverage requirement and confirm it saves.
2. Link a Skill to a Course from either the Skill's or the Course's screen.
3. Confirm the Thematic Area and Specific Occupation screens offer no create or delete control.
4. Create a Mixed Commission for a Plant, add members, and confirm formal activation succeeds
   only once representation is balanced and both officers are present.
5. Confirm the Risk Probability/Impact Level screens offer no create/deactivate/delete control.
6. On the Risk Threshold screen, save a set with a gap and confirm it is refused; save a
   complete, contiguous set and confirm it replaces the prior one.

## 7. The end-to-end suite

The automated suite lives at `frontend/tests/e2e/`, one file per user story, written only after
every story above is otherwise complete (Principle XIV). It runs against the MSW-mocked API
double described in `research.md`, never against the running backend. **No agent runs it.**
Once authored, it is reported ready, and the maintainer runs it by hand:

```bash
npm run test:e2e --prefix frontend
```
