using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using MonitorKontrol.Services;
using MonitorKontrol.Tests.Fakes;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class BackgroundWorkQueueTests
    {
        private static readonly TimeSpan Limit = TimeSpan.FromSeconds(5);

        [Test]
        public void AFailingJobIsLoggedAndTheNextOneStillRuns()
        {
            var log = new MemoryLog();
            var queue = new BackgroundWorkQueue(log);
            var finished = new ManualResetEventSlim();

            queue.Run(() => { throw new InvalidOperationException("broken job"); });
            queue.Run(finished.Set);

            Assert.That(finished.Wait(Limit), Is.True);
            Assert.That(log.Lines.Single(), Does.Contain("broken job"));
        }

        [Test]
        public void WaitingUpdatesWithTheSameKeyAreReplaced()
        {
            var queue = new BackgroundWorkQueue(new MemoryLog());
            var started = new ManualResetEventSlim();
            var release = new ManualResetEventSlim();
            var finished = new ManualResetEventSlim();
            var ran = new List<string>();

            queue.Run(() =>
            {
                started.Set();
                release.Wait(Limit);
            });
            Assert.That(started.Wait(Limit), Is.True);
            queue.RunLatest("a", () => ran.Add("old"));
            queue.RunLatest("a", () => ran.Add("new"));
            queue.RunLatest("b", () => ran.Add("other"));
            queue.Run(finished.Set);
            release.Set();

            Assert.That(finished.Wait(Limit), Is.True);
            Assert.That(ran, Is.EquivalentTo(new[] { "new", "other" }));
        }

        [Test]
        public void WhileOneSliderIsDraggedTheSecondMonitorGetsItsTurn()
        {
            var queue = new BackgroundWorkQueue(new MemoryLog());
            var started = new ManualResetEventSlim();
            var release = new ManualResetEventSlim();
            var finished = new ManualResetEventSlim();
            var ran = new List<string>();
            int left = 20;
            Action drag = null;
            drag = () =>
            {
                ran.Add("first");
                if (--left > 0) queue.RunLatest("first", drag); // the mouse moved on while this value was sent
                else finished.Set();
            };

            queue.Run(() =>
            {
                started.Set();
                release.Wait(Limit);
            });
            Assert.That(started.Wait(Limit), Is.True);
            queue.RunLatest("first", drag);
            queue.RunLatest("second", () => ran.Add("second"));
            release.Set();

            Assert.That(finished.Wait(Limit), Is.True);
            Assert.That(ran.IndexOf("second"), Is.EqualTo(1));
        }
    }
}
