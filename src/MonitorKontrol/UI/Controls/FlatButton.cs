using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    internal class FlatButton : FlatControl
    {
        protected const int CornerRadius = 6;

        /// <summary>The main action on the screen.</summary>
        public bool IsPrimary { get; set; }

        /// <summary>Lies on a popup, which needs a lighter button to stand out.</summary>
        public bool IsOnPopup { get; set; }

        protected override void Draw(Graphics graphics)
        {
            Shapes.FillRounded(graphics, FillColor(), Body, Theme.Px(CornerRadius));
            if (ShowsFocus) Shapes.FocusRing(graphics, Body, Theme.Px(CornerRadius));
            Color textColor = IsPrimary && Enabled ? Theme.Colors.Window : TextColor;
            TextRenderer.DrawText(graphics, Text, IsPrimary ? Fonts.Strong : Font, Body, textColor, CenteredText);
        }

        private Color FillColor()
        {
            if (IsPrimary && Enabled)
            {
                if (IsPressed) return Theme.Colors.PrimaryPressed;
                return IsHovered ? Theme.Colors.PrimaryHover : Theme.Colors.Text;
            }
            bool isAtRest = !IsHovered && !IsPressed;
            if (IsOnPopup && isAtRest) return Theme.Colors == Palette.Dark ? Theme.Colors.SelectedTab : Theme.Colors.Surface;
            return SurfaceColor;
        }
    }
}
