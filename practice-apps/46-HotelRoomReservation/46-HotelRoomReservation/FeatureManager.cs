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

        services.AddTransient<HotelRoomReservationForm>();
        services.AddTransient<HotelRoomReservationShowHotelRoomReservationService>();
        services.AddTransient<HotelRoomReservationTask>();
        services.AddTransient<HotelRoomReservationExecuteHotelRoomReservationService>();

        #endregion

        return services;
    }
}
