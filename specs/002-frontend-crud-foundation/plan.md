# Implementation Plan: Frontend CRUD Foundation

**Branch**: `002-frontend-crud-foundation` | **Date**: 2026-08-01 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/002-frontend-crud-foundation/spec.md`

## Summary

Deliver the React frontend for every one of the 25 catalog resource groups already exposed by
`001-training-backend-foundation`, organized as six independently deployable user stories
(simulated sign-in; organizational backbone; employee master; competency and training
catalogs; STPS compliance catalogs; risk configuration), with scope-driven navigation and
action visibility, and a temporary role-picker sign-in screen over the existing simulated
bearer-token scaffold. No backend change is introduced; this feature consumes the API
contracts already published in `001-training-backend-foundation/contracts/`.

## Technical Context

**Language/Version**: TypeScript 5.9.3, targeting the browser via Vite 8.2.0

**Primary Dependencies**: React 19.2.8, React DOM 19.2.8, React Router 8.3.0 (routing),
TanStack Query 5.101.4 (server-state fetching and caching against the 25 endpoint groups),
React Hook Form 7.84.0 + Zod 4.4.3 + @hookform/resolvers 5.6.0 (form state and schema
validation), i18next 26.3.6 + react-i18next 17.0.11 (i18n engine, resolving both UI-authored
strings and backend-emitted translation keys), Tailwind CSS 4.3.3 (styling via design tokens),
lucide-react 1.28.0 (icon set, per Principle XI)

**Storage**: N/A — this feature persists nothing of its own. The signed-in role, its token, and
the profile/scopes resolved from `GET /api/v1/me` are held only in the browser's
`sessionStorage` for the lifetime of the tab, matching FR-003's requirement to survive a
reload but not to persist beyond the browser session.

**Testing**: end-to-end suite only, authored last, against a mocked API double built with MSW
2.15.0, driven by Vitest 4.1.10 with @testing-library/react 16.3.2,
@testing-library/user-event 14.6.1, and @testing-library/jest-dom 7.0.0 in jsdom 30.0.1 — no
real browser, no Vite dev server, no live backend process, in the same in-process spirit as
the backend's `WebApplicationFactory` + EF Core InMemory double (Principle XIV)

**Target Platform**: Web browser, responsive from 375px wide through desktop, light and dark
color schemes (Principle XI)

**Project Type**: Web application — `frontend/` as a new sibling of the existing `backend/` at
the repository root

**Performance Goals**: No latency budget beyond the workflow-completion outcomes already
stated in spec.md's Success Criteria (SC-001–SC-007); no additional target was set

**Constraints**: Sidebar-drawer-only navigation, no top bar under any circumstance; token-only
Tailwind styling (no arbitrary values, no inline hex); both light and dark schemes defined for
every token used; Inter font and lucide-react icons exclusively; every user-facing string
resolved through i18n with complete `en-US` and `es-MX` locale files; every record's dates
rendered in the time zone of the plant the record belongs to, never the viewer's browser zone
(Principle XI)

**Scale/Scope**: 25 catalog resource groups across 6 user stories, one single-page application

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

**Pillar gate — BLOCKING, evaluate first**

- [x] **Never Assume** — four decision-shaped forks arose while filling this plan (sign-in
      interaction model, and — new in this plan — the routing library, the data-fetching
      approach, the form/validation approach, and the E2E test double/runner) and were put to
      the maintainer before this plan was written. All are recorded below and in spec.md's
      Confirmed Decisions. No open question remains.

**Backend gates** — N/A, this feature is frontend-only; it introduces no backend project,
endpoint, entity, or migration.

**Frontend gates**

- [x] **No top bar** — the sidebar drawer is the only navigation chrome across every screen;
      no header/app bar is introduced.
- [x] **Token-only styling** — every screen is built from the Tailwind theme extension mapping
      the constitution's spacing, radius, typography, and color tables; no arbitrary values or
      inline hex are used.
- [x] **Both color schemes** — every token used by a new component is defined for light and
      dark, and text meets WCAG AA contrast in both (spec.md SC-007).
- [x] **i18n complete** — every user-facing string, across both UI-authored copy and
      backend-emitted translation keys, resolves through i18next; `en-US` and `es-MX` locale
      files are kept complete together (spec.md FR-028, SC-006).

**Cross-cutting gates**

- [x] **Auditability** — this feature writes no audit-trail entries itself; every mutating
      action is a call to an endpoint already verified for actor attribution and evidentiary
      completeness in `001-training-backend-foundation` (that feature's T167/T171). The
      frontend's only auditability obligation is to collect and send the reason text an
      action requires, which FR-014, FR-021, and FR-022 already cover.
- [x] **Comment hygiene** — public component props, hooks, and exported functions carry a
      documentation comment describing their purpose; no reference to agents, prompts, specs,
      or task identifiers appears in code or comments.
- [x] **Testing discipline** — the end-to-end suite is scheduled as its own final phase
      against the MSW double described above; no task instructs an agent to run `npm test`,
      `vitest`, or any equivalent; each user story ships its own manual UI drill guide
      alongside its implementation tasks, not deferred to the end.

## Project Structure

### Documentation (this feature)

```text
specs/002-frontend-crud-foundation/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md         # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)

