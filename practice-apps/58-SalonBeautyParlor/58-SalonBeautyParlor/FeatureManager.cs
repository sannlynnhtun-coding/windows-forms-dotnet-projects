using SalonBeautyParlor.Features.Hospitality.SalonBeautyParlor;
using SalonBeautyParlor.Shared.Database;

namespace SalonBeautyParlor;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<SalonBeautyParlorDatabase>();

        #endregion

        #region SalonBeautyParlor workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<SalonBeautyParlor.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<SalonBeautyParlor.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<SalonBeautyParlorForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<SalonBeautyParlorShowSalonBeautyParlorService>();

        services.AddTransient<SalonBeautyParlorTask>();

        services.AddTransient<SalonBeautyParlorExecuteSalonBeautyParlorService>();

        #endregion

        return services;
    }
}
