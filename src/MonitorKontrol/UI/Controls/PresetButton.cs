using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>A saved brightness. Outlined while the monitor is at that brightness.</summary>
    internal sealed class PresetButton : FlatControl
    {
        private const int TextGap = 4;

        private bool isActive;
        private int value;

        /// <summary>The brightness this button sets, shown after its name.</summary>
        public int Value
        {
            get { return value; }
            set
            {
                this.value = value;
                AccessibleName = $"{Text} {value}";
                Invalidate();
            }
        }

        public bool IsActive
        {
            get { return isActive; }
            set
            {
                if (isActive == value) return;
                isActive = value;
                Invalidate();
            }
        }

        protected override void Draw(Graphics graphics)
        {
            float radius = Body.Height / 2f;
            Shapes.FillRounded(graphics, SurfaceColor, Body, radius);
            if (IsActive) Shapes.OutlineRounded(graphics, TextColor, Body, radius, 1.5f * Theme.Scale);
            if (ShowsFocus) Shapes.FocusRing(graphics, Body, radius);
            DrawTexts(graphics, IsActive ? Fonts.SmallStrong : Fonts.Small);
        }

        // The name matters more than the number, so the number is a little fainter.
        private void DrawTexts(Graphics graphics, Font font)
        {
            string number = Value.ToString();
            int nameWidth = WidthOf(Text, font), gap = Theme.Px(TextGap);
            int left = Body.Left + (Body.Width - nameWidth - gap - WidthOf(number, font)) / 2;
            TextRenderer.DrawText(graphics, Text, font, Rectangle.FromLTRB(left, Body.Top, Body.Right, Body.Bottom), TextColor, LeftText);
            var numberArea = Rectangle.FromLTRB(left + nameWidth + gap, Body.Top, Body.Right, Body.Bottom);
            TextRenderer.DrawText(graphics, number, font, numberArea, IsActive ? TextColor : Theme.Colors.SecondaryText, LeftText);
        }

        private static int WidthOf(string text, Font font)
        {
            return TextRenderer.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPadding).Width;
        }
    }
}
