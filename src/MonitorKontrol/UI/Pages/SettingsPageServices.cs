using System;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;

namespace MonitorKontrol.UI.Pages
{
    /// <summary>What the settings page works with.</summary>
    internal sealed class SettingsPageServices
    {
        public SettingsPageServices(AppSettings settings, HotkeyListener hotkeys, IAutoStart autoStart, PopupOpener editPresets, Action applySettings, Action<Action<string>> createReport)
        {
            Settings = settings;
            Hotkeys = hotkeys;
            AutoStart = autoStart;
            EditPresets = editPresets;
            ApplySettings = applySettings;
            CreateReport = createReport;
        }

        public AppSettings Settings { get; }
        public HotkeyListener Hotkeys { get; }
        public IAutoStart AutoStart { get; }

        /// <summary>Opens the popup that changes the preset values.</summary>
        public PopupOpener EditPresets { get; }

        /// <summary>Makes saved changes to the shortcut, language and theme take effect.</summary>
        public Action ApplySettings { get; }

        /// <summary>Builds the report in the background, then calls back on the UI thread.</summary>
        public Action<Action<string>> CreateReport { get; }
    }
}
