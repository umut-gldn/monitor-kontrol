using System.Collections.Generic;
using System.Linq;
using MonitorKontrol.Monitors;

namespace MonitorKontrol.Tests.Fakes
{
    /// <summary>A simulated monitor. It keeps its state while connections to it are opened and closed.</summary>
    internal sealed class FakeDevice
    {
        public FakeDevice(string name, params byte[] codes)
        {
            Name = name;
            Values = codes.ToDictionary(code => code, code => new VcpValue(50, 100));
        }

        public string Name { get; }
        public Dictionary<byte, VcpValue> Values { get; }
        public List<string> Writes { get; } = new List<string>();
        public string Capabilities { get; set; } = "";
        public bool IsAsleep { get; set; }
        public int ReadCount { get; private set; }

        /// <summary>Makes every open connection stop working, as sleep and resolution changes do.</summary>
        public int Generation { get; private set; }

        public void InvalidateConnections()
        {
            Generation++;
        }

        public IMonitor Open()
        {
            return new Connection(this);
        }

        private sealed class Connection : IMonitor
        {
            private readonly FakeDevice device;
            private readonly int generation;
            private bool isClosed;

            public Connection(FakeDevice device)
            {
                this.device = device;
                generation = device.Generation;
            }

            public string Id => device.Name;
            public string Name => device.Name;
            public string DeviceName => @"\\.\" + device.Name;
            private bool Works => !isClosed && !device.IsAsleep && generation == device.Generation;

            public bool TryRead(byte code, out VcpValue value)
            {
                device.ReadCount++;
                value = default(VcpValue);
                return Works && device.Values.TryGetValue(code, out value);
            }

            public bool TryWrite(byte code, int value)
            {
                if (!Works) return false;
                device.Values[code] = device.Values[code].WithCurrent(value);
                device.Writes.Add($"{code:X2}={value}");
                return true;
            }

            public string ReadCapabilities()
            {
                return Works ? device.Capabilities : "";
            }

            public void Dispose()
            {
                isClosed = true;
            }
        }
    }
}
