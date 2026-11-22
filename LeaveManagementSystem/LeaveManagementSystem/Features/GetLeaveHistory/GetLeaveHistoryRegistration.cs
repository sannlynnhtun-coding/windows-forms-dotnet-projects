using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetLeaveHistory;

#region Related declarations

public static class GetLeaveHistoryRegistration
{
    public static IServiceCollection AddGetLeaveHistoryFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmHistory>()
        .AddTransient<GetLeaveHistoryService>();
}

#endregion
