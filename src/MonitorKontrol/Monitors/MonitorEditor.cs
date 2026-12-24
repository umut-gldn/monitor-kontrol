using System;
using System.Collections.Generic;
using System.Linq;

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
        private IDictionary<string, int> previousOthers = new Dictionary<string, int>();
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

        /// <summary>Changes to the brightness apply to all monitors. Other settings always belong to one.</summary>
        public bool SharesBrightness { get; set; }

        public bool CanUndo => changedFeature != null;

        /// <param name="continuesLastChange">true while one drag goes on, however long it takes.</param>
        public void SetValue(MonitorFeature feature, int value, bool continuesLastChange = false)
        {
            if (!controller.TryGetValue(feature.Code, out var before)) return;
            var othersBefore = controller.OtherBrightness;
            controller.SetValue(feature.Code, value);
            if (SharesBrightness && feature.Code == VcpCode.Brightness) controller.CopyBrightnessToOthers();

            controller.TryGetValue(feature.Code, out var after);
            var changedOthers = othersBefore.Except(controller.OtherBrightness).ToDictionary(pair => pair.Key, pair => pair.Value);
            if (after.Current != before.Current || changedOthers.Count > 0) Remember(feature, before.Current, changedOthers, continuesLastChange);
        }

        public void SetOption(MonitorFeature feature, byte option)
        {
            byte before = controller.CurrentOption(feature);
            if (option == before) return;
            controller.SetOption(feature, option);
            Remember(feature, before, new Dictionary<string, int>(), false);
        }

        public void Undo()
        {
            if (!CanUndo) return;
            if (changedFeature.IsChoice) controller.SetOption(changedFeature, (byte)previousValue);
            else controller.SetValue(changedFeature.Code, previousValue);
            foreach (var other in previousOthers) controller.SetOtherBrightness(other.Key, other.Value); // each to its own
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

        private void Remember(MonitorFeature feature, int before, IDictionary<string, int> othersBefore, bool continuesLastChange)
        {
            int now = clock();
            bool isSameChange = feature == changedFeature && (continuesLastChange || unchecked(now - lastChangeAt) < SameChangeMs);
            lastChangeAt = now;
            if (isSameChange)
            {
                // A monitor that was already at the new level when the drag began can change later in the same drag.
                foreach (var other in othersBefore)
                    if (!previousOthers.ContainsKey(other.Key)) previousOthers.Add(other);
                return;
            }
            changedFeature = feature;
            changedMonitorId = controller.ActiveMonitor.Id;
            previousValue = before;
            previousOthers = othersBefore;
            HistoryChanged();
        }
    }
}
