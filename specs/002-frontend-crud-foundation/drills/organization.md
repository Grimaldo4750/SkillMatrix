# Manual Drill Guide: Manage the Organizational Backbone (User Story 2)

Executable by hand in the running application, signed in as `SystemAdmin` or `TrainingAdmin`
unless a step says otherwise.

## 1. Build one full chain

1. Navigate to **Organization → Plants**. Create a plant (code, name, legal name, RFC, address,
   time zone).
2. Open the new plant. **Expect**: its detail screen shows the fields just entered and a legal
   obligations panel (active headcount, Mixed Commission requirement, NOM-035 level).
3. Navigate to **Organization → Areas**. Create an area, choosing the plant just created as its
   parent.
4. Navigate to **Organization → Departments**. Create a department under that area.
5. Navigate to **Organization → Production Lines**. Create a production line under that
   department.
6. Navigate to **Organization → Shifts**. Create a shift at the plant, with a start and end time.
7. Navigate to **Organization → Job Positions**. Create a job position under the department.
8. Open the new job position. **Expect**: a Levels section is shown, empty. Create a level
   (code, name, ordinal 1).

## 2. Edit and confirm no reload is needed

1. Open any record created above and edit one field.
2. **Expect**: the updated value is shown immediately without a page reload.

## 3. Deactivate and reactivate

1. On any non-plant record, deactivate it with a reason.
2. **Expect**: it shows as inactive, and no longer appears as an option in another record's
   parent picker.
3. Reactivate it with a reason.
4. **Expect**: it shows as active again and reappears in parent pickers.

## 4. Permanent deletion, allowed and refused

1. Create a throwaway area with no children, deactivate it, then delete it permanently.
2. **Expect**: it disappears from the list entirely.
3. Attempt to permanently delete the department created in Step 1 (which still has a
   production line and a job position under it) after deactivating it.
4. **Expect**: the deletion is refused and the specific dependents blocking it (for example
   "1 active ProductionLine") are named on screen.
5. Attempt the same permanent-delete flow on the Plant created in Step 1.
6. **Expect**: no delete control is offered for a plant at all, active or inactive.

## 5. Scope-gated visibility

1. Sign in as `Supervisor` (read-only for Organization).
2. Navigate through every Organization screen used above.
3. **Expect**: every record is viewable, but no create, edit, deactivate, activate, or delete
   control is rendered anywhere.
4. Sign in as `Employee`.
5. **Expect**: the Organization section does not appear in the sidebar at all, and navigating
   directly to `/organization/plants` redirects away.
