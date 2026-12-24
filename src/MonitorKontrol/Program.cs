using System;
using System.Linq;
using System.Windows.Forms;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] arguments)
        {
            var instance = new SingleInstance();
            if (!instance.IsFirst)
            {
                instance.ShowRunningCopy();
                return;
            }

            var log = new FileLog(FileLog.DefaultPath);
            LogUnhandledErrors(log);
            log.Write($"Started {Application.ProductVersion} / {WindowsVersion.Describe()}{(StorePackage.IsCurrent ? " / Store" : "")}");

            DisplayScaling.Enable();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var app = new TrayApplication(log))
            {
                instance.ListenForShowRequests(app.RequestOpenWindow);
                bool startsInTray = arguments.Contains(RegistryAutoStart.StartInTrayArgument) || StorePackage.WasStartedByWindows();
                if (!startsInTray) app.OpenWindow();
                Application.Run(app);
            }
        }

        private static void LogUnhandledErrors(ILog log)
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => log.Write("Window error: " + e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (sender, e) => log.Write("Stopped by an error: " + e.ExceptionObject);
        }
    }
}
