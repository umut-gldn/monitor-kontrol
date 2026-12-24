using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.Win32;

namespace MonitorKontrol.Monitors
{
    /// <summary>
    /// Windows calls most monitors "Generic PnP Monitor". The real model name is in the EDID block
    /// that the monitor sent when it was plugged in, which Windows keeps in the registry.
    /// </summary>
    public static class EdidNameReader
    {
        private const int EdidLength = 128;
        private const int FirstDescriptor = 54;
        private const int DescriptorLength = 18;
        private const int DescriptorTextOffset = 5;
        private const int DescriptorTextLength = 13;
        private const byte MonitorNameTag = 0xFC;

        /// <returns>The model name, or null if it cannot be found.</returns>
        internal static string Read(string deviceName, int index)
        {
            var device = new DdcNative.DisplayDevice { Size = Marshal.SizeOf(typeof(DdcNative.DisplayDevice)) };
            if (!DdcNative.EnumDisplayDevices(deviceName, (uint)index, ref device, DdcNative.GetDeviceInterfaceName)) return null;

            // Id looks like \\?\DISPLAY#GBT2718#5&abc&0&UID4352#{guid}
            string[] parts = device.Id.Split('#');
            if (parts.Length < 3) return null;

            string path = $@"SYSTEM\CurrentControlSet\Enum\DISPLAY\{parts[1]}\{parts[2]}\Device Parameters";
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(path))
                    return key?.GetValue("EDID") is byte[] edid ? Parse(edid) : null;
            }
            catch (Exception e) when (e is SecurityException || e is UnauthorizedAccessException || e is IOException)
            {
                return null; // the generic name is good enough
            }
        }

        public static string Parse(byte[] edid)
        {
            if (edid.Length < EdidLength) return null;
            for (int start = FirstDescriptor; start + DescriptorLength < EdidLength; start += DescriptorLength)
            {
                bool isText = edid[start] == 0 && edid[start + 1] == 0;
                if (!isText || edid[start + 3] != MonitorNameTag) continue;
                string name = Encoding.ASCII.GetString(edid, start + DescriptorTextOffset, DescriptorTextLength).Split('\n')[0].Trim();
                return name.Length > 0 ? name : null;
            }
            return null;
        }
    }
}
