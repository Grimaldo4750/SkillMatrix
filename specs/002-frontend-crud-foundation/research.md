# Phase 0 Research: Frontend CRUD Foundation

**Date**: 2026-08-01 | **Plan**: [plan.md](./plan.md) | **Spec**: [spec.md](./spec.md)

Every entry below records a decision, its rationale, and the alternative considered. The five
marked **(maintainer-confirmed)** were put to the maintainer as decision-shaped questions
before or during implementation, per Principle I; the rest follow directly from the
constitution or from a constraint that leaves no other defensible choice, and did not need a
question.

---

## Routing library **(maintainer-confirmed)**

- **Decision**: React Router, package `react-router` at 8.3.0 (not the `react-router-dom`
  subpackage — see the version note below).
- **Rationale**: The de facto standard for React SPA routing, with the ecosystem maturity and
  documentation depth needed for a 25-resource application, including nested routes and route
  guards for the scope-gated navigation FR-005–FR-007 require.
- **Alternatives considered**: TanStack Router — stronger end-to-end route type-safety, but a
  smaller ecosystem and fewer worked examples for scope-based route guarding, for a feature
  where routing itself is a straightforward sidebar-to-page mapping rather than a place that
  needs that extra type rigor.
- **Version note (found during implementation)**: `npm audit` flagged `react-router` 7.12.0–
  8.2.0 for a high-severity CSRF advisory (GHSA-qwww-vcr4-c8h2, RSC-mode action execution before
  a 400 response). `react-router-dom` has no release past 7.18.2 — the separate `-dom` package
  was retired as of v8, with `react-router` itself now the only package to import from. `react-
  router` 8.3.0 is both the patched release and the current canonical package, so both problems
  resolved with the same change; this is the same approved library, not a new fork.

## Data fetching and caching **(maintainer-confirmed)**

- **Decision**: TanStack Query 5.101.4.
- **Rationale**: Handles loading, error, cache, and refetch/invalidation-after-mutation state
  uniformly across all 25 resource groups, avoiding hand-rolled fetch state in each of the ~75
  screens (list/detail/form per resource). Its query-key model maps directly onto the
  list/read/create/update/deactivate/activate/delete operations in
  `001-training-backend-foundation/contracts/catalog-operations.md`.
- **Alternatives considered**: A manual `fetch` wrapper with per-screen hooks — no new
  dependency, but each of the 25 resources would re-implement the same loading/error/cache
  logic, working against FR-025's uniform list behavior across every screen.

## Forms and validation **(maintainer-confirmed)**

- **Decision**: React Hook Form 7.84.0 + Zod 4.4.3 + @hookform/resolvers 5.6.0.
- **Rationale**: React Hook Form keeps ~25 create/edit forms performant without re-rendering on
  every keystroke; Zod schemas give each form typed, declarative validation that mirrors the
  backend's FluentValidation rules, and its per-field error shape maps directly onto the
  `FieldError` array the API's envelope already returns (`envelope.md`), which FR-026 requires
  to reach the user next to the field it names.
- **Alternatives considered**: Manually controlled inputs with hand-written validation per
  form — no new dependency, but 25 separate, inconsistent implementations of the same
  field-error-mapping behavior.

## End-to-end test double and runner **(maintainer-confirmed)**

- **Decision**: Mock Service Worker (MSW) 2.15.0 as the isolated API double, exercised by
  Vitest 4.1.10 with @testing-library/react 16.3.2, @testing-library/user-event 14.6.1, and
  @testing-library/jest-dom 7.0.0 running in jsdom 30.0.1 — entirely in-process, no real
  browser and no Vite dev server started.
- **Rationale**: Mirrors the spirit of the backend's own double — `WebApplicationFactory` plus
  EF Core InMemory runs the whole request pipeline in-process without a real database engine.
  MSW's Node request interception lets the same complete user-journey tests run in-process
  without a real network call or a real backend, satisfying Principle XIV's "mocked or
  otherwise isolated database double" for a frontend feature, where the "double" is the API
  the frontend depends on rather than a database.
- **Alternatives considered**: Playwright against a running Vite dev server with MSW installed
  as a browser service worker — closer to what a user's browser actually renders, but requires
  standing up a real server process and a real (headless) browser, which is closer to "real
  infrastructure" than an isolated double, and was rejected on exactly that basis.

## TypeScript version **(maintainer-confirmed)**

- **Decision**: TypeScript 5.9.3, not the 7.0.2 release that is `npm`'s `latest` tag as of this
  feature's plan.
- **Rationale**: `npm install` failed during implementation: `typescript-eslint`'s current
  stable line (8.65.0, including its canary prereleases) declares a peer requirement of
  `typescript >=4.8.4 <6.1.0`, and TypeScript's own registry shows no stabilized 6.x release —
  the project jumped from the 5.x line directly to the 7.x (Go-port) line, leaving no in-range
  version between the two. 5.9.3 is the newest release that is both genuinely stable and inside
  `typescript-eslint`'s supported range.
- **Alternatives considered**: Forcing the install with TypeScript 7.0.2 and
  `--legacy-peer-deps` — rejected because `typescript-eslint` is not verified against the 7.x
  compiler API at all, risking silent linting failures or false negatives on a tool this
  project relies on for type-aware rules, in exchange for a compiler version with no
  functional requirement behind it.

