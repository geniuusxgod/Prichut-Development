using NUnit.Framework;

namespace Prichut.Resort.Tests
{
    // Bez trestu za neaktivitu (pilier 3): cas mimo hry nic negeneruje ani neberie.
    public sealed class OfflineTests
    {
        [Test]
        public void NothingChangesWhileTheResortWaitsBetweenWaves()
        {
            ResortSession session = TestResort.NewSession();
            session.State.coins = 700;
            int energy = session.State.energy;
            int value = session.State.resortValue;
            TestResort.Run(session, 3600f, 1f);
            Assert.AreEqual(700, session.State.coins, "No passive income.");
            Assert.AreEqual(energy, session.State.energy, "No Energy regeneration.");
            Assert.AreEqual(value, session.State.resortValue, "Nothing decays.");
            Assert.AreEqual(WavePhase.AwaitingWave, session.Phase, "No wave runs without the player.");
        }

        [Test]
        public void ReturnAfterALongPauseContinuesWhereItStopped()
        {
            ResortSession session = TestResort.NewSession();
            session.StartWave();
            TestResort.RunUntil(session, WavePhase.WaveActive);
            TestResort.Run(session, 30f);
            session.Pause();
            float time = session.Wave.time;
            int waiting = 0;
            foreach (NeedRun run in session.Wave.needs) waiting += run.Waiting;
            TestResort.Run(session, 3f * 24f * 3600f, 60f);
            int after = 0;
            foreach (NeedRun run in session.Wave.needs) after += run.Waiting;
            Assert.AreEqual(time, session.Wave.time, 0.0001f);
            Assert.AreEqual(waiting, after, "Nobody left the queue during three days away.");
            Assert.IsTrue(session.Resume());
            TestResort.RunUntil(session, WavePhase.WaveComplete);
            Assert.AreEqual(WavePhase.WaveComplete, session.Phase);
        }
    }
}
