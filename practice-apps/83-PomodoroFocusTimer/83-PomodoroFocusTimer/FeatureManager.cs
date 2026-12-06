using PomodoroFocusTimer.Features.Utilities.PomodoroFocusTimer;
using PomodoroFocusTimer.Shared.Database;

namespace PomodoroFocusTimer;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<PomodoroFocusTimerDatabase>();

        #endregion

        #region PomodoroFocusTimer workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<PomodoroFocusTimer.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<PomodoroFocusTimer.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<PomodoroFocusTimerForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<PomodoroFocusTimerShowPomodoroFocusTimerService>();

        services.AddTransient<PomodoroFocusTimerTask>();

        services.AddTransient<PomodoroFocusTimerExecutePomodoroFocusTimerService>();

        #endregion

        return services;
    }
}
