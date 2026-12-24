using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>
    /// Base for the app's own controls: flicker-free painting, mouse states and keyboard use. The control is a
    /// little larger than its visible body, so there is room for the focus ring around it.
    /// </summary>
    internal abstract class FlatControl : Control
    {
        protected const TextFormatFlags LeftText = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        protected const TextFormatFlags RightText = TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        protected const TextFormatFlags CenteredText = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

        protected FlatControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.StandardDoubleClick, false); // two quick clicks are two clicks
            BackColor = Theme.Colors.Window;
            Font = Fonts.Body;
            Cursor = Cursors.Hand;
        }

        /// <summary>Space around the body in design units.</summary>
        protected virtual int Outset => 4;

        protected Rectangle Body
        {
            get
            {
                int outset = Theme.Px(Outset);
                return Rectangle.Inflate(ClientRectangle, -outset, -outset);
            }
        }

        /// <summary>The visible part in screen coordinates.</summary>
        public Rectangle ScreenArea => RectangleToScreen(Body);

        protected bool IsHovered { get; private set; }
        protected bool IsPressed { get; private set; }

        /// <summary>Focus is only shown to people who use the keyboard.</summary>
        protected bool ShowsFocus => Focused && ShowFocusCues;

        protected Color TextColor => Enabled ? Theme.Colors.Text : Theme.Colors.Disabled;

        protected Color SurfaceColor
        {
            get
            {
                if (!Enabled) return Theme.Colors.Surface;
                if (IsPressed) return Theme.Colors.SurfacePressed;
                return IsHovered ? Theme.Colors.SurfaceHover : Theme.Colors.Surface;
            }
        }

        /// <summary>Places the visible body. Both arguments are in design units.</summary>
        public void Place(Rectangle body, Point parentOrigin)
        {
            Bounds = Rectangle.Inflate(ToPixels(body, parentOrigin), Theme.Px(Outset), Theme.Px(Outset));
        }

        /// <summary>Rounds the edges rather than the size, so neighbors stay aligned at every scale.</summary>
        public static Rectangle ToPixels(Rectangle area, Point parentOrigin)
        {
            int x = Theme.Px(parentOrigin.X), y = Theme.Px(parentOrigin.Y);
            return Rectangle.FromLTRB(Theme.Px(area.Left) - x, Theme.Px(area.Top) - y, Theme.Px(area.Right) - x, Theme.Px(area.Bottom) - y);
        }

        protected abstract void Draw(Graphics graphics);

        /// <summary>The control was clicked with the left button, or Enter or Space was pressed on it.</summary>
        protected virtual void OnActivated()
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half; // shapes start exactly on pixel edges
            Draw(e.Graphics);
        }

        protected override void OnClick(EventArgs e)
        {
            if (e is MouseEventArgs mouse && mouse.Button != MouseButtons.Left) return;
            base.OnClick(e);
            OnActivated();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            IsPressed = e.Button == MouseButtons.Left;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            IsPressed = false;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            IsHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            IsHovered = false;
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) OnClick(EventArgs.Empty);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            IsPressed = false;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }
    }
}
