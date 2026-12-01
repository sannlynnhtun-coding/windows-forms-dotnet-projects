using GroceryScanner.Features.Business.GroceryScanner;

namespace GroceryScanner;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<GroceryScannerForm>();
        Application.Run(form);
    }
}
