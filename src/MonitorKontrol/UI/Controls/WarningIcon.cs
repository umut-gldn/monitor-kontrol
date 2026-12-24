using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    internal sealed class WarningIcon : Control
    {
        public WarningIcon()
        {
            SetStyle(ControlStyles.Selectable, false);
            BackColor = Theme.Colors.Window;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Icons.Warning(e.Graphics, Theme.Colors.Error, PointF.Empty);
        }
    }
}
