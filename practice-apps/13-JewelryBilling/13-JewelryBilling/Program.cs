using JewelryBilling.Features.Business.JewelryBilling;

namespace JewelryBilling;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<JewelryBillingForm>();
        Application.Run(form);
    }
}
