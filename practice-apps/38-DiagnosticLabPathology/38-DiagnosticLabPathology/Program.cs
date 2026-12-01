using DiagnosticLabPathology.Features.Healthcare.DiagnosticLabPathology;

namespace DiagnosticLabPathology;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<DiagnosticLabPathologyForm>();
        Application.Run(form);
    }
}
