using System;
using System.Collections.Generic;
using System.Drawing;

namespace MonitorKontrol.UI.Theming
{
    /// <summary>The text styles of the design.</summary>
    internal static class Fonts
    {
        private const string RegularFamily = "Segoe UI";
        private const string SemiboldFamily = "Segoe UI Semibold";

        private static readonly Dictionary<Tuple<string, float>, Font> cache = new Dictionary<Tuple<string, float>, Font>();

        public static Font Value => Get(SemiboldFamily, 32);
        public static Font CompactValue => Get(SemiboldFamily, 22);
        public static Font Title => Get(SemiboldFamily, 18);
        public static Font Heading => Get(SemiboldFamily, 16);
        public static Font Body => Get(RegularFamily, 14);
        public static Font Strong => Get(SemiboldFamily, 14);
        public static Font Small => Get(RegularFamily, 13);
        public static Font SmallStrong => Get(SemiboldFamily, 13);

        // Sized in pixels rather than points so text follows the scale of the screen the window is on.
        private static Font Get(string family, int size)
        {
            var key = Tuple.Create(family, size * Theme.Scale);
            if (!cache.TryGetValue(key, out var font))
                cache[key] = font = new Font(family, key.Item2, FontStyle.Regular, GraphicsUnit.Pixel);
            return font;
        }
    }
}
