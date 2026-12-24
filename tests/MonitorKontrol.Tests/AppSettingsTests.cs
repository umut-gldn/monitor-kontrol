using System;
using System.Linq;
using MonitorKontrol.Services;
using MonitorKontrol.Tests.Fakes;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class AppSettingsTests
    {
        private MemorySettingsStore store;
        private AppSettings settings;

        [SetUp]
        public void CreateSettings()
        {
            store = new MemorySettingsStore();
            settings = new AppSettings(store);
        }

        [Test]
        public void ChoicesAreRememberedAfterARestart()
        {
            var shortcut = BrightnessShortcut.All.Last();
            var preset = BrightnessPreset.All.First();
            settings.Shortcut = shortcut;
            settings.UseTurkish = false;
            settings.Theme = ThemeChoice.Dark;
            settings.IsCompact = true;
            settings.MonitorId = "DISPLAY#GBT2718";
            settings.SetBrightness(preset, 65);
            settings.SetTime(preset, new TimeSpan(0, 30, 0));
            settings.SharesBrightness = true;

            var afterRestart = new AppSettings(store);

            Assert.That(afterRestart.Shortcut, Is.SameAs(shortcut));
            Assert.That(afterRestart.UseTurkish, Is.False);
            Assert.That(afterRestart.Theme, Is.EqualTo(ThemeChoice.Dark));
            Assert.That(afterRestart.IsCompact, Is.True);
            Assert.That(afterRestart.MonitorId, Is.EqualTo("DISPLAY#GBT2718"));
            Assert.That(afterRestart.GetBrightness(preset), Is.EqualTo(65));
            Assert.That(afterRestart.GetTime(preset), Is.EqualTo(new TimeSpan(0, 30, 0)));
            Assert.That(afterRestart.SharesBrightness, Is.True);
        }

        [TestCase(-1)]
        [TestCase(99)]
        public void AnInvalidSavedShortcutFallsBackToTheDefault(int saved)
        {
            store.Write("Shortcut", saved);

            Assert.That(settings.Shortcut, Is.SameAs(BrightnessShortcut.All[0]));
        }

        [Test]
        public void AnInvalidSavedThemeFollowsWindows()
        {
            store.Write("Theme", 7);

            Assert.That(settings.Theme, Is.EqualTo(ThemeChoice.SameAsWindows));
        }

        [Test]
        public void EachPresetIsSavedSeparately()
        {
            var presets = BrightnessPreset.All;
            for (int i = 0; i < presets.Count; i++) settings.SetBrightness(presets[i], i);

            Assert.That(presets.Select(settings.GetBrightness), Is.EqualTo(new[] { 0, 1, 2 }));
        }
    }
}
