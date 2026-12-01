using GarmentPos.Features.Business.GarmentPos;

namespace GarmentPos;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<GarmentPosForm>();
        Application.Run(form);
    }
}
