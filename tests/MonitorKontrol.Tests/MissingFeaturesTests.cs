using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.Tests.Fakes;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class MissingFeaturesTests
    {
        [SetUp]
        public void UseTurkish()
        {
            LocalizedText.UseTurkish = true;
        }

        [Test]
        public void ListsEverythingTheMonitorDoesNotSupport()
        {
            Assert.That(Describe("(vcp(10 12))", VcpCode.Brightness, VcpCode.Contrast),
                Is.EqualTo("Bu monitör ses, giriş ve renk ayarlarının bilgisayardan değiştirilmesine izin vermiyor."));

            LocalizedText.UseTurkish = false;
            Assert.That(Describe("(vcp(10 12))", VcpCode.Brightness, VcpCode.Contrast),
                Is.EqualTo("This monitor doesn't allow volume, input or color to be changed from the computer."));
        }

        [Test]
        public void NamesASingleMissingSetting()
        {
            string text = Describe("(vcp(10 60(0F 11) 16))", VcpCode.Brightness, VcpCode.InputSource, VcpCode.RedGain);

            Assert.That(text, Is.EqualTo("Bu monitör ses ayarının bilgisayardan değiştirilmesine izin vermiyor."));
        }

        [Test]
        public void SaysNothingWhenEverythingIsSupported()
        {
            Assert.That(Describe("(vcp(10 60(0F 11) 62 16))", VcpCode.Brightness, VcpCode.InputSource, VcpCode.Volume, VcpCode.RedGain), Is.Null);
        }

        [Test]
        public void SaysNothingWhileTheListIsStillBeingRead()
        {
            var controller = CreateController(new FakeDevice("Slow", VcpCode.Brightness), out var queue);
            controller.Connect();
            queue.RunNext(); // connected, but the capabilities have not been read yet

            Assert.That(controller.Status, Is.EqualTo(ConnectionStatus.Ready));
            Assert.That(MissingFeatures.Describe(controller), Is.Null);
        }

        [Test]
        public void SaysNothingWhenTheMonitorDoesNotTellWhatItSupports()
        {
            Assert.That(Describe("", VcpCode.Brightness, VcpCode.InputSource), Is.Null);
        }

        private static string Describe(string capabilities, params byte[] codes)
        {
            var controller = CreateController(new FakeDevice("Monitor", codes) { Capabilities = capabilities }, out var queue);
            controller.Connect();
            queue.RunAll();
            return MissingFeatures.Describe(controller);
        }

        private static MonitorController CreateController(FakeDevice device, out ManualWorkQueue queue)
        {
            var provider = new FakeMonitorProvider();
            provider.Devices.Add(device);
            queue = new ManualWorkQueue();
            return new MonitorController(new MonitorSession(provider), queue, new ManualDispatcher(), new MemoryLog());
        }
    }
}
