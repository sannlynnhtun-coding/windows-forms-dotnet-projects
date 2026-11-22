using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.ApplyLeave;

#region Related declarations

public static class ApplyLeaveRegistration
{
    public static IServiceCollection AddApplyLeaveFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmApplyLeave>()
        .AddTransient<ApplyLeaveService>();
}

#endregion
