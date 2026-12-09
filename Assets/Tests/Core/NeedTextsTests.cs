using NUnit.Framework;

namespace Prichut.Resort.Tests
{
    public sealed class NeedTextsTests
    {
        [Test]
        public void EveryNeedHasItsOwnCalmTexts()
        {
            foreach (NeedId need in ResortCatalog.AllNeeds)
            {
                foreach (string text in new[] { NeedTexts.Smooth(need), NeedTexts.NoWorker(need), NeedTexts.TooSmall(need) })
                {
                    Assert.IsNotEmpty(text);
                    StringAssert.DoesNotContain(" - ", text);
                    StringAssert.DoesNotContain("lost", text.ToLowerInvariant(), "No 'you lost' tone.");
                }
            }
            Assert.AreNotEqual(NeedTexts.TooSmall(NeedId.Food), NeedTexts.TooSmall(NeedId.Drinks));
        }
    }
}
