using System;
using System.Linq;
using MonitorKontrol.UI.Controls;
using NUnit.Framework;

namespace MonitorKontrol.Tests
{
    [TestFixture]
    public class TimeEntryTests
    {
        [TestCase("2310", "23:10")]
        [TestCase("0005", "00:05")]
        [TestCase("0830", "08:30")]
        [TestCase("830", "08:30")] // no hour starts with 8, so the minutes come next
        [TestCase("1945", "19:45")]
        public void TypingAWholeTimeCompletesIt(string digits, string expected)
        {
            var entry = Entry("12:34");
            var isComplete = digits.Select(digit => entry.Type(digit - '0')).ToList();
            Assert.That(isComplete.Last(), Is.True);
            Assert.That(isComplete.Take(digits.Length - 1), Has.None.True, "it must not be saved halfway");
            Assert.That(entry.Time, Is.EqualTo(Time(expected)));
        }

        [Test]
        public void DigitsThatMakeAnImpossibleTimeAreIgnored()
        {
            var entry = Entry("12:34");
            Type(entry, "25"); // 25 o'clock doesn't exist: still waiting for the second digit
            Assert.That(entry.IsOnMinutes, Is.False);
            Type(entry, "3");
            Assert.That(entry.Time, Is.EqualTo(Time("23:34")));
        }

        [Test]
        public void NoSequenceOfKeysMakesAnImpossibleTime()
        {
            var random = new Random(1);
            var entry = Entry("23:59");
            for (int i = 0; i < 20000; i++)
            {
                int key = random.Next(14);
                if (key < 10) entry.Type(key);
                else if (key < 12) entry.MoveTo(key == 10);
                else entry.Step(key == 12 ? 1 : -1);
                Assert.That(entry.Time, Is.GreaterThanOrEqualTo(TimeSpan.Zero).And.LessThan(TimeSpan.FromDays(1)));
            }
        }

        [Test]
        public void TheMinutesCanBeTypedAlone()
        {
            var entry = Entry("23:00");
            entry.MoveTo(true);
            Type(entry, "10");
            Assert.That(entry.Time, Is.EqualTo(Time("23:10")));
            Type(entry, "45"); // changed their mind
            Assert.That(entry.Time, Is.EqualTo(Time("23:45")));
        }

        [Test]
        public void AOneDigitHourCanBeFollowedByAColon()
        {
            var entry = Entry("23:00");
            Type(entry, "1");
            entry.MoveTo(true);
            Type(entry, "30");
            Assert.That(entry.Time, Is.EqualTo(Time("01:30")));
        }

        [Test]
        public void SteppingGoesAroundWithoutTouchingTheOtherPart()
        {
            var entry = Entry("23:59");
            entry.Step(1);
            Assert.That(entry.Time, Is.EqualTo(Time("00:59")));
            entry.MoveTo(true);
            entry.Step(1);
            Assert.That(entry.Time, Is.EqualTo(Time("00:00")));
            entry.Step(-1);
            Assert.That(entry.Time, Is.EqualTo(Time("00:59")));
        }

        private static void Type(TimeEntry entry, string digits)
        {
            foreach (char digit in digits) entry.Type(digit - '0');
        }

        private static TimeEntry Entry(string time)
        {
            return new TimeEntry(Time(time));
        }

        private static TimeSpan Time(string time)
        {
            return TimeSpan.Parse(time);
        }
    }
}
