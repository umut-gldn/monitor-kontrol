using System.Windows.Forms;
using Microsoft.Win32;

namespace MonitorKontrol.Services
{
    /// <summary>Starts the app with Windows, without opening its window.</summary>
    internal sealed class RegistryAutoStart : IAutoStart
    {
        public const string StartInTrayArgument = "--tray";

        private const string KeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string EntryName = "MonitorKontrol";

        private static string Command => $"\"{Application.ExecutablePath}\" {StartInTrayArgument}";

        public bool IsEnabled
        {
            get
            {
                using (var key = Registry.CurrentUser.OpenSubKey(KeyPath)) return key?.GetValue(EntryName) != null;
            }
            set
            {
                using (var key = Registry.CurrentUser.CreateSubKey(KeyPath))
                {
                    if (value) key.SetValue(EntryName, Command);
                    else key.DeleteValue(EntryName, false);
                }
            }
        }

        /// <summary>Call when the app starts: a new version is often downloaded to another place.</summary>
        public void FollowMovedProgram()
        {
            if (IsEnabled) IsEnabled = true;
        }
    }
}
