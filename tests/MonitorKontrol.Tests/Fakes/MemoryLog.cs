using System;
using System.Collections.Generic;
using MonitorKontrol.Services;

namespace MonitorKontrol.Tests.Fakes
{
    internal sealed class MemoryLog : ILog
    {
        public List<string> Lines { get; } = new List<string>();

        public void Write(string text)
        {
            Lines.Add(text);
        }

        public string ReadTail(int lineCount)
        {
            return string.Join(Environment.NewLine, Lines);
        }
    }
}
