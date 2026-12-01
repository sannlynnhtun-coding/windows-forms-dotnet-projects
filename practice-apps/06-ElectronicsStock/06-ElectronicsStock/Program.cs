using ElectronicsStock.Features.Business.ElectronicsStock;

namespace ElectronicsStock;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ElectronicsStockForm>();
        Application.Run(form);
    }
}
