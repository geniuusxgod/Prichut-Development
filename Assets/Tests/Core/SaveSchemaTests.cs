using NUnit.Framework;

namespace Prichut.Resort.Tests
{
    public sealed class SaveSchemaTests
    {
        [Test]
        public void NewGameAndRunningWaveAreValid()
        {
            ResortSession session = TestResort.NewSession();
            CollectionAssert.IsEmpty(SaveSchema.Validate(session.State, session.Config));
            session.StartWave();
            TestResort.RunUntil(session, WavePhase.WaveActive);
            TestResort.Run(session, 40f);
            CollectionAssert.IsEmpty(SaveSchema.Validate(session.State, session.Config));
        }

        [Test]
        public void BrokenDataIsDetected()
        {
            ResortSession session = TestResort.NewSession();
            session.State.coins = -5;
            session.State.Building(BuildingId.Pool).level = 9;
            session.State.saveVersion = 99;
            Assert.AreEqual(3, SaveSchema.Validate(session.State, session.Config).Count);
            CollectionAssert.IsNotEmpty(SaveSchema.Validate(null, session.Config));
        }
    }
}
