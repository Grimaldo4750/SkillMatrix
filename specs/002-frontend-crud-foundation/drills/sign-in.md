# Manual Drill Guide: Sign In With a Simulated Role (User Story 1)

Executable by hand in the running application. Prerequisite: the backend from
`001-training-backend-foundation` running with its five simulated tokens configured, and
`frontend/.env.local` filled in with the matching values (see
[contracts/session.md](../contracts/session.md)).

## 1. The sign-in screen offers exactly five roles, nothing else

1. Navigate to the application's root URL with no prior session (a fresh browser profile, or
   after clearing `sessionStorage`).
2. **Expect**: the sign-in screen is shown, offering exactly five buttons — Employee,
   Supervisor, Evaluator, Training Administrator, System Administrator.
3. **Expect**: no password field and no field to paste a token value appears anywhere on the
   screen.

## 2. Signing in reaches the main screen

1. Click **Employee**.
2. **Expect**: the screen briefly shows a signing-in indicator, then routes to the home screen.
3. **Expect**: the sidebar shows no catalog sections (the Employee role holds only
   `self:read`).
4. Sign out (action available from the home screen).
5. Click **System Administrator**.
6. **Expect**: the home screen is reached and every sidebar section is visible (verified fully
   once User Stories 2–6 have added their sections; for now, confirm no error is shown).

## 3. The session survives a reload

1. While signed in as any role, reload the browser tab.
2. **Expect**: the sign-in screen is *not* shown again — the same role remains signed in and
   the home screen appears directly.

## 4. Signing out clears the session

1. While signed in, use the sign-out action.
2. **Expect**: the sign-in screen appears again.
3. Reload the tab.
4. **Expect**: the sign-in screen is still shown — signing out did not leave a stale session
   behind.

## 5. An unreachable or rejected token signs the user out

1. Stop the backend (or edit `frontend/.env.local` to an invalid token value and restart the
   dev server).
2. Attempt to sign in with any role.
3. **Expect**: a translated error message is shown on the sign-in screen (never a raw network
   or exception message), and no session is established.
4. Restore the backend/token value, sign in successfully, then stop the backend again and
   trigger any request from within the app (for example a reload that re-renders a
   data-fetching screen).
5. **Expect**: the user is returned to the sign-in screen once a request resolves to an
   unauthenticated outcome.
