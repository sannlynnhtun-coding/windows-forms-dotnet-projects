using BrickBreakerArkanoid.Features.Games.BrickBreakerArkanoid;

namespace BrickBreakerArkanoid;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<BrickBreakerArkanoidForm>();
        Application.Run(form);
    }
}
