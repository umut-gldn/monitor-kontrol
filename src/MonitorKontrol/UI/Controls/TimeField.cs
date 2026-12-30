using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>
    /// A time of day to type over, for use in popups. The new time counts when it is complete, on Enter, or when the
    /// user goes elsewhere. Escape brings the old one back.
    /// </summary>
    internal sealed class TimeField : FlatControl
    {
        private const int CornerRadius = 6;
        private const int PartRadius = 3;
        private const int PartHeight = 18;
        private const int PartPadding = 2;
        private const string Separator = ":";

        private TimeSpan time;
        private TimeEntry entry;

        public TimeField(string accessibleName, TimeSpan time)
        {
            this.time = time;
            entry = new TimeEntry(time);
            AccessibleName = accessibleName;
            AccessibleRole = AccessibleRole.Text;
            BackColor = Theme.Colors.Popup;
            Font = Fonts.Small;
            Cursor = Cursors.IBeam;
            ShowTime();
        }

        public event Action<TimeSpan> TimeChanged = delegate { };

        protected override void Draw(Graphics graphics)
        {
            var surface = Focused ? Theme.Colors.Popup : IsHovered ? Theme.Colors.Track : Theme.Colors.PopupHover;
            Shapes.FillRounded(graphics, surface, Body, Theme.Px(CornerRadius));
            if (Focused) Shapes.OutlineRounded(graphics, Theme.Colors.Text, Body, Theme.Px(CornerRadius), 2 * Theme.Scale);

            var minutes = PartArea(true);
            var hour = PartArea(false);
            DrawPart(graphics, hour, entry.Time.Hours, Focused && !entry.IsOnMinutes);
            DrawPart(graphics, minutes, entry.Time.Minutes, Focused && entry.IsOnMinutes);
            DrawText(graphics, Separator, Rectangle.FromLTRB(hour.Right, Body.Top, minutes.Left, Body.Bottom), TextColor);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            bool wasFocused = Focused;
            base.OnMouseDown(e);
            // The first click starts with the hour, so the whole time can be typed at once.
            if (wasFocused) Edit(() => entry.MoveTo(e.X >= Body.Left + Body.Width / 2));
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Left || keyData == Keys.Right || keyData == Keys.Up || keyData == Keys.Down || base.IsInputKey(keyData);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.Escape || entry.Time == time) return base.ProcessCmdKey(ref msg, keyData);
            StartOver(); // the next Escape closes the popup
            return true;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter) Save();
            else if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Back) Edit(() => entry.MoveTo(false));
            else if (e.KeyCode == Keys.Right) Edit(() => entry.MoveTo(true));
            else if (e.KeyCode == Keys.Up) Edit(() => entry.Step(1));
            else if (e.KeyCode == Keys.Down) Edit(() => entry.Step(-1));
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            bool isComplete = false;
            if (e.KeyChar >= '0' && e.KeyChar <= '9') Edit(() => isComplete = entry.Type(e.KeyChar - '0'));
            else if (e.KeyChar == ':' || e.KeyChar == '.') Edit(() => entry.MoveTo(true));
            if (isComplete) Save();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            StartOver();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Save();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Save(); // a popup can close before the focus has left
            base.OnHandleDestroyed(e);
        }

        private void Edit(Action change)
        {
            change();
            ShowTime();
        }

        private void StartOver()
        {
            Edit(() => entry = new TimeEntry(time));
        }

        private void Save()
        {
            if (entry.Time == time) return;
            time = entry.Time;
            TimeChanged(time);
        }

        private void ShowTime()
        {
            Text = entry.Time.ToString(@"hh\:mm"); // for screen readers
            Invalidate();
        }

        private Rectangle PartArea(bool minutes)
        {
            int width = TextLine.MeasureWidth("00", Font) + 2 * Theme.Px(PartPadding), height = Theme.Px(PartHeight);
            int gap = TextLine.MeasureWidth(Separator, Font) + Theme.Px(PartPadding), left = Body.Left + (Body.Width - 2 * width - gap) / 2;
            return new Rectangle(minutes ? left + width + gap : left, Body.Top + (Body.Height - height) / 2, width, height);
        }

        private void DrawPart(Graphics graphics, Rectangle area, int number, bool isSelected)
        {
            if (isSelected) Shapes.FillRounded(graphics, Theme.Colors.Text, area, Theme.Px(PartRadius));
            DrawText(graphics, number.ToString("00"), area, isSelected ? Theme.Colors.Popup : TextColor);
        }

        private void DrawText(Graphics graphics, string text, Rectangle area, Color color)
        {
            TextRenderer.DrawText(graphics, text, Font, area, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
