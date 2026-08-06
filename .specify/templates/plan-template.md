# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]

**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit-plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project.

  Principle I (Never Assume): every field below MUST hold a value confirmed by the
  maintainer or fixed by the constitution. Placeholder text, "NEEDS CLARIFICATION",
  and best-guess defaults are forbidden. If a value is unknown, STOP and ask.
-->

**Language/Version**: [confirmed value]

**Primary Dependencies**: [confirmed value]

**Storage**: [confirmed value, or N/A]

**Testing**: end-to-end suite only, authored last, against [confirmed mocked/isolated database
double] — no test-first, no agent-run tests (Principle XIV)

**Target Platform**: [confirmed value]

**Project Type**: [confirmed value]

**Performance Goals**: [confirmed value, or N/A if the maintainer stated none]

**Constraints**: [confirmed value, or N/A if the maintainer stated none]

**Scale/Scope**: [confirmed value]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Evaluate each gate below. Mark PASS, N/A, or record the violation in Complexity Tracking.

**Pillar gate — BLOCKING, evaluate first**

- [ ] **Never Assume** — this plan contains no assumption, no best-guess default, no
      placeholder value, and no `[NEEDS CLARIFICATION]` marker. Every open question was put
      to the maintainer and answered before the plan was written. If any doubt remains, the
      plan is NOT complete: stop and ask (Principle I)

**Backend gates** (skip if the feature is frontend-only)

- [ ] **Layering** — dependencies point inward only (Domain <- Application <- Persistence/Api);
      no outward project reference introduced (Principle II)
- [ ] **Feature slices** — every use case placed at
      `Application/Features/[Feature]/[UseCase]{Command|Query,Handler,Validation}.cs` (Principle III)
- [ ] **Logic placement** — all business logic in handlers; repositories perform data
      operations only; no `IQueryable` leaves Persistence (Principle IV)
- [ ] **One public type per file**, file name equals type name (Principle V)
- [ ] **Thin controllers** — no entities, commands, or queries as action parameters;
      controller builds the command/query and calls the mediator (Principle VI)
- [ ] **Response envelope** — every response wrapped; `ResponseCode` values stable;
      messages are translation keys; HTTP status mapped per constitution (Principle VII)
- [ ] **Provider isolation** — no provider-specific API or SQL outside
      `Persistence/Providers/[Provider]/`; all objects schema-qualified (Principle VIII)
- [ ] **Migration safety** — plan creates/applies NO migrations; any required migration is
      surfaced to the maintainer with PowerShell commands (Principle VIII)
- [ ] **Approved stack** — Mediator, Mapster, Serilog, EF Core, FluentValidation,
      Asp.Versioning; no MediatR or AutoMapper; any new dependency approved by the
      maintainer with its license stated (Principle IX)
- [ ] **Versioning** — routes under `/api/v{version}/`; no breaking change to a published
      version; auth accessed only through `ICurrentUser` (Principle X)

**Frontend gates** (skip if the feature is backend-only)

- [ ] **No top bar** of any kind introduced; navigation via sidebar drawer only (Principle XI)
- [ ] **Token-only styling** — no arbitrary Tailwind values, no inline hex; Inter font;
      `lucide-react` icons only (Principle XI)
- [ ] **Both color schemes** defined for every new token; WCAG AA contrast (Principle XI)
- [ ] **i18n complete** — no hardcoded user-facing strings; keys present in every locale file
      under `page.feature.key` (Principle XI)

**Cross-cutting gates**

- [ ] **Auditability** — training/certification/position/level/promotion data carries actor
      attribution, soft-delete semantics, and a complete evidentiary chain; no regulatory
      requirement inferred without confirmation (Principle XII)
- [ ] **Comment hygiene** — XML `<summary>` on public members; no references to agents,
      prompts, specs, or process; no unresolved-question comments (Principle XIII)
- [ ] **Testing discipline** — no test-writing scheduled before or interleaved with
      implementation; the end-to-end suite is its own final phase, run only against a mocked
      database double; no task instructs an agent to execute a test command; every user
      story's manual drill guide (Postman/Insomnia for REST, UI steps for frontend) ships
      with that story (Principle XIV)

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
# [REMOVE IF UNUSED] Option 1: Single project (DEFAULT)
src/
├── models/
├── services/
├── cli/
└── lib/

tests/
├── contract/
├── integration/
└── unit/

# [REMOVE IF UNUSED] Option 2: Web application (when "frontend" + "backend" detected)
backend/
├── src/
│   ├── models/
│   ├── services/
│   └── api/
└── tests/

frontend/
├── src/
│   ├── components/
│   ├── pages/
│   └── services/
└── tests/

# [REMOVE IF UNUSED] Option 3: Mobile + API (when "iOS/Android" detected)
api/
└── [same as backend above]

ios/ or android/
└── [platform-specific structure: feature modules, UI flows, platform tests]
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
