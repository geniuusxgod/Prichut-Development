using NUnit.Framework;

namespace Prichut.Resort.Tests
{
    public sealed class EnergyTests
    {
        [Test]
        public void BoostHalvesServiceTimeForFifteenSecondsOncePerWave()
        {
            ResortSession session = TestResort.NewSession();
            session.StartWave();
            TestResort.RunUntil(session, WavePhase.WaveActive);
            NeedRun drinks = session.Wave.Find(NeedId.Drinks);
            float normal = session.SpeedOf(drinks);
            int energy = session.State.energy;
            Assert.IsTrue(session.Boost(BuildingId.BeachBar));
            Assert.AreEqual(energy - 3, session.State.energy);
            Assert.AreEqual(normal * 2f, session.SpeedOf(drinks), 0.0001f);
            Assert.IsFalse(session.Boost(BuildingId.BeachBar), "1 boost per building per wave.");
            Assert.AreEqual(3, session.CapacityOf(BuildingId.BeachBar), "Boost never changes seats.");
            TestResort.Run(session, 15.2f);
            Assert.AreEqual(normal, session.SpeedOf(drinks), 0.0001f, "Back to normal after 15 s.");
        }

        [Test]
        public void EnergyRewardFollowsRatingAndIsPaidOnce()
        {
            ResortSession session = TestResort.NewSession();
            session.StartWave();
            TestResort.RunUntil(session, WavePhase.WaveComplete);
            int expected = session.Config.energyDropByRating[(int)session.LastResult.rating];
            Assert.AreEqual(expected, session.LastResult.energy);
            int before = session.State.energy;
            session.ClaimRewards();
            session.ClaimRewards();
            Assert.AreEqual(before + expected, session.State.energy);
        }

        [Test]
        public void NoEnergyIsASafeNoOp()
        {
            ResortSession session = TestResort.NewSession();
            session.State.energy = 0;
            session.StartWave();
            TestResort.RunUntil(session, WavePhase.WaveActive);
            Assert.IsFalse(session.Boost(BuildingId.Reception));
            Assert.AreEqual(0, session.State.energy);
            TestResort.RunUntil(session, WavePhase.WaveComplete);
            Assert.AreEqual(WavePhase.WaveComplete, session.Phase, "HR1: the wave still finishes without Energy.");
        }
    }
}
