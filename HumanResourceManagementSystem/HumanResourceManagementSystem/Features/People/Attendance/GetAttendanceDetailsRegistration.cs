using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Attendance;

#region Related declarations

public static class GetAttendanceDetailsRegistration
{
    public static IServiceCollection AddGetAttendanceDetailsFeature(this IServiceCollection services) => services.AddTransient<AttendanceGetAttendanceDetailsService>();
}

#endregion
