using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Pages
{
    internal enum PageKind
    {
        Display,
        Color,
        Settings
    }

    /// <summary>
    /// The content of one tab. Positions are in design units measured from the window's corner, so they match
    /// the design. NextTop is where the next control goes.
    /// </summary>
    internal abstract class Page : Panel
    {
        protected const int ContentLeft = 16;
        protected const int ContentWidth = 308;

        private const int FirstTop = 106;
        private const int PickerHeight = 36;
        private const int PickerGap = 8;

        // Leaves the window's border free and has room for focus rings.
        private static readonly Rectangle AreaUnderTabs = new Rectangle(8, 97, 324, 322);

        private readonly ToolTip hints = new ToolTip();
        private readonly Rectangle area;

        protected Page(PageKind kind, string title) : this(kind, title, AreaUnderTabs)
        {
        }

        protected Page(PageKind kind, string title, Rectangle area)
        {
            this.area = area;
            Kind = kind;
            Title = title;
            BackColor = Theme.Colors.Window;
            Bounds = FlatControl.ToPixels(area, Point.Empty);
        }

        public PageKind Kind { get; }
        public string Title { get; }

        /// <summary>Where the lowest control ends, in pixels from the top of the window.</summary>
        public int ContentBottom => Top + Controls.Cast<Control>().Max(control => control.Bottom);

        protected int NextTop { get; set; } = FirstTop;

        /// <summary>Updates the controls after values change elsewhere, such as with the shortcut.</summary>
        public virtual void RefreshValues()
        {
        }

        protected void Add(FlatControl control, int left, int top, int width, int height)
        {
            control.Place(new Rectangle(left, top, width, height), area.Location);
            Controls.Add(control);
        }

        protected void AddLine(Control line, int left, int top, int width, int height)
        {
            line.Bounds = FlatControl.ToPixels(new Rectangle(left, top, width, height), area.Location);
            Controls.Add(line);
        }

        protected void AddPicker(FieldPicker picker)
        {
            Add(picker, ContentLeft, NextTop, ContentWidth, PickerHeight);
            NextTop += PickerHeight + PickerGap;
        }

        /// <summary>Adds text over as many lines as it needs.</summary>
        protected void AddText(string text, Font font, Color color, int left, int gapBelow)
        {
            int width = ContentLeft + ContentWidth - left;
            int height = (int)System.Math.Ceiling(TextLine.MeasureHeight(text, font, Theme.Px(width)) / Theme.Scale);
            AddLine(new TextLine(text, font, color) { Wraps = true }, left, NextTop, width, height);
            NextTop += height + gapBelow;
        }

        protected void SetHint(Control control, string text)
        {
            hints.SetToolTip(control, text);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) hints.Dispose();
            base.Dispose(disposing);
        }
    }
}
