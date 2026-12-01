using SupermarketBilling.Features.Business.SupermarketCheckout;

namespace SupermarketBilling;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<SupermarketCheckoutForm>();
        Application.Run(form);
    }
}
