using UniversityDormitoryHostel.Features.Education.UniversityDormitoryHostel;

namespace UniversityDormitoryHostel;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<UniversityDormitoryHostelForm>();
        Application.Run(form);
    }
}
