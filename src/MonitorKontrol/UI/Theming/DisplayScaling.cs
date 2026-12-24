using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace MonitorKontrol.UI.Theming
{
    /// <summary>Keeps the window sharp on screens with different scaling.</summary>
    internal static class DisplayScaling
    {
        private const float DefaultDpi = 96f;
        private const uint NearestMonitor = 2;
        private const int EffectiveDpi = 0;
        private static readonly IntPtr PerMonitorAwareV2 = new IntPtr(-4);

        /// <summary>Must run before the first window is created.</summary>
        public static void Enable()
        {
            try
            {
                if (SetProcessDpiAwarenessContext(PerMonitorAwareV2)) return;
            }
            catch (EntryPointNotFoundException)
            {
                // older than Windows 10 1703
            }
            SetProcessDPIAware();
        }

        public static float GetScale(Point location)
        {
            try
            {
                IntPtr monitor = MonitorFromPoint(new NativePoint { X = location.X, Y = location.Y }, NearestMonitor);
                if (GetDpiForMonitor(monitor, EffectiveDpi, out uint dpi, out _) == 0) return dpi / DefaultDpi;
            }
            catch (Exception e) when (e is DllNotFoundException || e is EntryPointNotFoundException)
            {
                // older than Windows 8.1, where every screen has the same scale
            }
            using (var screen = Graphics.FromHwnd(IntPtr.Zero)) return screen.DpiX / DefaultDpi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint
        {
            public int X, Y;
        }

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        private static extern bool SetProcessDpiAwarenessContext(IntPtr context);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(NativePoint point, uint flags);

        [DllImport("shcore.dll")]
        private static extern int GetDpiForMonitor(IntPtr monitor, int type, out uint x, out uint y);
    }
}
