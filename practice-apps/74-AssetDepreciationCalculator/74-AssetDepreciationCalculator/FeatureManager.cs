using AssetDepreciationCalculator.Features.Enterprise.AssetDepreciationCalculator;
using AssetDepreciationCalculator.Shared.Database;

namespace AssetDepreciationCalculator;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<AssetDepreciationCalculatorDatabase>();

        #endregion

        #region AssetDepreciationCalculator workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<AssetDepreciationCalculator.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<AssetDepreciationCalculator.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<AssetDepreciationCalculatorForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<AssetDepreciationCalculatorShowAssetDepreciationCalculatorService>();

        services.AddTransient<AssetDepreciationCalculatorTask>();

        services.AddTransient<AssetDepreciationCalculatorExecuteAssetDepreciationCalculatorService>();

        #endregion

        return services;
    }
}
