using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.CreateAttendance;

#region Related declarations

public static class CreateAttendanceRegistration
{
    public static IServiceCollection AddCreateAttendanceFeature(this IServiceCollection services) => services.AddTransient<CreateAttendanceService>();
}

#endregion
