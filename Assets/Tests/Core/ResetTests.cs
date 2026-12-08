using NUnit.Framework;

namespace Prichut.Resort.Tests
{
    public sealed class ResetTests
    {
        [Test]
        public void ResetStartsANewResortOnlyBetweenWaves()
        {
            ResortSession session = TestResort.NewSession();
            session.State.coins = 999;
            session.State.completedWaves = 5;
            session.StartWave();
            Assert.IsFalse(session.ResetProgress(), "Not during a wave.");
            TestResort.RunUntil(session, WavePhase.WaveComplete);
            session.ClaimRewards();
            session.FinishUpgradeStep();
            Assert.IsTrue(session.ResetProgress());
            Assert.AreEqual(0, session.State.completedWaves);
            Assert.AreEqual(session.Config.startCoins, session.State.coins);
            Assert.AreEqual(2, WorkerRoster.WorkerCount(session.State));
        }
    }
}
