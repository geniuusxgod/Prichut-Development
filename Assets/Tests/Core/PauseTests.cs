using NUnit.Framework;

namespace Prichut.Resort.Tests
{
    public sealed class PauseTests
    {
        [Test]
        public void PauseFreezesArrivalServiceBoostAndRush()
        {
            ResortSession session = TestResort.NewSession();
            session.State.completedWaves = 1;
            session.StartWave();
            TestResort.RunUntil(session, WavePhase.WaveActive);
            TestResort.Run(session, 40f);
            session.Boost(BuildingId.BeachBar);
            NeedRun drinks = session.Wave.Find(NeedId.Drinks);
            float time = session.Wave.time;
            float boost = drinks.boostRemaining;
            int arrived = drinks.DemandArrived;
            int filled = drinks.filled;
            float seat = drinks.Seated > 0 ? drinks.seats[0] : -1f;

            session.Pause();
            TestResort.Run(session, 600f);
            Assert.AreEqual(time, session.Wave.time, 0.0001f);
            Assert.AreEqual(boost, drinks.boostRemaining, 0.0001f, "Boost time is frozen too.");
            Assert.AreEqual(arrived, drinks.DemandArrived);
            Assert.AreEqual(filled, drinks.filled);
            if (seat >= 0f) Assert.AreEqual(seat, drinks.seats[0], 0.0001f);
            Assert.IsFalse(session.Wave.rushFired, "Rush moves together with the wave.");
            Assert.IsFalse(session.MoveWorkerFrom(BuildingId.Reception), "No worker moves while paused.");
            session.Resume();
            TestResort.Run(session, 6f);
            Assert.IsTrue(session.Wave.rushFired);
        }
    }
}
