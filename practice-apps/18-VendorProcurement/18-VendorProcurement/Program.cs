using VendorProcurement.Features.Business.VendorProcurement;

namespace VendorProcurement;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<VendorProcurementForm>();
        Application.Run(form);
    }
}
