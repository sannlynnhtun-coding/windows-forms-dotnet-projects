using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Leave.LeaveApplications;

#region Related declarations

public static class GetLeaveEmployeeRegistration
{
    public static IServiceCollection AddGetLeaveEmployeeFeature(this IServiceCollection services) => services.AddTransient<LeaveApplicationsGetLeaveEmployeeService>();
}

#endregion
