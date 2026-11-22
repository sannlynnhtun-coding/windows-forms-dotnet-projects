using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.ShowLeaveDashboard;

#region Related declarations

public static class ShowLeaveDashboardRegistration
{
    public static IServiceCollection AddShowLeaveDashboardFeature(this IServiceCollection services) => services.AddTransient<LeaveManagementSystem.Form1>();
}

#endregion
