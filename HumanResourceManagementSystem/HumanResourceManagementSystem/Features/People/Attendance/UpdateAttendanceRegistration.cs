using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Attendance;

#region Related declarations

public static class UpdateAttendanceRegistration
{
    public static IServiceCollection AddUpdateAttendanceFeature(this IServiceCollection services) => services.AddTransient<AttendanceUpdateAttendanceService>();
}

#endregion
