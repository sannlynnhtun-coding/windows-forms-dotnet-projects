using AirlineTicketReservation.Features.Hospitality.AirlineTicketReservation;
using AirlineTicketReservation.Shared.Database;

namespace AirlineTicketReservation;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<AirlineTicketReservationDatabase>();

        #endregion

        #region AirlineTicketReservation workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<AirlineTicketReservation.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<AirlineTicketReservation.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<AirlineTicketReservationForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<AirlineTicketReservationShowAirlineTicketReservationService>();

        services.AddTransient<AirlineTicketReservationTask>();

        services.AddTransient<AirlineTicketReservationExecuteAirlineTicketReservationService>();

        #endregion

        return services;
    }
}
