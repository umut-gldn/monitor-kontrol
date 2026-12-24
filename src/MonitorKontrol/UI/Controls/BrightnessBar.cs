using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>
    /// The whole small window: a bar that fills up with the brightness. Dragging anywhere on it changes the value,
    /// the sun moves the window, and its two buttons appear while the mouse is over it.
    /// </summary>
    internal sealed class BrightnessBar : ValueControl
    {
        private const int HandleWidth = 36;
        private const int SunLeft = 12;
        private const int SidePadding = 13;
        private const int ButtonSize = 26;
        private const int ButtonsWidth = 2 * ButtonSize + 5;

        private readonly ToolTip hints = new ToolTip();
        private readonly string message;
        private readonly string moveHint;
        private Part hovered;
        private Part pressed;

        /// <param name="message">Shown instead of the brightness while there is no monitor to control, or null.</param>
        public BrightnessBar(int maximum, string message, string moveHint) : base(Texts.Brightness, maximum)
        {
            this.message = message;
            this.moveHint = moveHint;
            BackColor = Theme.Colors.BrightnessRest;
        }

        private enum Part
        {
            None,
            Handle,
            Bar,
            Expand,
            Close
        }

        public event Action ExpandClicked = delegate { };
        public event Action CloseClicked = delegate { };

        protected override int Outset => 0;
        protected override float TravelWidth => Body.Width;

        /// <summary>This part moves the window.</summary>
        public bool IsHandle(Point location)
        {
            return PartAt(location) == Part.Handle;
        }

        protected override bool CanDragFrom(Point location)
        {
            return PartAt(location) == Part.Bar;
        }

        protected override void Draw(Graphics graphics)
        {
            if (message != null)
            {
                DrawMessage(graphics);
                return;
            }

            // Drawn twice, so that text and icons keep their contrast where the filled part ends.
            int split = Body.Left + (int)Math.Round((float)Body.Width * Value / Maximum);
            DrawContent(graphics, Rectangle.FromLTRB(split, Body.Top, Body.Right, Body.Bottom), Theme.Colors.BrightnessRest, Theme.Colors.Text);
            DrawContent(graphics, Rectangle.FromLTRB(Body.Left, Body.Top, split, Body.Bottom), Theme.Colors.Brightness, Theme.Colors.OnBrightness);
            graphics.ResetClip();
            if (ShowsFocus) Shapes.OutlineRounded(graphics, Theme.Colors.Text, Body, Theme.Px(6), 2 * Theme.Scale);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (IsHeld) return;
            var part = PartAt(e.Location);
            if (part == hovered) return;
            hovered = part;
            Cursor = CursorFor(part);
            hints.SetToolTip(this, HintFor(part));
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovered = Part.None;
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            pressed = PartAt(e.Location);
            base.OnMouseDown(e);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (!(e is MouseEventArgs mouse))
            {
                ExpandClicked(); // Enter or Space; Escape closes the window
                return;
            }
            if (mouse.Button != MouseButtons.Left || PartAt(mouse.Location) != pressed) return;
            if (pressed == Part.Expand) ExpandClicked();
            if (pressed == Part.Close) CloseClicked();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) hints.Dispose();
            base.Dispose(disposing);
        }

        private void DrawContent(Graphics graphics, Rectangle area, Color background, Color foreground)
        {
            if (area.Width <= 0) return;
            graphics.SetClip(area);
            using (var brush = new SolidBrush(background)) graphics.FillRectangle(brush, area);

            float sun = Icons.SunSize * Theme.Scale;
            Icons.Sun(graphics, foreground, new PointF(Body.Left + Theme.Px(SunLeft), Body.Top + (Body.Height - sun) / 2));

            int padding = Theme.Px(SidePadding);
            var textArea = Rectangle.FromLTRB(Body.Left + Theme.Px(HandleWidth), Body.Top, Body.Right - padding, Body.Bottom);
            var alignment = IsHovered ? LeftText : RightText; // makes room for the buttons
            TextRenderer.DrawText(graphics, Value.ToString(), Fonts.Heading, textArea, foreground, alignment | TextFormatFlags.PreserveGraphicsClipping);
            DrawButtons(graphics, foreground);
        }

        private void DrawMessage(Graphics graphics)
        {
            var area = Rectangle.FromLTRB(Body.Left + Theme.Px(SunLeft), Body.Top, Body.Right - Theme.Px(IsHovered ? ButtonsWidth : SunLeft), Body.Bottom);
            TextRenderer.DrawText(graphics, message, Fonts.Small, area, Theme.Colors.Text, LeftText);
            DrawButtons(graphics, Theme.Colors.Text);
        }

        private void DrawButtons(Graphics graphics, Color color)
        {
            if (!IsHovered) return;
            DrawButton(graphics, color, Part.Expand, Icons.Expand);
            DrawButton(graphics, color, Part.Close, Icons.Close);
        }

        private void DrawButton(Graphics graphics, Color color, Part part, IconPainter icon)
        {
            var area = ButtonArea(part);
            if (part == hovered) Shapes.FillRounded(graphics, Color.FromArgb((int)(Theme.Colors.HoverHaloOpacity * 255), color), area, Theme.Px(6));
            float size = Icons.Size * Theme.Scale;
            icon(graphics, color, new PointF(area.Left + (area.Width - size) / 2, area.Top + (area.Height - size) / 2));
        }

        private Rectangle ButtonArea(Part part)
        {
            int size = Theme.Px(ButtonSize), left = Body.Right - Theme.Px(ButtonsWidth);
            return new Rectangle(part == Part.Expand ? left : left + size, Body.Top + (Body.Height - size) / 2, size, size);
        }

        private Part PartAt(Point location)
        {
            if (ButtonArea(Part.Expand).Contains(location)) return Part.Expand;
            if (ButtonArea(Part.Close).Contains(location)) return Part.Close;
            return message != null || location.X < Body.Left + Theme.Px(HandleWidth) ? Part.Handle : Part.Bar;
        }

        private static Cursor CursorFor(Part part)
        {
            if (part == Part.Handle) return Cursors.SizeAll;
            return part == Part.Bar ? Cursors.SizeWE : Cursors.Hand;
        }

        private string HintFor(Part part)
        {
            switch (part)
            {
                case Part.Handle: return moveHint;
                case Part.Expand: return Texts.Expand;
                case Part.Close: return Texts.CloseHint;
                default: return "";
            }
        }
    }
}
