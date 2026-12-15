# E2 - Entity Decision Record

## Purpose

E2 preserves what a successful controlled evaluation established about the
exact E0 mapped entity without resolving that entity's identity.

E2 consumes E1. It does not provide another QSL evaluation route.

## Processing boundary

The established composition is:

consumer-owned reality
-> E0 admission
-> E0 mapping
-> E1 QSL-controlled evaluation
-> E2 entity decision record

An E2 decision record is attributable to:

- the exact E0 mapped representation,
- the unchanged E0 mapping provenance,
- the exact successful E1 evaluation,
- QSL's exact structured processing result, and
- the consumer-owned result value produced by that processing.

## Authority

QSL remains authoritative for:

- evaluation,
- processing success or failure,
- runtime diagnostics, and
- QSL provenance.

Wilds.Entities does not copy or reinterpret those semantics.

## Failure rule

An unsuccessful QSL evaluation cannot become an entity decision record.

A failed attempted evaluation may contain useful QSL diagnostics, but E2 does
not treat processing failure as knowledge about the identity of the entity.

## Identity boundary

E2 does not resolve identity.

A valid entity may accumulate attributable decisions while its identity
remains unresolved.

Identity resolution belongs to a later Wilds.Entities capability.

## Consumer vocabulary

The result held by an entity decision record remains consumer-owned.

Wilds.Entities must not require understanding of domain terms such as hole,
terrain, difficulty, settlement, weapon, article, or any other consumer
vocabulary.

## Product boundaries

E2 introduces:

- no Wanderdisc domain dependency,
- no Resonance dependency,
- no procedural-generation responsibility, and
- no duplicate QSL processing or provenance model.

Consumers remain responsible for interpreting decision results and deciding
how those results affect their own world.

## Runtime entity composition

E2 also exposes `RuntimeEntity<TRepresentation>` as the combined runtime view
of one exact stable E0 mapping.

A runtime entity retains:

- the exact mapped consumer representation,
- the exact E0 mapping provenance,
- the processed request-specific runtime-property snapshot,
- the attributable E2 decisions that established processed values,
- unresolved identity.

Runtime vocabulary does not expand the mapped representation's permanent
schema. It may differ by request, service, customer, or consumer.

The consumer-facing service assigns runtime vocabulary. QSL remains
authoritative for processing. `RuntimeEntityService` validates and composes
the successful processed state around the same exact mapped entity.

A runtime entity therefore allows calculated properties that did not exist on
the original static type to travel as first-class runtime values without
creating a replacement representation type or rebuilding the underlying
consumer object.


## Certified E2 RuntimeEntity Gateway

**Status:** Certified, December 14, 2026.

Wilds.Entities E2 certifies preservation of the exact mapped subject, native consumer state, QSL-derived runtime vocabulary, and attributable decisions without expanding the static consumer schema or resolving entity identity.

The producer certification passed 27/27 regression tests and 5/5 RuntimeEntity gateway tests.

**Knowledge record:** `wilds-entities-e2-runtime-entity-transport`

**Producer checkpoint:** `5c3b21f46b5b55b44ccdaa089fe628bf578e24c5`

**Evidence:** `C:\Users\jmatt\source\products\audits\wildsentities\WildsEntities-E2-COMBINED-CERTIFICATION-20261214-163508.txt`
