using System;
using System.Collections.Generic;
using System.Linq;
using MonitorKontrol.Services;

namespace MonitorKontrol.Monitors
{
    public enum ConnectionStatus
    {
        Searching,
        Ready,
        NotResponding
    }

    /// <summary>
    /// The UI's view of the monitor. Lives on the UI thread: slow work goes to the queue and results
    /// come back through the dispatcher.
    /// </summary>
    public sealed class MonitorController
    {
        // Right after Windows starts or a monitor wakes up, it can take a few seconds to answer.
        private const int MaxRetries = 3;
        private const int RetryDelayMs = 2500;
        private const int DisplayChangeDelayMs = 1500;
        private const int PresetSettleDelayMs = 400;

        // Larger maximums are bit fields, not levels a slider could show.
        private const int MaxSliderRange = 1000;

        private readonly MonitorSession session;
        private readonly IWorkQueue queue;
        private readonly IUiDispatcher ui;
        private readonly ILog log;
        private readonly Dictionary<string, int> lastUserChange = new Dictionary<string, int>();

        private MonitorSnapshot snapshot = MonitorSnapshot.Empty;
        private Capabilities capabilities = Capabilities.Unknown;
        private string pickedId; // the user's choice, kept while that monitor is unplugged
        private string lastActiveId;
        private string lastSummary;
        private int retriesLeft = MaxRetries;
        private int changeCounter;
        private bool connecting;
        private bool reconnectRequested;
        private bool displayChangePending;

        /// <param name="pickedId">The monitor the user picked the last time the app ran, or null.</param>
        public MonitorController(MonitorSession session, IWorkQueue queue, IUiDispatcher ui, ILog log, string pickedId = null)
        {
            this.pickedId = pickedId;
            this.session = session;
            this.queue = queue;
            this.ui = ui;
            this.log = log;
        }

        /// <summary>The monitor, its status or its list of settings changed: rebuild the screen.</summary>
        public event Action LayoutChanged = delegate { };

        /// <summary>Only values changed: refresh the controls.</summary>
        public event Action ValuesChanged = delegate { };

        /// <summary>A monitor didn't accept a change, for example because it is asleep.</summary>
        public event Action WriteFailed = delegate { };

        public ConnectionStatus Status { get; private set; }

        /// <summary>false while the monitor's list of settings is still being read, or when the monitor doesn't give one.</summary>
        public bool KnowsWhatIsSupported { get; private set; }

        public IList<MonitorInfo> Monitors => snapshot.Monitors;
        public int ActiveIndex => snapshot.ActiveIndex;
        public MonitorInfo ActiveMonitor => ActiveIndex < Monitors.Count ? Monitors[ActiveIndex] : null;

        public void Connect()
        {
            retriesLeft = MaxRetries;
            StartConnecting();
        }

        public void SelectMonitor(int index)
        {
            pickedId = Monitors[index].Id;
            Connect();
        }

        public void OnDisplaySettingsChanged()
        {
            if (displayChangePending) return; // Windows sends several of these in a row
            displayChangePending = true;
            ui.PostDelayed(DisplayChangeDelayMs, () =>
            {
                displayChangePending = false;
                Connect();
            });
        }

        /// <summary>Reads the values again, since the user may have used the monitor's own buttons.</summary>
        public void Refresh()
        {
            if (!snapshot.IsResponding)
            {
                if (!connecting) Connect();
                return;
            }
            int startedAt = changeCounter;
            var codes = snapshot.Values.Keys.ToList();
            queue.Run(() =>
            {
                var values = session.Read(codes);
                var others = session.ReadOtherBrightness();
                ui.Post(() => ApplyRefresh(values, others, startedAt));
            });
        }

        public bool TryGetValue(byte code, out VcpValue value)
        {
            return snapshot.Values.TryGetValue(code, out value);
        }

        public void SetValue(byte code, int value)
        {
            if (!TryGetValue(code, out var known)) return;
            value = Math.Max(0, Math.Min(known.Maximum, value));
            Store(code, known.WithCurrent(value));
            QueueWrite(ActiveMonitor.Id, code, value);
            ValuesChanged();
        }

        /// <summary>The brightness of the monitors not in use, by monitor id.</summary>
        public IDictionary<string, int> OtherBrightness => snapshot.OtherBrightness.ToDictionary(pair => pair.Key, pair => pair.Value.Current);

        public void SetOtherBrightness(string monitorId, int value)
        {
            if (!snapshot.OtherBrightness.TryGetValue(monitorId, out var known)) return; // unplugged meanwhile
            snapshot.OtherBrightness[monitorId] = known.WithCurrent(value);
            MarkChanged(monitorId, VcpCode.Brightness);
            QueueWrite(monitorId, VcpCode.Brightness, value);
        }

        /// <summary>Gives the other monitors the brightness of the one in use.</summary>
        public void CopyBrightnessToOthers()
        {
            if (!TryGetValue(VcpCode.Brightness, out var source) || source.Maximum == 0) return;
            foreach (var other in snapshot.OtherBrightness.ToList())
                SetOtherBrightness(other.Key, (int)Math.Round((double)source.Current * other.Value.Maximum / source.Maximum));
        }

