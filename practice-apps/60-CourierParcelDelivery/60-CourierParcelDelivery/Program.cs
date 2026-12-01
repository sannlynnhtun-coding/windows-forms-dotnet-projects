using CourierParcelDelivery.Features.Hospitality.CourierParcelDelivery;

namespace CourierParcelDelivery;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<CourierParcelDeliveryForm>();
        Application.Run(form);
    }
}
