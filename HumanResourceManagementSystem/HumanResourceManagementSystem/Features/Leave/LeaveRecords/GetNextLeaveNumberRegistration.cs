using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

#region Related declarations

public static class GetNextLeaveNumberRegistration
{
    public static IServiceCollection AddGetNextLeaveNumberFeature(this IServiceCollection services) => services.AddTransient<LeaveRecordsGetNextLeaveNumberService>();
}

#endregion
