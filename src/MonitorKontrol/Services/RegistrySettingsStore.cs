using Microsoft.Win32;

namespace MonitorKontrol.Services
{
    internal sealed class RegistrySettingsStore : ISettingsStore
    {
        private const string KeyPath = @"Software\MonitorKontrol";

        public int Read(string name, int fallback)
        {
            using (var key = Registry.CurrentUser.OpenSubKey(KeyPath))
                return key?.GetValue(name) is int saved ? saved : fallback;
        }

        public void Write(string name, int value)
        {
            using (var key = Registry.CurrentUser.CreateSubKey(KeyPath)) key.SetValue(name, value);
        }
    }
}
