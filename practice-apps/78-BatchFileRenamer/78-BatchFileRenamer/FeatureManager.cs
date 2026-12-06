using BatchFileRenamer.Features.Utilities.BatchFileRenamer;
using BatchFileRenamer.Shared.Database;

namespace BatchFileRenamer;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<BatchFileRenamerDatabase>();

        #endregion

        #region BatchFileRenamer workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<BatchFileRenamer.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<BatchFileRenamer.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<BatchFileRenamerForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<BatchFileRenamerShowBatchFileRenamerService>();

        services.AddTransient<BatchFileRenamerTask>();

        services.AddTransient<BatchFileRenamerExecuteBatchFileRenamerService>();

        #endregion

        return services;
    }
}
