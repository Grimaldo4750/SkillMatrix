# Tasks: Frontend CRUD Foundation

**Input**: Design documents from `/specs/002-frontend-crud-foundation/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/](./contracts/), [quickstart.md](./quickstart.md)

**Testing**: No test-first / TDD. Each user story ships a manual UI drill guide (numbered
navigate/act/expect steps, executable by hand in the running application) alongside its own
implementation tasks. A single end-to-end automated suite, run against an MSW-mocked API
double, is authored last as its own final phase — never interleaved with implementation, and
never executed by an agent (Constitution Principle XIV).

**Organization**: Tasks are grouped by user story to enable independent implementation and
testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1–US6)
- Every path below is under `frontend/`, a new sibling of the existing `backend/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [X] T001 Scaffold the Vite + React + TypeScript project in `frontend/` (`package.json`,
      `vite.config.ts`, `tsconfig.json`, `index.html`), pinned to the versions in plan.md's
      Technical Context. TypeScript pinned to 5.9.3, not the `latest` 7.0.2 tag — see
      research.md's "TypeScript version" entry (typescript-eslint's stable line caps at
      `<6.1.0` and no 6.x ever stabilized)
- [X] T002 [P] Configure ESLint and Prettier for `frontend/`
- [X] T003 [P] Configure Tailwind CSS with the design-token theme extension (spacing, radii,
      typography, and color tokens for both light and dark schemes) in `frontend/src/index.css`
      (Tailwind v4's CSS-first `@theme`, no separate `tailwind.config.ts` needed), per the
      constitution's Frontend Standards
- [X] T004 [P] Configure the Inter variable font (self-hosted via `@fontsource-variable/inter`)
      and the lucide-react icon defaults (stroke width 1.75, sizes 16/20/24) in
      `frontend/src/design-tokens/`
- [X] T005 [P] Create `frontend/.env.local.example` documenting `VITE_API_BASE_URL` and the
      five `VITE_SIMULATED_TOKEN_*` variable names with no values, per
      [contracts/session.md](./contracts/session.md)
- [X] T006 [P] Scaffold the i18n engine (i18next + react-i18next) in
      `frontend/src/i18n/index.ts`, and populate `frontend/src/i18n/locales/en-US.json` and
      `es-MX.json` with the `page` namespace skeleton plus all 237 backend-emitted
      `response`/`validation`/`error` keys (extracted from backend source, generated via
      `frontend/scripts/generate-backend-i18n.mjs`), per
      [contracts/i18n-keys.md](./contracts/i18n-keys.md)
- [X] T007 Create the application entry points `frontend/src/main.tsx` and
      `frontend/src/App.tsx`, wiring the i18n provider (routing and query-client providers are
      wired in Phase 2)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be
implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [X] T008 Implement the API client — base URL from env, bearer token injection, envelope
      response typing, translation-key error surface — in `frontend/src/api/client.ts` and
      `frontend/src/api/envelope.ts`
- [X] T009 [P] Configure the TanStack Query client and provider in
      `frontend/src/api/queryClient.ts`, wired into `frontend/src/App.tsx`
- [X] T010 Implement the Session entity, its `sessionStorage` persistence, and the
      role-to-env-token-variable mapping, per data-model.md's Session entity and
      [contracts/session.md](./contracts/session.md), in `frontend/src/auth/SessionContext.tsx`
      and `frontend/src/auth/roles.ts`. Fixed a real gap found during implementation: the
      backend's `GET /api/v1/me` did not expose `employeeId` at all — added it to
      `CurrentUserResult`/`GetCurrentUserHandler` in the backend (maintainer-confirmed) since
      FR-015 depends on it
- [X] T011 Implement the `ScopeGuard` mechanism — a route guard and an action-visibility
      hook/component checking the active session's scopes against the navigation/scope-guard
      table in [data-model.md](./data-model.md) — in `frontend/src/auth/ScopeGuard.tsx`
- [X] T012 Wire a global unauthenticated-response interceptor in the API client that clears the
      session and returns the user to sign-in (FR-004), in `frontend/src/api/client.ts` and
      `frontend/src/auth/SessionContext.tsx`
- [X] T013 [P] Build the shared layout components — `SidebarDrawer`, `AppLayout`, `PageShell`,
      `HeroCard` — token-styled, both color schemes, no top bar, in
      `frontend/src/components/layout/`
- [X] T014 [P] Build the shared UI primitives — `Button`, `Table`, `Pagination`,
      `SearchInput`, `ActiveInactiveFilter`, `Dialog`, `Field`, `ConflictBanner`,
      `FieldError` — in `frontend/src/components/ui/`
- [X] T015 [P] Build the plant-timezone date-formatting helper and the shared Zod primitives
      (code/name/description length rules, reason field, row version) in `frontend/src/lib/`
- [X] T016 Wire the base route tree in `frontend/src/App.tsx` (React Router) with the sidebar
      rendering only the sections the session's scopes allow (FR-005), initially empty of
      resource routes (`frontend/src/routes/sidebarSections.ts`, `SIDEBAR_SECTIONS`)

**Checkpoint**: Foundation ready — user story implementation can now begin

---

## Phase 3: User Story 1 - Sign in with a simulated role (Priority: P1) 🎯 MVP

**Goal**: A role-picker sign-in screen that authenticates against the simulated token
scaffold, persists the session across a reload, and signs the user out on demand or on an
unauthenticated response.

**Independent Test**: Sign in as each of the five roles in turn; confirm a reload keeps the
role signed in and sign-out returns to the sign-in screen.

### Manual Drill Guide for User Story 1

> Delivered with this story's implementation, not deferred to a later phase.

- [X] T017 [P] [US1] Write the manual UI drill guide for sign-in — numbered navigate/act/expect
      steps covering all four acceptance scenarios in spec.md's User Story 1 — in
      `specs/002-frontend-crud-foundation/drills/sign-in.md`

### Implementation for User Story 1

- [X] T018 [US1] Build the `SignInScreen` (role picker offering exactly the five configured
      roles, no password or token field) in `frontend/src/auth/SignInScreen.tsx`, calling
      `GET /api/v1/me` on role selection to populate the session
- [X] T019 [US1] Wire the sign-out action and session restore-on-load in
      `frontend/src/auth/SessionContext.tsx`
- [X] T020 [US1] Build the minimal main-screen shell (sidebar plus a placeholder home view)
      reachable after sign-in, in `frontend/src/App.tsx` and `frontend/src/routes/HomePage.tsx`.
      Verified live in-browser: sign-in screen renders all five roles, error path on an
      unreachable backend surfaces the translated message, dark/light schemes and the 375px
      mobile viewport all render correctly with no horizontal overflow
- [X] T021 [US1] Add the `page.signIn` and `page.common` i18n keys, in both `en-US` and
      `es-MX`, for the sign-in screen and the sidebar chrome

**Checkpoint**: At this point, signing in, staying signed in across a reload, and signing out
are fully functional and testable independently. No catalog screens exist yet.

---

## Phase 4: User Story 2 - Manage the organizational backbone (Priority: P1)

**Goal**: Full list/detail/create/edit/deactivate/activate/delete screens for Plants, Areas,
Departments, Production Lines, Shifts, Job Positions, and Job Position Levels (Plants without
delete), each respecting scope-driven visibility.

**Independent Test**: Create one plant, one area, one department, one production line, one
shift, one job position, and one level, chained together; edit, deactivate/reactivate, and
permanently delete a leaf record; confirm a record with dependents refuses deletion.

### Manual Drill Guide for User Story 2

- [X] T022 [P] [US2] Write the manual UI drill guide for the organizational backbone,
      following the same shape as User Story 1's guide, in
      `specs/002-frontend-crud-foundation/drills/organization.md`

### Implementation for User Story 2

- [X] T023 [US2] Create the Plants feature — Zod schema and TanStack Query hooks for
      list/detail/create/edit/deactivate/activate (no delete) — in
      `frontend/src/features/organization/plants/plants.schema.ts` and `plants.queries.ts`
- [X] T024 [US2] Build the Plants list, detail, and form screens, plus the obligations
      sub-view (FR-011), in `frontend/src/features/organization/plants/`
- [X] T025 [P] [US2] Create the Areas feature (schema, hooks, list/detail/form screens, parent
      picker to Plants, full CRUD including delete) in
      `frontend/src/features/organization/areas/`
- [X] T026 [P] [US2] Create the Departments feature (parent = Area, full CRUD) in
      `frontend/src/features/organization/departments/`
- [X] T027 [P] [US2] Create the Production Lines feature (parent = Department, full CRUD) in
      `frontend/src/features/organization/production-lines/`
- [X] T028 [P] [US2] Create the Shifts feature (parent = Plant, full CRUD) in
      `frontend/src/features/organization/shifts/`
- [X] T029 [P] [US2] Create the Job Positions feature (parent = Department, full CRUD) in
      `frontend/src/features/organization/job-positions/`
- [X] T030 [P] [US2] Create the Job Position Levels feature (nested under Job Position, full
      CRUD) in `frontend/src/features/organization/job-position-levels/`
- [X] T031 [US2] Wire the Organization sidebar section and its seven routes into
      `frontend/src/App.tsx`, guarded by `org:read`/`org:write` via `ScopeGuard`
- [X] T032 [US2] Add the `page.organization` i18n keys, in both `en-US` and `es-MX`, for all
      seven resources

**Verified live against the running backend** (real SQL Server instance already migrated by
the maintainer; simulated-identity tokens configured locally via user secrets for the five
roles) — full Plant→Area→Department chain created through the UI, edit, deactivate/activate
cycle, scope-gated visibility for Supervisor (read-only) and Employee (section absent, direct
navigation redirected home), the dependents-blocking refusal naming "1 active Department",
and a successful hard delete on a leaf record. Five real bugs were found this way and fixed:

1. The sign-in screen never navigated away after a successful sign-in (`RedirectIfSignedIn`
   guard added to the `/sign-in` route).
2. A race condition where a query could fire before the bearer token was attached on cold
   load, drawing a spurious `Unauthenticated` response that signed the user back out (token is
   now set synchronously during `SessionProvider`'s initializer, not in a `useEffect`).
3. `apiClient`'s hard-delete request called `response.json()` unconditionally, which throws on
   the empty body a 204 carries — every delete silently failed after the fact. The client now
   reads the body as text first and only parses when non-empty.
4. Hard delete requires the row version via an `If-Match` header (`DELETE` carries no body);
   `apiClient.delete` now takes and sends it, and every call site was updated.
5. The Production Lines and Job Positions feature slices used a camelCase resource path
   (`productionLines`, `jobPositions`) instead of the backend's kebab-case route
   (`production-lines`, `job-positions`), and Job Position Levels treated the nested list
   endpoint's paged response as a raw array. All three fixed.

**Checkpoint**: At this point, User Stories 1 AND 2 both work independently.

---

## Phase 5: User Story 3 - Manage the employee master (Priority: P1)

**Goal**: Employee list/detail/create/edit/deactivate/activate/terminate screens, assignment
history, and a self-service profile view for `self:read`-only sessions.

**Independent Test**: Register an employee, confirm the first assignment opens, reassign and
confirm the history shows the change, deactivate/reactivate, terminate, and confirm a
`self:read`-only session reaches only its own record.

### Manual Drill Guide for User Story 3

- [X] T033 [P] [US3] Write the manual UI drill guide for the employee master in
      `specs/002-frontend-crud-foundation/drills/employees.md`

### Implementation for User Story 3

- [X] T034 [US3] Create the Employees feature — schema and hooks for
      list/detail/create/edit/deactivate/activate/terminate — in
      `frontend/src/features/people/employees/employees.schema.ts` and `employees.queries.ts`
- [X] T035 [US3] Build the Employee list, detail, and create/edit screens, plus the read-only
      assignment-history sub-view, in `frontend/src/features/people/employees/`
- [X] T036 [US3] Build the terminate action (termination date and reason, distinct from
      deactivate's reason-only form) in `frontend/src/features/people/employees/`
- [X] T037 [US3] Build the self-service profile view for a `self:read`-only session (own
      record and own assignment history, no list) in `frontend/src/features/people/profile/`
- [X] T038 [US3] Wire the People sidebar section — the full list for `people:read`, the
      profile-only view for `self:read` — into `frontend/src/App.tsx`
- [X] T039 [US3] Add the `page.people` i18n keys, in both `en-US` and `es-MX`

**Verified live against the running backend**: registered an employee against a Job
Position→Level, Production Line, and Shift (the level picked via a two-step cascading select,
since levels are a nested resource with no global listing); confirmed the first assignment
opens automatically; terminated the employee and confirmed the assignment closed, the
termination date shows on the identity card, and only Edit remains available afterward;
confirmed the `Employee` role's sidebar shows only "My profile" (no Employees list), that its
profile view degrades gracefully with no linked employee record, and that direct navigation
to the employees list redirects home. Two more real bugs found and fixed:

1. An empty optional email field was sent to the API as `""` rather than omitted, and the
   backend's email-format check rejects `""` as malformed rather than treating it as "not
   supplied" — fixed by preprocessing an empty string to `undefined` before validation.
2. Two sidebar sections both resolving to the label "People" (one for the Employees list, one
   for the self-service profile) collided on React's list key, which was keying sections by
   their resolved label text; sections are now keyed by position as well.

**Checkpoint**: At this point, User Stories 1, 2, AND 3 all work independently.

---

## Phase 6: User Story 4 - Manage competency and training catalogs (Priority: P2)

**Goal**: Full CRUD for Skill Categories, Skills, Courses, Certification Types, Training
Agents, and Awareness Topics, plus linked-resource management for Skill Coverage
Requirements, Course Skills, and Job Position Requirements.

**Independent Test**: Attempt a critical skill with no coverage requirement and confirm
refusal; add a requirement and confirm success; link a skill to a course; edit a job
position's required skill set and an awareness topic's required positions.

### Manual Drill Guide for User Story 4

- [ ] T040 [P] [US4] Write the manual UI drill guide for competency and training catalogs in
      `specs/002-frontend-crud-foundation/drills/competency.md`

### Implementation for User Story 4

- [X] T041 [US4] Create the Skill Categories feature (full CRUD) in
      `frontend/src/features/competency/skill-categories/`. Verified live: created a category,
      wired into the sidebar and routes, confirmed scope-gated visibility.
- [ ] T042 [US4] Create the Skills feature (full CRUD), surfacing the API's refusal when a
      critical skill has no coverage requirement (FR-018), in
      `frontend/src/features/competency/skills/`
- [ ] T043 [US4] Build Skill Coverage Requirement management (add/edit/deactivate/
      activate/delete requirement rows) from the Skill's detail screen, in
      `frontend/src/features/competency/skills/`
- [ ] T044 [P] [US4] Create the Courses feature (full CRUD) in
      `frontend/src/features/competency/courses/`
- [ ] T045 [US4] Build Course Skill linking, reachable from both the Course's and the Skill's
      detail screens, in `frontend/src/features/competency/courses/` and
      `frontend/src/features/competency/skills/`
- [ ] T046 [P] [US4] Create the Certification Types feature (full CRUD) in
      `frontend/src/features/competency/certification-types/`
- [ ] T047 [P] [US4] Create the Training Agents feature (full CRUD) in
      `frontend/src/features/competency/training-agents/`
- [ ] T048 [P] [US4] Create the Awareness Topics feature (full CRUD), including its
      required-job-positions linking, in `frontend/src/features/competency/awareness-topics/`
- [ ] T049 [US4] Build Job Position Requirement linking, reachable from both the Job
      Position's (Organization) and the Skill's detail screens, in
      `frontend/src/features/competency/job-position-requirements/`
- [ ] T050 [US4] Wire the Competency sidebar section and its routes into
      `frontend/src/App.tsx`, guarded by `competency:read`/`competency:write`
- [ ] T051 [US4] Add the `page.competency` i18n keys, in both `en-US` and `es-MX`

**Checkpoint**: At this point, User Stories 1 through 4 all work independently.

---

## Phase 7: User Story 5 - Manage STPS compliance catalogs (Priority: P2)

**Goal**: Restricted-shape screens for Thematic Areas and Specific Occupations, full CRUD for
Document Types, and Mixed Commission/Member management including formal activation.

**Independent Test**: Confirm the official catalogs offer no create/delete control; create a
document type; build a Mixed Commission to balanced representation and confirm formal
activation succeeds, and that a second active commission per plant is refused.

### Manual Drill Guide for User Story 5

- [ ] T052 [P] [US5] Write the manual UI drill guide for STPS compliance catalogs in
      `specs/002-frontend-crud-foundation/drills/compliance.md`

### Implementation for User Story 5

- [ ] T053 [US5] Create the Thematic Areas feature (list/detail/edit-label-only/deactivate/
      activate, no create or delete, per FR-019) in
      `frontend/src/features/compliance/thematic-areas/`
- [ ] T054 [P] [US5] Create the Specific Occupations feature (same restricted shape) in
      `frontend/src/features/compliance/specific-occupations/`
- [ ] T055 [P] [US5] Create the Document Types feature (full CRUD) in
      `frontend/src/features/compliance/document-types/`
- [ ] T056 [US5] Create the Mixed Commissions feature (create/edit/deactivate/activate plus
      the formal commission-activation action, surfacing the API's refusal reasons per
      FR-022) in `frontend/src/features/compliance/mixed-commissions/`
- [ ] T057 [US5] Build Mixed Commission Member management from the Mixed Commission's detail
      screen in `frontend/src/features/compliance/mixed-commissions/`
- [ ] T058 [US5] Wire the Compliance sidebar section and its routes into
      `frontend/src/App.tsx`, guarded by `compliance:read`/`compliance:write`
- [ ] T059 [US5] Add the `page.compliance` i18n keys, in both `en-US` and `es-MX`

**Checkpoint**: At this point, User Stories 1 through 5 all work independently.

---

## Phase 8: User Story 6 - Configure risk scales (Priority: P3)

**Goal**: Edit-only screens for the two fixed rating scales and a single whole-set-replace
screen for the risk threshold table.

**Independent Test**: Edit a probability level's label; save a threshold set with a gap and
confirm refusal; save a complete, contiguous set and confirm it replaces the prior one.

### Manual Drill Guide for User Story 6

- [ ] T060 [P] [US6] Write the manual UI drill guide for risk configuration in
      `specs/002-frontend-crud-foundation/drills/risk.md`

### Implementation for User Story 6

- [ ] T061 [US6] Create the Risk Probability Levels feature (list/detail/edit only, no
      create/deactivate/delete, per FR-023) in
      `frontend/src/features/risk/probability-levels/`
- [ ] T062 [P] [US6] Create the Risk Impact Levels feature (same restricted shape) in
      `frontend/src/features/risk/impact-levels/`
- [ ] T063 [US6] Build the Risk Thresholds whole-set-replace screen (single save action,
      surfacing the API's gap refusal per FR-024) in `frontend/src/features/risk/thresholds/`
- [ ] T064 [US6] Wire the Risk sidebar section and its routes into `frontend/src/App.tsx`,
      guarded by `risk:read`/`risk:write`
- [ ] T065 [US6] Add the `page.risk` i18n keys, in both `en-US` and `es-MX`

**Checkpoint**: All six user stories are now independently functional.

---

## Phase 9: Polish & Cross-Cutting Concerns

**Purpose**: Verification that spans every user story above

- [ ] T066 [P] Verify every list screen supports pagination, search, and active/inactive
      filtering, matching each endpoint's query parameters (FR-025), across all 25 resource
      groups
- [ ] T067 [P] Verify the stale-save conflict flow (FR-027) surfaces consistently through the
      shared `ConflictBanner` across every create/edit form
- [ ] T068 [P] Verify `en-US` and `es-MX` carry the same key set with no missing key,
      including every backend-emitted key from
      `001-training-backend-foundation/contracts/envelope.md` (FR-028, SC-006)
- [ ] T069 [P] Verify every screen meets WCAG AA contrast in both color schemes and uses only
      design tokens, no arbitrary Tailwind values or inline hex (FR-029, SC-007)
- [ ] T070 Verify no top bar, header bar, or app bar exists anywhere and the sidebar drawer is
      the sole navigation chrome (Principle XI)
- [ ] T071 Verify every displayed date renders in the time zone of the plant the record belongs
      to, never the viewer's browser zone (FR-030)
- [ ] T072 Run the `quickstart.md` validation walkthrough manually against a running backend
      and record the outcome of each numbered step

---

## Phase 10: End-to-End Verification (Final)

**Purpose**: The feature's single automated suite, written only now that every user story
above is complete. It exercises complete user journeys against the MSW-mocked API double
described in research.md — never the real backend — and is never run by an agent.

- [ ] T073 Set up the MSW request-handler double (mirroring the envelope shape and all 25
      resource endpoints) in `frontend/tests/e2e/mocks/`
- [ ] T074 [P] End-to-end test for the primary flow through User Story 1 (sign in, reload
      persistence, sign out, unauthenticated auto-sign-out) in
      `frontend/tests/e2e/sign-in.test.tsx`
- [ ] T075 [P] End-to-end test for the primary flow through User Story 2 (organizational
      chain creation, edit, deactivate/reactivate, delete, refusal-with-dependents) in
      `frontend/tests/e2e/organization.test.tsx`
- [ ] T076 [P] End-to-end test for the primary flow through User Story 3 (employee creation,
      reassignment history, deactivate/reactivate, terminate, self-view) in
      `frontend/tests/e2e/employees.test.tsx`
- [ ] T077 [P] End-to-end test for the primary flow through User Story 4 (critical-skill
      coverage refusal and success, course-skill linking) in
      `frontend/tests/e2e/competency.test.tsx`
- [ ] T078 [P] End-to-end test for the primary flow through User Story 5 (official catalog
      restricted shape, Mixed Commission activation rules) in
      `frontend/tests/e2e/compliance.test.tsx`
- [ ] T079 [P] End-to-end test for the primary flow through User Story 6 (threshold gap
      refusal, complete-set replace) in `frontend/tests/e2e/risk.test.tsx`

> Report this suite as ready to run. Do not execute it — the maintainer runs it manually with
> `npm run test:e2e --prefix frontend`.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion — BLOCKS all user stories
- **User Stories (Phase 3–8)**: All depend on Foundational phase completion
  - Sequentially in priority order (US1 → US2 → US3 → US4 → US5 → US6) is the intended path,
    since US1 is the only route into any other screen
  - US2–US6 are otherwise independent of each other and could proceed in parallel if staffed
- **Polish (Phase 9)**: Depends on all six user stories being complete
- **End-to-End Verification (Phase 10, Final)**: Depends on Polish — written only after
  everything else is done, never interleaved with it

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational (Phase 2). Every other story depends on
  it functionally (nothing else is reachable without a session), but no other story's code
  depends on US1's files beyond the shared `SessionContext`/`ScopeGuard` built in Phase 2.
- **User Story 2 (P2)**: Can start after Foundational. Referenced by US3's employee
  assignment fields (job position level, production line, shift) and by US4/US5's
  organization-scoped pickers, but is independently testable on its own.
- **User Story 3 (P1)**: Can start after Foundational; its create/edit screens reference
  User Story 2's active records but the story itself is independently testable once at least
  one organizational chain exists.
- **User Story 4 (P2)**: Can start after Foundational; independently testable.
- **User Story 5 (P2)**: Can start after Foundational; Mixed Commission membership
  references People (employees), but is independently testable.
- **User Story 6 (P3)**: Can start after Foundational; fully independent of every other
  story.

### Within Each User Story

- The manual drill guide can be written alongside or after the implementation it documents
- Schema/hooks before screens
- Parent resources before the child pickers that reference them
- Story complete before moving to the next priority

### Parallel Opportunities

- All Setup tasks marked [P] can run in parallel
- All Foundational tasks marked [P] can run in parallel (within Phase 2)
- Once Foundational completes, User Stories 2 through 6 can proceed in parallel if staffed
  (US1 should land first in practice, since it gates reaching any other screen)
- Independent resource features within a story marked [P] can run in parallel
- The end-to-end tests in the final phase, once started, can be written in parallel per story

---

## Parallel Example: User Story 2

```bash
# Launch the independent organization resource features together:
Task: "Create the Areas feature in frontend/src/features/organization/areas/"
Task: "Create the Departments feature in frontend/src/features/organization/departments/"
Task: "Create the Production Lines feature in frontend/src/features/organization/production-lines/"
Task: "Create the Shifts feature in frontend/src/features/organization/shifts/"
Task: "Create the Job Positions feature in frontend/src/features/organization/job-positions/"
Task: "Create the Job Position Levels feature in frontend/src/features/organization/job-position-levels/"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL — blocks all stories)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: run the sign-in drill guide independently
5. Deploy/demo if ready

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 → validate via its drill guide → demo (MVP!)
3. Add User Story 2 → validate → demo
4. Add User Story 3 → validate → demo
5. Add User Story 4 → validate → demo
6. Add User Story 5 → validate → demo
7. Add User Story 6 → validate → demo
8. Polish, then the final end-to-end suite

### Parallel Team Strategy

With multiple developers, after Setup + Foundational + User Story 1 (needed by everyone to
reach any screen): Developer A takes US2, Developer B takes US3 and US4, Developer C takes
US5 and US6.

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Each user story should be independently completable and manually verifiable via its drill
  guide
- No test-first: implementation is never blocked on a test
- The end-to-end suite is written last and is never executed by an agent — the maintainer
  runs it
- Stop at any checkpoint to validate a story independently
- Avoid: vague tasks, same-file conflicts, cross-story dependencies that break independence
