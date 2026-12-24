namespace MonitorKontrol.Services
{
    public interface ISettingsStore
    {
        int Read(string name, int fallback);
        void Write(string name, int value);
    }
}
