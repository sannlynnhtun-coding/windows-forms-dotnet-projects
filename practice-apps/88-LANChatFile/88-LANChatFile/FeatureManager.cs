using LANChatFile.Features.Utilities.LANChatFile;
using LANChatFile.Shared.Database;

namespace LANChatFile;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<LANChatFileDatabase>();

        #endregion

        #region LANChatFile workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<LANChatFile.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<LANChatFile.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<LANChatFileForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<LANChatFileShowLANChatFileService>();

        services.AddTransient<LANChatFileTask>();

        services.AddTransient<LANChatFileExecuteLANChatFileService>();

        #endregion

        return services;
    }
}
