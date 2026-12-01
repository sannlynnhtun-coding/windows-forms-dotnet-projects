using WholesaleDistribution.Features.Business.WholesaleDistribution;

namespace WholesaleDistribution;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<WholesaleDistributionForm>();
        Application.Run(form);
    }
}
