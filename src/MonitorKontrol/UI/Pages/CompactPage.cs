using System.Drawing;
using System.Linq;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;

namespace MonitorKontrol.UI.Pages
{
    /// <summary>The content of the small window: only the brightness.</summary>
    internal sealed class CompactPage : Page
    {
        public static readonly Size WindowSize = new Size(208, 36);

        // Leaves the window's border free.
        private static readonly Rectangle Area = new Rectangle(1, 1, WindowSize.Width - 2, WindowSize.Height - 2);

        private readonly MonitorController controller;

        public CompactPage(MonitorController controller, MonitorEditor editor) : base(PageKind.Display, Texts.DisplayTab, Area)
        {
            this.controller = controller;
            var brightness = FeatureCatalog.Get(VcpCode.Brightness);
            controller.TryGetValue(brightness.Code, out var known);

            string message = null;
            if (controller.Status == ConnectionStatus.Searching) message = Texts.Searching;
            else if (!controller.IsSupported(brightness)) message = Texts.NotResponding;

            // With several monitors, says which ones the bar changes.
            string changed = editor.SharesBrightness ? string.Join(" + ", controller.Monitors.Select(monitor => monitor.Name)) : controller.ActiveMonitor?.Name;
            string hint = controller.Monitors.Count > 1 ? $"{changed}\n{Texts.MoveHint}" : Texts.MoveHint;
            Bar = new BrightnessBar(known.Maximum, message, hint);
            Bar.ValueChangedByUser += (value, continuesDrag) => editor.SetValue(brightness, value, continuesDrag);
            Add(Bar, Area.Left, Area.Top, Area.Width, Area.Height);
            RefreshValues();
        }

        public BrightnessBar Bar { get; }

        public override void RefreshValues()
        {
            if (controller.TryGetValue(VcpCode.Brightness, out var value)) Bar.Value = value.Current;
        }
    }
}
