using ScreenRecorderScreenshot.Features.Utilities.ScreenRecorderScreenshot;

namespace ScreenRecorderScreenshot;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ScreenRecorderScreenshotForm>();
        Application.Run(form);
    }
}
