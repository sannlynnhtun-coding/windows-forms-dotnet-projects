using PingPongAI.Features.Games.PingPongAI;

namespace PingPongAI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<PingPongAIForm>();
        Application.Run(form);
    }
}
