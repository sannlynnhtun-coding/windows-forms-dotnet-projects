using StudentInformationAdmission.Features.Education.StudentInformationAdmission;

namespace StudentInformationAdmission;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<StudentInformationAdmissionForm>();
        Application.Run(form);
    }
}
