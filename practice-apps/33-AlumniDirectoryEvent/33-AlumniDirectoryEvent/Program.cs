using AlumniDirectoryEvent.Features.Education.AlumniDirectoryEvent;

namespace AlumniDirectoryEvent;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<AlumniDirectoryEventForm>();
        Application.Run(form);
    }
}
