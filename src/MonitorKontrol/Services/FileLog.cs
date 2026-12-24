using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace MonitorKontrol.Services
{
    /// <summary>Writes to a file on this computer only. A log that cannot be written never stops the app.</summary>
    public sealed class FileLog : ILog
    {
        private const long MaxBytes = 200000;

        private readonly object gate = new object();
        private readonly string path;

        public FileLog(string path)
        {
            this.path = path;
        }

        public static string DefaultPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MonitorKontrol", "log.txt");

        public void Write(string text)
        {
            string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            lock (gate)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    var file = new FileInfo(path);
                    if (file.Exists && file.Length > MaxBytes) file.Delete();
                    File.AppendAllText(path, $"{time} {text}{Environment.NewLine}");
                }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                {
                }
            }
        }

        public string ReadTail(int lineCount)
        {
            lock (gate)
            {
                try
                {
                    string[] lines = File.ReadAllLines(path);
                    return string.Join(Environment.NewLine, lines.Skip(lines.Length - lineCount));
                }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                {
                    return "";
                }
            }
        }
    }
}
