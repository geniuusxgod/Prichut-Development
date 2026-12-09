using NUnit.Framework;
using Prichut.Resort.Game;

namespace Prichut.Resort.Tests
{
    public sealed class ConfigLoaderTests
    {
        [Test]
        public void ChangedValueInFileChangesTheGameWithoutCode()
        {
            ResortConfig config = ConfigLoader.FromJson("{\"waveTimer\": 45, \"coinsPerUnit\": 20}", out var errors);
            CollectionAssert.IsEmpty(errors);
            Assert.AreEqual(45f, config.waveTimer);
            Assert.AreEqual(3, config.CapacityForLevel(1), "Keys not in the file keep their defaults.");

            var fast = new ResortSession(config);
            var normal = new ResortSession(ResortConfig.CreateDefault());
            fast.StartWave();
            normal.StartWave();
            for (int i = 0; i < 500; i++)
            {
                fast.Tick(0.1f);
                normal.Tick(0.1f);
            }
            Assert.IsTrue(fast.AllGuestsArrived, "Arrival closes after 45 s from the file.");
            Assert.IsFalse(normal.AllGuestsArrived);
        }

        [Test]
        public void FileBreakingHardRulesIsRejected()
        {
            ResortConfig config = ConfigLoader.FromJson("{\"utilizationEmpty\": 0}", out var errors);
            CollectionAssert.IsNotEmpty(errors);
            Assert.AreEqual(ResortConfig.CreateDefault().utilizationEmpty, config.utilizationEmpty);
        }

        [Test]
        public void ShippedConfigFileIsValid()
        {
            var asset = UnityEngine.Resources.Load<UnityEngine.TextAsset>(ConfigLoader.ResourcePath);
            Assert.IsNotNull(asset);
            ConfigLoader.FromJson(asset.text, out var errors);
            CollectionAssert.IsEmpty(errors);
        }
    }
}
