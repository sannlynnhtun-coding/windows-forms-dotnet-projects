using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

#region Related declarations

public static class UpdateLeaveRegistration
{
    public static IServiceCollection AddUpdateLeaveFeature(this IServiceCollection services) => services.AddTransient<LeaveRecordsUpdateLeaveService>();
}

#endregion
