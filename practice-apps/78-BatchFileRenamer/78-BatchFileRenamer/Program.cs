using BatchFileRenamer.Features.Utilities.BatchFileRenamer;

namespace BatchFileRenamer;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<BatchFileRenamerForm>();
        Application.Run(form);
    }
}
