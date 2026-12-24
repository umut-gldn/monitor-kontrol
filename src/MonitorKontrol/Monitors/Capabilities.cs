using System;
using System.Collections.Generic;
using System.Globalization;

namespace MonitorKontrol.Monitors
{
    /// <summary>
    /// The settings a monitor says it supports, parsed from text such as "(...vcp(10 12 60(0F 11))...)".
    /// A code followed by a list only accepts those values.
    /// </summary>
    public sealed class Capabilities
    {
        public static readonly Capabilities Unknown = new Capabilities(new Dictionary<byte, IList<byte>>());

        private static readonly IList<byte> NoOptions = new byte[0];
        private readonly Dictionary<byte, IList<byte>> optionsByCode;

        private Capabilities(Dictionary<byte, IList<byte>> optionsByCode)
        {
            this.optionsByCode = optionsByCode;
        }

        public bool IsKnown => optionsByCode.Count > 0;
        public ICollection<byte> Codes => optionsByCode.Keys;

        public bool Lists(byte code)
        {
            return optionsByCode.ContainsKey(code);
        }

        public IList<byte> OptionsFor(byte code)
        {
            return optionsByCode.TryGetValue(code, out var options) ? options : NoOptions;
        }

        public static Capabilities Parse(string text)
        {
            const string sectionStart = "vcp(";
            int start = text.IndexOf(sectionStart, StringComparison.OrdinalIgnoreCase);
            if (start < 0) return Unknown;

            var result = new Dictionary<byte, IList<byte>>();
            IList<byte> options = null;
            int depth = 1;
            for (int i = start + sectionStart.Length; i < text.Length && depth > 0; i++)
            {
                if (text[i] == '(') depth++;
                else if (text[i] == ')') depth--;
                else if (IsHexPair(text, i))
                {
                    byte value = byte.Parse(text.Substring(i, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    i++; // some monitors leave out the spaces, so read exactly two digits
                    if (depth == 1) result[value] = options = new List<byte>();
                    else if (depth == 2 && options != null) options.Add(value);
                }
            }
            return new Capabilities(result);
        }

        private static bool IsHexPair(string text, int index)
        {
            return index + 1 < text.Length && Uri.IsHexDigit(text[index]) && Uri.IsHexDigit(text[index + 1]);
        }
    }
}
