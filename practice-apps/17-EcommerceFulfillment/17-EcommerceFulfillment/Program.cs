using EcommerceFulfillment.Features.Business.EcommerceFulfillment;

namespace EcommerceFulfillment;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<EcommerceFulfillmentForm>();
        Application.Run(form);
    }
}
