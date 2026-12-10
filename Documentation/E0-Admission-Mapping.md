# E0 Admission and Mapping

## Status

Implementation stage. Not yet certified.

## Scope

E0 admits arbitrary consumer-owned reference objects, preserves caller-supplied vocabulary exactly, maps content through consumer-supplied mappers, and retains attributable admission and mapping provenance.

## Ownership

The consumer remains authoritative for source content and vocabulary meaning. Wilds.Entities retains the exact consumer object reference and does not clone, normalize, serialize, or reinterpret its meaning during admission.

Mappers are consumer-supplied implementations of `IEntityMapper<TContent, TRepresentation>`. Wilds.Entities coordinates mapping and provenance but does not invent unsupported mapped state.

## Boundaries

E0 does not execute QSL. QSL evaluation is the next stage.

E0 does not depend on Wilds Core, Wilds.Discoveries, WildsEngine.Qsl, Resonance, Wanderdisc, Unity, Babylon.js, or another engine.

E0 contains no candidates, revisions, validation lifecycle, decisions, projection, procedural generation, graph processing, clustering, similarity search, or constraint solving.

## Certification intent

E0 will be eligible for certification only when focused tests prove exact consumer-reference retention, unrelated consumer-shape support, exact vocabulary preservation, attributable admission-to-mapping provenance, explicit failure for null mapped output, and absence of forbidden product dependencies.
