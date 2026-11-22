using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Attendance;

#region Related declarations

public static class GetNextAttendanceNumberRegistration
{
    public static IServiceCollection AddGetNextAttendanceNumberFeature(this IServiceCollection services) => services.AddTransient<AttendanceGetNextAttendanceNumberService>();
}

#endregion
