using BankingATMSimulation.Features.Enterprise.BankingATMSimulation;

namespace BankingATMSimulation;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<BankingATMSimulationForm>();
        Application.Run(form);
    }
}
