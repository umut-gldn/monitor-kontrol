using System.Collections.Generic;
using System.Linq;
using MonitorKontrol.Services;

namespace MonitorKontrol.Monitors
{
    /// <summary>Says which settings this monitor keeps to its own buttons, so people don't look for them.</summary>
    public static class MissingFeatures
    {
        /// <returns>One sentence, or null if nothing is missing.</returns>
        public static string Describe(MonitorController controller)
        {
            if (!controller.KnowsWhatIsSupported) return null;

            var missing = new List<string>();
            if (!Supports(controller, VcpCode.Volume)) missing.Add(Texts.MissingVolume);
            if (!Supports(controller, VcpCode.InputSource)) missing.Add(Texts.MissingInput);
            if (!FeatureCatalog.In(FeatureGroup.Color).Any(controller.IsSupported)) missing.Add(Texts.MissingColor);

            if (missing.Count == 0) return null;
            if (missing.Count == 1) return string.Format(Texts.MissingOne, missing[0]);
            string list = string.Join(", ", missing.Take(missing.Count - 1)) + Texts.ListEnd + missing.Last();
            return string.Format(Texts.MissingSeveral, list);
        }

        private static bool Supports(MonitorController controller, byte code)
        {
            return controller.IsSupported(FeatureCatalog.Get(code));
        }
    }
}
