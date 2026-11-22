using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.UpdateAttendance;

#region Related declarations

public static class UpdateAttendanceRegistration
{
    public static IServiceCollection AddUpdateAttendanceFeature(this IServiceCollection services) => services.AddTransient<UpdateAttendanceService>();
}

#endregion
