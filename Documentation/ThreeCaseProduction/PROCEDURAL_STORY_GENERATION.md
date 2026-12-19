# VERITAS MORTIS — Procedural Story Generation Architecture

- **Status:** **Completed** (100% offline, deterministic seeded C# architecture verified across 54 seeded runs in EditMode + live PlayMode)
- **Source Files (`Assets/Scripts/Investigation/Procedural/`):**
  - `ProceduralMysteryModels.cs`
  - `ProceduralMysteryValidator.cs`
  - `Case01LockedAnnexTemplate.cs`
  - `Case02StJudeWardCTemplate.cs`
  - `Case03NorthParishBelfryTemplate.cs`
  - `ProceduralMysteryGenerator.cs`
- **Generation Modes Supported:** `FixedCanonical` (deterministic Variant A for baseline QA), `SeededProcedural` (draws reproducible integer seed selecting across 3 distinct culprit/motive/twist variants per case + timeline minute jitter), and `ReplayFromSeed` (exact deterministic reconstruction).
- **Automated Validation Invariants (`ProceduralMysteryValidator`):**
  1. Exactly 1 culprit exists inside the 3-suspect roster and never collides with `victimId`.
  2. Monotonic chronological timeline (`orderMinutes` non-decreasing).
  3. Every evidence item maps to a real `worldPropId` present in the target 3D scene.
  4. Every contradiction references a valid `suspectId` and discoverable `requiredEvidenceId`; true culprit always has `>= 1` contradiction and `>= 2` non-red-herring supporting clues.
  5. Automatic retry up to 8 attempts with deterministic fallback if any check fails.
- **Test Verification:** `ThreeCaseProceduralAndInterrogationTests.ProceduralGenerator_AllThreeCasesValidateAcrossManySeedsAndProduceDistinctVariants` **PASS** (verified all 9 culprit/variant combinations across Cases 01, 02, and 03).
