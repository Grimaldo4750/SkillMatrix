# i18n Key Contract

Two kinds of key live in the same locale file (`src/i18n/locales/en-US.json`,
`src/i18n/locales/es-MX.json`), as sibling top-level namespaces:

```json
{
  "page": {
    "signIn": { "...": "..." },
    "organization": { "...": "..." },
    "people": { "...": "..." },
    "competency": { "...": "..." },
    "compliance": { "...": "..." },
    "risk": { "...": "..." },
    "common": { "...": "..." }
  },
  "response": { "success": "...", "...": "..." },
  "validation": { "catalog": { "...": "..." }, "...": "..." },
  "error": { "catalog": { "...": "..." }, "...": "..." }
}
```

## `page.*` — UI-authored strings

Structured `page.feature.key`, per the constitution's mandated shape. One feature namespace per
sidebar section plus `signIn` and `common`:

- `page.signIn` — role labels, sign-in/sign-out actions.
- `page.organization`, `page.people`, `page.competency`, `page.compliance`, `page.risk` — one
  namespace per section, covering that section's screen titles, field labels, and action
  labels (create, edit, deactivate, activate, delete, terminate, formal-activate, save,
  cancel) for every resource the section contains.
- `page.common` — strings shared by every screen: pagination controls, search placeholder,
  active/inactive filter labels, the stale-record conflict message and its reload action
  (FR-027), empty-state text.

## `response.*`, `validation.*`, `error.*` — backend-emitted keys

Every key the API can emit is enumerated in
`001-training-backend-foundation/contracts/envelope.md`. This feature's locale files MUST carry
an `en-US` and an `es-MX` string for each one listed there, addressed by its own dotted path
exactly as the backend emits it — no re-nesting, no aliasing (see `research.md`'s "Locale-file
layering for backend-emitted keys"). `error.unexpected` (the middleware's catch-all) is
included alongside the resource-specific keys.

## Completeness rule

FR-028 and SC-006 require both locale files to carry the same key set. A key present in `page.*`
in one file and missing in the other, or a backend-emitted key with no translation in one
locale, is a defect in this feature, not a follow-up item.
