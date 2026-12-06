using EventBanquetHall.Features.Hospitality.EventBanquetHall;
using EventBanquetHall.Shared.Database;

namespace EventBanquetHall;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<EventBanquetHallDatabase>();

        #endregion

        #region EventBanquetHall workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<EventBanquetHall.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<EventBanquetHall.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<EventBanquetHallForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<EventBanquetHallShowEventBanquetHallService>();

        services.AddTransient<EventBanquetHallTask>();

        services.AddTransient<EventBanquetHallExecuteEventBanquetHallService>();

        #endregion

        return services;
    }
}
