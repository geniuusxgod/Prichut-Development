using NUnit.Framework;
using Prichut.Resort.Game;

namespace Prichut.Resort.Tests
{
    public sealed class RushTextTests
    {
        [TestCase(BuildingId.BeachBar, "Sudden rush at Beach Bar!")]
        [TestCase(BuildingId.Restaurant, "Sudden rush at Restaurant!")]
        [TestCase(BuildingId.Reception, "Sudden rush at Reception!")]
        public void TextNamesTheBuildingThatIsHit(BuildingId building, string expected)
        {
            Assert.AreEqual(expected, RushPrompt.RushText(building));
        }

        [Test]
        public void PromptNamesTheActuallyEmptyBuilding()
        {
            var session = new ResortSession(ResortConfig.CreateDefault());
            session.MoveWorkerFrom(BuildingId.BeachBar);
            session.State.completedWaves = 1;
            session.StartWave();
            BuildingId? hit = null;
            session.EventRaised += e => { if (e.type == ResortEventType.RushStarted) hit = e.building; };
            for (int i = 0; i < 500 && hit == null; i++) session.Tick(0.1f);
            Assert.AreEqual(BuildingId.BeachBar, hit);
            StringAssert.Contains("Beach Bar", RushPrompt.RushText(hit.Value));
        }
    }
}
