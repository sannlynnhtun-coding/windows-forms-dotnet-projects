using ClipboardHistoryManager.Features.Utilities.ClipboardHistoryManager;

namespace ClipboardHistoryManager;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ClipboardHistoryManagerForm>();
        Application.Run(form);
    }
}
