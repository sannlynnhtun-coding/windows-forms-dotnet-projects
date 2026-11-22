using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Leave.LeaveApplications;

#region Related declarations

public static class GetNextLeaveNumberRegistration
{
    public static IServiceCollection AddGetNextLeaveNumberFeature(this IServiceCollection services) => services.AddTransient<LeaveApplicationsGetNextLeaveNumberService>();
}

#endregion
