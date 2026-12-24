using System;
using System.Drawing;
using System.IO;
using System.Security;
using Microsoft.Win32;
using MonitorKontrol.Services;

namespace MonitorKontrol.UI.Theming
{
    /// <summary>The colors and the scale in use. Windows are rebuilt when either changes.</summary>
    internal static class Theme
    {
        public static Palette Colors { get; private set; } = Palette.Dark;

        /// <summary>1 at 100% Windows display scaling, 1.5 at 150%.</summary>
        public static float Scale { get; set; } = 1f;

        public static void Apply(ThemeChoice choice)
        {
            bool isLight = choice == ThemeChoice.Light || (choice == ThemeChoice.SameAsWindows && WindowsUsesLightApps());
            Colors = isLight ? Palette.Light : Palette.Dark;
        }

        /// <summary>Converts a size from the design, drawn at 100%, to pixels on this screen.</summary>
        public static int Px(int size)
        {
            return (int)Math.Round(size * Scale);
        }

        /// <summary>For a small window on another screen than the main one, which keeps its own scale.</summary>
        public static void WithScale(float scale, Action action)
        {
            float before = Scale;
            Scale = scale;
            try
            {
                action();
            }
            finally
            {
                Scale = before;
            }
        }

        private static bool WindowsUsesLightApps()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    return !(key?.GetValue("AppsUseLightTheme") is int value) || value != 0; // Windows is light when nothing is saved
            }
            catch (Exception e) when (e is SecurityException || e is UnauthorizedAccessException || e is IOException)
            {
                return true;
            }
        }
    }
}
