using System.Drawing;

namespace MonitorKontrol.UI
{
    internal static class AppIcon
    {
        /// <summary>Picks the drawing made for this size. Shrinking a larger one would blur it next to the clock.</summary>
        public static Icon Load(Size size)
        {
            using (var stream = typeof(AppIcon).Assembly.GetManifestResourceStream("app.ico")) return new Icon(stream, size);
        }
    }
}
