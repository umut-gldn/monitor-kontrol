using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>A saved brightness. Outlined while the monitor is at that brightness.</summary>
    internal sealed class PresetButton : FlatControl
    {
        private const int CornerRadius = 6;

        private bool isActive;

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
            float radius = Theme.Px(CornerRadius);
            Shapes.FillRounded(graphics, SurfaceColor, Body, radius);
            if (IsActive) Shapes.OutlineRounded(graphics, TextColor, Body, radius, 1.5f * Theme.Scale);
            if (ShowsFocus) Shapes.FocusRing(graphics, Body, radius);
            TextRenderer.DrawText(graphics, Text, IsActive ? Fonts.Strong : Fonts.Body, Body, TextColor, CenteredText);
        }
    }
}
