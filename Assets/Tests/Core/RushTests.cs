using NUnit.Framework;

namespace Prichut.Resort.Tests
{
    public sealed class RushTests
    {
        private static ResortSession WaveTwo()
        {
            ResortSession session = TestResort.NewSession();
            session.State.completedWaves = 1;
            session.StartWave();
            TestResort.RunUntil(session, WavePhase.WaveActive);
            return session;
        }

        [Test]
        public void RushHitsTheEmptyBuildingOnceAndRaisesTheTotal()
        {
            ResortSession session = WaveTwo();
            BuildingId empty = WorkerRoster.EmptyBuildings(session.State)[0];
            NeedRun run = session.Wave.Find(ResortCatalog.NeedOf(empty));
            int before = run.DemandTotal;
            int events = 0;
            session.EventRaised += e => { if (e.type == ResortEventType.RushStarted) events++; };
            TestResort.Run(session, 46f);
            Assert.AreEqual(1, events);
            Assert.AreEqual((int)empty, session.Wave.rushBuilding);
            Assert.AreEqual(before + 6, run.DemandTotal);
            TestResort.RunUntil(session, WavePhase.WaveComplete);
            Assert.AreEqual(run.DemandTotal, session.LastResult.needs.Find(n => n.need == run.need).served);
        }

        [Test]
        public void RushIsNotInTheForecast()
        {
            ResortSession session = TestResort.NewSession();
            session.State.completedWaves = 1;
            int total = 0;
            foreach (NeedRun need in session.Forecast()) total += need.DemandTotal;
            Assert.AreEqual(38, total, "Wave 2 forecast is 12 + 16 + 10 without the rush.");
        }
    }
}
