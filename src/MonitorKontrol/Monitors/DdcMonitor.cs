using System;
using System.Text;
using System.Threading;

namespace MonitorKontrol.Monitors
{
    internal sealed class DdcMonitor : IMonitor
    {
        // Monitors drop the odd request, so one failure does not mean "unsupported".
        private const int ReadAttempts = 2;
        private const int CapabilityAttempts = 3;
        private const int ReadRetryDelayMs = 40;
        private const int CapabilityRetryDelayMs = 100;
        private const int MaxCapabilityLength = 65536;

        // The DDC/CI standard asks for a 50 ms pause after each write.
        private const int WriteDelayMs = 50;

        private readonly IntPtr handle;

        public DdcMonitor(IntPtr handle, string id, string name, string deviceName)
        {
            this.handle = handle;
            Id = id;
            Name = name;
            DeviceName = deviceName;
        }

        public string Id { get; }
        public string Name { get; }
        public string DeviceName { get; }

        public bool TryRead(byte code, out VcpValue value)
        {
            for (int attempt = 0; attempt < ReadAttempts; attempt++)
            {
                if (DdcNative.GetVCPFeatureAndVCPFeatureReply(handle, code, out _, out uint current, out uint maximum))
                {
                    value = new VcpValue((int)current, (int)maximum);
                    return true;
                }
                Thread.Sleep(ReadRetryDelayMs);
            }
            value = default(VcpValue);
            return false;
        }

        public bool TryWrite(byte code, int value)
        {
            bool written = DdcNative.SetVCPFeature(handle, code, (uint)value);
            Thread.Sleep(WriteDelayMs);
            return written;
        }

        public string ReadCapabilities()
        {
            for (int attempt = 0; attempt < CapabilityAttempts; attempt++)
            {
                if (DdcNative.GetCapabilitiesStringLength(handle, out uint length) && length > 0 && length < MaxCapabilityLength)
                {
                    var buffer = new byte[length];
                    if (DdcNative.CapabilitiesRequestAndCapabilitiesReply(handle, buffer, length))
                        return Encoding.ASCII.GetString(buffer).TrimEnd('\0');
                }
                Thread.Sleep(CapabilityRetryDelayMs);
            }
            return "";
        }

        public void Dispose()
        {
            DdcNative.DestroyPhysicalMonitor(handle);
        }
    }
}
