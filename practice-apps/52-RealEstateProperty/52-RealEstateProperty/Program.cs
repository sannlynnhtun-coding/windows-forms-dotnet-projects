using RealEstateProperty.Features.Hospitality.RealEstateProperty;

namespace RealEstateProperty;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<RealEstatePropertyForm>();
        Application.Run(form);
    }
}
