using CustomRichText.Features.Utilities.CustomRichText;

namespace CustomRichText;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<CustomRichTextForm>();
        Application.Run(form);
    }
}
