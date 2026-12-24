using System;
using System.Threading;
using System.Windows.Forms;
using MonitorKontrol.Services;
using Timer = System.Windows.Forms.Timer;

namespace MonitorKontrol.UI
{
    /// <summary>Must be created on the UI thread.</summary>
    internal sealed class FormsUiDispatcher : IUiDispatcher
    {
        private readonly SynchronizationContext uiThread = new WindowsFormsSynchronizationContext();

        public void Post(Action action)
        {
            uiThread.Post(_ => action(), null);
        }

        public void PostDelayed(int delayMs, Action action)
        {
            var timer = new Timer { Interval = delayMs };
            timer.Tick += (sender, e) =>
            {
                timer.Dispose();
                action();
            };
            timer.Start();
        }
    }
}
