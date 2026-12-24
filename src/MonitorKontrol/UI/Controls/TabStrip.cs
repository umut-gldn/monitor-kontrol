using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    internal sealed class TabStrip : FlatControl
    {
        private const int StripRadius = 8;
        private const int TabRadius = 6;
        private const int Inset = 3;
        private const int Gap = 2;

        private readonly IList<string> names;
        private int hoveredIndex = -1;

        public TabStrip(IList<string> names, int selectedIndex)
        {
            this.names = names;
            SelectedIndex = selectedIndex;
            AccessibleRole = AccessibleRole.PageTabList;
            AccessibleName = names[selectedIndex];
        }

        public event Action<int> Selected = delegate { };

        public int SelectedIndex { get; private set; }

        protected override void Draw(Graphics graphics)
        {
            Shapes.FillRounded(graphics, Theme.Colors.Surface, Body, Theme.Px(StripRadius));
            for (int i = 0; i < names.Count; i++) DrawTab(graphics, i);
            if (ShowsFocus) Shapes.FocusRing(graphics, Body, Theme.Px(StripRadius));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int index = IndexAt(e.Location);
            if (e.Button == MouseButtons.Left && index >= 0) Select(index);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int index = IndexAt(e.Location);
            if (index == hoveredIndex) return;
            hoveredIndex = index;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoveredIndex = -1;
            base.OnMouseLeave(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left && SelectedIndex > 0) Select(SelectedIndex - 1);
            if (e.KeyCode == Keys.Right && SelectedIndex < names.Count - 1) Select(SelectedIndex + 1);
        }

        private void DrawTab(Graphics graphics, int index)
        {
            var area = TabArea(index);
            bool isSelected = index == SelectedIndex, isHovered = index == hoveredIndex;
            if (isSelected) Shapes.FillRounded(graphics, Theme.Colors.SelectedTab, area, Theme.Px(TabRadius));
            else if (isHovered) Shapes.FillRounded(graphics, SurfaceColor, area, Theme.Px(TabRadius));

            Color color = isSelected || isHovered ? Theme.Colors.Text : Theme.Colors.SecondaryText;
            TextRenderer.DrawText(graphics, names[index], isSelected ? Fonts.SmallStrong : Fonts.Small, Rectangle.Round(area), color, CenteredText);
        }

        private RectangleF TabArea(int index)
        {
            float inset = Theme.Px(Inset), gap = Theme.Px(Gap);
            float width = (Body.Width - 2 * inset - (names.Count - 1) * gap) / names.Count;
            return new RectangleF(Body.Left + inset + index * (width + gap), Body.Top + inset, width, Body.Height - 2 * inset);
        }

        private int IndexAt(Point location)
        {
            for (int i = 0; i < names.Count; i++)
                if (TabArea(i).Contains(location)) return i;
            return -1;
        }

        private void Select(int index)
        {
            if (index == SelectedIndex) return;
            SelectedIndex = index;
            AccessibleName = names[index];
            Invalidate();
            Selected(index);
        }
    }
}
