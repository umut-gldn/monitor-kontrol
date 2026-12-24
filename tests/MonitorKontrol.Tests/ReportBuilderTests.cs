using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.Tests.Fakes;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class ReportBuilderTests
    {
        [Test]
        public void ContainsWhatIsNeededToReproduceAProblem()
        {
            var device = new FakeDevice("G25F2", VcpCode.Brightness, 0xE0) { Capabilities = "(vcp(10 E0))" };
            string report = BuildReport(device);

            Assert.That(report, Does.Contain("Monitor: G25F2"));
            Assert.That(report, Does.Contain("(vcp(10 E0))"));
            Assert.That(report, Does.Contain("E0: 50 / 100"), "unknown codes help to support new monitors");
            Assert.That(report, Does.Contain("an earlier error"));
        }

        [Test]
        public void ASilentMonitorIsNotAskedForEveryCode()
        {
            var device = new FakeDevice("Silent") { IsAsleep = true };
            int readsBefore = device.ReadCount;
            BuildReport(device);

            Assert.That(device.ReadCount - readsBefore, Is.LessThan(5));
        }

        [Test]
        public void AMonitorWithoutAListIsOnlyAskedForWhatTheAppUses()
        {
            var device = new FakeDevice("No list", VcpCode.Brightness);
            BuildReport(device);

            Assert.That(device.ReadCount, Is.LessThan(30), "each question can take a tenth of a second, and changes wait meanwhile");
        }

        private static string BuildReport(FakeDevice device)
        {
            var provider = new FakeMonitorProvider();
            provider.Devices.Add(device);
            var session = new MonitorSession(provider);
            session.Connect(null, exactly: false);
            var log = new MemoryLog();
            log.Write("an earlier error");
            return new ReportBuilder(session, log, "1.0").Build(device.Name);
        }
    }
}
