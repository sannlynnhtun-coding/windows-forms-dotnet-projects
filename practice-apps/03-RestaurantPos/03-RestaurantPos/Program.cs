using RestaurantPos.Features.Business.RestaurantPos;

namespace RestaurantPos;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<RestaurantPosForm>();
        Application.Run(form);
    }
}
