using ScientificProgrammerCalculator.Features.Utilities.ScientificProgrammerCalculator;

namespace ScientificProgrammerCalculator;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ScientificProgrammerCalculatorForm>();
        Application.Run(form);
    }
}
