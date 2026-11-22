using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Home.Dashboard;

#region Related declarations

public static class GetDashboardStatisticsRegistration
{
    public static IServiceCollection AddGetDashboardStatisticsFeature(this IServiceCollection services) => services.AddTransient<DashboardGetDashboardStatisticsService>();
}

#endregion
