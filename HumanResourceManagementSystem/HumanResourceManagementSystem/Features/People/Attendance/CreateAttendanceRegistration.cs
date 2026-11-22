using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Attendance;

#region Related declarations

public static class CreateAttendanceRegistration
{
    public static IServiceCollection AddCreateAttendanceFeature(this IServiceCollection services) => services.AddTransient<AttendanceCreateAttendanceService>();
}

#endregion
