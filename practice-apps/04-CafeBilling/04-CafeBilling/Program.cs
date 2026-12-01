using CafeBilling.Features.Business.CafeBilling;

namespace CafeBilling;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<CafeBillingForm>();
        Application.Run(form);
    }
}
