using HealthInsuranceClaim.Features.Healthcare.HealthInsuranceClaim;

namespace HealthInsuranceClaim;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<HealthInsuranceClaimForm>();
        Application.Run(form);
    }
}
