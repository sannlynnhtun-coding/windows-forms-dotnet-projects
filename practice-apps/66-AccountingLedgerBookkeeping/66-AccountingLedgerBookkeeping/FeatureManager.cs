using AccountingLedgerBookkeeping.Features.Enterprise.AccountingLedgerBookkeeping;
using AccountingLedgerBookkeeping.Shared.Database;

namespace AccountingLedgerBookkeeping;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<AccountingLedgerBookkeepingDatabase>();

        #endregion

        #region AccountingLedgerBookkeeping workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<AccountingLedgerBookkeeping.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<AccountingLedgerBookkeeping.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<AccountingLedgerBookkeepingForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<AccountingLedgerBookkeepingShowAccountingLedgerBookkeepingService>();

        services.AddTransient<AccountingLedgerBookkeepingTask>();

        services.AddTransient<AccountingLedgerBookkeepingExecuteAccountingLedgerBookkeepingService>();

        #endregion

        return services;
    }
}
