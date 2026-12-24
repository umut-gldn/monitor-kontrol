using System;
using System.Text;
using MonitorKontrol.Monitors;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class EdidNameReaderTests
    {
        private const int LastDescriptor = 108;

        [Test]
        public void ReadsTheNameFromTheLastDescriptor()
        {
            Assert.That(EdidNameReader.Parse(CreateEdid("G25F2\n       ")), Is.EqualTo("G25F2"));
        }

        [Test]
        public void ReadsANameThatFillsTheWholeField()
        {
            Assert.That(EdidNameReader.Parse(CreateEdid("DELL U2720QXY")), Is.EqualTo("DELL U2720QXY"));
        }

        [Test]
        public void MissingOrShortDataHasNoName()
        {
            Assert.That(EdidNameReader.Parse(new byte[128]), Is.Null);
            Assert.That(EdidNameReader.Parse(new byte[20]), Is.Null);
        }

        private static byte[] CreateEdid(string name)
        {
            var edid = new byte[128];
            edid[LastDescriptor + 3] = 0xFC;
            byte[] text = Encoding.ASCII.GetBytes(name);
            Array.Copy(text, 0, edid, LastDescriptor + 5, text.Length);
            return edid;
        }
    }
}
