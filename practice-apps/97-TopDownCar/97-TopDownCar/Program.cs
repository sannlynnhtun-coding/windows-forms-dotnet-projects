using TopDownCar.Features.Games.TopDownCar;

namespace TopDownCar;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<TopDownCarForm>();
        Application.Run(form);
    }
}
