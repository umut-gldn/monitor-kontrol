using System;
using System.Linq;

namespace MonitorKontrol.Services
{
    /// <summary>
    /// Says when it is time for a preset. Each time counts once: a level the user picks later stays until the next
    /// time. What was done is saved, so restarting the app doesn't repeat it.
    /// </summary>
    public sealed class BrightnessSchedule
    {
        private readonly AppSettings settings;
        private readonly Func<DateTime> clock;

        public BrightnessSchedule(AppSettings settings, Func<DateTime> clock)
        {
            this.settings = settings;
            this.clock = clock;
        }

        public bool IsOn
        {
            get { return settings.FollowsSchedule; }
            set
            {
                settings.FollowsSchedule = value;
                Forget(); // turning it on switches to the right preset at once
            }
        }

        /// <returns>The preset to switch to now, or null.</returns>
        public BrightnessPreset FindDue()
        {
            if (!IsOn) return null;
            var now = clock();
            var latest = BrightnessPreset.All
                .Select(preset => new { Preset = preset, Start = LastStart(settings.GetTime(preset), now) })
                .OrderBy(entry => entry.Start)
                .Last();
            bool isDone = settings.LastScheduledPreset == latest.Preset.SettingName && settings.LastScheduledAt >= latest.Start;
            return isDone ? null : latest.Preset;
        }

        public void MarkDone(BrightnessPreset preset)
        {
            settings.LastScheduledPreset = preset.SettingName;
            settings.LastScheduledAt = clock();
        }

        public void Forget()
        {
            settings.LastScheduledPreset = "";
        }

        private static DateTime LastStart(TimeSpan time, DateTime now)
        {
            var today = now.Date + time;
            return today <= now ? today : today.AddDays(-1);
        }
    }
}
