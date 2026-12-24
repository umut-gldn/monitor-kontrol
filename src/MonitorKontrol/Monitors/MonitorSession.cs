using System.Collections.Generic;
using System.Linq;

namespace MonitorKontrol.Monitors
{
    /// <summary>
    /// Holds the open monitor connections and talks to the active one. Not thread safe:
    /// everything here runs on the work queue.
    /// </summary>
    public sealed class MonitorSession
    {
        private static readonly IList<byte> AllCodes = FeatureCatalog.All.Select(f => f.Code).ToList();

        private readonly IMonitorProvider provider;
        private IList<IMonitor> monitors = new IMonitor[0];
        private int activeIndex;

        public MonitorSession(IMonitorProvider provider)
        {
            this.provider = provider;
        }

        public string ActiveDeviceName => Active?.DeviceName;
        private IMonitor Active => activeIndex < monitors.Count ? monitors[activeIndex] : null;

        /// <param name="exactly">
        /// true: stay on the preferred monitor even if it does not answer, because the user picked it.
        /// false: move on to the first one that answers (a laptop's own screen usually does not).
        /// </param>
        public MonitorSnapshot Connect(int preferredIndex, bool exactly)
        {
            Reopen();
            int preferred = preferredIndex < monitors.Count ? preferredIndex : 0;

            var candidates = new List<int> { preferred };
            if (!exactly) candidates.AddRange(Enumerable.Range(0, monitors.Count).Where(i => i != preferred));

            foreach (int candidate in candidates)
            {
                activeIndex = candidate;
                var values = Read(AllCodes);
                if (values.Count > 0) return Snapshot(values);
            }

            activeIndex = preferred;
            return Snapshot(new Dictionary<byte, VcpValue>());
        }

        public IDictionary<byte, VcpValue> Read(IEnumerable<byte> codes)
        {
            var values = new Dictionary<byte, VcpValue>();
            if (Active == null) return values;
            foreach (byte code in codes)
            {
                if (Active.TryRead(code, out var value)) values[code] = value;
                else if (code == VcpCode.Brightness) break; // no brightness means no DDC/CI: do not wait for the rest
            }
            return values;
        }

        /// <summary>Sleep and resolution changes invalidate open connections, so a failed write reconnects and tries once more.</summary>
        public bool Write(byte code, int value)
        {
            if (Active == null) return false;
            if (Active.TryWrite(code, value)) return true;

            string deviceName = Active.DeviceName;
            Reopen();
            int sameDevice = monitors.ToList().FindIndex(m => m.DeviceName == deviceName);
            if (sameDevice < 0) return false;
            if (activeIndex >= monitors.Count || monitors[activeIndex].DeviceName != deviceName) activeIndex = sameDevice;
            return Active.TryWrite(code, value);
        }

        public string ReadCapabilities()
        {
            return Active?.ReadCapabilities() ?? "";
        }

        private void Reopen()
        {
            foreach (var monitor in monitors) monitor.Dispose();
            monitors = new IMonitor[0]; // stays valid if the search below throws
            monitors = provider.FindAll();
        }

        private MonitorSnapshot Snapshot(IDictionary<byte, VcpValue> values)
        {
            var infos = monitors.Select(m => new MonitorInfo(m.Name, m.DeviceName)).ToList();
            return new MonitorSnapshot(infos, activeIndex, values);
        }
    }
}
