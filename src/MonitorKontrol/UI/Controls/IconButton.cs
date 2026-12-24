using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>A button with an icon, and a short text after it when Text is set.</summary>
    internal sealed class IconButton : FlatControl
    {
        private const int CornerRadius = 6;
        private const int SidePadding = 10;
        private const int TextGap = 6;

        private readonly IconPainter icon;

        public IconButton(IconPainter icon, string accessibleName)
        {
            this.icon = icon;
            AccessibleName = accessibleName;
            AccessibleRole = AccessibleRole.PushButton;
            Font = Fonts.Small;
        }

        /// <summary>Shows only the icon until the mouse is over it.</summary>
        public bool IsQuiet { get; set; }

        /// <summary>The width in design units that fits the icon and the text.</summary>
        public int PreferredBodyWidth
        {
            get
            {
                float textWidth = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width / Theme.Scale;
                return 2 * SidePadding + Icons.Size + TextGap + (int)System.Math.Ceiling(textWidth);
            }
        }

        protected override void Draw(Graphics graphics)
        {
            bool isAtRest = !IsHovered && !IsPressed;
            if (!IsQuiet || !isAtRest) Shapes.FillRounded(graphics, SurfaceColor, Body, Theme.Px(CornerRadius));
            if (ShowsFocus) Shapes.FocusRing(graphics, Body, Theme.Px(CornerRadius));

            Color color = IsQuiet && isAtRest ? Theme.Colors.SecondaryText : TextColor;
            float iconSize = Icons.Size * Theme.Scale, y = Body.Top + (Body.Height - iconSize) / 2;
            if (Text.Length == 0)
            {
                icon(graphics, color, new PointF(Body.Left + (Body.Width - iconSize) / 2, y));
                return;
            }
            icon(graphics, color, new PointF(Body.Left + Theme.Px(SidePadding), y));
            var textArea = Rectangle.FromLTRB(Body.Left + Theme.Px(SidePadding + Icons.Size + TextGap), Body.Top, Body.Right, Body.Bottom);
            TextRenderer.DrawText(graphics, Text, Font, textArea, color, LeftText & ~TextFormatFlags.EndEllipsis);
        }
    }
}
