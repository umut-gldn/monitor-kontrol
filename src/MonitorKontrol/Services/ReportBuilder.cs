using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MonitorKontrol.Monitors;

namespace MonitorKontrol.Services
{
    /// <summary>
    /// Describes a monitor in enough detail to reproduce a user's problem without having that monitor.
    /// Runs on the work queue.
    /// </summary>
    public sealed class ReportBuilder
    {
        private const int LogLineCount = 40;

        private readonly MonitorSession session;
        private readonly ILog log;
        private readonly string appVersion;

        public ReportBuilder(MonitorSession session, ILog log, string appVersion)
        {
            this.session = session;
            this.log = log;
            this.appVersion = appVersion;
        }

        public string Build(string monitorName)
        {
            string capabilities = session.ReadCapabilities();
            var report = new StringBuilder();
            report.AppendLine($"MonitorKontrol {appVersion} / {WindowsVersion.Describe()}");
            report.AppendLine("Monitor: " + monitorName);
            report.AppendLine("Capabilities: " + (capabilities.Length > 0 ? capabilities : "(none)"));
            foreach (var pair in session.Read(CodesToRead(capabilities)))
                report.AppendLine($"{pair.Key:X2}: {pair.Value.Current} / {pair.Value.Maximum}");
            report.AppendLine("Log:");
            report.AppendLine(log.ReadTail(LogLineCount));
            return report.ToString();
        }

        // Brightness first: if it does not answer, the session skips the rest instead of waiting for each one.
        private static IEnumerable<byte> CodesToRead(string capabilities)
        {
            var known = Capabilities.Parse(capabilities);
            var codes = known.IsKnown ? known.Codes : FeatureCatalog.All.Select(feature => feature.Code);
            return new[] { VcpCode.Brightness }.Concat(codes.Where(c => c != VcpCode.Brightness));
        }
    }
}
