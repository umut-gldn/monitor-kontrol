using System;
using System.Collections.Generic;
using MonitorKontrol.Services;

namespace MonitorKontrol.Tests.Fakes
{
    /// <summary>Runs posted code at once and keeps delayed code until the test lets the time pass.</summary>
    internal sealed class ManualDispatcher : IUiDispatcher
    {
        private readonly Queue<Action> held = new Queue<Action>();
        private List<Action> delayed = new List<Action>();
        private bool isBusy;

        public int DelayedCount => delayed.Count;

        public void Post(Action action)
        {
            if (isBusy) held.Enqueue(action);
            else action();
        }

        /// <summary>Posted code waits, as it does while the UI thread is handling a click.</summary>
        public void StartBeingBusy()
        {
            isBusy = true;
        }

        public void StopBeingBusy()
        {
            isBusy = false;
            while (held.Count > 0) held.Dequeue()();
        }

        public void PostDelayed(int delayMs, Action action)
        {
            delayed.Add(action);
        }

        public void LetTimePass()
        {
            var due = delayed;
            delayed = new List<Action>();
            due.ForEach(action => action());
        }
    }
}
