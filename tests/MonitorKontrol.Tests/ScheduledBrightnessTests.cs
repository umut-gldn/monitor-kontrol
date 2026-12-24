using System;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.Tests.Fakes;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    /// <summary>The default times: day 08:00 (80), evening 19:00 (45), night 23:00 (15).</summary>
    [TestFixture]
    public class ScheduledBrightnessTests
    {
        private static readonly MonitorFeature Brightness = FeatureCatalog.Get(VcpCode.Brightness);
        private static readonly BrightnessPreset Night = BrightnessPreset.All[0];
        private static readonly BrightnessPreset Day = BrightnessPreset.All[2];

        private FakeDevice device;
        private ManualWorkQueue queue;
        private ManualDispatcher ui;
        private AppSettings settings;
        private MonitorController controller;
        private MonitorEditor editor;
        private BrightnessSchedule schedule;
        private ScheduledBrightness scheduled;
        private DateTime now;

        [SetUp]
        public void StartAt14()
        {
            device = new FakeDevice("G25F2", VcpCode.Brightness);
            settings = new AppSettings(new MemorySettingsStore());
            now = new DateTime(2026, 12, 25, 14, 0, 0);
            StartApp();
        }

        [Test]
        public void NothingHappensUntilTheUserTurnsItOn()
        {
            CheckAt(23, 0);

            Assert.That(device.Writes, Is.Empty);
        }

        [Test]
        public void TurningItOnSwitchesToTheRightPresetAtOnce()
        {
            TurnOn();

            Assert.That(Current(), Is.EqualTo(80));
        }

        [Test]
        public void EachTimeBringsItsPreset()
        {
            TurnOn();
            CheckAt(18, 59);
            Assert.That(Current(), Is.EqualTo(80));

            CheckAt(19, 0);
            Assert.That(Current(), Is.EqualTo(45));

            CheckAt(23, 0);
            Assert.That(Current(), Is.EqualTo(15));

            NextDay();
            CheckAt(3, 0);
            Assert.That(Current(), Is.EqualTo(15), "still night after midnight");

            CheckAt(8, 0);
            Assert.That(Current(), Is.EqualTo(80));
        }

        [Test]
        public void ALevelTheUserPicksStaysUntilTheNextTime()
        {
            TurnOn();
            Pick(60);
            CheckAt(18, 30);
            Assert.That(Current(), Is.EqualTo(60));

            CheckAt(19, 0);
            Assert.That(Current(), Is.EqualTo(45));
        }

        [Test]
        public void RestartingTheAppDoesNotOverrideTheUsersLevel()
        {
            TurnOn();
            Pick(60);
            StartApp();
            CheckAt(15, 0);

            Assert.That(Current(), Is.EqualTo(60));
        }

        [Test]
        public void ATimeThatPassedWhileTheComputerWasOffIsCaughtUp()
        {
            TurnOn();
            CheckAt(20, 0);
            NextDay();
            now = now.Date.AddHours(9);
            StartApp();
            Check();

            Assert.That(Current(), Is.EqualTo(80));
        }

        [Test]
        public void TheSamePresetComesBackAfterADayOff()
        {
            TurnOn();
            Pick(60);
            NextDay();
            CheckAt(14, 0);

            Assert.That(Current(), Is.EqualTo(80));
        }

        [Test]
        public void AMonitorThatSleepsAtThatMomentIsSetWhenItWakesUp()
        {
            TurnOn();
            device.IsAsleep = true;
            CheckAt(23, 0);
            CheckAt(23, 1);
            CheckAt(23, 30);
            Assert.That(Current(), Is.EqualTo(80));

            device.IsAsleep = false;
            CheckAt(23, 31); // finds the monitor again
            CheckAt(23, 32);

            Assert.That(Current(), Is.EqualTo(15));
        }

        [Test]
        public void AFailedChangeByTheUserDoesNotBringThePresetBack()
        {
            TurnOn();
            CheckAt(15, 0);
            device.IsAsleep = true;
            Pick(60);
            device.IsAsleep = false;
            CheckAt(15, 1);
            CheckAt(15, 2);

            Assert.That(device.Writes, Is.EqualTo(new[] { "10=80" }));
        }

        [Test]
        public void MovingATimePastNowSwitchesToThePresetThatShouldBeOn()
        {
            TurnOn();
            settings.SetTime(Night, new TimeSpan(13, 30, 0));
            Check();

            Assert.That(Current(), Is.EqualTo(15));
        }

        [Test]
        public void MovingTheTimeOfThePresetThatIsOnKeepsTheUsersLevel()
        {
            TurnOn();
            Pick(60);
            settings.SetTime(Day, new TimeSpan(9, 30, 0));
            Check();

            Assert.That(Current(), Is.EqualTo(60));
        }

        [Test]
        public void TheOtherMonitorFollowsTheScheduleWhenBrightnessIsShared()
        {
            var second = new FakeDevice("Second", VcpCode.Brightness);
            StartApp(second);
            editor.SharesBrightness = true;
            TurnOn();

            Assert.That(second.Values[VcpCode.Brightness].Current, Is.EqualTo(80));
        }

        [Test]
        public void KeepsCheckingWhileTheAppRuns()
        {
            scheduled.Start();
            TurnOn();
            now = now.Date.AddHours(19);
            ui.LetTimePass();
            queue.RunAll();
            Assert.That(Current(), Is.EqualTo(45));

            now = now.Date.AddHours(23);
            ui.LetTimePass();
            queue.RunAll();
            Assert.That(Current(), Is.EqualTo(15));
        }

        private void StartApp(FakeDevice second = null)
        {
            var provider = new FakeMonitorProvider();
            provider.Devices.Add(device);
            if (second != null) provider.Devices.Add(second);
            queue = new ManualWorkQueue();
            ui = new ManualDispatcher();
            controller = new MonitorController(new MonitorSession(provider), queue, ui, new MemoryLog());
            editor = new MonitorEditor(controller, () => 0);
            schedule = new BrightnessSchedule(settings, () => now);
            scheduled = new ScheduledBrightness(schedule, settings, controller, editor, ui);
            controller.Connect();
            queue.RunAll();
        }

        private void TurnOn()
        {
            schedule.IsOn = true;
            Check();
        }

        private void Pick(int value)
        {
            editor.SetValue(Brightness, value);
            queue.RunAll();
        }

        private void NextDay()
        {
            now = now.Date.AddDays(1);
        }

        private void CheckAt(int hour, int minute)
        {
            now = now.Date + new TimeSpan(hour, minute, 0);
            Check();
        }

        private void Check()
        {
            scheduled.Check();
            queue.RunAll();
        }

        private int Current()
        {
            return device.Values[VcpCode.Brightness].Current;
        }
    }
}
