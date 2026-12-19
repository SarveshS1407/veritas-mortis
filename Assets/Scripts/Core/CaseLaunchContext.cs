using System;

namespace VeritasMortis.Core
{
    /// <summary>
    /// Lightweight static handoff bridging CaseSelection.unity and the active investigation scene
    /// so New Investigation, Continue Investigation, Restart Seed, and Fixed Canonical modes
    /// propagate cleanly across Unity scene loads with zero circular assembly references.
    /// </summary>
    public static class CaseLaunchContext
    {
        public static string PendingCaseId { get; private set; } = string.Empty;
        public static bool ForceNewGeneration { get; private set; }
        public static bool UseSeededProcedural { get; private set; }
        public static int? ExplicitSeed { get; private set; }

        public static void RequestContinueOrStart(string caseId, bool useSeededProceduralIfNew = false)
        {
            PendingCaseId = caseId ?? string.Empty;
            ForceNewGeneration = false;
            UseSeededProcedural = useSeededProceduralIfNew;
            ExplicitSeed = null;
        }

        public static void RequestNewSeededInvestigation(string caseId, int? explicitSeed = null)
        {
            PendingCaseId = caseId ?? string.Empty;
            ForceNewGeneration = true;
            UseSeededProcedural = true;
            ExplicitSeed = explicitSeed;
        }

        public static void RequestCanonicalReset(string caseId)
        {
            PendingCaseId = caseId ?? string.Empty;
            ForceNewGeneration = true;
            UseSeededProcedural = false;
            ExplicitSeed = null;
        }

        public static void Consume()
        {
            ForceNewGeneration = false;
            ExplicitSeed = null;
        }
    }
}
