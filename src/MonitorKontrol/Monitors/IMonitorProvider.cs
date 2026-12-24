using System.Collections.Generic;

namespace MonitorKontrol.Monitors
{
    public interface IMonitorProvider
    {
        IList<IMonitor> FindAll();
    }
}
