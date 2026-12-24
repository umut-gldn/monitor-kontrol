using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;
using MonitorKontrol.UI.Windows;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>A small button with a time of day, for use in popups. Opens a grid with all the times.</summary>
    internal sealed class TimePicker : Picker
    {
        public const string TimeFormat = @"hh\:mm";

        /// <param name="chosen">The time picked now.</param>
        public TimePicker(string accessibleName, Func<TimeSpan> chosen, Action<TimeSpan> onChosen) : base((anchor, owner) =>
        {
            var grid = new TimeGrid(chosen(), onChosen);
            grid.ShowNextTo(anchor, owner);
            return grid;
        })
        {
            AccessibleName = accessibleName;
            BackColor = Theme.Colors.Popup;
            Font = Fonts.Small;
        }

        protected override void Draw(Graphics graphics)
        {
            var surface = IsHovered || IsPressed ? Theme.Colors.Track : Theme.Colors.PopupHover;
            Shapes.FillRounded(graphics, surface, Body, Theme.Px(CornerRadius));
            if (ShowsFocus || IsOpen) Shapes.FocusRing(graphics, Body, Theme.Px(CornerRadius));
            TextRenderer.DrawText(graphics, Text, Font, Body, TextColor, CenteredText);
        }
    }
}
