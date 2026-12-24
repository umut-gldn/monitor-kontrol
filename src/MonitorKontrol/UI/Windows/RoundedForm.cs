using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>
    /// A window without a title bar, with a shadow and a thin border. Windows 11 rounds its corners;
    /// older versions keep them square.
    /// </summary>
    internal abstract class RoundedForm : Form
    {
        private const int DropShadowStyle = 0x20000;
        private const int CornerPreferenceAttribute = 33;
        private const int BorderColorAttribute = 34;
        private const int RoundCorners = 2;

        private bool hasSystemBorder;

        protected RoundedForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected abstract Color BorderColor { get; }

        protected override CreateParams CreateParams
        {
            get
            {
                var parameters = base.CreateParams;
                parameters.ClassStyle |= DropShadowStyle;
                return parameters;
            }
        }

        /// <summary>Call again after the theme changes.</summary>
        protected void ApplyBorder()
        {
            int corners = RoundCorners, color = ColorTranslator.ToWin32(BorderColor);
            hasSystemBorder = DwmSetWindowAttribute(Handle, CornerPreferenceAttribute, ref corners, sizeof(int)) == 0 &&
                              DwmSetWindowAttribute(Handle, BorderColorAttribute, ref color, sizeof(int)) == 0;
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyBorder();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (hasSystemBorder) return;
            using (var pen = new Pen(BorderColor)) e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
    }
}
