using SchoolBusRouting.Features.Education.SchoolBusRouting;

namespace SchoolBusRouting;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<SchoolBusRoutingForm>();
        Application.Run(form);
    }
}
