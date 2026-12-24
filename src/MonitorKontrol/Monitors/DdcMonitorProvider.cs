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
                string interfaceName = GetInterfaceName(deviceName, i);
                string name = EdidNameReader.Read(interfaceName) ?? physical[i].Description;
                string id = interfaceName.Length > 0 ? interfaceName : $"{deviceName}#{i}";
                found.Add(new DdcMonitor(physical[i].Handle, id, name, deviceName));
            }
        }

        // Belongs to one monitor on one port, also after restarting Windows. Device names can change then.
        private static string GetInterfaceName(string deviceName, int index)
        {
            var device = new DdcNative.DisplayDevice { Size = Marshal.SizeOf(typeof(DdcNative.DisplayDevice)) };
            return DdcNative.EnumDisplayDevices(deviceName, (uint)index, ref device, DdcNative.GetDeviceInterfaceName) ? device.Id : "";
        }

        private static string GetDeviceName(IntPtr screen)
        {
            var info = new DdcNative.MonitorInfo { Size = Marshal.SizeOf(typeof(DdcNative.MonitorInfo)) };
            return DdcNative.GetMonitorInfo(screen, ref info) ? info.DeviceName : "";
        }
    }
}
