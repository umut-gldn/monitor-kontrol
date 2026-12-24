using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>The monitor's name as a picker, shown when there are several monitors.</summary>
    internal sealed class TitlePicker : Picker
    {
        public TitlePicker(string accessibleName, string selectedText, Func<IEnumerable<PickerOption>> loadOptions) : base(loadOptions)
        {
            AccessibleName = accessibleName;
            Text = selectedText;
            Font = Fonts.Title;
        }

        /// <summary>The width in design units that fits the name.</summary>
        public int PreferredBodyWidth
        {
            get
            {
                float textWidth = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width / Theme.Scale;
                return 3 * SidePadding - 2 + Icons.Size + (int)Math.Ceiling(textWidth);
            }
        }

        protected override void Draw(Graphics graphics)
        {
            base.Draw(graphics);
            int padding = Theme.Px(SidePadding);
            var textArea = Rectangle.FromLTRB(Body.Left + padding, Body.Top, Body.Right - padding - Theme.Px(Icons.Size + 8), Body.Bottom);
            TextRenderer.DrawText(graphics, Text, Font, textArea, TextColor, LeftText);
        }
    }
}
