using LocalFileEncryption.Features.Utilities.LocalFileEncryption;

namespace LocalFileEncryption;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<LocalFileEncryptionForm>();
        Application.Run(form);
    }
}
