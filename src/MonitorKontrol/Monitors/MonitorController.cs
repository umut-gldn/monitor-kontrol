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
        private readonly Dictionary<byte, int> lastUserChange = new Dictionary<byte, int>();

        private MonitorSnapshot snapshot = MonitorSnapshot.Empty;
        private Capabilities capabilities = Capabilities.Unknown;
        private int preferredIndex;
        private int retriesLeft = MaxRetries;
        private int changeCounter;
        private bool pickedByUser;
        private bool connecting;
        private bool reconnectRequested;
        private bool displayChangePending;

        public MonitorController(MonitorSession session, IWorkQueue queue, IUiDispatcher ui, ILog log)
        {
            this.session = session;
            this.queue = queue;
            this.ui = ui;
            this.log = log;
        }

        /// <summary>The monitor, its status or its list of settings changed: rebuild the screen.</summary>
        public event Action LayoutChanged = delegate { };

        /// <summary>Only values changed: refresh the controls.</summary>
        public event Action ValuesChanged = delegate { };

        public ConnectionStatus Status { get; private set; }

        /// <summary>false while the monitor's list of settings is still being read, so some may be missing from the screen.</summary>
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
            preferredIndex = index;
            pickedByUser = true;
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
                ui.Post(() => ApplyRefresh(values, startedAt));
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
            QueueWrite(code, value);
            ValuesChanged();
        }

        public void SetOption(MonitorFeature feature, byte option)
        {
            if (!TryGetValue(feature.Code, out var known)) return;
            Store(feature.Code, known.WithCurrent(option)); // options are identifiers: the maximum does not apply
            QueueWrite(feature.Code, option);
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
            lastUserChange[code] = ++changeCounter;
        }

        private void StartConnecting()
        {
            if (connecting)
            {
                reconnectRequested = true; // runs again with the latest choice when the current attempt ends
                return;
            }
            connecting = true;
            int index = preferredIndex;
            bool exactly = pickedByUser;
            queue.Run(() => ConnectOnQueue(index, exactly));
        }

        private void ConnectOnQueue(int index, bool exactly)
        {
            MonitorSnapshot found;
            try
            {
                found = session.Connect(index, exactly);
            }
            catch (Exception e)
            {
                log.Write("Could not read monitors: " + e);
                found = MonitorSnapshot.Empty;
            }
            log.Write($"Monitors: {string.Join(", ", found.Monitors.Select(m => m.Name))} | active: {found.ActiveIndex} | values read: {found.Values.Count}");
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
            preferredIndex = found.ActiveIndex;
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
                    KnowsWhatIsSupported = true;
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

        private void ApplyRefresh(IDictionary<byte, VcpValue> values, int startedAt)
        {
            if (values.Count == 0)
            {
                Connect();
                return;
            }
            foreach (var pair in values)
            {
                bool changedMeanwhile = lastUserChange.TryGetValue(pair.Key, out int changedAt) && changedAt > startedAt;
                if (!changedMeanwhile) snapshot.Values[pair.Key] = pair.Value;
            }
            ValuesChanged();
        }

        private void QueueWrite(byte code, int value)
        {
            string target = ActiveMonitor.DeviceName;
            queue.RunLatest(code, () => WriteOnQueue(target, code, value));
        }

        private void WriteOnQueue(string target, byte code, int value)
        {
            // The queue may already be on another monitor while the screen still shows the previous one.
            if (session.ActiveDeviceName != target) return;

            bool written = session.Write(code, value);
            if (!written) log.Write($"Could not write {code:X2}={value}");
            ui.Post(() =>
            {
                var status = written ? ConnectionStatus.Ready : ConnectionStatus.NotResponding;
                if (Status == status) return;
                Status = status;
                LayoutChanged();
            });
        }
    }
}
