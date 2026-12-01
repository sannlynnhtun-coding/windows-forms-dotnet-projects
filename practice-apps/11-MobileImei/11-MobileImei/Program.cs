using MobileImei.Features.Business.MobileImei;

namespace MobileImei;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<MobileImeiForm>();
        Application.Run(form);
    }
}