## i18n engine

- **Decision**: i18next 26.3.6 + react-i18next 17.0.11, no browser-language auto-detection
  package.
- **Rationale**: i18next's resource-bundle format is a direct match for the constitution's
  mandated locale-file shape (`{ "page": { "feature": { "key": "value" } } }`), and it is the
  dominant, actively maintained choice for this shape in the React ecosystem. Browser-language
  detection is deliberately omitted: the constitution fixes `en-US` as the default locale, and
  auto-detecting the viewer's browser locale would silently override that default without a
  request from the maintainer to do so. A manual locale toggle is used instead; nothing here
  needed a question because omitting the more invasive option is the narrower, more
  conservative reading of what was actually specified.
- **Alternatives considered**: `react-intl` — a capable alternative, but its ICU-message-based
  resource shape does not match the constitution's fixed nested-JSON key path convention as
  directly.

## Session storage mechanism

- **Decision**: Browser `sessionStorage`, one entry holding the entire resolved session — role,
  token, and the `userId`/`displayName`/`department`/`employeeId`/`scopes` returned by
  `GET /api/v1/me` at the moment of sign-in. A reload restores directly from this entry with no
  network call; `/me` is called again only on an explicit sign-in, never on restore.
- **Rationale**: FR-003 requires the session to survive a page reload, not to outlive the
  browser session; `sessionStorage` is the narrowest mechanism that satisfies exactly that and
  nothing more. The profile and scopes are still sourced from `/me`, and only from `/me` — the
  frontend never re-declares the role-bundle-to-scope mapping that already exists in the
  backend's simulated-identity configuration (`contracts/identity.md`) — but they are fetched
  once at sign-in and cached in the same storage entry as the token, so a reload is instant and
  does not depend on the backend being reachable at that instant.
- **Alternatives considered**: Re-fetching `/me` on every reload instead of caching its result —
  rejected because it makes every page reload depend on a network round trip and on the backend
  being up, for a value (the token's meaning) that does not change mid-session. `localStorage`
  for the whole entry — persists across browser restarts, which is more than FR-003 asked for
  and would keep a temporary development token alive longer than the feature requires.

## Keeping simulated token values out of version control

- **Decision**: The five token values are read from Vite environment variables
  (`VITE_SIMULATED_TOKEN_EMPLOYEE`, `_SUPERVISOR`, `_EVALUATOR`, `_TRAININGADMIN`,
  `_SYSTEMADMIN`) supplied through a git-ignored `.env.local`; only an `.env.local.example`
  documenting the variable names, with no values, is committed. The role picker maps a role
  name to one of these variables at build/run time; no token string is ever written into
  committed frontend source.
- **Rationale**: Principle X requires the simulated identity's token values to stay out of
  version control. The frontend presents the same literal token values already configured on
  the backend side (also via user secrets, also git-ignored per that feature's quickstart), so
  the same out-of-repo mechanism is the only choice that keeps both sides of the same secret
  consistently excluded from git; there is no second reasonable option that satisfies the
  constitutional requirement.
- **Alternatives considered**: none — hardcoding the tokens in committed source is foreclosed
  outright by Principle X, so this was not a fork to bring to the maintainer.

## Locale-file layering for backend-emitted keys

- **Decision**: Backend-emitted translation keys (`response.*`, `validation.*`, `error.*`, as
  cataloged in `001-training-backend-foundation/contracts/envelope.md`) are stored as their own
  top-level namespaces in each locale JSON file, as siblings of the `page` namespace the
  constitution mandates for UI-authored copy — for example `{ "page": {...}, "validation": {...},
  "error": {...}, "response": {...} }`.
- **Rationale**: The constitution's `page.feature.key` shape describes how UI-authored strings
  are organized; it does not require every key in the file to live under `page`, and the
  backend's own translation keys are already a fixed, flat, dotted convention the frontend must
  reproduce verbatim to resolve them. Treating them as sibling top-level namespaces avoids
  inventing a second, aliased key for every backend response code and error, which would be an
  extra translation surface to keep in sync for no benefit.
- **Alternatives considered**: nesting backend keys under a synthetic `page.api.*` namespace —
  rejected because it requires rewriting every backend-issued key at the point of lookup, adding
  a translation step that has no purpose beyond fitting a convention that was never meant to
  cover machine-emitted keys in the first place.

## Cross-origin access to the backend (found during implementation)

- **Decision**: Added a configuration-driven CORS policy to the backend (`Program.cs`,
  `appsettings.Development.json`'s new `Cors:AllowedOrigins` array, set to
  `http://localhost:5173` for local development), rather than a wildcard origin.
- **Rationale**: The frontend and backend are two separate projects on two separate origins in
  every environment this feature runs in (Vite dev server on one port, the API on another); with
  no CORS policy at all the browser blocks every request outright, which is not a design choice
  but a mechanical requirement of the architecture the constitution already fixes (two separate
  projects, Frontend Standards' React + Vite stack). The allowed-origin list is configuration,
  not a hardcoded wildcard, matching this codebase's existing carefulness about environment-
  specific values (mirrors the simulated-identity token pattern: values live in configuration,
  not in code, and are set per environment).
- **Alternatives considered**: `AllowAnyOrigin` — rejected as an unnecessarily permissive default
  for an HR system with legally significant records, for no benefit over an explicit list.
