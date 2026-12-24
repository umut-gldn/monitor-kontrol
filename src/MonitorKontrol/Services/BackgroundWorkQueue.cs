using System;
using System.Collections.Generic;
using System.Threading;

namespace MonitorKontrol.Services
{
    public sealed class BackgroundWorkQueue : IWorkQueue
    {
        private readonly object gate = new object();
        private readonly Queue<Action> jobs = new Queue<Action>();
        private readonly Dictionary<string, Action> updates = new Dictionary<string, Action>();
        private readonly Queue<string> updateOrder = new Queue<string>();
        private readonly ILog log;

        public BackgroundWorkQueue(ILog log)
        {
            this.log = log;
            new Thread(Work) { IsBackground = true, Name = "Monitor work" }.Start();
        }

        public void Run(Action job)
        {
            lock (gate)
            {
                jobs.Enqueue(job);
                Monitor.Pulse(gate);
            }
        }

        public void RunLatest(string key, Action job)
        {
            lock (gate)
            {
                if (!updates.ContainsKey(key)) updateOrder.Enqueue(key);
                updates[key] = job;
                Monitor.Pulse(gate);
            }
        }

        private void Work()
        {
            while (true)
            {
                Action job = WaitForNext();
                try
                {
                    job();
                }
                catch (Exception e)
                {
                    log.Write("Background job failed: " + e); // one bad job must not stop the queue
                }
            }
        }

        private Action WaitForNext()
        {
            lock (gate)
            {
                while (jobs.Count == 0 && updates.Count == 0) Monitor.Wait(gate);
                if (updates.Count == 0) return jobs.Dequeue();

                string key = updateOrder.Dequeue();
                var next = updates[key];
                updates.Remove(key);
                return next;
            }
        }
    }
}
