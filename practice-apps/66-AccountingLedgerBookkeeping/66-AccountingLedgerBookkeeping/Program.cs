using AccountingLedgerBookkeeping.Features.Enterprise.AccountingLedgerBookkeeping;

namespace AccountingLedgerBookkeeping;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<AccountingLedgerBookkeepingForm>();
        Application.Run(form);
    }
}
