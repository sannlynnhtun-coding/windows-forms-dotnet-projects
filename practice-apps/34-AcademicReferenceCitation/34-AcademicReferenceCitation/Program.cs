using AcademicReferenceCitation.Features.Education.AcademicReferenceCitation;

namespace AcademicReferenceCitation;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<AcademicReferenceCitationForm>();
        Application.Run(form);
    }
}
