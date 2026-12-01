using VaccinationImmunizationTracker.Features.Healthcare.VaccinationImmunizationTracker;

namespace VaccinationImmunizationTracker;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<VaccinationImmunizationTrackerForm>();
        Application.Run(form);
    }
}
