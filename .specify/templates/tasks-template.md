---

description: "Task list template for feature implementation"
---

# Tasks: [FEATURE NAME]

**Input**: Design documents from `/specs/[###-feature-name]/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Testing**: No test-first / TDD. Each user story ships a manual drill guide (Postman/Insomnia
request steps for REST endpoints, numbered UI steps for frontend features) alongside its own
implementation tasks. A single end-to-end automated suite, run against a mocked database
double, is authored last as its own final phase — never interleaved with implementation, and
never executed by an agent.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Single project**: `src/`, `tests/` at repository root
- **Web app**: `backend/src/`, `frontend/src/`
- **Mobile**: `api/src/`, `ios/src/` or `android/src/`
- Paths shown below assume single project - adjust based on plan.md structure

<!--
  ============================================================================
  IMPORTANT: The tasks below are SAMPLE TASKS for illustration purposes only.

  The /speckit-tasks command MUST replace these with actual tasks based on:
  - User stories from spec.md (with their priorities P1, P2, P3...)
  - Feature requirements from plan.md
  - Entities from data-model.md
  - Endpoints from contracts/

  Tasks MUST be organized by user story so each story can be:
  - Implemented independently
  - Tested independently
  - Delivered as an MVP increment

  DO NOT keep these sample tasks in the generated tasks.md file.
  ============================================================================
-->

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [ ] T001 Create project structure per implementation plan
- [ ] T002 Initialize [language] project with [framework] dependencies
- [ ] T003 [P] Configure linting and formatting tools

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

Examples of foundational tasks (adjust based on your project):

- [ ] T004 Define code-first schema/configuration (do NOT create or apply migrations — report the required migration with PowerShell commands for manual execution)
- [ ] T005 [P] Implement authentication/authorization framework
- [ ] T006 [P] Setup API routing and middleware structure
- [ ] T007 Create base models/entities that all stories depend on
- [ ] T008 Configure error handling and logging infrastructure
- [ ] T009 Setup environment configuration management

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - [Title] (Priority: P1) 🎯 MVP

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Manual Drill Guide for User Story 1

> Delivered with this story's implementation, not deferred to a later phase.

- [ ] T010 [P] [US1] Write the drill guide for [endpoint] — numbered Postman/Insomnia request
      steps (method, URL, headers, body) with expected status/response, or numbered UI steps
      for a frontend feature — in specs/[###-feature]/drills/[name].md, for the maintainer to
      run by hand

### Implementation for User Story 1

- [ ] T011 [P] [US1] Create [Entity1] model in src/models/[entity1].py
- [ ] T012 [P] [US1] Create [Entity2] model in src/models/[entity2].py
- [ ] T013 [US1] Implement [Service] in src/services/[service].py (depends on T011, T012)
- [ ] T014 [US1] Implement [endpoint/feature] in src/[location]/[file].py
- [ ] T015 [US1] Add validation and error handling
- [ ] T016 [US1] Add logging for user story 1 operations

**Checkpoint**: At this point, User Story 1 should be fully functional and testable independently

---

## Phase 4: User Story 2 - [Title] (Priority: P2)

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Manual Drill Guide for User Story 2

- [ ] T017 [P] [US2] Write the drill guide for [endpoint] in
      specs/[###-feature]/drills/[name].md, following the same shape as User Story 1's guide

### Implementation for User Story 2

- [ ] T018 [P] [US2] Create [Entity] model in src/models/[entity].py
- [ ] T019 [US2] Implement [Service] in src/services/[service].py
- [ ] T020 [US2] Implement [endpoint/feature] in src/[location]/[file].py
- [ ] T021 [US2] Integrate with User Story 1 components (if needed)

**Checkpoint**: At this point, User Stories 1 AND 2 should both work independently

---

## Phase 5: User Story 3 - [Title] (Priority: P3)

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Manual Drill Guide for User Story 3

- [ ] T022 [P] [US3] Write the drill guide for [endpoint] in
      specs/[###-feature]/drills/[name].md, following the same shape as prior stories' guides

### Implementation for User Story 3

- [ ] T023 [P] [US3] Create [Entity] model in src/models/[entity].py
- [ ] T024 [US3] Implement [Service] in src/services/[service].py
- [ ] T025 [US3] Implement [endpoint/feature] in src/[location]/[file].py

**Checkpoint**: All user stories should now be independently functional

---

[Add more user story phases as needed, following the same pattern]

---

## Phase N: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [ ] TXXX [P] Documentation updates in docs/
- [ ] TXXX Code cleanup and refactoring
- [ ] TXXX Performance optimization across all stories
- [ ] TXXX Security hardening
- [ ] TXXX Run quickstart.md validation

---

## Phase N+1: End-to-End Verification (Final)

**Purpose**: The feature's single automated suite, written only now that every user story
above is complete. It exercises complete flows against a mocked/isolated database double —
never the real configured database — and is never run by an agent.

- [ ] TXXX Set up the mocked/isolated database double used exclusively by this suite
- [ ] TXXX [P] End-to-end test for the primary flow through User Story 1, against the mocked
      database double
- [ ] TXXX [P] End-to-end test for the primary flow through User Story 2, against the mocked
      database double
- [ ] TXXX [P] End-to-end test for the primary flow through User Story 3, against the mocked
      database double

> Report this suite as ready to run. Do not execute it — the maintainer runs it manually.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational phase completion
  - User stories can then proceed in parallel (if staffed)
  - Or sequentially in priority order (P1 → P2 → P3)
- **Polish (Phase N)**: Depends on all desired user stories being complete
- **End-to-End Verification (Phase N+1, Final)**: Depends on Polish - written only after
  everything else is done, never interleaved with it

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational (Phase 2) - No dependencies on other stories
- **User Story 2 (P2)**: Can start after Foundational (Phase 2) - May integrate with US1 but should be independently testable
- **User Story 3 (P3)**: Can start after Foundational (Phase 2) - May integrate with US1/US2 but should be independently testable

### Within Each User Story

- The drill guide can be written alongside or after the implementation it documents
- Models before services
- Services before endpoints
- Core implementation before integration
- Story complete before moving to next priority

### Parallel Opportunities

- All Setup tasks marked [P] can run in parallel
- All Foundational tasks marked [P] can run in parallel (within Phase 2)
- Once Foundational phase completes, all user stories can start in parallel (if team capacity allows)
- Models within a story marked [P] can run in parallel
- Different user stories can be worked on in parallel by different team members
- The end-to-end tests in the final phase, once started, can be written in parallel per story

---

## Parallel Example: User Story 1

```bash
# Launch all models for User Story 1 together:
Task: "Create [Entity1] model in src/models/[entity1].py"
Task: "Create [Entity2] model in src/models/[entity2].py"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Test User Story 1 independently
5. Deploy/demo if ready

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 → Test independently → Deploy/Demo (MVP!)
3. Add User Story 2 → Test independently → Deploy/Demo
4. Add User Story 3 → Test independently → Deploy/Demo
5. Each story adds value without breaking previous stories

### Parallel Team Strategy

With multiple developers:

1. Team completes Setup + Foundational together
2. Once Foundational is done:
   - Developer A: User Story 1
   - Developer B: User Story 2
   - Developer C: User Story 3
3. Stories complete and integrate independently

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Each user story should be independently completable and manually verifiable via its drill guide
- No test-first: implementation is never blocked on a test
- The end-to-end suite is written last and is never executed by an agent — the maintainer runs it
- Commit after each task or logical group
- Stop at any checkpoint to validate story independently
- Avoid: vague tasks, same file conflicts, cross-story dependencies that break independence
