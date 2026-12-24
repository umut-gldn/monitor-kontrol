using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>
    /// A track with a handle. Only the handle can be dragged; clicking the track does nothing.
    /// </summary>
    internal sealed class Slider : ValueControl
    {
        private readonly SliderStyle style;
        private int? marker;
        private bool isOverGrip;

        public Slider(string accessibleName, int maximum, SliderStyle style) : base(accessibleName, maximum)
        {
            this.style = style;
        }

        /// <summary>The value undo would go back to, shown as a thin line.</summary>
        public int? Marker
        {
            get { return marker; }
            set
            {
                if (marker == value) return;
                marker = value;
                Invalidate();
            }
        }

        protected override int Outset => 6; // the halo around the handle

        protected override float TravelWidth => Math.Max(1, Body.Width - HandleWidth);

        private float HandleWidth => style.Handle.Width * Theme.Scale;

        protected override void Draw(Graphics graphics)
        {
            float unit = Theme.Scale, center = Body.Top + Body.Height / 2f;
            var handle = new RectangleF(HandleLeft(Value), center - style.Handle.Height * unit / 2, HandleWidth, style.Handle.Height * unit);

            float trackTop = center - style.TrackHeight * unit / 2, trackHeight = style.TrackHeight * unit;
            float outer = style.TrackRadius * unit, inner = style.InnerRadius * unit, gap = style.Gap * unit;
            var filled = RectangleF.FromLTRB(Body.Left, trackTop, handle.Left - gap, trackTop + trackHeight);
            var rest = RectangleF.FromLTRB(handle.Right + gap, trackTop, Body.Right, trackTop + trackHeight);
            Shapes.FillRounded(graphics, Enabled ? style.Fill : Theme.Colors.Track, filled, outer, inner);
            Shapes.FillRounded(graphics, Theme.Colors.Track, rest, inner, outer);

            DrawMarker(graphics, handle, center);
            DrawHandle(graphics, handle);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool isOver = CanDragFrom(e.Location);
            if (isOver != isOverGrip)
            {
                isOverGrip = isOver;
                Invalidate();
            }
            Cursor = IsHeld || isOver ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            isOverGrip = false;
            base.OnMouseLeave(e);
        }

        private void DrawMarker(Graphics graphics, RectangleF handle, float center)
        {
            if (marker == null || marker == Value) return;
            float width = style.Marker.Width * Theme.Scale, height = style.Marker.Height * Theme.Scale;
            var line = new RectangleF(HandleLeft(marker.Value) + (HandleWidth - width) / 2, center - height / 2, width, height);
            if (line.Right > handle.Left && line.Left < handle.Right) return;
            bool isOnFill = line.Left < handle.Left;
            Shapes.FillRounded(graphics, isOnFill ? Theme.Colors.Window : Theme.Colors.SecondaryText, line, width / 2);
        }

        private void DrawHandle(Graphics graphics, RectangleF handle)
        {
            float radius = handle.Width / 2, unit = Theme.Scale;
            Color color = Enabled ? Theme.Colors.Text : Theme.Colors.Disabled;
            if (ShowsFocus && !IsHeld)
            {
                var ring = RectangleF.Inflate(handle, 4 * unit, 4 * unit);
                Shapes.FillRounded(graphics, Theme.Colors.Window, ring, radius + 4 * unit);
                Shapes.OutlineRounded(graphics, color, ring, radius + 4 * unit, 2 * unit);
            }
            else if (IsHeld)
            {
                DrawHalo(graphics, handle, 6 * unit, Theme.Colors.PressedHaloOpacity);
                handle.Inflate(-unit, 0);
            }
            else if (isOverGrip)
            {
                handle.Inflate(unit, 0);
                DrawHalo(graphics, handle, 4 * unit, Theme.Colors.HoverHaloOpacity);
            }
            Shapes.FillRounded(graphics, color, handle, radius);
        }

        private static void DrawHalo(Graphics graphics, RectangleF handle, float size, float opacity)
        {
            var halo = RectangleF.Inflate(handle, size, size);
            Shapes.FillRounded(graphics, Color.FromArgb((int)(opacity * 255), Theme.Colors.Text), halo, handle.Width / 2 + size);
        }

        private float HandleLeft(int position)
        {
            return (float)Math.Round(Body.Left + TravelWidth * position / Maximum);
        }

        protected override bool CanDragFrom(Point location)
        {
            float middle = HandleLeft(Value) + HandleWidth / 2, center = Body.Top + Body.Height / 2f;
            return Math.Abs(location.X - middle) <= style.Grip.Width * Theme.Scale / 2 &&
                   Math.Abs(location.Y - center) <= style.Grip.Height * Theme.Scale / 2;
        }
    }
}
