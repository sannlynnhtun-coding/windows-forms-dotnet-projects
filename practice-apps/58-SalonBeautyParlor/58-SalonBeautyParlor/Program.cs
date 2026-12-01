using SalonBeautyParlor.Features.Hospitality.SalonBeautyParlor;

namespace SalonBeautyParlor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<SalonBeautyParlorForm>();
        Application.Run(form);
    }
}
