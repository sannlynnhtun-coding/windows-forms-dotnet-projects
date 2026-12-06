using BusTicketBooking.Features.Hospitality.BusTicketBooking;
using BusTicketBooking.Shared.Database;

namespace BusTicketBooking;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<BusTicketBookingDatabase>();

        #endregion

        #region BusTicketBooking workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<BusTicketBooking.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<BusTicketBooking.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<BusTicketBookingForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<BusTicketBookingShowBusTicketBookingService>();

        services.AddTransient<BusTicketBookingTask>();

        services.AddTransient<BusTicketBookingExecuteBusTicketBookingService>();

        #endregion

        return services;
    }
}
