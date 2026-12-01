using Minesweeper.Features.Games.Minesweeper;

namespace Minesweeper;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<MinesweeperForm>();
        Application.Run(form);
    }
}
