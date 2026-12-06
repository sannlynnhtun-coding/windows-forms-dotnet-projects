using AlumniDirectoryEvent.Features.Education.AlumniDirectoryEvent;
using AlumniDirectoryEvent.Shared.Database;

namespace AlumniDirectoryEvent;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<AlumniDirectoryEventDatabase>();

        #endregion

        #region AlumniDirectoryEvent workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<AlumniDirectoryEvent.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<AlumniDirectoryEvent.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<AlumniDirectoryEventForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<AlumniDirectoryEventShowAlumniDirectoryEventService>();

        services.AddTransient<AlumniDirectoryEventTask>();

        services.AddTransient<AlumniDirectoryEventExecuteAlumniDirectoryEventService>();

        #endregion

        return services;
    }
}
