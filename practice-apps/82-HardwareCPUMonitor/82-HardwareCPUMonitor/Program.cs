using HardwareCPUMonitor.Features.Utilities.HardwareCPUMonitor;

namespace HardwareCPUMonitor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<HardwareCPUMonitorForm>();
        Application.Run(form);
    }
}
