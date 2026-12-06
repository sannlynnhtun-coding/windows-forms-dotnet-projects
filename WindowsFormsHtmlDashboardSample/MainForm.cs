namespace WindowsFormsHtmlDashboardSample
{
    public sealed class MainForm : Form
    {
        private readonly PosMemoryDatabase database = new PosMemoryDatabase();

        private readonly Timer refreshTimer;

        private readonly Timer salesTimer;

        private readonly string dashboardPath;

        private ChromiumWebBrowser browser;

        private bool timersStarted;

        public MainForm()
        {
            Text = "POS Command Dashboard";

            StartPosition = FormStartPosition.CenterScreen;

            MinimumSize = new Size(1180, 760);

            Size = new Size(1440, 900);

            dashboardPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dashboard.html");

            refreshTimer = new Timer
            {
                Interval = 15000
            };
            refreshTimer.Tick += (sender, args) => SaveDashboardFile(reloadBrowser: true);

            salesTimer = new Timer
            {
                Interval = 6500
            };
            salesTimer.Tick += (sender, args) =>
            {
                database.RecordRandomSale();

                SaveDashboardFile(reloadBrowser: true);
            };

            InitializeBrowser();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            refreshTimer.Stop();

            salesTimer.Stop();

            browser?.Dispose();

            base.OnFormClosing(e);
        }

        private void InitializeBrowser()
        {
            SaveDashboardFile(reloadBrowser: false);

            browser = new ChromiumWebBrowser(new Uri(dashboardPath).AbsoluteUri)
            {
                Dock = DockStyle.Fill
            };
            browser.LoadingStateChanged += BrowserOnLoadingStateChanged;
            browser.JavascriptMessageReceived += BrowserOnJavascriptMessageReceived;

            Controls.Add(browser);
        }

        private void BrowserOnLoadingStateChanged(object sender, LoadingStateChangedEventArgs e)
        {
            if (e.IsLoading)
            {
                return;
            }

            RunOnUiThread(
                () =>
            {
                if (!timersStarted)
                {
                    timersStarted = true;

                    refreshTimer.Start();

                    salesTimer.Start();
                }
            });
        }

        private void BrowserOnJavascriptMessageReceived(object sender, JavascriptMessageReceivedEventArgs e)
        {
            var command = e.Message == null ? string.Empty : e.Message.ToString();

            RunOnUiThread(
                () =>
            {
                if (command.Equals("record-sale", StringComparison.OrdinalIgnoreCase))
                {
                    database.RecordRandomSale();
                }
                else if (command.Equals("reset-demo", StringComparison.OrdinalIgnoreCase))
                {
                    database.Reset();
                }

                SaveDashboardFile(reloadBrowser: true);
            });
        }

        private void SaveDashboardFile(bool reloadBrowser)
        {
            var json = database.GetDashboardJson();
            var html = DashboardHtmlPage.Render(json);

            File.WriteAllText(dashboardPath, html);

            if (!reloadBrowser || browser == null || browser.IsDisposed || !browser.IsBrowserInitialized)
            {
                return;
            }

            browser.Reload(ignoreCache: true);
        }

        private void RunOnUiThread(Action action)
        {
            if (IsDisposed)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(action);

                return;
            }

            action();
        }
    }
}
