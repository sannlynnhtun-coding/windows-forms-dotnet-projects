using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.DeleteAttendance;

#region Related declarations

public static class DeleteAttendanceRegistration
{
    public static IServiceCollection AddDeleteAttendanceFeature(this IServiceCollection services) => services.AddTransient<DeleteAttendanceService>();
}

#endregion
