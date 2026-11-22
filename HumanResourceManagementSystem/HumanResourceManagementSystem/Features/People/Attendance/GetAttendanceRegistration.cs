using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Attendance;

#region Related declarations

public static class GetAttendanceRegistration
{
    public static IServiceCollection AddGetAttendanceFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Attendance_Details>()
        .AddTransient<AttendanceGetAttendanceService>();
}

#endregion