        public void SetOption(MonitorFeature feature, byte option)
        {
            if (!TryGetValue(feature.Code, out var known)) return;
            Store(feature.Code, known.WithCurrent(option)); // options are identifiers: the maximum does not apply
            QueueWrite(ActiveMonitor.Id, feature.Code, option);
            ValuesChanged();

            // A color or picture preset makes the monitor change its other values too.
            if (feature.Group == FeatureGroup.Color) ui.PostDelayed(PresetSettleDelayMs, Refresh);
        }

        public byte CurrentOption(MonitorFeature feature)
        {
            TryGetValue(feature.Code, out var value);
            return (byte)(value.Current & 0xFF); // some monitors put unrelated data in the high byte
        }

        public IList<byte> OptionsFor(MonitorFeature feature)
        {
            return capabilities.OptionsFor(feature.Code);
        }

        public bool IsSupported(MonitorFeature feature)
        {
            if (!TryGetValue(feature.Code, out var value)) return false;
            if (feature.IsChoice) return capabilities.OptionsFor(feature.Code).Count > 1; // never guess the options

            bool hasRange = value.Maximum > 0 && value.Maximum <= MaxSliderRange;
            bool isListed = !capabilities.IsKnown || capabilities.Lists(feature.Code) || IsBasic(feature.Code);
            return hasRange && isListed;
        }

        // Some monitors answer to these but forget to list them.
        private static bool IsBasic(byte code)
        {
            return code == VcpCode.Brightness || code == VcpCode.Contrast;
        }

        private void Store(byte code, VcpValue value)
        {
            snapshot.Values[code] = value;
            MarkChanged(ActiveMonitor.Id, code);
        }

        private void MarkChanged(string monitorId, byte code)
        {
            lastUserChange[KeyOf(monitorId, code)] = ++changeCounter;
        }

        private bool WasChangedAfter(int moment, string monitorId, byte code)
        {
            return lastUserChange.TryGetValue(KeyOf(monitorId, code), out int changedAt) && changedAt > moment;
        }

        private static string KeyOf(string monitorId, byte code)
        {
            return $"{code:X2} {monitorId}";
        }

        private void StartConnecting()
        {
            if (connecting)
            {
                reconnectRequested = true; // runs again with the latest choice when the current attempt ends
                return;
            }
            connecting = true;
            string id = pickedId ?? lastActiveId;
            bool exactly = pickedId != null;
            queue.Run(() => ConnectOnQueue(id, exactly));
        }

        private void ConnectOnQueue(string id, bool exactly)
        {
            MonitorSnapshot found;
            try
            {
                found = session.Connect(id, exactly);
            }
            catch (Exception e)
            {
                log.Write("Could not read monitors: " + e);
                found = MonitorSnapshot.Empty;
            }
            string summary = $"Monitors: {string.Join(", ", found.Monitors.Select(m => m.Name))} | active: {found.ActiveIndex} | values read: {found.Values.Count}";
            if (summary != lastSummary) log.Write(summary); // a sleeping monitor is looked for many times
            lastSummary = summary;
            ui.Post(() => FinishConnecting(found));
        }

        private void FinishConnecting(MonitorSnapshot found)
        {
            connecting = false;
            if (reconnectRequested)
            {
                reconnectRequested = false;
                StartConnecting();
                return;
            }

            snapshot = found;
            lastActiveId = ActiveMonitor?.Id ?? lastActiveId;
            capabilities = Capabilities.Unknown;
            KnowsWhatIsSupported = false;
            Status = found.IsResponding ? ConnectionStatus.Ready : ConnectionStatus.NotResponding;
            LayoutChanged();

            if (found.IsResponding) LoadCapabilities(found);
            else RetryLater();
        }

        // Can take seconds, so the sliders are already usable while this runs.
        private void LoadCapabilities(MonitorSnapshot owner)
        {
            queue.Run(() =>
            {
                var loaded = Capabilities.Parse(session.ReadCapabilities());
                ui.Post(() =>
                {
                    if (snapshot != owner) return; // switched to another monitor meanwhile
                    capabilities = loaded;
                    KnowsWhatIsSupported = loaded.IsKnown;
                    LayoutChanged();
                });
            });
        }

        private void RetryLater()
        {
            if (retriesLeft == 0) return;
            retriesLeft--;
            ui.PostDelayed(RetryDelayMs, () =>
            {
                if (!snapshot.IsResponding && !connecting) StartConnecting();
            });
        }

        private void ApplyRefresh(IDictionary<byte, VcpValue> values, IDictionary<string, VcpValue> others, int startedAt)
        {
            if (values.Count == 0)
            {
                Connect();
                return;
            }
            foreach (var pair in values)
                if (!WasChangedAfter(startedAt, ActiveMonitor.Id, pair.Key)) snapshot.Values[pair.Key] = pair.Value;
            foreach (var pair in others)
                if (snapshot.OtherBrightness.ContainsKey(pair.Key) && !WasChangedAfter(startedAt, pair.Key, VcpCode.Brightness))
                    snapshot.OtherBrightness[pair.Key] = pair.Value;
            ValuesChanged();
        }

        private void QueueWrite(string monitorId, byte code, int value)
        {
            queue.RunLatest(KeyOf(monitorId, code), () => WriteOnQueue(monitorId, code, value));
        }

        private void WriteOnQueue(string monitorId, byte code, int value)
        {
            if (session.Write(monitorId, code, value)) return;
            log.Write($"Could not write {code:X2}={value}");
            ui.Post(() =>
            {
                WriteFailed();
                Connect(); // finds out whether the monitor is gone, and shows its real values if it isn't
            });
        }
    }
}
