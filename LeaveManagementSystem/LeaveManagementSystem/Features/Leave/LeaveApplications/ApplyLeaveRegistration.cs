using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Leave.LeaveApplications;

#region Related declarations

public static class ApplyLeaveRegistration
{
    public static IServiceCollection AddApplyLeaveFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmApplyLeave>()
        .AddTransient<LeaveApplicationsApplyLeaveService>();
}

#endregion
