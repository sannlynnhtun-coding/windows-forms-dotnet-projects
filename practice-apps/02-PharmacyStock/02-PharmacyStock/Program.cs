using PharmacyStock.Features.Business.PharmacyStock;

namespace PharmacyStock;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<PharmacyStockForm>();
        Application.Run(form);
    }
}
