using System;
using System.Collections.Generic;

namespace MonitorKontrol.Services
{
    /// <summary>A one-click brightness level. The user can save a different level to it.</summary>
    public sealed class BrightnessPreset
    {
        public static readonly IList<BrightnessPreset> All = new[]
        {
            new BrightnessPreset(Texts.Night, "Preset2", 15, 23),
            new BrightnessPreset(Texts.Evening, "Preset1", 45, 19),
            new BrightnessPreset(Texts.Day, "Preset0", 80, 8)
        };

        private BrightnessPreset(LocalizedText name, string settingName, int defaultValue, int defaultHour)
        {
            Name = name;
            SettingName = settingName;
            DefaultValue = defaultValue;
            DefaultTime = TimeSpan.FromHours(defaultHour);
        }

        public LocalizedText Name { get; }
        public string SettingName { get; }
        public int DefaultValue { get; }

        /// <summary>When the schedule switches to it.</summary>
        public TimeSpan DefaultTime { get; }
    }
}
