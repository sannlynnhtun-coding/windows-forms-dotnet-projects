using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

#region Related declarations

public static class GetLeavesRegistration
{
    public static IServiceCollection AddGetLeavesFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Leave_Details>()
        .AddTransient<LeaveRecordsGetLeavesService>();
}

#endregion
