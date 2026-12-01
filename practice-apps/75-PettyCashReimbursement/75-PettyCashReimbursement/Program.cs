using PettyCashReimbursement.Features.Enterprise.PettyCashReimbursement;

namespace PettyCashReimbursement;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<PettyCashReimbursementForm>();
        Application.Run(form);
    }
}
