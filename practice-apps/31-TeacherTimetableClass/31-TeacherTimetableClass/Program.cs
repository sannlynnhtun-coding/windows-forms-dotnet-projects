using TeacherTimetableClass.Features.Education.TeacherTimetableClass;

namespace TeacherTimetableClass;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<TeacherTimetableClassForm>();
        Application.Run(form);
    }
}
