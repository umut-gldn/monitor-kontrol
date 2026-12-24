using System.Collections.Generic;

namespace MonitorKontrol.Monitors
{
    /// <summary>What was found when the app connected: the monitors, the one in use, and its values.</summary>
    public sealed class MonitorSnapshot
    {
        public static readonly MonitorSnapshot Empty = new MonitorSnapshot(new MonitorInfo[0], 0, new Dictionary<byte, VcpValue>(), new Dictionary<string, VcpValue>());

        public MonitorSnapshot(IList<MonitorInfo> monitors, int activeIndex, IDictionary<byte, VcpValue> values, IDictionary<string, VcpValue> otherBrightness)
        {
            Monitors = monitors;
            ActiveIndex = activeIndex;
            Values = values;
            OtherBrightness = otherBrightness;
        }

        public IList<MonitorInfo> Monitors { get; }
        public int ActiveIndex { get; }
        public IDictionary<byte, VcpValue> Values { get; }

        /// <summary>The brightness of the monitors not in use, by monitor id.</summary>
        public IDictionary<string, VcpValue> OtherBrightness { get; }

        public bool IsResponding => Values.Count > 0;
    }

    public sealed class MonitorInfo
    {
        public MonitorInfo(string id, string name, string deviceName)
        {
            Id = id;
            Name = name;
            DeviceName = deviceName;
        }

        public string Id { get; }
        public string Name { get; }
        public string DeviceName { get; }
    }
}
