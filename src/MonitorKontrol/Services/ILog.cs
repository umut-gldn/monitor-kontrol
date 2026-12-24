namespace MonitorKontrol.Services
{
    public interface ILog
    {
        void Write(string text);

        /// <summary>The last lines of the log, for the problem report.</summary>
        string ReadTail(int lineCount);
    }
}
