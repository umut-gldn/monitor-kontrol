using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    internal sealed class ToggleSwitch : FlatControl
    {
        private const int SwitchWidth = 40;
        private const int SwitchHeight = 20;
        private const int KnobSize = 11;

        private bool isOn;

        public ToggleSwitch(string label, bool isOn)
        {
            Text = label;
            AccessibleName = label;
            AccessibleRole = AccessibleRole.CheckButton;
            this.isOn = isOn;
        }

        public event Action<bool> Toggled = delegate { };

        public bool IsOn
        {
            get { return isOn; }
            set
            {
                isOn = value;
                Invalidate();
            }
        }

        protected override void Draw(Graphics graphics)
        {
            TextRenderer.DrawText(graphics, Text, Font, Body, TextColor, LeftText);

            int width = Theme.Px(SwitchWidth), height = Theme.Px(SwitchHeight);
            var area = new RectangleF(Body.Right - width, Body.Top + (Body.Height - height) / 2, width, height);
            float radius = height / 2f, knob = KnobSize * Theme.Scale, margin = (height - knob) / 2;
            if (isOn)
            {
                Shapes.FillRounded(graphics, OnColor(), area, radius);
                DrawKnob(graphics, Theme.Colors.Window, area.Right - margin - knob, area.Top + margin, knob);
            }
            else
            {
                if (IsHovered) Shapes.FillRounded(graphics, SurfaceColor, area, radius);
                Shapes.OutlineRounded(graphics, Theme.Colors.SwitchOutline, area, radius, 1.5f * Theme.Scale);
                DrawKnob(graphics, IsHovered || ShowsFocus ? Theme.Colors.Text : Theme.Colors.SwitchOutline, area.Left + margin, area.Top + margin, knob);
            }
            if (ShowsFocus) Shapes.FocusRing(graphics, area, radius);
        }

        protected override void OnActivated()
        {
            IsOn = !IsOn;
            Toggled(IsOn);
        }

        private Color OnColor()
        {
            if (IsPressed) return Theme.Colors.PrimaryPressed;
            return IsHovered ? Theme.Colors.PrimaryHover : Theme.Colors.Text;
        }

        private static void DrawKnob(Graphics graphics, Color color, float x, float y, float size)
        {
            using (var brush = new SolidBrush(color)) graphics.FillEllipse(brush, x, y, size, size);
        }
    }
}
