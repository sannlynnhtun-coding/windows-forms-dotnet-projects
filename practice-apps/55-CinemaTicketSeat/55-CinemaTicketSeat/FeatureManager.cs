using CinemaTicketSeat.Features.Hospitality.CinemaTicketSeat;
using CinemaTicketSeat.Shared.Database;

namespace CinemaTicketSeat;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<CinemaTicketSeatDatabase>();

        #endregion

        #region CinemaTicketSeat workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<CinemaTicketSeatForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<CinemaTicketSeatShowCinemaTicketSeatService>();
        services.AddTransient<CinemaTicketSeatTask>();
        services.AddTransient<CinemaTicketSeatExecuteCinemaTicketSeatService>();

        #endregion

        return services;
    }
}
