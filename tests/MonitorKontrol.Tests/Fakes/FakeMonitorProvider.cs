using System;
using System.Collections.Generic;
using System.Linq;
using MonitorKontrol.Monitors;

namespace MonitorKontrol.Tests.Fakes
{
    internal sealed class FakeMonitorProvider : IMonitorProvider
    {
        public List<FakeDevice> Devices { get; } = new List<FakeDevice>();
        public Exception Failure { get; set; }

        public IList<IMonitor> FindAll()
        {
            if (Failure != null) throw Failure;
            return Devices.Select(device => device.Open()).ToList();
        }
    }
}
