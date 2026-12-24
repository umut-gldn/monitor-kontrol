using System;

namespace MonitorKontrol.Services
{
    /// <summary>
    /// Tells whether this copy was installed from the Microsoft Store. The Windows features for that are looked up
    /// by name, so that the same .exe also runs on its own and needs no extra files.
    /// </summary>
    internal static class StorePackage
    {
        public static bool IsCurrent { get; } = HasPackage();

        /// <summary>Windows started the app by itself, because the user turned on "Start with Windows".</summary>
        public static bool WasStartedByWindows()
        {
            if (!IsCurrent) return false;
            var activation = Find("ApplicationModel.AppInstance").GetMethod("GetActivatedEventArgs").Invoke(null, null);
            if (activation == null) return false;
            return Find("ApplicationModel.Activation.IActivatedEventArgs").GetProperty("Kind").GetValue(activation).ToString() == "StartupTask";
        }

        /// <param name="name">Without "Windows." at the start.</param>
        public static Type Find(string name)
        {
            return Type.GetType($"Windows.{name}, Windows, ContentType=WindowsRuntime", true);
        }

        private static bool HasPackage()
        {
            try
            {
                return Find("ApplicationModel.Package").GetProperty("Current").GetValue(null) != null;
            }
            catch (Exception)
            {
                return false; // Windows answers this question with an error when there is no package
            }
        }
    }
}
