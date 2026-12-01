using HRLeaveShift.Features.Enterprise.HRLeaveShift;

namespace HRLeaveShift;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<HRLeaveShiftForm>();
        Application.Run(form);
    }
}
