using HelpdeskITSupport.Features.Enterprise.HelpdeskITSupport;

namespace HelpdeskITSupport;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<HelpdeskITSupportForm>();
        Application.Run(form);
    }
}
