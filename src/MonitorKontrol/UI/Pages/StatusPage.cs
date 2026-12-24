using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Pages
{
    /// <summary>Takes the place of the settings while there is no connection to a monitor.</summary>
    internal sealed class StatusPage : Page
    {
        private const int NumberLeft = 20;
        private const int TextLeft = 46;

        public StatusPage(MonitorController controller) : base(PageKind.Display, Texts.DisplayTab)
        {
            NextTop = 116;
            if (controller.Status == ConnectionStatus.Searching)
            {
                AddText(Texts.Searching, Fonts.Body, Theme.Colors.SecondaryText, ContentLeft, 0);
                return;
            }

            AddLine(new WarningIcon(), ContentLeft, NextTop + 1, 20, 20);
            AddText(Texts.NotResponding, Fonts.Heading, Theme.Colors.Error, TextLeft, 14);
            AddText(Texts.ExternalOnly, Fonts.Body, Theme.Colors.SecondaryText, TextLeft, 12);
            string[] steps = { Texts.CheckDdc, Texts.CheckCable, Texts.CheckOtherApps };
            for (int i = 0; i < steps.Length; i++)
            {
                AddLine(new TextLine($"{i + 1}.", Fonts.Body, Theme.Colors.Text), NumberLeft, NextTop, 20, 20);
                AddText(steps[i], Fonts.Body, Theme.Colors.Text, TextLeft, 10);
            }

            var retry = new FlatButton { Text = Texts.TryAgain, IsPrimary = true };
            retry.Click += (sender, e) => controller.Connect();
            Add(retry, ContentLeft, NextTop + 12, ContentWidth, 36);
        }
    }
}
