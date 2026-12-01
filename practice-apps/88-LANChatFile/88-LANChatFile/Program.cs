using LANChatFile.Features.Utilities.LANChatFile;

namespace LANChatFile;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<LANChatFileForm>();
        Application.Run(form);
    }
}
