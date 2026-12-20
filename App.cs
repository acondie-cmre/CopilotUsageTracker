using System.Text;
using System.Timers;

namespace CopilotUsageTracker;

class App
{
    private readonly Credentials _credentials;
    private readonly CopilotUsageFetcher _fetcher;
    private readonly CopilotUsageTracker _tracker;

    private readonly NotifyIcon _trayIcon;
    private readonly ContextMenuStrip _contextMenu;

    private readonly ToolStripMenuItem _refreshCredentialsMenuItem;
    private readonly ToolStripMenuItem _quitMenuItem;
    private readonly System.Timers.Timer _timer;
    private bool _refreshActive = false;

    //-------------------------------------------------------------------------------------------------------------------------------------

    public App(string queryURL, int refreshIntervalSeconds) {
        _credentials = new();
        _fetcher = new(queryURL);
        _tracker = new();

        // Build context menu
        _refreshCredentialsMenuItem = new("Refresh Credentials", null, RefreshCredentials_Click);
        _quitMenuItem = new("Quit", null, Quit_Click);
        _contextMenu = new() {
            Items = {
                _refreshCredentialsMenuItem,
                "-",
                _quitMenuItem
            }
        };

        // Create tray icon
        _trayIcon = new() {
            Icon = SystemIcons.Question,
            Text = "Example text",
            ContextMenuStrip = _contextMenu
        };
        _trayIcon.Click += TrayIcon_Click;
        UpdateTooltip();

        // Start a timer for polling data
        _timer = new() {
            Interval = refreshIntervalSeconds * 1000.0,
            Enabled = true
        };
        _timer.Elapsed += RefreshTimer_Elapsed;
        _timer.Start();

        // Pull initial data
        RefreshTimer_Elapsed(null, new ElapsedEventArgs(DateTime.UtcNow));

        // Make the tray icon visible
        _trayIcon.Visible = true;
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    private void RefreshTimer_Elapsed(object? sender, ElapsedEventArgs e) {
        if (_refreshActive) { return; }

        var accessToken = _credentials.AccessToken;
        if (accessToken == null) { return; }

        _refreshActive = true;
        try {
            var usage = _fetcher.FetchUsage(_credentials.Username, accessToken);
            if (usage == null) {
                _credentials.Clear();
                _trayIcon.ShowBalloonTip(
                    5000,
                    "Credentials Error",
                    "Failed to poll Github for data.  Please check your credentials.",
                    ToolTipIcon.Warning
                );
                return;
            }

            _tracker.Update(usage);
            UpdateTooltip();
        } finally {
            _refreshActive = false;
        }
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    private void TrayIcon_Click(object? sender, EventArgs e) {
        var builder = new StringBuilder();

        builder.Append(_credentials.Username);
        if (_credentials.HasAccessToken) {
            builder.Append(" (authenticated)");
        } else {
            builder.Append(" (not authenticated)");
        }
        builder.AppendLine();
        var title = builder.ToString();

        builder.Clear();
        var state = _tracker.Latest;
        if (state.HasValue) {
            builder.AppendFormat("{0} credits used", state.Value.TotalCreditsUsed);
            builder.AppendLine();

            builder.AppendFormat(
                "  [chat] {0} credits used ({1:0}% remaining)",
                state.Value.Chat.CreditsUsed,
                state.Value.Chat.PercentRemaining
            );
            builder.AppendLine();

            builder.AppendFormat(
                "  [comp] {0} credits used ({1:0}% remaining)",
                state.Value.Completions.CreditsUsed,
                state.Value.Completions.PercentRemaining
            );
            builder.AppendLine();

            builder.AppendFormat(
                "  [prem] {0} credits used ({1:0}% remaining)",
                state.Value.Premium.CreditsUsed,
                state.Value.Premium.PercentRemaining
            );
            builder.AppendLine();
        } else {
            builder.Append("No data");
        }
        var body = builder.ToString();

        _trayIcon.ShowBalloonTip(5000, title, body, ToolTipIcon.None);
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    private void RefreshCredentials_Click(object? sender, EventArgs e) {
        while (true) {
            // Show the dialog for entering the access token
            using var authTokenForm = new EnterAuthTokenForm(_credentials.Username);
            var result = authTokenForm.ShowDialog();
            if (result == DialogResult.Cancel) {
                return;
            }

            // Test the access token works
            var decoded = _fetcher.FetchUsage(authTokenForm.Username, authTokenForm.AuthToken);
            if (decoded != null) {
                // Store the credentials and update the tracked state
                _credentials.Update(authTokenForm.Username, authTokenForm.AuthToken);
                _tracker.Update(decoded);
                UpdateTooltip();
                return;
            }

            // Access token test failed.  Ask if the user wants to try again
            var retry = MessageBox.Show(
                "Github credentials failed.",
                "Error",
                MessageBoxButtons.RetryCancel,
                MessageBoxIcon.Exclamation
            );
            if (retry == DialogResult.Cancel) {
                return;
            }
        }
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    private void UpdateTooltip() {
        // Tooltip is limited to 128 characters.  Just display the username and total credit usage.
        var state = _tracker.Latest;
        if (state.HasValue) {
            _trayIcon.Text = $"{_credentials.Username}: {state.Value.TotalCreditsUsed} credits used";
        } else {
            _trayIcon.Text = $"{_credentials.Username}: No data";
        }
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    private static void Quit_Click(object? sender, EventArgs e) {
        Application.Exit();
    }
}
