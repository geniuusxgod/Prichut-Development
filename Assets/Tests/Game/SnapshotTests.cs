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
