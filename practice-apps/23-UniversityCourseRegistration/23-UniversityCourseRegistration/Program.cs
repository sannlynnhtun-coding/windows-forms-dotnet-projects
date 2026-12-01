using UniversityCourseRegistration.Features.Education.UniversityCourseRegistration;

namespace UniversityCourseRegistration;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<UniversityCourseRegistrationForm>();
        Application.Run(form);
    }
}
