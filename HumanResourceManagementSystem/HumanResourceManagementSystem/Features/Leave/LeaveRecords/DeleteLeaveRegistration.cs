using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

#region Related declarations

public static class DeleteLeaveRegistration
{
    public static IServiceCollection AddDeleteLeaveFeature(this IServiceCollection services) => services.AddTransient<LeaveRecordsDeleteLeaveService>();
}

#endregion
