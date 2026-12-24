using System;
using System.Globalization;

namespace MonitorKontrol.Services
{
    /// <summary>The user's saved choices.</summary>
    public sealed class AppSettings
    {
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

        public bool IsTrayHintShown
        {
            get { return ReadFlag("TrayHintShown", false); }
            set { WriteFlag("TrayHintShown", value); }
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
