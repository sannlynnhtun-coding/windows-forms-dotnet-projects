using MultiBranchSync.Features.Business.MultiBranchSync;
using MultiBranchSync.Shared.Database;

namespace MultiBranchSync;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<MultiBranchSyncDatabase>();

        #endregion

        #region MultiBranchSync workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<MultiBranchSync.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<MultiBranchSync.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<MultiBranchSyncForm>();

        services.AddTransient<ConsolidatedReportForm>();

        services.AddTransient<MultiBranchSyncShowMultiBranchSyncService>();

        services.AddTransient<MultiBranchSyncTask>();

        services.AddTransient<MultiBranchSyncExecuteMultiBranchSyncService>();

        #endregion

        return services;
    }
}
