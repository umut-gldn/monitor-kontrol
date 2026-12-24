using System.Collections.Generic;
using MonitorKontrol.Services;

namespace MonitorKontrol.Monitors
{
    public enum FeatureGroup
    {
        Display,
        Color
    }

    /// <summary>A monitor setting the app can show: a slider, or a list of choices when it has option names.</summary>
    public sealed class MonitorFeature
    {
        private readonly IDictionary<byte, LocalizedText> optionNames;

        public MonitorFeature(byte code, FeatureGroup group, LocalizedText label, IDictionary<byte, LocalizedText> optionNames = null)
        {
            Code = code;
            Group = group;
            Label = label;
            this.optionNames = optionNames;
        }

        public byte Code { get; }
        public FeatureGroup Group { get; }
        public LocalizedText Label { get; }
        public bool IsChoice => optionNames != null;

        public string OptionName(byte option)
        {
            return optionNames.TryGetValue(option, out var name) ? name.ToString() : $"{Texts.Option} {option:X2}";
        }
    }
}
