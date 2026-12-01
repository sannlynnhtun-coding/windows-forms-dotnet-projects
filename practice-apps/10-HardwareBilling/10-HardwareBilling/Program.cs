using HardwareBilling.Features.Business.HardwareBilling;

namespace HardwareBilling;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<HardwareBillingForm>();
        Application.Run(form);
    }
}
