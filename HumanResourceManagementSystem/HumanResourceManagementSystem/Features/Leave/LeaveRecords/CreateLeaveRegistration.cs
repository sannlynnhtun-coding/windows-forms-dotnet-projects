using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

#region Related declarations

public static class CreateLeaveRegistration
{
    public static IServiceCollection AddCreateLeaveFeature(this IServiceCollection services) => services.AddTransient<LeaveRecordsCreateLeaveService>();
}

#endregion
