using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;
using MonitorKontrol.UI.Windows;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>Opens a popup next to the anchor, which is in screen coordinates.</summary>
    internal delegate Form PopupOpener(Rectangle anchor, Form owner);

    /// <summary>Opens a list or another popup next to itself. Derived classes decide how the closed picker looks.</summary>
    internal abstract class Picker : FlatControl
    {
        protected const int CornerRadius = 6;
        protected const int SidePadding = 12;

        private const int ClosingClickMs = 100;

        private readonly PopupOpener openPopup;
        private int closedAtTick = Environment.TickCount - ClosingClickMs;
        private bool isClosingClick;

        protected Picker(Func<IEnumerable<PickerOption>> loadOptions) : this((anchor, owner) =>
        {
            var list = new OptionList(loadOptions());
            list.ShowNextTo(anchor, owner);
            return list;
        })
        {
        }

        protected Picker(PopupOpener openPopup)
        {
            this.openPopup = openPopup;
            AccessibleRole = AccessibleRole.ComboBox;
        }

        protected bool IsOpen { get; private set; }

        protected override void Draw(Graphics graphics)
        {
            Shapes.FillRounded(graphics, SurfaceColor, Body, Theme.Px(CornerRadius));
            if (ShowsFocus || IsOpen) Shapes.FocusRing(graphics, Body, Theme.Px(CornerRadius));
            float size = Icons.Size * Theme.Scale;
            Icons.Chevron(graphics, Enabled ? Theme.Colors.SecondaryText : Theme.Colors.Disabled,
                new PointF(Body.Right - Theme.Px(SidePadding) - size, Body.Top + (Body.Height - size) / 2));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            // Pressing the picker while its popup is open closes the popup: do not open it again.
            isClosingClick = unchecked(Environment.TickCount - closedAtTick) < ClosingClickMs;
            base.OnMouseDown(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            isClosingClick = false;
            base.OnKeyDown(e);
        }

        protected override void OnActivated()
        {
            if (isClosingClick) return;
            IsOpen = true;
            Invalidate();
            openPopup(ScreenArea, FindForm()).FormClosed += (sender, e) =>
            {
                closedAtTick = Environment.TickCount;
                IsOpen = false;
                Invalidate();
            };
        }
    }
}
