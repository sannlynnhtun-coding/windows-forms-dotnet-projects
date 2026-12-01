using ClassicSnake.Features.Games.ClassicSnake;

namespace ClassicSnake;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ClassicSnakeForm>();
        Application.Run(form);
    }
}
