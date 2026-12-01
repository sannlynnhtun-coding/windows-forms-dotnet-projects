using AssetDepreciationCalculator.Features.Enterprise.AssetDepreciationCalculator;

namespace AssetDepreciationCalculator;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<AssetDepreciationCalculatorForm>();
        Application.Run(form);
    }
}
