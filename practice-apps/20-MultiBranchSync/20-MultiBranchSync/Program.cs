using MultiBranchSync.Features.Business.MultiBranchSync;

namespace MultiBranchSync;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<MultiBranchSyncForm>();
        Application.Run(form);
    }
}
