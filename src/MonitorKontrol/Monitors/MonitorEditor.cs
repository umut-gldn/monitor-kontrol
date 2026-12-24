using System;

namespace MonitorKontrol.Monitors
{
    /// <summary>
    /// Changes settings for the user and remembers the last change so it can be undone. Quick changes to the
    /// same setting, such as several clicks on "+", count as one.
    /// </summary>
    public sealed class MonitorEditor
    {
        public const int SameChangeMs = 1000;

        private readonly MonitorController controller;
        private readonly Func<int> clock;

        private MonitorFeature changedFeature;
        private string changedMonitorId;
        private int previousValue;
        private int lastChangeAt;

        /// <param name="clock">Milliseconds, such as Environment.TickCount.</param>
        public MonitorEditor(MonitorController controller, Func<int> clock)
        {
            this.controller = controller;
            this.clock = clock;
            controller.LayoutChanged += () =>
            {
                if (controller.ActiveMonitor?.Id != changedMonitorId) Forget(); // never undo on another monitor
            };
        }

        /// <summary>There is a new change to undo, or none anymore.</summary>
        public event Action HistoryChanged = delegate { };

        public bool CanUndo => changedFeature != null;

        /// <param name="continuesLastChange">true while one drag goes on, however long it takes.</param>
        public void SetValue(MonitorFeature feature, int value, bool continuesLastChange = false)
        {
            if (!controller.TryGetValue(feature.Code, out var before)) return;
            controller.SetValue(feature.Code, value);
            controller.TryGetValue(feature.Code, out var after);
            if (after.Current != before.Current) Remember(feature, before.Current, continuesLastChange);
        }

        public void SetOption(MonitorFeature feature, byte option)
        {
            byte before = controller.CurrentOption(feature);
            if (option == before) return;
            controller.SetOption(feature, option);
            Remember(feature, before, false);
        }

        public void Undo()
        {
            if (!CanUndo) return;
            if (changedFeature.IsChoice) controller.SetOption(changedFeature, (byte)previousValue);
            else controller.SetValue(changedFeature.Code, previousValue);
            Forget();
        }

        public void Forget()
        {
            if (!CanUndo) return;
            changedFeature = null;
            HistoryChanged();
        }

        /// <returns>The value the setting would go back to, or null if undo is about something else.</returns>
        public int? PreviousValueOf(MonitorFeature feature)
        {
            return feature == changedFeature ? previousValue : (int?)null;
        }

        private void Remember(MonitorFeature feature, int before, bool continuesLastChange)
        {
            int now = clock();
            bool isSameChange = feature == changedFeature && (continuesLastChange || unchecked(now - lastChangeAt) < SameChangeMs);
            lastChangeAt = now;
            if (isSameChange) return;
            changedFeature = feature;
            changedMonitorId = controller.ActiveMonitor.Id;
            previousValue = before;
            HistoryChanged();
        }
    }
}
