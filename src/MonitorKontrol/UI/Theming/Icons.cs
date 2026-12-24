using System;
using System.Drawing;

namespace MonitorKontrol.UI.Theming
{
    internal delegate void IconPainter(Graphics graphics, Color color, PointF origin);

    /// <summary>The design's icons. Each fits in a square of <see cref="Size"/> units.</summary>
    internal static class Icons
    {
        public const int Size = 12;
        public const int SunSize = 16;

        private const float Thickness = 1.5f;

        public static void Close(Graphics graphics, Color color, PointF origin)
        {
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(1.5f, 1.5f), new PointF(10.5f, 10.5f));
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(10.5f, 1.5f), new PointF(1.5f, 10.5f));
        }

        public static void Minus(Graphics graphics, Color color, PointF origin)
        {
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(1.5f, 6), new PointF(10.5f, 6));
        }

        public static void Plus(Graphics graphics, Color color, PointF origin)
        {
            Minus(graphics, color, origin);
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(6, 1.5f), new PointF(6, 10.5f));
        }

        public static void Chevron(Graphics graphics, Color color, PointF origin)
        {
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(2, 4), new PointF(6, 8), new PointF(10, 4));
        }

        public static void Tick(Graphics graphics, Color color, PointF origin)
        {
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(1.5f, 6.5f), new PointF(4.5f, 9.5f), new PointF(10.5f, 2.5f));
        }

        public static void Undo(Graphics graphics, Color color, PointF origin)
        {
            float unit = Theme.Scale;
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(4.5f, 1.5f), new PointF(1.5f, 4.5f), new PointF(4.5f, 7.5f));
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(1.5f, 4.5f), new PointF(7.5f, 4.5f));
            using (var pen = Shapes.CreatePen(color, Thickness))
                graphics.DrawArc(pen, origin.X + 4.5f * unit, origin.Y + 4.5f * unit, 6 * unit, 6 * unit, -90, 180);
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(7.5f, 10.5f), new PointF(4.5f, 10.5f));
        }

        /// <summary>Arrows pointing inwards.</summary>
        public static void Shrink(Graphics graphics, Color color, PointF origin)
        {
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(7, 1.5f), new PointF(7, 5), new PointF(10.5f, 5));
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(7, 5), new PointF(10.5f, 1.5f));
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(5, 10.5f), new PointF(5, 7), new PointF(1.5f, 7));
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(5, 7), new PointF(1.5f, 10.5f));
        }

        /// <summary>Arrows pointing outwards.</summary>
        public static void Expand(Graphics graphics, Color color, PointF origin)
        {
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(7, 1.5f), new PointF(10.5f, 1.5f), new PointF(10.5f, 5));
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(10.5f, 1.5f), new PointF(6.8f, 5.2f));
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(5, 10.5f), new PointF(1.5f, 10.5f), new PointF(1.5f, 7));
            Shapes.Lines(graphics, color, origin, Thickness, new PointF(1.5f, 10.5f), new PointF(5.2f, 6.8f));
        }

        /// <summary>A larger icon: SunSize units wide.</summary>
        public static void Sun(Graphics graphics, Color color, PointF origin)
        {
            const int rayCount = 8;
            const float center = SunSize / 2f, radius = 3.4f, rayStart = 5.6f, rayEnd = 7;
            float unit = Theme.Scale;
            using (var brush = new SolidBrush(color))
                graphics.FillEllipse(brush, origin.X + (center - radius) * unit, origin.Y + (center - radius) * unit, 2 * radius * unit, 2 * radius * unit);
            for (int i = 0; i < rayCount; i++)
            {
                float x = (float)Math.Cos(2 * Math.PI * i / rayCount), y = (float)Math.Sin(2 * Math.PI * i / rayCount);
                Shapes.Lines(graphics, color, origin, Thickness, new PointF(center + rayStart * x, center + rayStart * y), new PointF(center + rayEnd * x, center + rayEnd * y));
            }
        }

        /// <summary>A larger icon: 20 units wide.</summary>
        public static void Warning(Graphics graphics, Color color, PointF origin)
        {
            float unit = Theme.Scale;
            using (var pen = Shapes.CreatePen(color, Thickness))
                graphics.DrawEllipse(pen, origin.X + 1.5f * unit, origin.Y + 1.5f * unit, 17 * unit, 17 * unit);
            Shapes.Lines(graphics, color, origin, 1.8f, new PointF(10, 5.8f), new PointF(10, 10.8f));
            using (var brush = new SolidBrush(color)) graphics.FillEllipse(brush, origin.X + 9 * unit, origin.Y + 13.1f * unit, 2 * unit, 2 * unit);
        }
    }
}
