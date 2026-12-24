using System;
using System.Collections.Generic;
using System.Linq;
using MonitorKontrol.Services;

namespace MonitorKontrol.Tests.Fakes
{
    /// <summary>Runs jobs only when the test says so, so a test can act while the monitor is still "busy".</summary>
    internal sealed class ManualWorkQueue : IWorkQueue
    {
        private readonly Queue<Action> jobs = new Queue<Action>();
        private readonly Dictionary<string, Action> updates = new Dictionary<string, Action>();

        public void Run(Action job)
        {
            jobs.Enqueue(job);
        }

        public void RunLatest(string key, Action job)
        {
            updates[key] = job;
        }

        public void DropUpdates()
        {
            updates.Clear();
        }

        public void RunAll()
        {
            while (RunNext())
            {
            }
        }

        public bool RunNext()
        {
            if (updates.Count > 0)
            {
                var next = updates.First();
                updates.Remove(next.Key);
                next.Value();
                return true;
            }
            if (jobs.Count == 0) return false;
            jobs.Dequeue()();
            return true;
        }
    }
}
