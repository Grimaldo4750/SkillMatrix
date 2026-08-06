# Manual Drill Guide: Manage the Employee Master (User Story 3)

Executable by hand in the running application, signed in as `TrainingAdmin` or
`SystemAdmin` unless a step says otherwise. Assumes at least one Job Position with a Level,
one Production Line, and one Shift already exist (User Story 2).

## 1. Register a worker and confirm the first assignment

1. Navigate to **People → Employees** and create an employee, picking a Job Position (then
   one of its Levels), a Production Line, and a Shift.
2. **Expect**: the employee appears in the list; opening it shows the Production Line and
   Shift in the identity card, and the assignment history shows exactly one row with no
   "Effective To" date.

## 2. Reassign and confirm history is preserved, not edited

1. Edit the employee, changing the Production Line or Shift, and give a reason for the
   change.
2. **Expect**: the assignment history now shows two rows — the previous one closed with an
   "Effective To" date, and a new one open with no end date.

## 3. Deactivate and reactivate

1. Deactivate the employee with a reason.
2. **Expect**: the status shows inactive.
3. Reactivate with a reason.
4. **Expect**: the status returns to active.

## 4. Terminate

1. On an active employee, choose **Terminate**, supply a termination date and a reason.
2. **Expect**: the status shows terminated, the termination date appears on the identity
   card, the assignment history's open row is now closed on that date, and no further
   deactivate/activate/terminate action is offered — only Edit remains.

## 5. Self-service view

1. Sign in as `Employee`.
2. **Expect**: the sidebar shows only **My profile**, no Employees list.
3. Navigate directly to the employees list URL.
4. **Expect**: redirected away, identical to the route not existing.
5. Open **My profile**.
6. **Expect**: if the signed-in token is linked to an employee record, that worker's own
   record and assignment history are shown; if not linked, an empty state is shown rather
   than an error.

## 6. Scope-gated visibility

1. Sign in as `Supervisor` (holds `people:read` but not `people:write`).
2. Open the employees list and one employee's detail screen.
3. **Expect**: every field is visible but no create, edit, deactivate, activate, or
   terminate control is rendered anywhere.
