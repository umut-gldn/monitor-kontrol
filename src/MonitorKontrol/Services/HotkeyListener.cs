using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MonitorKontrol.Services
{
    /// <summary>Listens for the brightness shortcut in every program, using an invisible window of its own.</summary>
    internal sealed class HotkeyListener : NativeWindow, IDisposable
    {
        private const int WmHotkey = 0x0312;
        private const int UpId = 1;
        private const int DownId = 2;

        private readonly ILog log;

        public HotkeyListener(ILog log)
        {
            this.log = log;
            CreateHandle(new CreateParams { Caption = nameof(HotkeyListener) });
        }

        public event Action UpPressed = delegate { };
        public event Action DownPressed = delegate { };

        /// <summary>false when another program already uses the shortcut.</summary>
        public bool IsAvailable { get; private set; }

        public void Listen(BrightnessShortcut shortcut)
        {
            Stop();
            IsAvailable = shortcut.IsOff || (Register(UpId, shortcut.Modifiers, shortcut.Up) & Register(DownId, shortcut.Modifiers, shortcut.Down));
            if (!IsAvailable) log.Write("Shortcut is taken: " + shortcut.Name);
        }

        public void Dispose()
        {
            Stop();
            DestroyHandle();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WmHotkey)
            {
                if (m.WParam.ToInt32() == UpId) UpPressed();
                else DownPressed();
            }
            base.WndProc(ref m);
        }

        private bool Register(int id, ShortcutModifiers modifiers, Keys key)
        {
            return RegisterHotKey(Handle, id, (uint)modifiers, (uint)key);
        }

        private void Stop()
        {
            UnregisterHotKey(Handle, UpId);
            UnregisterHotKey(Handle, DownId);
        }

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr window, int id);
    }
}
