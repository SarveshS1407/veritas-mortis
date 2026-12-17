using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using VeritasMortis.Investigation.Case01;
using VeritasMortis.Investigation.Suspects;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Automated verification for the data-driven Suspect Roster, Investigation Relationship Graph,
    /// epistemic status evaluation, ScriptableObject integrity, and atomic persistence.
    /// </summary>
    public sealed class SuspectSystemTests
    {
        [Test]
        public void Case01SuspectAssets_ExistAndMatchCanonicalNonSpoilerProfileSchema()
        {
            var graph = AssetDatabase.LoadAssetAtPath<CaseInvestigationGraphAsset>("Assets/Data/Suspects/SO_Case01_InvestigationGraph.asset");
            Assert.IsNotNull(graph, "SO_Case01_InvestigationGraph.asset must exist.");
            Assert.AreEqual(Case01SuspectCatalog.CaseId, graph.CaseId);
            Assert.AreEqual("Thomas Hale", graph.Victim.fullName);
            Assert.AreEqual(3, graph.Suspects.Length, "Case 01 must expose 3 distinct non-victim suspect/witness profiles.");
            Assert.AreEqual(3, graph.Locations.Length);
            Assert.AreEqual(7, graph.TimelineEvents.Length);

            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var asset in graph.Suspects)
            {
                Assert.IsNotNull(asset);
                var p = asset.Profile;
                Assert.IsTrue(ids.Add(p.suspectId), $"Duplicate suspectId: {p.suspectId}");
                Assert.IsFalse(string.IsNullOrWhiteSpace(p.fullName));
                Assert.Greater(p.age, 20);
                Assert.IsFalse(string.IsNullOrWhiteSpace(p.occupation));
                Assert.IsFalse(string.IsNullOrWhiteSpace(p.physicalDescription));
                Assert.IsFalse(string.IsNullOrWhiteSpace(p.clothing));
                Assert.IsFalse(string.IsNullOrWhiteSpace(p.alibiClaim));
                Assert.Greater(p.statements.Length, 0);
                Assert.Greater(p.relationships.Length, 0);

                // Must never automatically spoil the culprit inside profile descriptors
                StringAssert.DoesNotContain("culprit", p.narrativeRole.ToLowerInvariant());
                StringAssert.DoesNotContain("murderer", p.motiveInformation.ToLowerInvariant());

                // Every linked clue ID must exist in canonical Case 01 evidence catalog
                foreach (var cid in p.linkedEvidenceIds)
                {
                    Assert.IsTrue(LockedAnnexEvidenceCatalog.TryGetEvidence(cid, out _), $"Suspect {p.suspectId} references unknown clue '{cid}'.");
                }
            }
        }

        [Test]
        public void SuspectInvestigationService_UpdatesStatusFromEvidenceWithoutAutoRevealingCulprit()
        {
            var svc = SuspectInvestigationService.CreateForCase01();
            var discovered = new List<string>();

            // Baseline: Hollis starts AlibiUnverified, Clara PersonOfInterest, Dr. Ward Questioned
            var h0 = svc.EvaluateSuspect(Case01SuspectCatalog.HollisId, discovered);
            var c0 = svc.EvaluateSuspect(Case01SuspectCatalog.ClaraId, discovered);
            var w0 = svc.EvaluateSuspect(Case01SuspectCatalog.WardId, discovered);
            Assert.AreEqual(SuspectStatus.AlibiUnverified, h0.CurrentStatus);
            Assert.AreEqual(SuspectStatus.PersonOfInterest, c0.CurrentStatus);
            Assert.AreEqual(SuspectStatus.Questioned, w0.CurrentStatus);
            Assert.AreEqual(0, h0.DiscoveredContradictions.Count);

            // Discovering ev_carbon_punch exposes direct contradiction on Hollis's alibi
            discovered.Add("ev_carbon_punch");
            var h1 = svc.EvaluateSuspect(Case01SuspectCatalog.HollisId, discovered);
            Assert.AreEqual(SuspectStatus.ContradictionFound, h1.CurrentStatus);
            Assert.AreEqual(1, h1.DiscoveredContradictions.Count);
            Assert.AreEqual("con_hollis_punch", h1.DiscoveredContradictions[0].contradictionId);

            // Discovering ev_cracked_watch + ev_stamp_weight corroborates homicide & clears post-breach coroner Dr. Ward
            discovered.Add("ev_cracked_watch");
            discovered.Add("ev_stamp_weight");
            var w1 = svc.EvaluateSuspect(Case01SuspectCatalog.WardId, discovered);
            Assert.AreEqual(SuspectStatus.Cleared, w1.CurrentStatus);

            // Visible timeline grows strictly as linked physical evidence is found
            Assert.Greater(svc.GetVisibleTimelineEvents(discovered).Count, svc.GetVisibleTimelineEvents(Array.Empty<string>()).Count);
        }

        [Test]
        public void SuspectInvestigationService_AtomicPersistenceRoundTripsCleanly()
        {
            string dir = Path.Combine(Path.GetTempPath(), "VeritasSuspectPersist_" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(dir, "suspect_state.json");
            try
            {
                var svcA = SuspectInvestigationService.CreateForCase01();
                svcA.MarkQuestioned(Case01SuspectCatalog.ClaraId);
                svcA.SetPlayerNote(Case01SuspectCatalog.HollisId, "Check Badge #04 punch time against desk log.");
                Assert.IsTrue(svcA.SaveState(path));
                Assert.IsFalse(File.Exists(path + ".tmp"), "Atomic save must leave no .tmp file.");

                var svcB = SuspectInvestigationService.CreateForCase01();
                Assert.IsTrue(svcB.LoadState(path));
                Assert.IsTrue(svcB.IsQuestioned(Case01SuspectCatalog.ClaraId));
                Assert.AreEqual("Check Badge #04 punch time against desk log.", svcB.GetPlayerNote(Case01SuspectCatalog.HollisId));
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }
    }
}
