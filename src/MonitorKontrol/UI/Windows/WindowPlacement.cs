using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>Decides where the window opens: where the user left it, or in the corner next to the clock.</summary>
    public static class WindowPlacement
    {
        /// <param name="saved">Where the user left the window, or null if it was never moved.</param>
        /// <param name="workAreas">The part of each screen that is not covered by the taskbar.</param>
        /// <returns>The saved place, or null if it is not on any screen now, such as after unplugging a monitor.</returns>
        public static Point? FindSaved(Point? saved, IEnumerable<Rectangle> workAreas)
        {
            return saved != null && workAreas.Any(area => area.Contains(saved.Value)) ? saved : null;
        }

        public static Point InCorner(Rectangle workArea, Size window, int margin)
        {
            return new Point(workArea.Right - window.Width - margin, workArea.Bottom - window.Height - margin);
        }

        /// <summary>Moves the window just enough to be completely visible.</summary>
        public static Point KeepInside(Rectangle workArea, Size window, Point location)
        {
            int left = Math.Max(workArea.Left, Math.Min(location.X, workArea.Right - window.Width));
            int top = Math.Max(workArea.Top, Math.Min(location.Y, workArea.Bottom - window.Height));
            return new Point(left, top);
        }
    }
}
