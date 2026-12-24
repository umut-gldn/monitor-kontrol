using MonitorKontrol.Monitors;
using MonitorKontrol.Tests.Fakes;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class MonitorEditorTests
    {
        private static readonly MonitorFeature Brightness = FeatureCatalog.Get(VcpCode.Brightness);
        private static readonly MonitorFeature Contrast = FeatureCatalog.Get(VcpCode.Contrast);
        private static readonly MonitorFeature Input = FeatureCatalog.Get(VcpCode.InputSource);

        private FakeDevice device;
        private FakeMonitorProvider provider;
        private ManualWorkQueue queue;
        private MonitorController controller;
        private MonitorEditor editor;
        private int now;

        [SetUp]
        public void Connect()
        {
            device = new FakeDevice("G25F2", VcpCode.Brightness, VcpCode.Contrast) { Capabilities = "(vcp(10 12 60(0F 11)))" };
            device.Values[VcpCode.InputSource] = new VcpValue(0x0F, 3);
            provider = new FakeMonitorProvider();
            provider.Devices.Add(device);
            queue = new ManualWorkQueue();
            controller = new MonitorController(new MonitorSession(provider), queue, new ManualDispatcher(), new MemoryLog());
            controller.Connect();
            queue.RunAll();
            now = 0;
            editor = new MonitorEditor(controller, () => now);
        }

        [Test]
        public void UndoRestoresTheMonitorsPreviousValue()
        {
            editor.SetValue(Brightness, 15);
            Assert.That(editor.CanUndo, Is.True);

            editor.Undo();
            queue.RunAll();

            Assert.That(device.Values[VcpCode.Brightness].Current, Is.EqualTo(50));
            Assert.That(editor.CanUndo, Is.False);
        }

        [Test]
        public void ALongDragIsUndoneAsAWhole()
        {
            editor.SetValue(Brightness, 52);
            for (int value = 53; value <= 90; value++)
            {
                now += 2 * MonitorEditor.SameChangeMs; // the user holds still for a while
                editor.SetValue(Brightness, value, continuesLastChange: true);
            }

            Assert.That(editor.PreviousValueOf(Brightness), Is.EqualTo(50));
        }

        [Test]
        public void QuickClicksCountAsOneChangeButALaterClickIsNew()
        {
            editor.SetValue(Brightness, 55);
            now += 200;
            editor.SetValue(Brightness, 60);
            Assert.That(editor.PreviousValueOf(Brightness), Is.EqualTo(50));

            now += MonitorEditor.SameChangeMs;
            editor.SetValue(Brightness, 65);
            Assert.That(editor.PreviousValueOf(Brightness), Is.EqualTo(60));
        }

        [Test]
        public void ChangingAnotherSettingRightAwayIsANewChange()
        {
            editor.SetValue(Brightness, 90);
            editor.SetValue(Contrast, 20);

            editor.Undo();

            Assert.That(controller.TryGetValue(VcpCode.Contrast, out var contrast) ? contrast.Current : -1, Is.EqualTo(50));
            Assert.That(controller.TryGetValue(VcpCode.Brightness, out var brightness) ? brightness.Current : -1, Is.EqualTo(90));
        }

        [Test]
        public void NothingToUndoWhenTheValueStaysTheSame()
        {
            controller.SetValue(VcpCode.Brightness, 100);

            editor.SetValue(Brightness, 105); // "+" at the maximum

            Assert.That(editor.CanUndo, Is.False);
        }

        [Test]
        public void AChangeToOneMonitorIsNotUndoneOnAnother()
        {
            editor.SetValue(Brightness, 15);
            queue.RunAll();
            provider.Devices.Clear(); // unplugged, so the app moves on to the other monitor
            provider.Devices.Add(new FakeDevice("Other", VcpCode.Brightness));
            controller.Connect();
            queue.RunAll();

            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("Other"));
            Assert.That(editor.CanUndo, Is.False);
        }

        [Test]
        public void UndoGoesBackToThePreviousInput()
        {
            editor.SetOption(Input, 0x11);
            editor.Undo();
            queue.RunAll();

            Assert.That(device.Values[VcpCode.InputSource].Current, Is.EqualTo(0x0F));
        }
    }
}
