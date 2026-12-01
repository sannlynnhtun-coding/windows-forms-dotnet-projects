using BakeryShop.Features.Business.BakeryShop;

namespace BakeryShop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<BakeryShopForm>();
        Application.Run(form);
    }
}
