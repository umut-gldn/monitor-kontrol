using MonitorKontrol.Monitors;
using MonitorKontrol.Tests.Fakes;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class SharedBrightnessTests
    {
        private static readonly MonitorFeature Brightness = FeatureCatalog.Get(VcpCode.Brightness);
        private static readonly MonitorFeature Contrast = FeatureCatalog.Get(VcpCode.Contrast);

        private FakeDevice first;
        private FakeDevice second;
        private FakeMonitorProvider provider;
        private ManualWorkQueue queue;
        private MonitorController controller;
        private MonitorEditor editor;
        private int now;

        [SetUp]
        public void ConnectTwoMonitors()
        {
            first = new FakeDevice("First", VcpCode.Brightness, VcpCode.Contrast);
            second = new FakeDevice("Second", VcpCode.Brightness, VcpCode.Contrast);
            second.Values[VcpCode.Brightness] = new VcpValue(40, 100);
            provider = new FakeMonitorProvider();
            provider.Devices.Add(first);
            provider.Devices.Add(second);
            queue = new ManualWorkQueue();
            controller = new MonitorController(new MonitorSession(provider), queue, new ManualDispatcher(), new MemoryLog());
            controller.Connect();
            queue.RunAll();
            now = 0;
            editor = new MonitorEditor(controller, () => now) { SharesBrightness = true };
        }

        [Test]
        public void BothMonitorsGetTheNewBrightness()
        {
            Set(Brightness, 15);

            Assert.That(BrightnessOf(first), Is.EqualTo(15));
            Assert.That(BrightnessOf(second), Is.EqualTo(15));
        }

        [Test]
        public void OtherSettingsStayWithTheMonitorInUse()
        {
            Set(Contrast, 70);

            Assert.That(second.Writes, Is.Empty);
        }

        [Test]
        public void WhenTurnedOffOnlyTheMonitorInUseChanges()
        {
            editor.SharesBrightness = false;
            Set(Brightness, 15);

            Assert.That(second.Writes, Is.Empty);
        }

        [Test]
        public void UndoGivesEachMonitorItsOwnBrightnessBack()
        {
            Set(Brightness, 15);
            Undo();

            Assert.That(BrightnessOf(first), Is.EqualTo(50));
            Assert.That(BrightnessOf(second), Is.EqualTo(40));
        }

        [Test]
        public void UndoAfterADragPastTheOtherMonitorsLevelStillRestoresIt()
        {
            editor.SetValue(Brightness, 40); // the second monitor is at 40 already
            editor.SetValue(Brightness, 30, continuesLastChange: true);
            queue.RunAll();
            Undo();

            Assert.That(BrightnessOf(first), Is.EqualTo(50));
            Assert.That(BrightnessOf(second), Is.EqualTo(40));
        }

        [Test]
        public void UndoLeavesTheOtherMonitorAloneWhenItWasNotChanged()
        {
            editor.SharesBrightness = false;
            Set(Brightness, 15);
            editor.SharesBrightness = true;
            Undo();

            Assert.That(second.Writes, Is.Empty);
        }

        [Test]
        public void AChangeThatOnlyMovesTheOtherMonitorCanBeUndone()
        {
            Set(Brightness, 50); // the monitor in use is at 50 already
            Assert.That(BrightnessOf(second), Is.EqualTo(50));

            Undo();
            Assert.That(BrightnessOf(second), Is.EqualTo(40));
        }

        [Test]
        public void MonitorsWithAnotherScaleGetTheSamePercentage()
        {
            second.Values[VcpCode.Brightness] = new VcpValue(10, 50);
            controller.Connect();
            queue.RunAll();

            Set(Brightness, 80);

            Assert.That(BrightnessOf(second), Is.EqualTo(40));
        }

        [Test]
        public void ChangesReachBothMonitorsAfterSleepBrokeTheConnections()
        {
            first.InvalidateConnections();
            second.InvalidateConnections();
            Set(Brightness, 30);

            Assert.That(BrightnessOf(first), Is.EqualTo(30));
            Assert.That(BrightnessOf(second), Is.EqualTo(30));
        }

        [Test]
        public void TheOtherMonitorBeingOffDoesNotStopTheOneInUse()
        {
            second.IsAsleep = true;
            Set(Brightness, 30);

            Assert.That(BrightnessOf(first), Is.EqualTo(30));
            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
            Assert.That(controller.OtherBrightness, Is.Empty);
        }

        [Test]
        public void UndoKnowsWhatWasSetWithTheOtherMonitorsButtons()
        {
            second.Values[VcpCode.Brightness] = new VcpValue(90, 100);
            controller.Refresh(); // as when the window opens
            queue.RunAll();

            Set(Brightness, 15);
            Undo();

            Assert.That(BrightnessOf(second), Is.EqualTo(90));
        }

        [Test]
        public void WorksTheSameWhenTheSecondMonitorIsPicked()
        {
            controller.SelectMonitor(1);
            queue.RunAll();
            Set(Brightness, 25);

            Assert.That(BrightnessOf(first), Is.EqualTo(25));
            Assert.That(BrightnessOf(second), Is.EqualTo(25));
        }

        [TestCase(100, "G25F2 + DELL U2720Q")]
        [TestCase(16, "G25F2 + U2720Q")]
        [TestCase(5, null)]
        public void NamesAreShortenedToTheSpaceThereIs(int space, string expected)
        {
            Assert.That(MonitorNames.Join(new[] { "G25F2", "DELL U2720Q" }, text => text.Length <= space), Is.EqualTo(expected));
        }

        private void Set(MonitorFeature feature, int value)
        {
            editor.SetValue(feature, value);
            queue.RunAll();
        }

        private void Undo()
        {
            Assert.That(editor.CanUndo, Is.True);
            editor.Undo();
            queue.RunAll();
        }

        private static int BrightnessOf(FakeDevice device)
        {
            return device.Values[VcpCode.Brightness].Current;
        }
    }
}
