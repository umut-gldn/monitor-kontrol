using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using MonitorKontrol.Monitors;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    /// <summary>Checks the promises made in PRIVACY.md and SECURITY.md against the built program.</summary>
    [TestFixture]
    public class PrivacyTests
    {
        private static readonly Assembly App = typeof(MonitorController).Assembly;

        /// <summary>The names of all types and methods a .NET program uses are stored as plain text in its file.</summary>
        private static readonly string Contents = Encoding.ASCII.GetString(File.ReadAllBytes(App.Location));

        [TestCase("System.Net", Description = "goes online")]
        [TestCase("\0Process\0", Description = "starts other programs")]
        [TestCase("requireAdministrator", Description = "asks for administrator rights")]
        [TestCase("highestAvailable", Description = "asks for administrator rights")]
        public void TheProgramDoesNotUse(string name)
        {
            Assert.That(Contents.Contains(name), Is.False);
        }

        [Test]
        public void OnlyWindowsDisplayAndWindowLibrariesAreCalled()
        {
            const BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var libraries = App.GetTypes()
                .SelectMany(type => type.GetMethods(all))
                .Select(method => method.GetCustomAttribute<DllImportAttribute>()?.Value)
                .Where(library => library != null)
                .Distinct(StringComparer.OrdinalIgnoreCase);

            Assert.That(libraries, Is.EquivalentTo(new[] { "user32.dll", "dxva2.dll", "shcore.dll", "dwmapi.dll" }));
        }

        [Test]
        public void NothingButDotNetItselfIsIncluded()
        {
            var libraries = App.GetReferencedAssemblies().Select(library => library.Name);

            Assert.That(libraries, Is.SubsetOf(new[] { "mscorlib", "System", "System.Core", "System.Drawing", "System.Windows.Forms" }));
        }
    }
}
