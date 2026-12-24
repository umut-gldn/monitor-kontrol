using System.Drawing;
using MonitorKontrol.Services;
using MonitorKontrol.Tests.Fakes;
using MonitorKontrol.UI.Windows;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class WindowPlacementTests
    {
        private static readonly Rectangle Main = new Rectangle(0, 0, 1920, 1040);
        private static readonly Rectangle LeftOfMain = new Rectangle(-1920, 0, 1920, 1080);
        private static readonly Size Window = new Size(340, 422);

        [Test]
        public void OpensInTheCornerUntilItIsMoved()
        {
            Assert.That(new AppSettings(new MemorySettingsStore()).WindowLocation, Is.Null);
            Assert.That(WindowPlacement.InCorner(Main, Window, 12), Is.EqualTo(new Point(1568, 606)));
        }

        [Test]
        public void IsRememberedAlsoOnAScreenToTheLeft()
        {
            var store = new MemorySettingsStore();
            new AppSettings(store).WindowLocation = new Point(-900, 100);

            var saved = new AppSettings(store).WindowLocation;

            Assert.That(WindowPlacement.FindSaved(saved, new[] { Main, LeftOfMain }), Is.EqualTo(new Point(-900, 100)));
        }

        [Test]
        public void IsForgottenWhileItsScreenIsUnplugged()
        {
            Assert.That(WindowPlacement.FindSaved(new Point(-900, 100), new[] { Main }), Is.Null);
        }

        [TestCase(1800, 1000, 1580, 618)]
        [TestCase(-50, -20, 0, 0)]
        [TestCase(300, 200, 300, 200)]
        public void StaysCompletelyOnTheScreen(int x, int y, int expectedX, int expectedY)
        {
            Assert.That(WindowPlacement.KeepInside(Main, Window, new Point(x, y)), Is.EqualTo(new Point(expectedX, expectedY)));
        }
    }
}
