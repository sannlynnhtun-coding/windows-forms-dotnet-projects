using WarehouseControl.Features.Business.WarehouseControl;

namespace WarehouseControl;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<WarehouseControlForm>();
        Application.Run(form);
    }
}
