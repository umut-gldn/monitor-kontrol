namespace MonitorKontrol.Services
{
    public interface ISettingsStore
    {
        int Read(string name, int fallback);
        void Write(string name, int value);

        /// <returns>null if nothing is saved.</returns>
        string ReadText(string name);
        void WriteText(string name, string value);
    }
}
