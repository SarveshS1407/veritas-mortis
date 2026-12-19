using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using VeritasMortis.Core;

namespace VeritasMortis.Tests.EditMode
{
    public sealed class CoreGameFlowTests
    {
        [Test]
        public void GameScenes_ResolveFlowState_MapsAllCoreScenes()
        {
            Assert.AreEqual(GameFlowState.MainMenu, GameScenes.ResolveFlowState(GameScenes.MainMenu));
            Assert.AreEqual(GameFlowState.CaseSelection, GameScenes.ResolveFlowState(GameScenes.CaseSelection));
            Assert.AreEqual(GameFlowState.Investigation, GameScenes.ResolveFlowState(GameScenes.Investigation01LockedAnnex));
            Assert.AreEqual(GameFlowState.MainMenu, GameScenes.ResolveFlowState("UnknownScene"));
        }

        [Test]
        public void CaseSelectionState_SelectsCase01_AndRejectsUnknownOrLockedCases()
        {
            var state = new CaseSelectionState();
            Assert.IsFalse(state.HasSelectedCase);

            Assert.IsTrue(state.TrySelectCase(CaseCatalog.Case01Id, out var okReason));
            Assert.IsEmpty(okReason);
            Assert.IsTrue(state.HasSelectedCase);
            Assert.AreEqual(CaseCatalog.Case01Id, state.SelectedCaseId);
            Assert.AreEqual(GameScenes.Investigation01LockedAnnex, state.SelectedCase.TargetSceneName);

            Assert.IsTrue(state.TrySelectCase(CaseCatalog.Case02Id, out var c02Reason));
            Assert.IsEmpty(c02Reason);
            Assert.AreEqual(GameScenes.Investigation02StJudeWardC, state.SelectedCase.TargetSceneName);

            Assert.IsTrue(state.TrySelectCase(CaseCatalog.Case03Id, out var c03Reason));
            Assert.IsEmpty(c03Reason);
            Assert.AreEqual(GameScenes.Investigation03NorthParishBelfry, state.SelectedCase.TargetSceneName);

            Assert.IsTrue(state.TrySelectCase(CaseCatalog.Case01Id, out _));
            Assert.IsFalse(state.TrySelectCase(CaseCatalog.Case04Id, out var archivedReason));
            Assert.IsNotEmpty(archivedReason);
            Assert.AreEqual(CaseCatalog.Case01Id, state.SelectedCaseId);

            Assert.IsFalse(state.TrySelectCase("does_not_exist", out var unknownReason));
            StringAssert.Contains("unknown", unknownReason.ToLowerInvariant());

            state.ClearSelection();
            Assert.IsFalse(state.HasSelectedCase);
            Assert.IsEmpty(state.SelectedCaseId);
        }

        [Test]
        public void SceneTransitionService_RejectsInvalidAndReEntrantTransitions()
        {
            var warnings = new List<string>();
            var loaded = new List<string>();
            var service = new SceneTransitionService(
                canLoadScene: scene => scene == GameScenes.CaseSelection || scene == GameScenes.MainMenu,
                loadSceneAction: scene => loaded.Add(scene),
                logWarning: msg => warnings.Add(msg),
                initialSceneName: GameScenes.MainMenu);

            Assert.IsFalse(service.CanTransitionTo(""));
            Assert.IsFalse(service.CanTransitionTo("MissingScene"));
            Assert.IsFalse(service.TryTransitionTo(""));
            Assert.IsFalse(service.TryTransitionTo("MissingScene"));
            Assert.AreEqual(0, loaded.Count);
            Assert.AreEqual(2, warnings.Count);

            Assert.IsTrue(service.TryTransitionTo(GameScenes.CaseSelection));
            Assert.IsTrue(service.IsTransitioning);
            Assert.IsFalse(service.TryTransitionTo(GameScenes.MainMenu));
            Assert.AreEqual(1, loaded.Count);
            Assert.AreEqual(3, warnings.Count);

            service.NotifySceneLoaded(GameScenes.CaseSelection);
            Assert.IsFalse(service.IsTransitioning);
            Assert.AreEqual(GameScenes.CaseSelection, service.ActiveSceneName);
        }

        [Test]
        public void GameBootstrap_EnsureRuntime_InitializesOnceWithoutDuplicates()
        {
            var first = GameBootstrap.EnsureRuntime();
            try
            {
                Assert.IsNotNull(first);
                Assert.IsTrue(first.IsInitialized);
                Assert.IsNotNull(first.SceneTransitions);
                Assert.IsNotNull(first.Cases);

                var second = GameBootstrap.EnsureRuntime();
                Assert.AreSame(first, second);

                var managers = Object.FindObjectsOfType<GameManager>();
                Assert.AreEqual(1, managers.Length);
            }
            finally
            {
                if (first != null)
                {
                    Object.DestroyImmediate(first.gameObject);
                }
            }
        }
    }
}
