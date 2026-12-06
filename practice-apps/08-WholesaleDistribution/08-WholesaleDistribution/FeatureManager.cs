using WholesaleDistribution.Features.Business.WholesaleDistribution;
using WholesaleDistribution.Shared.Database;

namespace WholesaleDistribution;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<WholesaleDistributionDatabase>();

        #endregion

        #region WholesaleDistribution workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<WholesaleDistribution.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<WholesaleDistribution.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<WholesaleDistributionForm>();

        services.AddTransient<OutstandingReportForm>();

        services.AddTransient<WholesaleDistributionShowWholesaleDistributionService>();

        services.AddTransient<WholesaleDistributionTask>();

        services.AddTransient<WholesaleDistributionExecuteWholesaleDistributionService>();

        #endregion

        return services;
    }
}
