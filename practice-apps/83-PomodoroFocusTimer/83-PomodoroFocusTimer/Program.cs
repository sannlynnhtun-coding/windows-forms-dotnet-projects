using PomodoroFocusTimer.Features.Utilities.PomodoroFocusTimer;

namespace PomodoroFocusTimer;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<PomodoroFocusTimerForm>();
        Application.Run(form);
    }
}
