using FlappyBird.Features.Games.FlappyBird;

namespace FlappyBird;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<FlappyBirdForm>();
        Application.Run(form);
    }
}
