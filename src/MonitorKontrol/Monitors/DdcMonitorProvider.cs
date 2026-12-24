using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MonitorKontrol.Monitors
{
    internal sealed class DdcMonitorProvider : IMonitorProvider
    {
        public IList<IMonitor> FindAll()
        {
            var found = new List<IMonitor>();
            DdcNative.MonitorCallback callback = (screen, deviceContext, bounds, data) =>
            {
                AddPhysicalMonitors(screen, found);
                return true;
            };
            DdcNative.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, callback, IntPtr.Zero);
            GC.KeepAlive(callback);
            return found;
        }

        // Mirrored displays share one screen, so a screen can have several physical monitors.
        private static void AddPhysicalMonitors(IntPtr screen, ICollection<IMonitor> found)
        {
            if (!DdcNative.GetNumberOfPhysicalMonitorsFromHMONITOR(screen, out uint count) || count == 0) return;

            var physical = new DdcNative.PhysicalMonitor[count];
            if (!DdcNative.GetPhysicalMonitorsFromHMONITOR(screen, count, physical)) return;

            string deviceName = GetDeviceName(screen);
            for (int i = 0; i < physical.Length; i++)
            {
                string name = EdidNameReader.Read(deviceName, i) ?? physical[i].Description;
                found.Add(new DdcMonitor(physical[i].Handle, $"{deviceName}#{i}", name, deviceName));
            }
        }

        private static string GetDeviceName(IntPtr screen)
        {
            var info = new DdcNative.MonitorInfo { Size = Marshal.SizeOf(typeof(DdcNative.MonitorInfo)) };
            return DdcNative.GetMonitorInfo(screen, ref info) ? info.DeviceName : "";
        }
    }
}
