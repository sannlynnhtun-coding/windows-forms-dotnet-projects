using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetAttendanceDetails;

#region Related declarations

public static class GetAttendanceDetailsRegistration
{
    public static IServiceCollection AddGetAttendanceDetailsFeature(this IServiceCollection services) => services.AddTransient<GetAttendanceDetailsService>();
}

#endregion
