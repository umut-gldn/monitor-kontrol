using MonitorKontrol.Services;

namespace MonitorKontrol.Monitors
{
    /// <summary>
    /// Switches the brightness at the scheduled times. When the monitor is asleep at that moment, it waits until
    /// the monitor answers again.
    /// </summary>
    public sealed class ScheduledBrightness
    {
        // Gives up on monitors that answer but don't accept changes.
        private const int MaxFailures = 5;

        private const int FirstCheckMs = 5000;
        private const int CheckIntervalMs = 30000;

        private readonly BrightnessSchedule schedule;
        private readonly AppSettings settings;
        private readonly MonitorController controller;
        private readonly MonitorEditor editor;
        private readonly IUiDispatcher ui;
        private readonly MonitorFeature brightness = FeatureCatalog.Get(VcpCode.Brightness);

        private BrightnessPreset unconfirmed; // sent since the last check, so a failed write may have been this one
        private int failures;

        public ScheduledBrightness(BrightnessSchedule schedule, AppSettings settings, MonitorController controller, MonitorEditor editor, IUiDispatcher ui)
        {
            this.schedule = schedule;
            this.settings = settings;
            this.controller = controller;
            this.editor = editor;
            this.ui = ui;
            controller.WriteFailed += OnWriteFailed;
        }

        public void Start()
        {
            ui.PostDelayed(FirstCheckMs, CheckRegularly);
        }

        /// <summary>Switches now if it is time. Also call this after the user changes the schedule.</summary>
        public void Check()
        {
            unconfirmed = null;
            var due = schedule.FindDue();
            if (due == null)
            {
                failures = 0;
                return;
            }
            if (!controller.TryGetValue(brightness.Code, out _))
            {
                controller.Refresh(); // Windows doesn't always tell when a monitor wakes up
                return;
            }
            editor.SetValue(brightness, settings.GetBrightness(due));
            schedule.MarkDone(due);
            unconfirmed = due;
        }

        private void CheckRegularly()
        {
            Check();
            ui.PostDelayed(CheckIntervalMs, CheckRegularly);
        }

        private void OnWriteFailed()
        {
            if (unconfirmed == null) return;
            unconfirmed = null;
            if (++failures < MaxFailures) schedule.Forget(); // the next check tries again
        }
    }
}
