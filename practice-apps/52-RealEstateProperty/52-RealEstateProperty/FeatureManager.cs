using RealEstateProperty.Features.Hospitality.RealEstateProperty;
using RealEstateProperty.Shared.Database;

namespace RealEstateProperty;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<RealEstatePropertyDatabase>();

        #endregion

        #region RealEstateProperty workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<RealEstateProperty.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<RealEstateProperty.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<RealEstatePropertyForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<RealEstatePropertyShowRealEstatePropertyService>();

        services.AddTransient<RealEstatePropertyTask>();

        services.AddTransient<RealEstatePropertyExecuteRealEstatePropertyService>();

        #endregion

        return services;
    }
}