```text
backend/                          # Existing — unchanged by this feature
└── ...

frontend/
├── package.json
├── vite.config.ts
├── tsconfig.json
├── index.html
├── .env.local.example             # Documents the five VITE_SIMULATED_TOKEN_* names, no values
├── src/
│   ├── main.tsx
│   ├── App.tsx                    # Router root + sidebar shell
│   ├── auth/
│   │   ├── SessionContext.tsx     # Signed-in role/token/profile/scopes, sessionStorage-backed
│   │   ├── roles.ts               # Role → env-token-variable-name mapping (no literal tokens)
│   │   ├── ScopeGuard.tsx         # Route guard (FR-007) and action-visibility guard (FR-006)
│   │   └── SignInScreen.tsx       # The role-picker screen (FR-001–FR-004)
│   ├── api/
│   │   ├── client.ts              # fetch wrapper: base URL, bearer token, envelope typing
│   │   └── queryClient.ts         # TanStack Query client configuration
│   ├── features/
│   │   ├── organization/          # Plants, Areas, Departments, Production Lines, Shifts,
│   │   │                          # Job Positions, Job Position Levels (US2)
│   │   ├── people/                # Employees, assignment history, self-profile view (US3)
│   │   ├── competency/            # Skill Categories, Skills, Coverage Requirements, Courses,
│   │   │                          # Course Skills, Certification Types, Training Agents,
│   │   │                          # Awareness Topics, Job Position Requirements (US4)
│   │   ├── compliance/            # Thematic Areas, Specific Occupations, Document Types,
│   │   │                          # Mixed Commissions, Mixed Commission Members (US5)
│   │   └── risk/                  # Risk Probability/Impact Levels, Risk Thresholds (US6)
│   │       # Each feature folder: {Resource}ListPage.tsx, {Resource}DetailPage.tsx,
│   │       # {Resource}Form.tsx, {resource}.queries.ts, {resource}.schema.ts
│   ├── components/
│   │   ├── layout/                # SidebarDrawer, PageShell, HeroCard
│   │   └── ui/                    # Design-system primitives: Button, Table, Dialog, Field, …
│   ├── i18n/
│   │   ├── index.ts
│   │   └── locales/
│   │       ├── en-US.json
│   │       └── es-MX.json
│   ├── design-tokens/             # Tailwind theme extension mapping the constitution's tables
│   └── lib/                       # Plant-timezone date formatting, shared zod primitives
└── tests/
    └── e2e/                       # Vitest + RTL + MSW, one file per user story, written last
```

**Structure Decision**: Web application layout (plan-template Option 2). `frontend/` is added as
a new sibling of the existing `backend/` at the repository root; nothing under `backend/` is
touched by this feature. Screens are organized by user story under `src/features/`, matching
the spec's own story grouping so each story's implementation and its manual drill guide stay
together.

## Complexity Tracking

*No violations. Every gate above passes or is marked N/A with its justification stated inline.*
