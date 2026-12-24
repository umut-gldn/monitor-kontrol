using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>A full-width picker with the setting's name on the left and the chosen option on the right.</summary>
    internal sealed class FieldPicker : Picker
    {
        private const int TextGap = 10;

        private readonly string label;

        public FieldPicker(string label, string selectedText, Func<IEnumerable<PickerOption>> loadOptions) : base(loadOptions)
        {
            this.label = label;
            AccessibleName = label;
            Text = selectedText;
        }

        public FieldPicker(string label, string selectedText, PopupOpener openPopup) : base(openPopup)
        {
            this.label = label;
            AccessibleName = label;
            Text = selectedText;
        }

        protected override void Draw(Graphics graphics)
        {
            base.Draw(graphics);
            int padding = Theme.Px(SidePadding);
            int labelWidth = TextRenderer.MeasureText(label, Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            var labelArea = new Rectangle(Body.Left + padding, Body.Top, labelWidth, Body.Height);
            var valueArea = Rectangle.FromLTRB(labelArea.Right + Theme.Px(TextGap), Body.Top, Body.Right - padding - Theme.Px(Icons.Size + TextGap), Body.Bottom);
            TextRenderer.DrawText(graphics, label, Font, labelArea, Enabled ? Theme.Colors.SecondaryText : Theme.Colors.Disabled, LeftText & ~TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(graphics, Text, Font, valueArea, TextColor, RightText);
        }
    }
}
