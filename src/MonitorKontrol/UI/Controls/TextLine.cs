using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>Plain text. Unlike Label, it adds no margin, so it lines up with the other controls.</summary>
    internal sealed class TextLine : Control
    {
        private readonly TextFormatFlags flags;

        public TextLine(string text, Font font, Color color, TextFormatFlags alignment = TextFormatFlags.Left)
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.Selectable, false);
            flags = alignment | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            BackColor = Theme.Colors.Window;
            ForeColor = color;
            Font = font;
            Text = text;
        }

        /// <summary>true: continues on the next line. false: one line, shortened with "…" when it does not fit.</summary>
        public bool Wraps { get; set; }

        /// <summary>The width in pixels on one line.</summary>
        public static int MeasureWidth(string text, Font font)
        {
            return TextRenderer.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
        }

        /// <summary>The height in pixels when wrapped to this width.</summary>
        public static int MeasureHeight(string text, Font font, int width)
        {
            return TextRenderer.MeasureText(text, font, new Size(width, 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Height;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var layout = Wraps ? TextFormatFlags.WordBreak : TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor, flags | layout);
        }

        protected override void OnTextChanged(System.EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }
    }
}
