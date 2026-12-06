using MeetingRoomBooking.Features.Enterprise.MeetingRoomBooking;
using MeetingRoomBooking.Shared.Database;

namespace MeetingRoomBooking;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<MeetingRoomBookingDatabase>();

        #endregion

        #region MeetingRoomBooking workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<MeetingRoomBooking.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<MeetingRoomBooking.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<MeetingRoomBookingForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<MeetingRoomBookingShowMeetingRoomBookingService>();

        services.AddTransient<MeetingRoomBookingTask>();

        services.AddTransient<MeetingRoomBookingExecuteMeetingRoomBookingService>();

        #endregion

        return services;
    }
}
