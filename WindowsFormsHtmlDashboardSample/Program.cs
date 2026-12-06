namespace WindowsFormsHtmlDashboardSample
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            var settings = new CefSettings
            {
                CachePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "WindowsFormsHtmlDashboardSample",
                    "CefSharp",
                    "Cache"),
                LogSeverity = LogSeverity.Warning
            };

            settings.CefCommandLineArgs["disable-gpu-shader-disk-cache"] = "1";

            Cef.Initialize(settings, performDependencyCheck: true, browserProcessHandler: null);

            try
            {
                Application.Run(new MainForm());
            }
            finally
            {
                Cef.Shutdown();
            }
        }
    }
}
