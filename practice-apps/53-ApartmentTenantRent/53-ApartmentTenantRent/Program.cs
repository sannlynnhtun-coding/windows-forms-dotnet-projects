using ApartmentTenantRent.Features.Hospitality.ApartmentTenantRent;

namespace ApartmentTenantRent;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ApartmentTenantRentForm>();
        Application.Run(form);
    }
}
