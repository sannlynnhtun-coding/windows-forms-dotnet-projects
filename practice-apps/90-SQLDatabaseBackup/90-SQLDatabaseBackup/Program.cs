using SQLDatabaseBackup.Features.Utilities.SQLDatabaseBackup;

namespace SQLDatabaseBackup;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<SQLDatabaseBackupForm>();
        Application.Run(form);
    }
}
