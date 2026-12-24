using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MonitorKontrol.UI.Theming
{
    /// <summary>Shapes used by several controls. Sizes are in pixels.</summary>
    internal static class Shapes
    {
        public static void FillRounded(Graphics graphics, Color color, RectangleF area, float radius)
        {
            FillRounded(graphics, color, area, radius, radius);
        }

        public static void FillRounded(Graphics graphics, Color color, RectangleF area, float leftRadius, float rightRadius)
        {
            if (area.Width <= 0 || area.Height <= 0) return;
            using (var path = CreateRoundedPath(area, leftRadius, rightRadius))
            using (var brush = new SolidBrush(color)) graphics.FillPath(brush, path);
        }

        /// <summary>Draws a line that lies completely inside the area.</summary>
        public static void OutlineRounded(Graphics graphics, Color color, RectangleF area, float radius, float thickness)
        {
            area.Inflate(-thickness / 2, -thickness / 2);
            float inner = Math.Max(0, radius - thickness / 2);
            using (var path = CreateRoundedPath(area, inner, inner))
            using (var pen = new Pen(color, thickness)) graphics.DrawPath(pen, path);
        }

        /// <summary>Draws the keyboard focus ring around an element, 2 px away from it.</summary>
        public static void FocusRing(Graphics graphics, RectangleF element, float radius)
        {
            float distance = 4 * Theme.Scale;
            element.Inflate(distance, distance);
            OutlineRounded(graphics, Theme.Colors.Text, element, radius + distance, 2 * Theme.Scale);
        }

        /// <summary>Draws connected lines given in the design's units, starting from the origin.</summary>
        public static void Lines(Graphics graphics, Color color, PointF origin, float thickness, params PointF[] points)
        {
            var scaled = Array.ConvertAll(points, p => new PointF(origin.X + p.X * Theme.Scale, origin.Y + p.Y * Theme.Scale));
            using (var pen = CreatePen(color, thickness)) graphics.DrawLines(pen, scaled);
        }

        public static Pen CreatePen(Color color, float thickness)
        {
            return new Pen(color, thickness * Theme.Scale) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        }

        private static GraphicsPath CreateRoundedPath(RectangleF area, float leftRadius, float rightRadius)
        {
            float limit = Math.Min(area.Width, area.Height);
            float left = Math.Max(0.01f, Math.Min(2 * leftRadius, limit)), right = Math.Max(0.01f, Math.Min(2 * rightRadius, limit));
            var path = new GraphicsPath();
            path.AddArc(area.Left, area.Top, left, left, 180, 90);
            path.AddArc(area.Right - right, area.Top, right, right, 270, 90);
            path.AddArc(area.Right - right, area.Bottom - right, right, right, 0, 90);
            path.AddArc(area.Left, area.Bottom - left, left, left, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
