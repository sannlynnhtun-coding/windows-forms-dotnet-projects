using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetNextAttendanceNumber;

#region Related declarations

public static class GetNextAttendanceNumberRegistration
{
    public static IServiceCollection AddGetNextAttendanceNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextAttendanceNumberService>();
}

#endregion
