using System;
using System.Threading;

namespace MonitorKontrol.Services
{
    /// <summary>Makes sure one copy runs. Starting the app again asks the running copy to show its window.</summary>
    internal sealed class SingleInstance
    {
        private const string SignalName = "MonitorKontrol.Show";

        // Kept open for the life of the process: closing it would let a second copy start.
        private readonly EventWaitHandle showSignal;

        public SingleInstance()
        {
            showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, SignalName, out bool isFirst);
            IsFirst = isFirst;
        }

        public bool IsFirst { get; }

        public void ShowRunningCopy()
        {
            showSignal.Set();
        }

        /// <summary>Calls back on a background thread.</summary>
        public void ListenForShowRequests(Action onRequested)
        {
            var listener = new Thread(() =>
            {
                while (showSignal.WaitOne()) onRequested();
            });
            listener.IsBackground = true;
            listener.Name = "Show requests";
            listener.Start();
        }
    }
}
