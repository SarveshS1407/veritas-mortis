using NUnit.Framework;
using UnityEngine;
using VeritasMortis.Core;
using VeritasMortis.UI;

namespace VeritasMortis.Tests.EditMode
{
    public sealed class CaseSelectionTests
    {
        [Test]
        public void CaseCatalog_ContainsCase01Metadata_WithoutExposingSolution()
        {
            Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case01Id, out var case01));
            Assert.AreEqual("THE ROOM THAT WAS LOCKED", case01.Title);
            Assert.AreEqual("Arthur Vance", case01.Investigator);
            Assert.AreEqual("Ashdown County", case01.Location);
            Assert.AreEqual("1998", case01.Year);
            Assert.AreEqual(GameScenes.Investigation01LockedAnnex, case01.TargetSceneName);
            Assert.IsTrue(case01.IsAvailable);

            StringAssert.DoesNotContain("Hollis", case01.Summary);
            StringAssert.DoesNotContain("twine", case01.Summary.ToLowerInvariant());
        }

        [Test]
        public void CaseArchiveEntry_ConvertsToDescriptor()
        {
            var entry = ScriptableObject.CreateInstance<CaseArchiveEntry>();
            try
            {
                var descriptor = entry.ToDescriptor();
                Assert.AreEqual(CaseCatalog.Case01Id, descriptor.CaseId);
                Assert.AreEqual("Arthur Vance", descriptor.Investigator);
                Assert.AreEqual("Ashdown County", descriptor.Location);
                Assert.AreEqual("1998", descriptor.Year);
                Assert.IsTrue(descriptor.IsAvailable);
            }
            finally
            {
                Object.DestroyImmediate(entry);
            }
        }

        [Test]
        public void CaseSelectionController_LoadsAllThreePlayableCasesAndRejectsArchivedCaseLaunch()
        {
            var host = new GameObject("TestCaseSelection");
            try
            {
                var controller = host.AddComponent<CaseSelectionController>();
                controller.LoadCases();

                Assert.GreaterOrEqual(controller.Cases.Count, 4);
                Assert.AreEqual(CaseCatalog.Case01Id, controller.SelectedCase.CaseId);
                Assert.IsTrue(controller.SelectedCase.IsAvailable);

                Assert.IsTrue(controller.SelectCaseById(CaseCatalog.Case02Id));
                Assert.IsTrue(controller.SelectedCase.IsAvailable);

                Assert.IsTrue(controller.SelectCaseById(CaseCatalog.Case03Id));
                Assert.IsTrue(controller.SelectedCase.IsAvailable);

                Assert.IsTrue(controller.SelectCaseById(CaseCatalog.Case04Id));
                Assert.IsFalse(controller.SelectedCase.IsAvailable);
                Assert.IsFalse(controller.BeginSelectedInvestigation());
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }
    }
}
