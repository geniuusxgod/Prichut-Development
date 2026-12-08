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
    }
}
