# Session Contract (Simulated Sign-In)

**Temporary.** Replaced in full when a real identity provider is connected, at which point this
entire screen and contract are removed, not adapted (Principle X's sunset condition).

## Sign-in screen

Presents exactly five options, one per configured role bundle, sourced from
`identity.md`'s role table: `Employee`, `Supervisor`, `Evaluator`, `TrainingAdmin`,
`SystemAdmin`. No password field, no token-paste field (FR-001; maintainer-confirmed in
spec.md's Confirmed Decisions).

## Token resolution

Each role name maps to one build-time environment variable, never to a literal string in
source:

| Role | Environment variable |
|---|---|
| `Employee` | `VITE_SIMULATED_TOKEN_EMPLOYEE` |
| `Supervisor` | `VITE_SIMULATED_TOKEN_SUPERVISOR` |
| `Evaluator` | `VITE_SIMULATED_TOKEN_EVALUATOR` |
| `TrainingAdmin` | `VITE_SIMULATED_TOKEN_TRAININGADMIN` |
| `SystemAdmin` | `VITE_SIMULATED_TOKEN_SYSTEMADMIN` |

These five variables are supplied through a git-ignored `.env.local`; `.env.local.example`
documents the names with empty values. Their literal values must match, one-to-one, the token
values the maintainer has already configured on the backend per `identity.md`, since the
frontend is presenting the same simulated identity, not a second one.

## Establishing a session

1. The user picks a role.
2. The frontend reads the matching environment variable and calls `GET /api/v1/me` with it as
   the bearer token.
3. On success, the session holds `role`, `token`, and the `userId`, `displayName`, `department`,
   `employeeId`, and `scopes` returned by `/me` (see `data-model.md`'s Session entity). The
   session is written to `sessionStorage` and the app routes to the main screen.
4. On failure (the token is rejected), the sign-in screen shows the error and no session is
   established.

## Session persistence

- Restored from `sessionStorage` on every app load; the app does not call `/me` again on
  restore, since the token, once accepted, does not change meaning mid-session (FR-003).
- Cleared, and the user returned to the sign-in screen, when: the user explicitly signs out, or
  any API response carries an `Unauthenticated` outcome (FR-004).

## What this contract deliberately does not do

- It does not implement token refresh, expiry, or renewal — the simulated tokens are static
  configuration, not issued sessions.
- It does not let a user type or paste an arbitrary token value.
- It does not persist beyond the browser session (no `localStorage`, no cookie, no server-side
  session record).
