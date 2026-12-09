using NUnit.Framework;

namespace Prichut.Resort.Tests
{
    public sealed class LaterTests
    {
        [Test]
        public void LaterChangesNothingButThePhase()
        {
            ResortSession session = TestResort.NewSession();
            session.StartWave();
            TestResort.RunUntil(session, WavePhase.WaveComplete);
            session.ClaimRewards();
            int coins = session.State.coins;
            int value = session.State.resortValue;
            int level = session.State.Building(BuildingId.Restaurant).level;
            Assert.IsTrue(session.FinishUpgradeStep(), "Later = finish the upgrade step without buying.");
            Assert.AreEqual(coins, session.State.coins);
            Assert.AreEqual(value, session.State.resortValue);
            Assert.AreEqual(level, session.State.Building(BuildingId.Restaurant).level);
            Assert.AreEqual(WavePhase.AwaitingWave, session.Phase);
            Assert.IsTrue(session.CanUpgrade(BuildingId.Restaurant) || session.State.coins < session.UpgradeCost(BuildingId.Restaurant),
                "The upgrade stays available from the building window.");
        }
    }
}
