using System;
using System.Drawing;
using System.Globalization;

namespace MonitorKontrol.Services
{
    /// <summary>The user's saved choices.</summary>
    public sealed class AppSettings
    {
        private const int NotSaved = int.MinValue;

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
