using MonitorKontrol.Monitors;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class CapabilitiesTests
    {
        [Test]
        public void ReadsCodesAndTheirOptions()
        {
            var capabilities = Capabilities.Parse("(prot(monitor)cmds(01 02 F3)vcp(10 12 60(0F 11 12) D6(01 04))mccs_ver(2.2))");

            Assert.That(capabilities.Codes, Is.EquivalentTo(new byte[] { 0x10, 0x12, 0x60, 0xD6 }));
            Assert.That(capabilities.OptionsFor(0x60), Is.EqualTo(new byte[] { 0x0F, 0x11, 0x12 }));
            Assert.That(capabilities.OptionsFor(0x10), Is.Empty);
        }

        [Test]
        public void ReadsCodesWrittenWithoutSpaces()
        {
            var capabilities = Capabilities.Parse("(VCP(101260(0F11)))");

            Assert.That(capabilities.Codes, Is.EquivalentTo(new byte[] { 0x10, 0x12, 0x60 }));
            Assert.That(capabilities.OptionsFor(0x60), Is.EqualTo(new byte[] { 0x0F, 0x11 }));
        }

        [Test]
        public void ReadsWhatARealGigabyteG25F2Sends()
        {
            var capabilities = Capabilities.Parse("(prot(monitor)type(LCD)model(G25F2)cmds(01 02 03 07 0C 4E E3 F3)" +
                "vcp(02 04 05 08 0B 0C 10 12 14(04 05 07 08 0B) 16 18 1A 60(11 12 0F) 62 8D AC AE B6 C0 C6 C8 C9 CA CC 87 " +
                "(01 02 03 04 06 07 08 09 0A 0D 0F 24) D6(04 05) DF) mswhql(1)asset_eep(40)mccs_ver(2.2))");

            Assert.That(capabilities.OptionsFor(VcpCode.InputSource), Is.EqualTo(new byte[] { 0x11, 0x12, 0x0F }));
            Assert.That(capabilities.OptionsFor(VcpCode.ColorPreset), Is.EqualTo(new byte[] { 0x04, 0x05, 0x07, 0x08, 0x0B }));
            Assert.That(capabilities.Lists(VcpCode.Sharpness), Is.True);
            Assert.That(capabilities.Lists(VcpCode.PictureMode), Is.False);
            Assert.That(capabilities.Lists(0xDF), Is.True, "reads on after the misplaced list");
        }

        [Test]
        public void ReadsWhatARealAsusVg247Q1ASends()
        {
            var capabilities = Capabilities.Parse("(prot(monitor)type(lcd)model(VG247Q1A)cmds(01 02 03 07 0C E3 F3)" +
                "vcp(02 03 04 05 08 10 12 14(05 06 08 0B) 16 18 1A 52 60(0F 11 12) 62 8A AC AE B6 C6 C8 C9 CC( 01 02 03 31) D6(01 04 05) DF " +
                "E0(00 01 02 03 04 05) E2(00 01) E2(00 01 02 03 04 05) E9(00 01) EF ) mswhql(1)mccs_ver(2.2)asset_eep(32)mpu_ver(01))");

            Assert.That(capabilities.OptionsFor(VcpCode.InputSource), Is.EqualTo(new byte[] { 0x0F, 0x11, 0x12 }));
            Assert.That(capabilities.OptionsFor(VcpCode.ColorPreset), Is.EqualTo(new byte[] { 0x05, 0x06, 0x08, 0x0B }));
            Assert.That(capabilities.Lists(VcpCode.Volume), Is.True);
            Assert.That(capabilities.Lists(VcpCode.Sharpness), Is.False);
            Assert.That(capabilities.Lists(0xEF), Is.True, "reads on after the list that appears twice");
        }

        [TestCase("")]
        [TestCase("(prot(monitor)type(LCD))")]
        [TestCase("(vcp(")]
        public void TextWithoutCodesIsUnknown(string text)
        {
            Assert.That(Capabilities.Parse(text).IsKnown, Is.False);
        }

        [Test]
        public void TextCutOffHalfwayKeepsWhatWasRead()
        {
            Assert.That(Capabilities.Parse("(vcp(10 12 60(0F 1").OptionsFor(0x60), Is.EqualTo(new byte[] { 0x0F }));
        }
    }
}
