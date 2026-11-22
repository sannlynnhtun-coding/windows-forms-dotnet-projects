using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

#region Related declarations

public static class FindLeavesRegistration
{
    public static IServiceCollection AddFindLeavesFeature(this IServiceCollection services) => services.AddTransient<LeaveRecordsFindLeavesService>();
}

#endregion
