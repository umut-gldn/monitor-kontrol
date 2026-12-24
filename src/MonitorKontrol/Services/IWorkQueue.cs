using System;

namespace MonitorKontrol.Services
{
    /// <summary>Runs slow work one job at a time, away from the UI thread.</summary>
    public interface IWorkQueue
    {
        void Run(Action job);

        /// <summary>
        /// Runs before ordinary jobs. A newer job with the same key replaces one still waiting, so dragging
        /// a slider sends the latest value instead of every value along the way.
        /// </summary>
        void RunLatest(byte key, Action job);
    }
}
