using NUnit.Framework;
using UnityEngine;

namespace Prichut.Resort.Tests
{
    public sealed class SnapshotTests
    {
        private static ResortSession Reload(ResortSession session)
        {
            string json = JsonUtility.ToJson(session.State);
            return new ResortSession(session.Config, JsonUtility.FromJson<ResortProgress>(json));
        }

        [Test]
        public void ActiveWaveContinuesExactlyAfterReload()
        {
            var a = new ResortSession(ResortConfig.CreateDefault());
            a.State.completedWaves = 1;
            a.StartWave();
            for (int i = 0; i < 600; i++) a.Tick(0.1f);
            a.Boost(BuildingId.Reception);
            ResortSession b = Reload(a);
            Assert.AreEqual(a.Phase, b.Phase);
            for (int i = 0; i < 6000 && a.Phase != WavePhase.WaveComplete; i++)
            {
                a.Tick(0.1f);
                b.Tick(0.1f);
            }

            Assert.AreEqual(WavePhase.WaveComplete, b.Phase);
            Assert.AreEqual(a.LastResult.satisfaction, b.LastResult.satisfaction, 0.0001f);
            Assert.AreEqual(a.LastResult.coins, b.LastResult.coins);
            Assert.AreEqual(a.LastResult.unitsTotal, b.LastResult.unitsTotal);
        }

        [Test]
        public void PendingResultIsNotPaidTwiceAfterReload()
        {
            var a = new ResortSession(ResortConfig.CreateDefault());
            a.StartWave();
            while (a.Phase != WavePhase.WaveComplete) a.Tick(0.1f);
            a.ClaimRewards();
            ResortSession b = Reload(a);
            int coins = b.State.coins;
            Assert.IsFalse(b.ClaimRewards(), "Reload does not repeat the reward.");
            Assert.AreEqual(coins, b.State.coins);
        }

        [Test]
        public void UnlocksAndOffersSurviveReload()
        {
            var a = new ResortSession(ResortConfig.CreateDefault());
            a.State.completedWaves = 6;
            a.State.coins = 5000;
            a.Unlock(BuildingId.Pool);
            a.MarkAreaOffered(BuildingId.Bungalows);
            a.Upgrade(BuildingId.Pool);
            ResortSession b = Reload(a);
            Assert.AreEqual(AreaState.Unlocked, b.AreaStateOf(BuildingId.Pool));
            Assert.AreEqual(2, b.State.Building(BuildingId.Pool).level);
            Assert.IsTrue(WorkerRoster.IsStaffed(b.State, BuildingId.Pool));
            Assert.AreEqual(AreaState.Available, b.AreaStateOf(BuildingId.Bungalows));
            Assert.IsNull(b.PendingAreaOffer, "An already offered area is not offered again.");
        }
    }
}
