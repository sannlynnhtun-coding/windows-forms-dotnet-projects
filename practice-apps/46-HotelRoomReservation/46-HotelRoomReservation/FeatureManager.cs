using HotelRoomReservation.Features.Hospitality.HotelRoomReservation;
using HotelRoomReservation.Shared.Database;

namespace HotelRoomReservation;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<HotelRoomReservationDatabase>();

        #endregion

        #region HotelRoomReservation workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<HotelRoomReservationForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<HotelRoomReservationShowHotelRoomReservationService>();
        services.AddTransient<HotelRoomReservationTask>();
        services.AddTransient<HotelRoomReservationExecuteHotelRoomReservationService>();

        #endregion

        return services;
    }
}
