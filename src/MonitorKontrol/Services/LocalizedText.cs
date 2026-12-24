namespace MonitorKontrol.Services
{
    /// <summary>A text in both languages. Converts to a string in the language currently chosen.</summary>
    public sealed class LocalizedText
    {
        private readonly string turkish;
        private readonly string english;

        public LocalizedText(string turkish, string english)
        {
            this.turkish = turkish;
            this.english = english;
        }

        public LocalizedText(string sameInBoth) : this(sameInBoth, sameInBoth)
        {
        }

        public static bool UseTurkish { get; set; }

        public override string ToString()
        {
            return UseTurkish ? turkish : english;
        }

        public static implicit operator string(LocalizedText text)
        {
            return text.ToString();
        }
    }
}
