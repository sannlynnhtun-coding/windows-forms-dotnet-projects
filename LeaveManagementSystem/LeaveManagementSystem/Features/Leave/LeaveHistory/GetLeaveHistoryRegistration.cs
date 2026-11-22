using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Leave.LeaveHistory;

#region Related declarations

public static class GetLeaveHistoryRegistration
{
    public static IServiceCollection AddGetLeaveHistoryFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmHistory>()
        .AddTransient<LeaveHistoryGetLeaveHistoryService>();
}

#endregion
