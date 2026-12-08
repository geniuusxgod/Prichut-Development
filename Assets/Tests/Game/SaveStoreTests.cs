using System.IO;
using NUnit.Framework;
using Prichut.Resort.Game;
using UnityEngine;

namespace Prichut.Resort.Tests
{
    public sealed class SaveStoreTests
    {
        private string directory;

        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "resort-save-tests-" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [Test]
        public void SaveWritesOneFileAndLeavesNoTemporaryFile()
        {
            var store = new SaveStore(directory);
            var session = new ResortSession(ResortConfig.CreateDefault());
            session.State.coins = 321;
            Assert.IsTrue(store.Save(session.State));
            Assert.IsTrue(File.Exists(store.MainPath));
            Assert.IsFalse(File.Exists(store.TempPath));
            var copy = JsonUtility.FromJson<ResortProgress>(File.ReadAllText(store.MainPath));
            Assert.AreEqual(321, copy.coins);
        }

        [Test]
        public void MissingOrBrokenSaveStartsANewGame()
        {
            var store = new SaveStore(directory);
            var config = ResortConfig.CreateDefault();
            Assert.IsNull(store.Load(config, out LoadOutcome outcome));
            Assert.AreEqual(LoadOutcome.NewGame, outcome);
            Directory.CreateDirectory(directory);
            File.WriteAllText(store.MainPath, "{ not json");
            Assert.IsNull(store.Load(config, out outcome));
            Assert.AreEqual(LoadOutcome.Corrupted, outcome);
        }

        [Test]
        public void SavedProgressLoadsBack()
        {
            var store = new SaveStore(directory);
            var config = ResortConfig.CreateDefault();
            var session = new ResortSession(config);
            session.State.completedWaves = 4;
            store.Save(session.State);
            ResortProgress loaded = store.Load(config, out LoadOutcome outcome);
            Assert.AreEqual(LoadOutcome.Loaded, outcome);
            Assert.AreEqual(4, loaded.completedWaves);
        }

        [Test]
        public void DamagedSaveFallsBackToThePreviousValidOne()
        {
            var store = new SaveStore(directory);
            var config = ResortConfig.CreateDefault();
            var session = new ResortSession(config);
            session.State.completedWaves = 2;
            store.Save(session.State);
            session.State.completedWaves = 3;
            store.Save(session.State);
            File.WriteAllText(store.MainPath, "garbage");
            ResortProgress loaded = store.Load(config, out LoadOutcome outcome);
            Assert.AreEqual(LoadOutcome.RestoredBackup, outcome);
            Assert.AreEqual(2, loaded.completedWaves);
        }

        // Simulacia vypnutia appky pocas zapisu: docasny subor ostal rozpisany, platny save nie je dotknuty.
        [Test]
        public void InterruptedWriteKeepsTheLastGoodSave()
        {
            var store = new SaveStore(directory);
            var config = ResortConfig.CreateDefault();
            var session = new ResortSession(config);
            session.State.completedWaves = 5;
            store.Save(session.State);
            File.WriteAllText(store.TempPath, "{\"coins\":12");
            ResortProgress loaded = store.Load(config, out LoadOutcome outcome);
            Assert.AreEqual(LoadOutcome.Loaded, outcome);
            Assert.AreEqual(5, loaded.completedWaves);
            Assert.IsTrue(store.Save(session.State), "The next save simply overwrites the leftover temp file.");
            Assert.IsFalse(File.Exists(store.TempPath));
        }
    }
}
