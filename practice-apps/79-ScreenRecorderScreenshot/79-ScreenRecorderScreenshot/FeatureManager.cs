using ScreenRecorderScreenshot.Features.Utilities.ScreenRecorderScreenshot;
using ScreenRecorderScreenshot.Shared.Database;

namespace ScreenRecorderScreenshot;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ScreenRecorderScreenshotDatabase>();

        #endregion

        #region ScreenRecorderScreenshot workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<ScreenRecorderScreenshot.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<ScreenRecorderScreenshot.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<ScreenRecorderScreenshotForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<ScreenRecorderScreenshotShowScreenRecorderScreenshotService>();

        services.AddTransient<ScreenRecorderScreenshotTask>();

        services.AddTransient<ScreenRecorderScreenshotExecuteScreenRecorderScreenshotService>();

        #endregion

        return services;
    }
}
