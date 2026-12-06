using ResortSpaBooking.Features.Hospitality.ResortSpaBooking;
using ResortSpaBooking.Shared.Database;

namespace ResortSpaBooking;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ResortSpaBookingDatabase>();

        #endregion

        #region ResortSpaBooking workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<ResortSpaBooking.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<ResortSpaBooking.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<ResortSpaBookingForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<ResortSpaBookingShowResortSpaBookingService>();

        services.AddTransient<ResortSpaBookingTask>();

        services.AddTransient<ResortSpaBookingExecuteResortSpaBookingService>();

        #endregion

        return services;
    }
}
