using StudentAttendanceTracker.Features.Education.StudentAttendanceTracker;

namespace StudentAttendanceTracker;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<StudentAttendanceTrackerForm>();
        Application.Run(form);
    }
}
