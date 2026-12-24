using System.Collections.Generic;
using MonitorKontrol.Services;

namespace MonitorKontrol.Tests.Fakes
{
    internal sealed class MemorySettingsStore : ISettingsStore
    {
        private readonly Dictionary<string, int> values = new Dictionary<string, int>();

        public int Read(string name, int fallback)
        {
            return values.TryGetValue(name, out int saved) ? saved : fallback;
        }

        public void Write(string name, int value)
        {
            values[name] = value;
        }
    }
}
