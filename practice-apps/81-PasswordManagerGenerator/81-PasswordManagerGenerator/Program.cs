using PasswordManagerGenerator.Features.Utilities.PasswordManagerGenerator;

namespace PasswordManagerGenerator;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<PasswordManagerGeneratorForm>();
        Application.Run(form);
    }
}
