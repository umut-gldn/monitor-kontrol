using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>A small window over the main one. Closes on Escape or a click elsewhere. A popup can open another one.</summary>
    internal abstract class Popup : RoundedForm
    {
        private const int ToolWindowStyle = 0x00000080;

        private const int Gap = 4;

        private bool isClosing;

        protected Popup()
        {
            ShowInTaskbar = false;
            KeyPreview = true;
            BackColor = Theme.Colors.Popup;
        }

        protected override Color BorderColor => Theme.Colors.PopupBorder;

        protected override CreateParams CreateParams
        {
            get
            {
                var parameters = base.CreateParams;
                parameters.ExStyle |= ToolWindowStyle; // keeps it out of Alt+Tab
                return parameters;
            }
        }

        protected void ShowOver(Form owner, Rectangle bounds)
        {
            Bounds = bounds;
            TopMost = owner.TopMost;
            Show(owner);
            Activate(); // the keyboard belongs to the popup, even right after another one closed
        }

        /// <summary>Opens below the anchor, or above it when there is no room below.</summary>
        protected void ShowNextTo(Form owner, Rectangle anchor, Size size)
        {
            ShowOver(owner, AreaNextTo(anchor, size));
        }

        protected static Rectangle AreaNextTo(Rectangle anchor, Size size)
        {
            int gap = Theme.Px(Gap), below = anchor.Bottom + gap, above = anchor.Top - gap - size.Height;
            var screen = Screen.FromRectangle(anchor).WorkingArea;
            int top = below + size.Height <= screen.Bottom ? below : above;
            return new Rectangle(WindowPlacement.KeepInside(screen, size, new Point(anchor.Left, top)), size);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape) Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isClosing = true;
            // Otherwise Windows may bring another program to the front when this window goes away.
            if (ActiveForm == this) Owner?.Activate();
            base.OnFormClosing(e);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (isClosing || OwnedForms.Length > 0) return;
            var parent = Owner as Popup;
            Close();
            parent?.BeginInvoke(new Action(parent.CloseUnlessInUse)); // when Windows has activated what was clicked
        }

        // The click that closed the popup opened by this one can be on this one, or outside both.
        private void CloseUnlessInUse()
        {
            if (!isClosing && !IsDisposed && ActiveForm != this) Close();
        }
    }
}
