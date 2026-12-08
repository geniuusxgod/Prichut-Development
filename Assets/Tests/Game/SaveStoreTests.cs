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
    }
}
