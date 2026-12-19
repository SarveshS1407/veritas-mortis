using System;
using VeritasMortis.Core;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>
    /// Controlled offline procedural mystery generator for all three Veritas Mortis cases.
    /// Produces reproducible, seeded, validator-verified GeneratedCaseInstance payloads
    /// with automatic retry rejection if any invariant fails.
    /// </summary>
    public static class ProceduralMysteryGenerator
    {
        public const int DefaultCanonicalSeed = 19981114;
        private const int MaxValidationRetries = 8;

        public static int GetDefaultCanonicalSeed(string caseId)
        {
            if (string.Equals(caseId, CaseCatalog.Case02Id, StringComparison.Ordinal)) return 19981029;
            if (string.Equals(caseId, CaseCatalog.Case03Id, StringComparison.Ordinal)) return 19981102;
            return DefaultCanonicalSeed;
        }

        public static GeneratedCaseInstance Generate(
            string caseId,
            int seed,
            CaseGenerationMode mode,
            out MysteryValidationResult validation)
        {
            int attemptSeed = seed;
            validation = new MysteryValidationResult();

            for (int attempt = 0; attempt < MaxValidationRetries; attempt++)
            {
                GeneratedCaseInstance candidate = BuildRaw(caseId, attemptSeed, mode);
                validation = ProceduralMysteryValidator.Validate(candidate);
                if (validation.IsValid)
                {
                    return candidate;
                }

                attemptSeed = unchecked(attemptSeed * 31 + 17);
            }

            // Final fallback to guaranteed canonical variant
            GeneratedCaseInstance fallback = BuildRaw(caseId, GetDefaultCanonicalSeed(caseId), CaseGenerationMode.FixedCanonical);
            validation = ProceduralMysteryValidator.Validate(fallback);
            return fallback;
        }

        public static int CreateFreshProceduralSeed(string caseId)
        {
            int baseHash = string.IsNullOrEmpty(caseId) ? 1998 : caseId.GetHashCode();
            int ticks = (int)(DateTime.UtcNow.Ticks & 0x00FFFFFF);
            int seed = Math.Abs(unchecked(baseHash ^ ticks));
            return seed == 0 ? 199801 : seed;
        }

        private static GeneratedCaseInstance BuildRaw(string caseId, int seed, CaseGenerationMode mode)
        {
            if (string.Equals(caseId, CaseCatalog.Case02Id, StringComparison.Ordinal))
            {
                return Case02StJudeWardCTemplate.Generate(seed, mode);
            }

            if (string.Equals(caseId, CaseCatalog.Case03Id, StringComparison.Ordinal))
            {
                return Case03NorthParishBelfryTemplate.Generate(seed, mode);
            }

            return Case01LockedAnnexTemplate.Generate(seed, mode);
        }
    }
}
