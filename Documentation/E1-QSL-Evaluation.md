# E1 QSL Evaluation

## Status

Implementation stage. Not yet certified.

## Scope

E1 evaluates an existing E0 mapped representation through QSL while preserving the exact mapping and its provenance.

The mapped representation value is the exact object bound into QSL. Explicitly approved attached state may be supplied with the request. The request carries ordinary QSL source; Wilds.Entities does not introduce another rule language.

## Ownership

QSL remains authoritative for parsing, evaluation, runtime-state availability, diagnostics, and QSL result semantics. Wilds.Entities owns the evaluation envelope and continuity back to its E0 mapping provenance.

## Boundary

E1-A does not define obligation, constraint, or decision domain objects. It first proves the generic mapped-state-to-QSL evaluation route.

Candidate generation, candidate revision, validation lifecycle, rejection reasons, deterministic seeds, Discoveries composition, Wilds Core integration, procedural generation, and engine adapters remain outside this stage.
