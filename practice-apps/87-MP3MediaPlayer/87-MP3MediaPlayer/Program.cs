using MP3MediaPlayer.Features.Utilities.MP3MediaPlayer;

namespace MP3MediaPlayer;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<LoginForm>();
        Application.Run(form);
    }
}
