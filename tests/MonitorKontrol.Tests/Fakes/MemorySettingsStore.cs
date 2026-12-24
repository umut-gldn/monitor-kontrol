using System.Collections.Generic;
using MonitorKontrol.Services;

namespace MonitorKontrol.Tests.Fakes
{
    internal sealed class MemorySettingsStore : ISettingsStore
    {
        private readonly Dictionary<string, int> numbers = new Dictionary<string, int>();
        private readonly Dictionary<string, string> texts = new Dictionary<string, string>();

        public int Read(string name, int fallback)
        {
            return numbers.TryGetValue(name, out int saved) ? saved : fallback;
        }

        public void Write(string name, int value)
        {
            numbers[name] = value;
        }

        public string ReadText(string name)
        {
            return texts.TryGetValue(name, out string saved) ? saved : null;
        }

        public void WriteText(string name, string value)
        {
            texts[name] = value;
        }
    }
}
