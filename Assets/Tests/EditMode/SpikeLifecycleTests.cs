using NUnit.Framework;
using UnityEngine;
using VStrike.Round;

namespace VStrike.Tests.EditMode
{
    public class SpikeLifecycleTests
    {
        [Test]
        public void SpikePlant_CompletesInExactlyFourSeconds()
        {
            GameObject spikeGo = new GameObject("TestSpike");
            SpikeController spike = spikeGo.AddComponent<SpikeController>();

            bool started = spike.TryStartPlant(SiteId.SiteA);
            Assert.IsTrue(started, "Spike should start planting.");
            Assert.AreEqual(SpikeState.Planting, spike.State);

            // Progress 3.9 seconds - should not be planted yet
            bool completedBefore = spike.ProgressPlant(3.9f);
            Assert.IsFalse(completedBefore);
            Assert.AreEqual(SpikeState.Planting, spike.State);

            // Complete the last 0.1s - total 4.0s
            bool completed = spike.ProgressPlant(0.1f);
            Assert.IsTrue(completed);
            Assert.AreEqual(SpikeState.Planted, spike.State);
            Assert.AreEqual(SiteId.SiteA, spike.PlantedSite);

            Object.DestroyImmediate(spikeGo);
        }

        [Test]
        public void SpikeDefuse_RetainsHalfProgressCheckpoint()
        {
            GameObject spikeGo = new GameObject("TestSpike");
            SpikeController spike = spikeGo.AddComponent<SpikeController>();

            // Force plant
            spike.TryStartPlant(SiteId.SiteB);
            spike.ProgressPlant(SpikeController.PLANT_DURATION);
            Assert.AreEqual(SpikeState.Planted, spike.State);

            // Start defusing and reach 4.0 seconds (> 3.5s half checkpoint)
            spike.TryStartDefuse();
            spike.ProgressDefuse(4.0f);
            Assert.AreEqual(4.0f, spike.DefuseProgress);

            // Cancel defuse (e.g. player let go of F key or peeked)
            spike.CancelDefuse();
            Assert.AreEqual(SpikeState.Planted, spike.State);
            Assert.AreEqual(SpikeController.DEFUSE_CHECKPOINT, spike.DefuseProgress, "Defuse progress must lock at 3.5s checkpoint.");

            // Resume defusing - only needs remaining 3.5s to reach 7.0s
            spike.TryStartDefuse();
            bool defused = spike.ProgressDefuse(3.5f);
            Assert.IsTrue(defused);
            Assert.AreEqual(SpikeState.Defused, spike.State);

            Object.DestroyImmediate(spikeGo);
        }

        [Test]
        public void RoundManager_DefendersWinOnSpikeDefuse()
        {
            GameObject managerGo = new GameObject("TestRoundManager");
            RoundManager roundManager = managerGo.AddComponent<RoundManager>();
            GameObject spikeGo = new GameObject("TestSpike");
            SpikeController spike = spikeGo.AddComponent<SpikeController>();

            // Plant spike
            spike.TryStartPlant(SiteId.SiteA);
            spike.ProgressPlant(SpikeController.PLANT_DURATION);

            // Defuse spike
            spike.TryStartDefuse();
            spike.ProgressDefuse(SpikeController.DEFUSE_DURATION);

            roundManager.EndRound(Team.Defenders, "Spike Defused");

            Assert.AreEqual(Team.Defenders, roundManager.WinningTeam);
            Assert.AreEqual(RoundPhase.RoundEnd, roundManager.CurrentPhase);

            Object.DestroyImmediate(managerGo);
            Object.DestroyImmediate(spikeGo);
        }
    }
}
