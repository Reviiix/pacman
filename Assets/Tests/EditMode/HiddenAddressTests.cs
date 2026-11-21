using NUnit.Framework;
using UserInterface.Logic;

namespace Tests.EditMode
{
    /// <summary>
    /// Checks how HiddenAddress rebuilds an email address from its two halves stored backwards.
    /// </summary>
    public class HiddenAddressTests
    {
        /// <summary>
        /// Two backwards halves join into the readable address with an @ between them.
        /// </summary>
        [Test]
        public void BackwardsHalvesJoinIntoTheReadableAddress()
        {
            Assert.AreEqual("hello@example.co.uk", HiddenAddress.Join("olleh", "ku.oc.elpmaxe"));
        }

        /// <summary>
        /// Reversing a readable half gives the form to store, and reversing that gives the half back.
        /// </summary>
        [Test]
        public void ReversingTwiceGivesTheOriginalText()
        {
            Assert.AreEqual("ku.oc.elpmaxe", HiddenAddress.Reverse("example.co.uk"));
            Assert.AreEqual("example.co.uk", HiddenAddress.Reverse(HiddenAddress.Reverse("example.co.uk")));
        }

        /// <summary>
        /// The stored halves never contain the readable address or either readable half.
        /// </summary>
        [Test]
        public void StoredHalvesDoNotContainTheReadableAddress()
        {
            var storedLocalPart = HiddenAddress.Reverse("hello");
            var storedDomain = HiddenAddress.Reverse("example.co.uk");
            StringAssert.DoesNotContain("hello", storedLocalPart + storedDomain);
            StringAssert.DoesNotContain("example", storedLocalPart + storedDomain);
        }

        /// <summary>
        /// Missing halves give an empty half rather than an error.
        /// </summary>
        [Test]
        public void MissingHalvesAreTreatedAsEmpty()
        {
            Assert.AreEqual("@", HiddenAddress.Join(null, string.Empty));
        }
    }
}
