using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Pages;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    internal sealed class MainWindow : RoundedForm
    {
        private const int WindowWidth = 340;
        private const int WindowHeight = 422;
        private const int ScreenMargin = 12;
        private const int ContentLeft = 16;
        private const int ContentRight = 324;
        private const int HeaderTop = 14;
        private const int HeaderHeight = 32;
        private const int HeaderGap = 8;
        private const int UndoRight = 296;

        private const int MouseReleaseCheckMs = 100;
        private const int TrayClickMs = 300;

        private readonly MonitorController controller;
        private readonly MonitorEditor editor;
        private readonly SettingsPageServices services;
        private readonly IUiDispatcher ui;

        private IList<Page> pages = new Page[0];
        private PageKind selectedPage;
        private Control title;
        private IconButton undo;
        private IconButton close;
        private Point openedAt;
        private int deactivatedAtTick;
        private bool isRebuildPending;

        public MainWindow(MonitorController controller, MonitorEditor editor, SettingsPageServices services, IUiDispatcher ui, Icon icon)
        {
            this.controller = controller;
            this.editor = editor;
            this.services = services;
            this.ui = ui;
            Text = Texts.AppName;
            Icon = icon;
            KeyPreview = true;

            controller.LayoutChanged += Rebuild;
            controller.ValuesChanged += RefreshPages;
            editor.HistoryChanged += () =>
            {
                UpdateHeader();
                RefreshPages();
            };
        }

        public event Action ClosedByUser = delegate { };

        /// <summary>The user was working in this window until now. Clicking the tray icon itself takes the focus away.</summary>
        public bool WasInFront => Visible && unchecked(Environment.TickCount - deactivatedAtTick) < TrayClickMs;

        protected override Color BorderColor => Theme.Colors.WindowBorder;

        /// <summary>Opens the window or brings it to the front. It stays open until the user closes it.</summary>
        public void Open()
        {
            openedAt = Cursor.Position;
            if (!Visible) editor.Forget(); // changes made with the shortcut before opening
            Build();
            Show();
            TopMost = true; // brings it to the front even when another program is active
            TopMost = false;
            Activate();
            close.Focus();
            controller.Refresh();
        }

        public void HideToTray()
        {
            ClosePopups();
            Hide();
            editor.Forget();
        }

        /// <summary>Call after the language, theme or shortcut changes.</summary>
        public void UpdateAppearance()
        {
            Text = Texts.AppName;
            Rebuild();
        }

        /// <summary>Updates the values on screen without building the window again.</summary>
        public void RefreshPages()
        {
            foreach (var page in pages) page.RefreshValues();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            deactivatedAtTick = Environment.TickCount;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode != Keys.Escape) return;
            if (OwnedForms.Length > 0) ClosePopups();
            else CloseByUser();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason != CloseReason.UserClosing) return;
            e.Cancel = true;
            CloseByUser();
        }

        private void CloseByUser()
        {
            HideToTray();
            ClosedByUser();
        }

        private void ClosePopups()
        {
            foreach (var popup in OwnedForms) popup.Close();
        }

        private void Rebuild()
        {
            if (isRebuildPending) return;
            isRebuildPending = true;
            ui.Post(RebuildWhenIdle); // the control that caused this may still be handling its click
        }

        // Rebuilding while a mouse button is down would cut off a slider being dragged.
        private void RebuildWhenIdle()
        {
            if (MouseButtons != MouseButtons.None)
            {
                ui.PostDelayed(MouseReleaseCheckMs, RebuildWhenIdle);
                return;
            }
            isRebuildPending = false;
            if (Visible) Build(); // a hidden window is built when it opens
        }

        private void Build()
        {
            var area = Screen.FromPoint(openedAt).WorkingArea;
            // Shrinks on small screens, so nothing ends up off screen.
            Theme.Scale = Math.Min(DisplayScaling.GetScale(openedAt), area.Height / (float)(WindowHeight + 2 * ScreenMargin));

            SuspendLayout();
            foreach (var control in Controls.Cast<Control>().ToList()) control.Dispose();
            BackColor = Theme.Colors.Window;
            ClientSize = new Size(Theme.Px(WindowWidth), Theme.Px(WindowHeight));
            Location = new Point(area.Right - Width - Theme.Px(ScreenMargin), area.Bottom - Height - Theme.Px(ScreenMargin));
            BuildHeader();
            BuildPages();
            ApplyBorder();
            ResumeLayout();
            close.Focus(); // not a slider, so a stray key press changes nothing
        }

        private void BuildHeader()
        {
            close = new IconButton(Icons.Close, Texts.CloseHint) { IsQuiet = true };
            close.Place(new Rectangle(ContentRight - 24, HeaderTop, HeaderHeight, HeaderHeight), Point.Empty);
            close.Click += (sender, e) => CloseByUser();

            undo = new IconButton(Icons.Undo, Texts.Undo) { Text = Texts.Undo };
            int undoWidth = undo.PreferredBodyWidth;
            undo.Place(new Rectangle(UndoRight - undoWidth, HeaderTop, undoWidth, HeaderHeight), Point.Empty);
            undo.Click += (sender, e) => editor.Undo();

            string name = controller.ActiveMonitor?.Name ?? Texts.AppName;
            if (controller.Monitors.Count > 1) title = new TitlePicker(Texts.Monitor, name, MonitorOptions);
            else title = new TextLine(name, Fonts.Title, Theme.Colors.Text);

            Controls.Add(title);
            Controls.Add(undo);
            Controls.Add(close);
            UpdateHeader();
        }

        private void UpdateHeader()
        {
            if (undo == null) return; // not opened yet
            undo.Visible = editor.CanUndo;

            int right = editor.CanUndo ? UndoRight - undo.PreferredBodyWidth : ContentRight - 24;
            int available = right - HeaderGap - ContentLeft;
            if (title is TitlePicker picker)
                picker.Place(new Rectangle(ContentLeft, HeaderTop, Math.Min(available, picker.PreferredBodyWidth), HeaderHeight), Point.Empty);
            else
                title.Bounds = FlatControl.ToPixels(new Rectangle(ContentLeft, HeaderTop, available, HeaderHeight), Point.Empty);
        }

        private void BuildPages()
        {
            pages = CreatePages().ToList();
            int index = Math.Max(0, pages.ToList().FindIndex(page => page.Kind == selectedPage));

            var tabs = new TabStrip(pages.Select(page => page.Title).ToList(), index);
            tabs.Place(new Rectangle(ContentLeft, 56, ContentRight - ContentLeft, 36), Point.Empty);
            tabs.Selected += SelectPage;
            Controls.Add(tabs);

            foreach (var page in pages) Controls.Add(page);
            ShowPage(index);
        }

        private IEnumerable<Page> CreatePages()
        {
            bool isReady = controller.Status == ConnectionStatus.Ready;
            if (isReady) yield return new DisplayPage(controller, editor, services.Settings, services.EditPresets);
            else yield return new StatusPage(controller);

            if (isReady && FeatureCatalog.In(FeatureGroup.Color).Any(controller.IsSupported)) yield return new ColorPage(controller, editor);
            yield return new SettingsPage(services);
        }

        private void SelectPage(int index)
        {
            selectedPage = pages[index].Kind;
            ShowPage(index);
        }

        private void ShowPage(int index)
        {
            for (int i = 0; i < pages.Count; i++) pages[i].Visible = i == index;
        }

        private IEnumerable<PickerOption> MonitorOptions()
        {
            return controller.Monitors.Select((monitor, index) =>
                new PickerOption($"{index + 1}. {monitor.Name}", index == controller.ActiveIndex, () =>
                {
                    editor.Forget();
                    controller.SelectMonitor(index);
                }));
        }
    }
}
