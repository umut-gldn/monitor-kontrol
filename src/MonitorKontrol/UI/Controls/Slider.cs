using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>
    /// Made so that settings are not changed by accident: only dragging the handle or using the keyboard moves it.
    /// Clicking the track, clicking the handle without moving and the mouse wheel do nothing.
    /// </summary>
    internal sealed class Slider : FlatControl
    {
        private const int DragThreshold = 3;
        private const int LargeStepCount = 10;

        private readonly SliderStyle style;
        private int value;
        private int? marker;
        private bool isOverGrip;
        private bool isHeld;
        private bool isDragging;
        private bool hasChangedInThisDrag;
        private int pressedAtX;
        private int valueWhenPressed;

        public Slider(string accessibleName, int maximum, SliderStyle style)
        {
            this.style = style;
            AccessibleName = accessibleName;
            AccessibleRole = AccessibleRole.Slider;
            Maximum = maximum;
        }

        /// <summary>The new value, and whether it belongs to the same drag as the previous one.</summary>
        public event Action<int, bool> ValueChangedByUser = delegate { };

        public int Maximum { get; }

        public int Value
        {
            get { return value; }
            set
            {
                int clamped = Clamp(value);
                if (clamped == this.value) return;
                this.value = clamped;
                AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
                Invalidate();
            }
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

        private float HandleWidth => style.Handle.Width * Theme.Scale;
        private float TravelWidth => Math.Max(1, Body.Width - HandleWidth);

        protected override void Draw(Graphics graphics)
        {
            float unit = Theme.Scale, center = Body.Top + Body.Height / 2f;
            var handle = new RectangleF(HandleLeft(value), center - style.Handle.Height * unit / 2, HandleWidth, style.Handle.Height * unit);

            float trackTop = center - style.TrackHeight * unit / 2, trackHeight = style.TrackHeight * unit;
            float outer = style.TrackRadius * unit, inner = style.InnerRadius * unit, gap = style.Gap * unit;
            var filled = RectangleF.FromLTRB(Body.Left, trackTop, handle.Left - gap, trackTop + trackHeight);
            var rest = RectangleF.FromLTRB(handle.Right + gap, trackTop, Body.Right, trackTop + trackHeight);
            Shapes.FillRounded(graphics, Enabled ? style.Fill : Theme.Colors.Track, filled, outer, inner);
            Shapes.FillRounded(graphics, Theme.Colors.Track, rest, inner, outer);

            DrawMarker(graphics, handle, center);
            DrawHandle(graphics, handle);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || !IsOnGrip(e.Location)) return;
            isHeld = true;
            isDragging = false;
            hasChangedInThisDrag = false;
            pressedAtX = e.X;
            valueWhenPressed = value;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool isOver = IsOnGrip(e.Location);
            if (isOver != isOverGrip)
            {
                isOverGrip = isOver;
                Invalidate();
            }
            if (e.Button != MouseButtons.Left) isHeld = false; // let go while another window had the mouse
            Cursor = isHeld || isOver ? Cursors.Hand : Cursors.Default;
            if (!isHeld) return;

            int distance = e.X - pressedAtX;
            if (!isDragging && Math.Abs(distance) < Theme.Px(DragThreshold)) return;
            isDragging = true;
            int moved = (int)Math.Round(valueWhenPressed + distance / TravelWidth * Maximum);
            if (ChangeByUser(moved, hasChangedInThisDrag)) hasChangedInThisDrag = true;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            isHeld = false;
            base.OnMouseUp(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            isOverGrip = false;
            base.OnMouseLeave(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return StepFor(keyData) != 0 || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int step = StepFor(e.KeyCode);
            if (step != 0) ChangeByUser(value + step, false);
        }

        private int StepFor(Keys key)
        {
            switch (key)
            {
                case Keys.Right:
                case Keys.Up:
                    return 1;
                case Keys.Left:
                case Keys.Down:
                    return -1;
                case Keys.PageUp:
                    return Math.Max(1, Maximum / LargeStepCount);
                case Keys.PageDown:
                    return -Math.Max(1, Maximum / LargeStepCount);
                default:
                    return 0;
            }
        }

        private void DrawMarker(Graphics graphics, RectangleF handle, float center)
        {
            if (marker == null || marker == value) return;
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
            if (ShowsFocus && !isHeld)
            {
                var ring = RectangleF.Inflate(handle, 4 * unit, 4 * unit);
                Shapes.FillRounded(graphics, Theme.Colors.Window, ring, radius + 4 * unit);
                Shapes.OutlineRounded(graphics, color, ring, radius + 4 * unit, 2 * unit);
            }
            else if (isHeld)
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

        private bool IsOnGrip(Point location)
        {
            float middle = HandleLeft(value) + HandleWidth / 2, center = Body.Top + Body.Height / 2f;
            return Math.Abs(location.X - middle) <= style.Grip.Width * Theme.Scale / 2 &&
                   Math.Abs(location.Y - center) <= style.Grip.Height * Theme.Scale / 2;
        }

        private bool ChangeByUser(int newValue, bool continuesDrag)
        {
            newValue = Clamp(newValue);
            if (newValue == value) return false;
            Value = newValue;
            ValueChangedByUser(newValue, continuesDrag);
            return true;
        }

        private int Clamp(int candidate)
        {
            return Math.Max(0, Math.Min(Maximum, candidate));
        }
    }
}
