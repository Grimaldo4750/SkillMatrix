# Official STPS Catalogs — Seed Source

`thematic-areas.json` and `specific-occupations.json` in this folder are the seed source for
the `ThematicArea` and `SpecificOccupation` catalogs (spec FR-038).

Both files ship **empty**. Their official codes and Spanish wording are fixed by the STPS
instrument that governs the DC-3 constancia, and inventing that content here would put
fabricated legal text into a database that produces real compliance documents — Principle I of
the constitution forbids inferring a regulatory requirement. The maintainer supplies the actual
catalog content, sourced from the official instrument, before the STPS compliance catalogs are
usable. This dependency is recorded in `spec.md` under **Dependencies**.

## File format

Each file is a JSON array of objects:

```json
[
  { "officialCode": "01", "officialName": "Official Spanish wording, verbatim", "englishLabel": "Optional English label" }
]
```

`officialCode` and `officialName` become immutable once seeded — the API rejects any attempt to
edit them. `englishLabel` is optional and remains editable through the API afterwards.
