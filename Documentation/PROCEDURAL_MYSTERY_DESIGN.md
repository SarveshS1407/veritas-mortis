# Procedural mystery design

## Invariant
Generate a concrete truth before generating player-facing clues or dialogue. A seed must reproduce the truth, suspect knowledge, clue graph, and presentation choices.

## Case model
A case instance contains a victim, perpetrator, motive, method, relationship graph, ordered event timeline, suspects, alibis, locations, evidence, witness statements, red herrings, and ending rules. Each claim should cite the event or knowledge state that produced it.

## Solvability contract
- Every valid solution has a connected chain of independently discoverable evidence.
- At least two evidence sources support the decisive inference.
- Red herrings can be disproved by obtainable facts.
- No required clue depends on a random hidden roll after case generation.
- Accusation scoring evaluates evidence support and contradiction handling, not a guessed suspect name alone.
- A validator checks timeline consistency, clue reachability, and whether each suspect can be eliminated or supported.

## Determinism
Use a recorded integer seed and a local deterministic random generator. Keep generation stages explicit: truth, cast, timeline, clue graph, dialogue knowledge, then surface text. Store generator/schema versions in saves so cases can be reproduced after updates.

## Test strategy
For fixed seed fixtures, assert reproducible truth and clue graphs. For batches of seeds, validate chronology, clue reachability, and solution uniqueness. Keep generated flavor text separate from facts that affect logic.
