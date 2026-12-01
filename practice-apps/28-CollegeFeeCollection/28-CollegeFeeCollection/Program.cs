using CollegeFeeCollection.Features.Education.CollegeFeeCollection;

namespace CollegeFeeCollection;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<CollegeFeeCollectionForm>();
        Application.Run(form);
    }
}
