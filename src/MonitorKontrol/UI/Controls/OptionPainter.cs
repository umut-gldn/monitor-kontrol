using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    internal enum RowState
    {
        Normal,
        Hovered,
        KeyboardSelected
    }

    /// <summary>Draws one row of a list.</summary>
    internal static class OptionPainter
    {
        public const int RowHeight = 32;
        public const int ListPadding = 4;

        /// <summary>Where the text starts in a list with ticks.</summary>
        public const int TextStartAfterTick = 32;

        /// <summary>Where the text starts in a list without ticks, such as the tray menu.</summary>
        public const int TextStart = 12;

        private const int RowRadius = 4;
        private const int TickStart = 10;

        public static void Draw(Graphics graphics, Rectangle row, string text, int textStart, bool isSelected, RowState state)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            if (state == RowState.Hovered) Shapes.FillRounded(graphics, Theme.Colors.PopupHover, row, Theme.Px(RowRadius));
            if (state == RowState.KeyboardSelected) Shapes.OutlineRounded(graphics, Theme.Colors.Text, row, Theme.Px(RowRadius), 2 * Theme.Scale);

            if (isSelected) Icons.Tick(graphics, Theme.Colors.Text, new PointF(row.X + Theme.Px(TickStart), row.Y + (row.Height - Icons.Size * Theme.Scale) / 2));
            var textArea = Rectangle.FromLTRB(row.Left + Theme.Px(textStart), row.Top, row.Right - Theme.Px(ListPadding), row.Bottom);
            TextRenderer.DrawText(graphics, text, isSelected ? Fonts.Strong : Fonts.Body, textArea, Theme.Colors.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
