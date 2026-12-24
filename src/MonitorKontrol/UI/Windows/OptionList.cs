using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>The list a picker opens, and the menu of the tray icon.</summary>
    internal sealed class OptionList : Popup
    {
        private const int None = -1;
        private const int MenuWidth = 172;

        private readonly IList<PickerOption> options;
        private readonly int textStart;
        private int highlighted = None;
        private bool usesKeyboard;

        public OptionList(IEnumerable<PickerOption> options)
        {
            this.options = options.ToList();
            textStart = this.options.Any(o => o.IsSelected) ? OptionPainter.TextStartAfterTick : OptionPainter.TextStart;
            Cursor = Cursors.Hand;
        }

        /// <summary>Opens below the anchor, or above it when there is no room below.</summary>
        public void ShowNextTo(Rectangle anchor, Form owner)
        {
            int width = Math.Max(anchor.Width, WidestRow());
            ShowNextTo(owner, anchor, new Size(width, ListHeight()));
        }

        /// <summary>Opens as a menu with a corner at the mouse, on the side where there is room.</summary>
        public void ShowAt(Point mouse)
        {
            var area = Screen.FromPoint(mouse).WorkingArea;
            var size = new Size(Math.Max(Theme.Px(MenuWidth), WidestRow()), ListHeight());
            int left = mouse.X + size.Width <= area.Right ? mouse.X : mouse.X - size.Width;
            int top = mouse.Y + size.Height <= area.Bottom ? mouse.Y : mouse.Y - size.Height;
            Bounds = new Rectangle(new Point(left, top), size);
            TopMost = true;
            Show();
            Activate(); // so that a click elsewhere closes it
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var highlight = usesKeyboard ? RowState.KeyboardSelected : RowState.Hovered;
            for (int i = 0; i < options.Count; i++)
                OptionPainter.Draw(e.Graphics, RowArea(i), options[i].Text, textStart, options[i].IsSelected, i == highlighted ? highlight : RowState.Normal);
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
            int current = highlighted == None ? Math.Max(0, options.ToList().FindIndex(o => o.IsSelected)) : highlighted;
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) Choose(highlighted);
            else if (e.KeyCode == Keys.Down) Highlight(Math.Min(current + 1, options.Count - 1), true);
            else if (e.KeyCode == Keys.Up) Highlight(Math.Max(current - 1, 0), true);
        }

        private int WidestRow()
        {
            int widestText = options.Max(o => TextRenderer.MeasureText(o.Text, Fonts.Strong, Size.Empty, TextFormatFlags.NoPadding).Width);
            return widestText + Theme.Px(textStart + 4 * OptionPainter.ListPadding);
        }

        private int ListHeight()
        {
            return options.Count * Theme.Px(OptionPainter.RowHeight) + 2 * Theme.Px(OptionPainter.ListPadding);
        }

        private void Choose(int index)
        {
            if (index == None) return;
            Close(); // first, because choosing can open another popup
            options[index].Select();
        }

        private void Highlight(int index, bool byKeyboard)
        {
            if (index == highlighted && byKeyboard == usesKeyboard) return;
            highlighted = index;
            usesKeyboard = byKeyboard;
            Invalidate();
        }

        private int IndexAt(Point location)
        {
            for (int i = 0; i < options.Count; i++)
                if (RowArea(i).Contains(location)) return i;
            return None;
        }

        private Rectangle RowArea(int index)
        {
            int padding = Theme.Px(OptionPainter.ListPadding), height = Theme.Px(OptionPainter.RowHeight);
            return new Rectangle(padding, padding + index * height, Width - 2 * padding, height);
        }
    }
}
