using System;
using System.Drawing;
using System.Globalization;

namespace MonitorKontrol.Services
{
    /// <summary>The user's saved choices.</summary>
    public sealed class AppSettings
    {
        private const int NotSaved = int.MinValue;
        private const int MinutesPerDay = 24 * 60;

        private readonly ISettingsStore store;

        public AppSettings(ISettingsStore store)
        {
            this.store = store;
        }

        /// <summary>Follows the Windows language until the user picks one.</summary>
        public bool UseTurkish
        {
            get { return ReadFlag("Turkish", CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "tr"); }
            set { WriteFlag("Turkish", value); }
        }

        public ThemeChoice Theme
        {
            get
            {
                var saved = (ThemeChoice)store.Read("Theme", (int)ThemeChoice.SameAsWindows);
                return Enum.IsDefined(typeof(ThemeChoice), saved) ? saved : ThemeChoice.SameAsWindows;
            }
            set { store.Write("Theme", (int)value); }
        }

        public BrightnessShortcut Shortcut
        {
            get
            {
                int index = store.Read("Shortcut", 0);
                return index >= 0 && index < BrightnessShortcut.All.Count ? BrightnessShortcut.All[index] : BrightnessShortcut.All[0];
            }
            set { store.Write("Shortcut", BrightnessShortcut.All.IndexOf(value)); }
        }

        /// <summary>The monitor the user picked from the list, or null.</summary>
        public string MonitorId
        {
            get { return store.ReadText("Monitor"); }
            set { store.WriteText("Monitor", value); }
        }

        /// <summary>Brightness changes apply to all monitors.</summary>
        public bool SharesBrightness
        {
            get { return ReadFlag("SharesBrightness", false); }
            set { WriteFlag("SharesBrightness", value); }
        }

        /// <summary>The presets come on by themselves at their times.</summary>
        public bool FollowsSchedule
        {
            get { return ReadFlag("Schedule", false); }
            set { WriteFlag("Schedule", value); }
        }

        /// <summary>The setting name of the preset the schedule switched to last.</summary>
        public string LastScheduledPreset
        {
            get { return store.ReadText("LastScheduledPreset"); }
            set { store.WriteText("LastScheduledPreset", value); }
        }

        public DateTime LastScheduledAt
        {
            get
            {
                string saved = store.ReadText("LastScheduledAt");
                return DateTime.TryParseExact(saved, "s", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time) ? time : DateTime.MinValue;
            }
            set { store.WriteText("LastScheduledAt", value.ToString("s", CultureInfo.InvariantCulture)); }
        }

        /// <summary>The window only shows the brightness.</summary>
        public bool IsCompact
        {
            get { return ReadFlag("Compact", false); }
            set { WriteFlag("Compact", value); }
        }

        public bool IsTrayHintShown
        {
            get { return ReadFlag("TrayHintShown", false); }
            set { WriteFlag("TrayHintShown", value); }
        }

        /// <summary>Where the user left the window, or null if it was never moved.</summary>
        public Point? WindowLocation
        {
            get
            {
                int left = store.Read("WindowLeft", NotSaved), top = store.Read("WindowTop", NotSaved);
                return left == NotSaved || top == NotSaved ? (Point?)null : new Point(left, top);
            }
            set
            {
                store.Write("WindowLeft", value?.X ?? NotSaved);
                store.Write("WindowTop", value?.Y ?? NotSaved);
            }
        }

        public int GetBrightness(BrightnessPreset preset)
        {
            return store.Read(preset.SettingName, preset.DefaultValue);
        }

        public void SetBrightness(BrightnessPreset preset, int value)
        {
            store.Write(preset.SettingName, value);
        }

        /// <summary>The time of day the schedule switches to this preset.</summary>
        public TimeSpan GetTime(BrightnessPreset preset)
        {
            int minutes = store.Read(preset.SettingName + "Time", (int)preset.DefaultTime.TotalMinutes);
            return minutes >= 0 && minutes < MinutesPerDay ? TimeSpan.FromMinutes(minutes) : preset.DefaultTime;
        }

        public void SetTime(BrightnessPreset preset, TimeSpan time)
        {
            store.Write(preset.SettingName + "Time", (int)time.TotalMinutes);
        }

        private bool ReadFlag(string name, bool fallback)
        {
            return store.Read(name, fallback ? 1 : 0) == 1;
        }

        private void WriteFlag(string name, bool value)
        {
            store.Write(name, value ? 1 : 0);
        }
    }
}
