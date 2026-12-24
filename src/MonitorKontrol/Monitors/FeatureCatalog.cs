using System.Collections.Generic;
using System.Linq;
using MonitorKontrol.Services;

namespace MonitorKontrol.Monitors
{
    /// <summary>Every setting the app knows, in display order. To support a new one, add it here.</summary>
    public static class FeatureCatalog
    {
        public static readonly IList<MonitorFeature> All = new[]
        {
            new MonitorFeature(VcpCode.Brightness, FeatureGroup.Display, Texts.Brightness),
            new MonitorFeature(VcpCode.Contrast, FeatureGroup.Display, Texts.Contrast),
            new MonitorFeature(VcpCode.Volume, FeatureGroup.Display, Texts.Volume),
            new MonitorFeature(VcpCode.InputSource, FeatureGroup.Display, Texts.Input, new Dictionary<byte, LocalizedText>
            {
                { 0x01, new LocalizedText("VGA") },
                { 0x03, new LocalizedText("DVI") },
                { 0x0F, new LocalizedText("DisplayPort 1") },
                { 0x10, new LocalizedText("DisplayPort 2") },
                { 0x11, new LocalizedText("HDMI 1") },
                { 0x12, new LocalizedText("HDMI 2") }
            }),
            new MonitorFeature(VcpCode.ColorPreset, FeatureGroup.Color, Texts.ColorTemperature, new Dictionary<byte, LocalizedText>
            {
                { 0x01, new LocalizedText("sRGB") },
                { 0x02, new LocalizedText("Panelin kendi rengi", "Panel native") },
                { 0x03, new LocalizedText("4000 K") },
                { 0x04, new LocalizedText("5000 K") },
                { 0x05, new LocalizedText("6500 K") },
                { 0x06, new LocalizedText("7500 K") },
                { 0x07, new LocalizedText("8200 K") },
                { 0x08, new LocalizedText("9300 K") },
                { 0x09, new LocalizedText("10000 K") },
                { 0x0A, new LocalizedText("11500 K") },
                { 0x0B, new LocalizedText("Kullanıcı 1", "User 1") },
                { 0x0C, new LocalizedText("Kullanıcı 2", "User 2") },
                { 0x0D, new LocalizedText("Kullanıcı 3", "User 3") }
            }),
            new MonitorFeature(VcpCode.PictureMode, FeatureGroup.Color, Texts.PictureMode, new Dictionary<byte, LocalizedText>
            {
                { 0x00, new LocalizedText("Standart", "Standard") },
                { 0x01, new LocalizedText("Üretkenlik", "Productivity") },
                { 0x02, new LocalizedText("Karma", "Mixed") },
                { 0x03, new LocalizedText("Film", "Movie") },
                { 0x04, new LocalizedText("Kullanıcı", "User") },
                { 0x05, new LocalizedText("Oyun", "Game") },
                { 0x06, new LocalizedText("Spor", "Sports") },
                { 0x08, new LocalizedText("Standart 2", "Standard 2") }
            }),
            new MonitorFeature(VcpCode.Sharpness, FeatureGroup.Color, Texts.Sharpness),
            new MonitorFeature(VcpCode.RedGain, FeatureGroup.Color, Texts.Red),
            new MonitorFeature(VcpCode.GreenGain, FeatureGroup.Color, Texts.Green),
            new MonitorFeature(VcpCode.BlueGain, FeatureGroup.Color, Texts.Blue)
        };

        public static MonitorFeature Get(byte code)
        {
            return All.First(feature => feature.Code == code);
        }

        public static IEnumerable<MonitorFeature> In(FeatureGroup group)
        {
            return All.Where(feature => feature.Group == group);
        }
    }
}
