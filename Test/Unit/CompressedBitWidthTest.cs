using NUnit.Framework;

namespace net.narazaka.avatarmenucreator.test
{
    public class CompressedBitWidthTest
    {
        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(4, 2)]
        [TestCase(5, 3)]
        [TestCase(8, 3)]
        [TestCase(9, 4)]
        [TestCase(256, 8)]
        public void CompressedBitWidth(int chooseCount, int bits)
        {
            var menu = new AvatarChooseMenu { ChooseCount = chooseCount };
            Assert.AreEqual(AvatarChooseMenu.HasNativeBitWidth && bits < 2 ? 2 : bits, menu.CompressedBitWidth);
        }

        [Test]
        public void NativeBitWidth()
        {
            var menu = new AvatarChooseMenu { ChooseCount = 5, UseCompressed = true, Synced = true };
            Assert.AreEqual(AvatarChooseMenu.HasNativeBitWidth ? 3 : 0, menu.NativeBitWidth);
            menu.Synced = false;
            Assert.AreEqual(0, menu.NativeBitWidth);
            menu.Synced = true;
            menu.UseCompressed = false;
            Assert.AreEqual(0, menu.NativeBitWidth);
        }

        [Test]
        public void ResetUseCompressed()
        {
            var menu = new AvatarChooseMenu();
            Assert.IsFalse(menu.UseCompressed);
            menu.Reset();
            Assert.AreEqual(AvatarChooseMenu.HasNativeBitWidth, menu.UseCompressed);
        }
    }
}
