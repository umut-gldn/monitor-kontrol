using System;

namespace MonitorKontrol.Monitors
{
    /// <summary>
    /// One physical monitor. Calls are slow (about 50 ms each) and block, so they belong on the work queue,
    /// never on the UI thread.
    /// </summary>
    public interface IMonitor : IDisposable
    {
        /// <summary>Tells the monitors apart. The same monitor on the same port keeps it, also after a restart.</summary>
        string Id { get; }

        string Name { get; }

        /// <summary>Windows device name such as \\.\DISPLAY1, used to find the matching screen.</summary>
        string DeviceName { get; }

        bool TryRead(byte code, out VcpValue value);
        bool TryWrite(byte code, int value);

        /// <summary>Raw capability string, or an empty string if the monitor does not report one.</summary>
        string ReadCapabilities();
    }
}
