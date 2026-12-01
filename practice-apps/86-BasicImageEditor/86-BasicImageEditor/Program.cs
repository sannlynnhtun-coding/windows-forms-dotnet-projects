using BasicImageEditor.Features.Utilities.BasicImageEditor;

namespace BasicImageEditor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<BasicImageEditorForm>();
        Application.Run(form);
    }
}
