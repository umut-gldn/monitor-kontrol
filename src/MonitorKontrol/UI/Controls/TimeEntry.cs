using System;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>
    /// A time of day while it is being typed: first the hour, then the minutes. Digits that would make a time that
    /// doesn't exist are ignored.
    /// </summary>
    public sealed class TimeEntry
    {
        private const int HoursPerDay = 24;
        private const int MinutesPerHour = 60;

        private int hour;
        private int minute;
        private bool expectsSecondDigit;

        public TimeEntry(TimeSpan time)
        {
            hour = time.Hours;
            minute = time.Minutes;
        }

        public TimeSpan Time => new TimeSpan(hour, minute, 0);

        /// <summary>true: digits change the minutes. false: they change the hour.</summary>
        public bool IsOnMinutes { get; private set; }

        private int Limit => IsOnMinutes ? MinutesPerHour : HoursPerDay;

        private int Part
        {
            get { return IsOnMinutes ? minute : hour; }
            set
            {
                if (IsOnMinutes) minute = value;
                else hour = value;
            }
        }

        /// <returns>Whether the time is complete.</returns>
        public bool Type(int digit)
        {
            int typed = expectsSecondDigit ? Part * 10 + digit : digit;
            if (typed >= Limit) return false;
            Part = typed;
            expectsSecondDigit = !expectsSecondDigit && typed * 10 < Limit;
            if (expectsSecondDigit) return false;
            if (IsOnMinutes) return true;
            IsOnMinutes = true;
            return false;
        }

        public void MoveTo(bool minutes)
        {
            IsOnMinutes = minutes;
            expectsSecondDigit = false;
        }

        /// <summary>Changes the hour or the minutes by one, and starts over at the end.</summary>
        public void Step(int direction)
        {
            Part = (Part + direction + Limit) % Limit;
            expectsSecondDigit = false;
        }
    }
}
