using System;
using System.Linq;
using MonitorKontrol.Monitors;
using MonitorKontrol.Tests.Fakes;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class MonitorControllerTests
    {
        private FakeDevice first;
        private FakeDevice second;
        private FakeMonitorProvider provider;
        private ManualWorkQueue queue;
        private ManualDispatcher ui;
        private MemoryLog log;
        private MonitorController controller;

        [SetUp]
        public void CreateController()
        {
            first = new FakeDevice("First", VcpCode.Brightness, VcpCode.Contrast);
            second = new FakeDevice("Second", VcpCode.Brightness, VcpCode.Contrast);
            provider = new FakeMonitorProvider();
            provider.Devices.Add(first);
            queue = new ManualWorkQueue();
            ui = new ManualDispatcher();
            log = new MemoryLog();
            controller = new MonitorController(new MonitorSession(provider), queue, ui, log);
        }

        [Test]
        public void ConnectingReadsTheMonitorsValues()
        {
            Connect();

            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("First"));
            Assert.That(Brightness(), Is.EqualTo(50));
        }

        [Test]
        public void DraggingASliderSendsOnlyTheLastValue()
        {
            Connect();

            for (int value = 51; value <= 90; value++) controller.SetValue(VcpCode.Brightness, value);
            queue.RunAll();

            Assert.That(first.Writes, Is.EqualTo(new[] { "10=90" }));
        }

        [TestCase(-20, 0)]
        [TestCase(250, 100)]
        public void ValuesStayInsideTheMonitorsRange(int requested, int expected)
        {
            Connect();

            controller.SetValue(VcpCode.Brightness, requested);
            queue.RunAll();

            Assert.That(first.Values[VcpCode.Brightness].Current, Is.EqualTo(expected));
        }

        [Test]
        public void WritingStillWorksAfterSleepBrokeTheConnection()
        {
            Connect();
            first.InvalidateConnections();

            controller.SetValue(VcpCode.Brightness, 30);
            queue.RunAll();

            Assert.That(first.Values[VcpCode.Brightness].Current, Is.EqualTo(30));
            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
        }

        [Test]
        public void AfterSleepTheSelectedMonitorIsWrittenNotAnotherOne()
        {
            provider.Devices.Add(second);
            Connect();
            controller.SelectMonitor(1);
            queue.RunAll();

            // Windows can list monitors in another order after waking up.
            provider.Devices.Reverse();
            first.InvalidateConnections();
            second.InvalidateConnections();
            controller.SetValue(VcpCode.Brightness, 30);
            queue.RunAll();

            Assert.That(second.Writes, Is.EqualTo(new[] { "10=30" }));
            Assert.That(first.Writes, Is.Empty);
        }

        [Test]
        public void AMonitorThatStopsAnsweringIsReported()
        {
            Connect();
            first.IsAsleep = true;

            controller.SetValue(VcpCode.Brightness, 30);
            queue.RunAll();

            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.NotResponding));
        }

        [Test]
        public void AMonitorThatFailedOnceIsUsedAgainWithoutTheUsersHelp()
        {
            Connect();
            first.IsAsleep = true;
            controller.SetValue(VcpCode.Brightness, 30);
            queue.RunAll();

            first.IsAsleep = false;
            ui.LetTimePass();
            queue.RunAll();

            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
        }

        [Test]
        public void AMonitorStillWakingUpIsFoundByTryingAgain()
        {
            first.IsAsleep = true;
            Connect();
            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.NotResponding));

            first.IsAsleep = false;
            ui.LetTimePass();
            queue.RunAll();

            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
        }

        [Test]
        public void TryingAgainStopsWhenTheMonitorNeverAnswers()
        {
            first.IsAsleep = true;
            Connect();

            for (int i = 0; i < 10; i++)
            {
                ui.LetTimePass();
                queue.RunAll();
            }

            Assert.That(ui.DelayedCount, Is.EqualTo(0));
        }

        [Test]
        public void AnErrorWhileSearchingDoesNotLeaveTheAppSearchingForever()
        {
            provider.Failure = new InvalidOperationException("driver problem");
            Connect();
            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.NotResponding));
            Assert.That(log.Lines.Any(line => line.Contains("driver problem")), Is.True);

            provider.Failure = null;
            Connect();

            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
        }

        [Test]
        public void PickingAMonitorWhileStillConnectingUsesTheLastChoice()
        {
            provider.Devices.Add(second);
            Connect();

            controller.SelectMonitor(1);
            controller.SelectMonitor(0);
            queue.RunAll();

            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("First"));
        }

        [Test]
        public void AValueMeantForOneMonitorIsNotSentToTheNextOne()
        {
            provider.Devices.Add(second);
            Connect();

            controller.SelectMonitor(1);
            ui.StartBeingBusy();
            queue.RunAll(); // the second monitor is connected, but the screen still shows the first
            controller.SetValue(VcpCode.Brightness, 10);
            queue.RunAll();
            ui.StopBeingBusy();

            Assert.That(second.Writes, Is.Empty);
            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("Second"));
        }

        [Test]
        public void ScreensThatCannotBeControlledAreNotListed()
        {
            var laptopScreen = new FakeDevice("Laptop");
            provider.Devices.Insert(0, laptopScreen);
            provider.Devices.Add(second);
            Connect();

            Assert.That(controller.Monitors.Select(monitor => monitor.Name), Is.EqualTo(new[] { "First", "Second" }));
            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("First"));
            Assert.That(laptopScreen.ReadCount, Is.EqualTo(1), "should give up after brightness");
        }

        [Test]
        public void PickingFromTheListWorksWhenAScreenWasLeftOut()
        {
            provider.Devices.Insert(0, new FakeDevice("Laptop"));
            provider.Devices.Add(second);
            Connect();

            controller.SelectMonitor(1);
            queue.RunAll();
            controller.SetValue(VcpCode.Brightness, 30);
            queue.RunAll();

            Assert.That(second.Writes, Is.EqualTo(new[] { "10=30" }));
        }

        [Test]
        public void WithOnlyALaptopScreenTheUserIsToldNothingAnswers()
        {
            provider.Devices.Clear();
            provider.Devices.Add(new FakeDevice("Laptop"));
            Connect();

            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.NotResponding));
            Assert.That(controller.Monitors.Count, Is.EqualTo(1));
        }

        [Test]
        public void TheMonitorTheUserPickedStaysSelectedWhileItWakesUp()
        {
            provider.Devices.Add(second);
            Connect();
            controller.SelectMonitor(1);
            queue.RunAll();

            second.IsAsleep = true;
            Connect();
            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("Second"), "not the first one, which would change the wrong monitor");
            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.NotResponding));

            second.IsAsleep = false;
            ui.LetTimePass();
            queue.RunAll();
            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
        }

        [Test]
        public void WhenThePickedMonitorIsUnpluggedTheOtherOneIsUsed()
        {
            provider.Devices.Add(second);
            Connect();
            controller.SelectMonitor(1);
            queue.RunAll();

            provider.Devices.Remove(second);
            Connect();

            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("First"));
            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
        }

        [Test]
        public void ThePickedMonitorIsUsedAgainWhenItIsPluggedBackIn()
        {
            provider.Devices.Add(second);
            Connect();
            controller.SelectMonitor(1);
            queue.RunAll();
            provider.Devices.Remove(second);
            Connect();

            provider.Devices.Add(second);
            Connect();

            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("Second"));
        }

        [Test]
        public void TheMonitorPickedLastTimeIsUsedAfterARestart()
        {
            provider.Devices.Add(second);
            controller = new MonitorController(new MonitorSession(provider), queue, ui, log, pickedId: "Second");
            Connect();

            Assert.That(controller.ActiveMonitor.Name, Is.EqualTo("Second"));
        }

        [Test]
        public void RefreshPicksUpChangesMadeWithTheMonitorsButtons()
        {
            Connect();
            first.Values[VcpCode.Brightness] = new VcpValue(20, 100);

            controller.Refresh();
            queue.RunAll();

            Assert.That(Brightness(), Is.EqualTo(20));
        }

        [Test]
        public void RefreshDoesNotUndoAChangeMadeWhileItWasReading()
        {
            Connect();
            controller.Refresh();

            controller.SetValue(VcpCode.Brightness, 75);
            queue.DropUpdates(); // the monitor still reports the old value
            queue.RunAll();

            Assert.That(Brightness(), Is.EqualTo(75));
        }

        [Test]
        public void RefreshStartedOnOneMonitorIsIgnoredAfterSwitching()
        {
            provider.Devices.Add(second);
            second.Values[VcpCode.Brightness] = new VcpValue(5, 100);
            Connect();

            controller.SelectMonitor(1);
            controller.Refresh();
            queue.RunAll();

            Assert.That(Brightness(), Is.EqualTo(5));
        }

        [Test]
        public void OnlySettingsTheMonitorListsAreOffered()
        {
            first.Values[VcpCode.Volume] = new VcpValue(0, 100);
            first.Values[VcpCode.InputSource] = new VcpValue(0x0F, 3);
            first.Capabilities = "(vcp(10 12 60(0F 11)))";
            Connect();

            Assert.That(controller.IsSupported(Feature(VcpCode.Brightness)), Is.True);
            Assert.That(controller.IsSupported(Feature(VcpCode.InputSource)), Is.True);
            Assert.That(controller.IsSupported(Feature(VcpCode.Volume)), Is.False, "answers, but is not listed");
        }

        [Test]
        public void InputsAreHiddenWhenTheMonitorDoesNotListThem()
        {
            first.Values[VcpCode.InputSource] = new VcpValue(0x0F, 3);
            Connect();

            Assert.That(controller.IsSupported(Feature(VcpCode.InputSource)), Is.False);
        }

        [Test]
        public void AnInputNumberAboveTheReportedMaximumIsSentUnchanged()
        {
            first.Values[VcpCode.InputSource] = new VcpValue(0x0F, 3);
            first.Capabilities = "(vcp(10 60(0F 11)))";
            Connect();

            controller.SetOption(Feature(VcpCode.InputSource), 0x11);
            queue.RunAll();

            Assert.That(first.Writes, Is.EqualTo(new[] { "60=17" }));
        }

        [Test]
        public void ValuesAreReadAgainAfterAColorPreset()
        {
            first.Values[VcpCode.ColorPreset] = new VcpValue(0x05, 11);
            first.Values[VcpCode.RedGain] = new VcpValue(100, 100);
            first.Capabilities = "(vcp(10 14(05 08) 16))";
            Connect();

            controller.SetOption(Feature(VcpCode.ColorPreset), 0x08);
            queue.RunAll();
            first.Values[VcpCode.RedGain] = new VcpValue(60, 100); // the monitor changes this by itself
            ui.LetTimePass();
            queue.RunAll();

            controller.TryGetValue(VcpCode.RedGain, out var red);
            Assert.That(red.Current, Is.EqualTo(60));
        }

        [Test]
        public void SeveralDisplayChangesInARowReconnectOnce()
        {
            Connect();
            controller.OnDisplaySettingsChanged();
            controller.OnDisplaySettingsChanged();
            controller.OnDisplaySettingsChanged();

            Assert.That(ui.DelayedCount, Is.EqualTo(1));
        }

        private void Connect()
        {
            controller.Connect();
            queue.RunAll();
        }

        private int Brightness()
        {
            Assert.That(controller.TryGetValue(VcpCode.Brightness, out var value), Is.True);
            return value.Current;
        }

        private static MonitorFeature Feature(byte code)
        {
            return FeatureCatalog.All.Single(feature => feature.Code == code);
        }
    }
}
