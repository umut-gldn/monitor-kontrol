using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>Shows the new brightness for a moment after a shortcut. Never takes focus from a game or an editor.</summary>
    internal sealed class BrightnessToast : RoundedForm
    {
        private const int VisibleMs = 1300;
        private const int NoActivateStyle = 0x08000000;
        private const int TopMostStyle = 0x00000008;
        private const int ToolWindowStyle = 0x00000080;

        private const int BodyWidth = 240;
        private const int BodyHeight = 56;
        private const int SidePadding = 16;
        private const int BarTop = 34;
        private const int BarHeight = 8;
        private const int BarGap = 2;

        private readonly Timer hideTimer = new Timer { Interval = VisibleMs };
        private VcpValue brightness;
        private float scale = 1f;

        public BrightnessToast()
        {
            ShowInTaskbar = false;
            hideTimer.Tick += (sender, e) =>
            {
                hideTimer.Stop();
                Hide();
            };
        }

        protected override Color BorderColor => Theme.Colors.WindowBorder;
        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var parameters = base.CreateParams;
                parameters.ExStyle |= NoActivateStyle | TopMostStyle | ToolWindowStyle;
                return parameters;
            }
        }

        public void Display(VcpValue value, Rectangle screenArea)
        {
            brightness = value;
            scale = DisplayScaling.GetScale(new Point(screenArea.Left + screenArea.Width / 2, screenArea.Top + screenArea.Height / 2));
            BackColor = Theme.Colors.Window;
            Theme.WithScale(scale, () =>
            {
                Size = new Size(Theme.Px(BodyWidth), Theme.Px(BodyHeight));
                Location = new Point(screenArea.Left + (screenArea.Width - Width) / 2, screenArea.Bottom - Height - Theme.Px(48));
            });
            ApplyBorder();
            if (!Visible) Show();
            hideTimer.Stop();
            hideTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Theme.WithScale(scale, () => Draw(e.Graphics));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) hideTimer.Dispose();
            base.Dispose(disposing);
        }

        private void Draw(Graphics graphics)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;

            const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
            int padding = Theme.Px(SidePadding);
            var textArea = new Rectangle(padding, Theme.Px(10), Width - 2 * padding, Theme.Px(20));
            TextRenderer.DrawText(graphics, Texts.Brightness, Fonts.Body, textArea, Theme.Colors.Text, flags | TextFormatFlags.Left);
            TextRenderer.DrawText(graphics, brightness.Current.ToString(), Fonts.Strong, textArea, Theme.Colors.Text, flags | TextFormatFlags.Right);
            DrawBar(graphics, new RectangleF(padding, Theme.Px(BarTop), textArea.Width, Theme.Px(BarHeight)));
        }

        private void DrawBar(Graphics graphics, RectangleF bar)
        {
            float radius = bar.Height / 2, inner = Theme.Scale, gap = Theme.Px(BarGap);
            float split = bar.Left + bar.Width * brightness.Current / brightness.Maximum;
            bool isEmpty = brightness.Current == 0, isFull = brightness.Current == brightness.Maximum;
            var filled = RectangleF.FromLTRB(bar.Left, bar.Top, isFull ? bar.Right : split - gap / 2, bar.Bottom);
            var rest = RectangleF.FromLTRB(isEmpty ? bar.Left : split + gap / 2, bar.Top, bar.Right, bar.Bottom);
            if (!isEmpty) Shapes.FillRounded(graphics, Theme.Colors.Brightness, filled, radius, isFull ? radius : inner);
            if (!isFull) Shapes.FillRounded(graphics, Theme.Colors.Track, rest, isEmpty ? radius : inner, radius);
        }
    }
}
