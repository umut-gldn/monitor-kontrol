using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>All half hours of the day at once, three hours in a row.</summary>
    internal sealed class TimeGrid : Popup
    {
        private const int None = -1;
        private const int StepMinutes = 30;
        private const int Count = 24 * 60 / StepMinutes;
        private const int Columns = 6;
        private const int CellWidth = 48;
        private const int CellHeight = 28;
        private const int GridPadding = 6;
        private const int CellRadius = 4;

        private readonly Action<TimeSpan> onChosen;
        private readonly int chosen;
        private int highlighted = None;
        private bool usesKeyboard;

        public TimeGrid(TimeSpan chosen, Action<TimeSpan> onChosen)
        {
            this.chosen = (int)chosen.TotalMinutes / StepMinutes;
            this.onChosen = onChosen;
            Cursor = Cursors.Hand;
        }

        /// <summary>Opens below the anchor, or above it when there is no room below.</summary>
        public void ShowNextTo(Rectangle anchor, Form owner)
        {
            var size = new Size(Columns * CellWidth + 2 * GridPadding, Count / Columns * CellHeight + 2 * GridPadding);
            ShowNextTo(owner, anchor, new Size(Theme.Px(size.Width), Theme.Px(size.Height)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            for (int i = 0; i < Count; i++) DrawCell(e.Graphics, i);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Highlight(IndexAt(e.Location), false);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left) Choose(IndexAt(e.Location));
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) Choose(highlighted);
            else if (e.KeyCode == Keys.Left) MoveHighlight(-1);
            else if (e.KeyCode == Keys.Right) MoveHighlight(1);
            else if (e.KeyCode == Keys.Up) MoveHighlight(-Columns);
            else if (e.KeyCode == Keys.Down) MoveHighlight(Columns);
        }

        private void DrawCell(Graphics graphics, int index)
        {
            var cell = CellArea(index);
            bool isChosen = index == chosen;
            if (isChosen) Shapes.FillRounded(graphics, Theme.Colors.Text, cell, Theme.Px(CellRadius));
            else if (index == highlighted && !usesKeyboard) Shapes.FillRounded(graphics, Theme.Colors.PopupHover, cell, Theme.Px(CellRadius));
            if (index == highlighted && usesKeyboard) Shapes.OutlineRounded(graphics, isChosen ? Theme.Colors.SecondaryText : Theme.Colors.Text, cell, Theme.Px(CellRadius), 2 * Theme.Scale);

            string text = TimeOf(index).ToString(TimePicker.TimeFormat);
            TextRenderer.DrawText(graphics, text, Fonts.Small, cell, isChosen ? Theme.Colors.Popup : Theme.Colors.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void MoveHighlight(int step)
        {
            int next = (highlighted == None ? chosen : highlighted) + step;
            if (next >= 0 && next < Count) Highlight(next, true);
        }

        private void Highlight(int index, bool byKeyboard)
        {
            if (index == highlighted && byKeyboard == usesKeyboard) return;
            highlighted = index;
            usesKeyboard = byKeyboard;
            Invalidate();
        }

        private void Choose(int index)
        {
            if (index == None) return;
            Close();
            onChosen(TimeOf(index));
        }

        private int IndexAt(Point location)
        {
            for (int i = 0; i < Count; i++)
                if (CellArea(i).Contains(location)) return i;
            return None;
        }

        private static TimeSpan TimeOf(int index)
        {
            return TimeSpan.FromMinutes(index * StepMinutes);
        }

        private static Rectangle CellArea(int index)
        {
            var area = new Rectangle(GridPadding + index % Columns * CellWidth, GridPadding + index / Columns * CellHeight, CellWidth, CellHeight);
            return FlatControl.ToPixels(area, Point.Empty);
        }
    }
}
