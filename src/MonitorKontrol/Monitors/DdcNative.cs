using System;
using System.Runtime.InteropServices;

namespace MonitorKontrol.Monitors
{
    /// <summary>Windows functions for finding monitors and talking to them over DDC/CI.</summary>
    internal static class DdcNative
    {
        public const uint GetDeviceInterfaceName = 1;

        [StructLayout(LayoutKind.Sequential)]
        public struct Rect
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
        public struct PhysicalMonitor
        {
            public IntPtr Handle;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct MonitorInfo
        {
            public int Size;
            public Rect Monitor, WorkArea;
            public uint Flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct DisplayDevice
        {
            public int Size;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
            public uint Flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
        }

        public delegate bool MonitorCallback(IntPtr monitor, IntPtr deviceContext, IntPtr bounds, IntPtr data);

        [DllImport("user32.dll")]
        public static extern bool EnumDisplayMonitors(IntPtr deviceContext, IntPtr clip, MonitorCallback callback, IntPtr data);

        [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW", CharSet = CharSet.Unicode)]
        public static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

        [DllImport("user32.dll", EntryPoint = "EnumDisplayDevicesW", CharSet = CharSet.Unicode)]
        public static extern bool EnumDisplayDevices(string deviceName, uint index, ref DisplayDevice device, uint flags);

        [DllImport("dxva2.dll")]
        public static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr monitor, out uint count);

        [DllImport("dxva2.dll", CharSet = CharSet.Unicode)]
        public static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr monitor, uint count, [In, Out] PhysicalMonitor[] monitors);

        [DllImport("dxva2.dll")]
        public static extern bool DestroyPhysicalMonitor(IntPtr handle);

        [DllImport("dxva2.dll")]
        public static extern bool GetVCPFeatureAndVCPFeatureReply(IntPtr handle, byte code, out int type, out uint current, out uint maximum);

        [DllImport("dxva2.dll")]
        public static extern bool SetVCPFeature(IntPtr handle, byte code, uint value);

        [DllImport("dxva2.dll")]
        public static extern bool GetCapabilitiesStringLength(IntPtr handle, out uint length);

        [DllImport("dxva2.dll")]
        public static extern bool CapabilitiesRequestAndCapabilitiesReply(IntPtr handle, [Out] byte[] text, uint length);
    }
}
