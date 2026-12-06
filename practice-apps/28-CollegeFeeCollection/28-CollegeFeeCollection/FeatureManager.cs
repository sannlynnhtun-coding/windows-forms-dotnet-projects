using CollegeFeeCollection.Features.Education.CollegeFeeCollection;
using CollegeFeeCollection.Shared.Database;

namespace CollegeFeeCollection;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<CollegeFeeCollectionDatabase>();

        #endregion

        #region CollegeFeeCollection workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<CollegeFeeCollection.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<CollegeFeeCollection.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<CollegeFeeCollectionForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<CollegeFeeCollectionShowCollegeFeeCollectionService>();

        services.AddTransient<CollegeFeeCollectionTask>();

        services.AddTransient<CollegeFeeCollectionExecuteCollegeFeeCollectionService>();

        #endregion

        return services;
    }
}
