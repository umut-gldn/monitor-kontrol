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
            var brightness = ReadBrightness(monitors);
            var answering = monitors.Where(monitor => brightness.ContainsKey(monitor.Id)).ToList();
            var preferred = Find(preferredId);
            bool usePreferred = preferred != null && (exactly || answering.Contains(preferred));
            active = usePreferred ? preferred : answering.FirstOrDefault() ?? monitors.FirstOrDefault();

            var listed = monitors.Where(monitor => monitor == active || answering.Contains(monitor)).ToList();
            foreach (var monitor in monitors.Except(listed)) monitor.Dispose();
            monitors = listed;

            var infos = listed.Select(monitor => new MonitorInfo(monitor.Id, monitor.Name, monitor.DeviceName)).ToList();
            if (active != null) brightness.Remove(active.Id);
            return new MonitorSnapshot(infos, Math.Max(0, listed.IndexOf(active)), Read(AllCodes), brightness);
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

        /// <returns>The brightness of the monitors not in use, by monitor id.</returns>
        public IDictionary<string, VcpValue> ReadOtherBrightness()
        {
            return ReadBrightness(monitors.Where(monitor => monitor != active));
        }

        /// <summary>Sleep and resolution changes invalidate open connections, so a failed write reconnects and tries once more.</summary>
        public bool Write(string id, byte code, int value)
        {
            if (TryWrite(id, code, value)) return true;

            string activeId = active?.Id;
            Reopen();
            active = Find(activeId);
            return TryWrite(id, code, value);
        }

        public string ReadCapabilities()
        {
            return active?.ReadCapabilities() ?? "";
        }

        private bool TryWrite(string id, byte code, int value)
        {
            var monitor = Find(id);
            return monitor != null && monitor.TryWrite(code, value);
        }

        private IMonitor Find(string id)
        {
            return monitors.FirstOrDefault(monitor => monitor.Id == id);
        }

        private static IDictionary<string, VcpValue> ReadBrightness(IEnumerable<IMonitor> from)
        {
            var found = new Dictionary<string, VcpValue>();
            foreach (var monitor in from)
                if (monitor.TryRead(VcpCode.Brightness, out var value)) found[monitor.Id] = value;
            return found;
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
