using System;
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
        private IMonitor active;

        public MonitorSession(IMonitorProvider provider)
        {
            this.provider = provider;
        }

        public string ActiveId => active?.Id;

        /// <summary>
        /// Finds the monitors that can be controlled. Screens that do not answer, such as a laptop's own, are left out.
        /// </summary>
        /// <param name="preferredId">The monitor to use if it is there, or null.</param>
        /// <param name="exactly">
        /// true: the user picked it, so stay on it even while it does not answer, for example because it is waking up.
        /// </param>
        public MonitorSnapshot Connect(string preferredId, bool exactly)
        {
            Reopen();
            var answering = monitors.Where(monitor => monitor.TryRead(VcpCode.Brightness, out _)).ToList();
            var preferred = monitors.FirstOrDefault(monitor => monitor.Id == preferredId);
            bool usePreferred = preferred != null && (exactly || answering.Contains(preferred));
            active = usePreferred ? preferred : answering.FirstOrDefault() ?? monitors.FirstOrDefault();

            var listed = monitors.Where(monitor => monitor == active || answering.Contains(monitor)).ToList();
            foreach (var monitor in monitors.Except(listed)) monitor.Dispose();
            monitors = listed;

            var infos = listed.Select(monitor => new MonitorInfo(monitor.Id, monitor.Name, monitor.DeviceName)).ToList();
            return new MonitorSnapshot(infos, Math.Max(0, listed.IndexOf(active)), Read(AllCodes));
        }

        public IDictionary<byte, VcpValue> Read(IEnumerable<byte> codes)
        {
            var values = new Dictionary<byte, VcpValue>();
            if (active == null) return values;
            foreach (byte code in codes)
            {
                if (active.TryRead(code, out var value)) values[code] = value;
                else if (code == VcpCode.Brightness) break; // no brightness means no DDC/CI: do not wait for the rest
            }
            return values;
        }

        /// <summary>Sleep and resolution changes invalidate open connections, so a failed write reconnects and tries once more.</summary>
        public bool Write(byte code, int value)
        {
            if (active == null) return false;
            if (active.TryWrite(code, value)) return true;

            string id = active.Id;
            Reopen();
            active = monitors.FirstOrDefault(monitor => monitor.Id == id);
            return active != null && active.TryWrite(code, value);
        }

        public string ReadCapabilities()
        {
            return active?.ReadCapabilities() ?? "";
        }

        private void Reopen()
        {
            foreach (var monitor in monitors) monitor.Dispose();
            active = null;
            monitors = new IMonitor[0]; // stays valid if the search below throws
            monitors = provider.FindAll();
        }
    }
}
