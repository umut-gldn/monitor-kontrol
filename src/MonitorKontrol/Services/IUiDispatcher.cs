using System;

namespace MonitorKontrol.Services
{
    /// <summary>Runs code on the UI thread.</summary>
    public interface IUiDispatcher
    {
        /// <summary>Can be called from any thread.</summary>
        void Post(Action action);

        /// <summary>Can only be called from the UI thread.</summary>
        void PostDelayed(int delayMs, Action action);
    }
}
