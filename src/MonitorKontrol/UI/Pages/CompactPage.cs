using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Pages
{
    /// <summary>The content of the small window: only the brightness.</summary>
    internal sealed class CompactPage : FeaturePage
    {
        // Leaves the window's border free.
        private static readonly Rectangle Area = new Rectangle(4, 2, 332, 56);

        public CompactPage(MonitorController controller, MonitorEditor editor)
            : base(PageKind.Display, Texts.DisplayTab, controller, editor, Area)
        {
            var brightness = FeatureCatalog.Get(VcpCode.Brightness);
            if (controller.Status != ConnectionStatus.Ready || !controller.IsSupported(brightness))
            {
                bool isSearching = controller.Status == ConnectionStatus.Searching;
                Grip = new TextLine(isSearching ? Texts.Searching : Texts.NotResponding, Fonts.Body, isSearching ? Theme.Colors.SecondaryText : Theme.Colors.Error);
                AddLine(Grip, ContentLeft, 14, 236, 32);
                return;
            }

            // Without a marker: there is no Undo button here to go with it.
            var slider = CreateSlider(brightness, SliderStyle.Medium(Theme.Colors.Brightness), showsMarker: false);
            if (controller.Monitors.Count > 1) SetHint(slider, controller.ActiveMonitor.Name);
            Add(slider, 12, 10, 196, 40);

            Grip = new TextLine("", Fonts.CompactValue, Theme.Colors.Text, TextFormatFlags.HorizontalCenter);
            KeepUpdated(() => Grip.Text = ValueOf(brightness).ToString());
            AddLine(Grip, 212, 14, 44, 32);
        }

        /// <summary>The text, which the user can also hold to move the window.</summary>
        public Control Grip { get; }
    }
}
