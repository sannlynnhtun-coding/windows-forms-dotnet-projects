using EyeClinicOptical.Features.Healthcare.EyeClinicOptical;
using EyeClinicOptical.Shared.Database;

namespace EyeClinicOptical;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<EyeClinicOpticalDatabase>();

        #endregion

        #region EyeClinicOptical workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<EyeClinicOptical.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<EyeClinicOptical.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<EyeClinicOpticalForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<EyeClinicOpticalShowEyeClinicOpticalService>();

        services.AddTransient<EyeClinicOpticalTask>();

        services.AddTransient<EyeClinicOpticalExecuteEyeClinicOpticalService>();

        #endregion

        return services;
    }
}
