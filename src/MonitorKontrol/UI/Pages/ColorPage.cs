using System.Drawing;
using System.Linq;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Pages
{
    /// <summary>Color temperature, picture mode, sharpness and the color channels.</summary>
    internal sealed class ColorPage : FeaturePage
    {
        private const int SliderLeft = 102;

        public ColorPage(MonitorController controller, MonitorEditor editor) : base(PageKind.Color, Texts.ColorTab, controller, editor)
        {
            var features = FeatureCatalog.In(FeatureGroup.Color).Where(controller.IsSupported).ToList();
            foreach (var feature in features.Where(f => f.IsChoice)) AddChoice(feature, option => editor.SetOption(feature, option));
            if (features.Any(f => f.IsChoice)) NextTop += 6;
            foreach (var feature in features.Where(f => !f.IsChoice)) AddSliderRow(feature, FillFor(feature.Code), SliderLeft);
        }

        private static Color FillFor(byte code)
        {
            switch (code)
            {
                case VcpCode.RedGain: return Theme.Colors.Red;
                case VcpCode.GreenGain: return Theme.Colors.Green;
                case VcpCode.BlueGain: return Theme.Colors.Blue;
                default: return Theme.Colors.SecondaryText;
            }
        }
    }
}
