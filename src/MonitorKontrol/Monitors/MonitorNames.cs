using System;
using System.Collections.Generic;
using System.Linq;

namespace MonitorKontrol.Monitors
{
    /// <summary>Names several monitors in little space.</summary>
    public static class MonitorNames
    {
        private const string Separator = " + ";

        /// <returns>The names, or the names without the brand if that is what fits, or null if neither fits.</returns>
        public static string Join(IEnumerable<string> names, Func<string, bool> fits)
        {
            var all = names.ToList();
            var candidates = new[] { string.Join(Separator, all), string.Join(Separator, all.Select(WithoutBrand)) };
            return candidates.FirstOrDefault(fits);
        }

        private static string WithoutBrand(string name)
        {
            int space = name.IndexOf(' ');
            return space < 0 ? name : name.Substring(space + 1);
        }
    }
}
