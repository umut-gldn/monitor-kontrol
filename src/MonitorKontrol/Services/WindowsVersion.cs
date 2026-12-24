using System;
using System.IO;
using System.Security;
using Microsoft.Win32;

namespace MonitorKontrol.Services
{
    /// <summary>Environment.OSVersion says "6.2" on every recent Windows, which does not help with a problem report.</summary>
    internal static class WindowsVersion
    {
        public static string Describe()
        {
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                    if (key?.GetValue("CurrentBuildNumber") is string build) return $"Windows build {build} {key.GetValue("DisplayVersion")}".TrimEnd();
            }
            catch (Exception e) when (e is SecurityException || e is UnauthorizedAccessException || e is IOException)
            {
                // the less exact version below will do
            }
            return Environment.OSVersion.ToString();
        }
    }
}
