using System.Collections.Generic;

namespace MonitorKontrol.Services
{
    /// <summary>A one-click brightness level. The user can save a different level to it.</summary>
    public sealed class BrightnessPreset
    {
        public static readonly IList<BrightnessPreset> All = new[]
        {
            new BrightnessPreset(Texts.Night, "Preset2", 15),
            new BrightnessPreset(Texts.Evening, "Preset1", 45),
            new BrightnessPreset(Texts.Day, "Preset0", 80)
        };

        private BrightnessPreset(LocalizedText name, string settingName, int defaultValue)
        {
            Name = name;
            SettingName = settingName;
            DefaultValue = defaultValue;
        }

        public LocalizedText Name { get; }
        public string SettingName { get; }
        public int DefaultValue { get; }
    }
}
