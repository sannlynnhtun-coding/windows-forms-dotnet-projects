using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

#region Related declarations

public static class GetLeaveDetailsRegistration
{
    public static IServiceCollection AddGetLeaveDetailsFeature(this IServiceCollection services) => services.AddTransient<LeaveRecordsGetLeaveDetailsService>();
}

#endregion
