using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetDashboardStatistics;

#region Related declarations

public static class GetDashboardStatisticsRegistration
{
    public static IServiceCollection AddGetDashboardStatisticsFeature(this IServiceCollection services) => services.AddTransient<GetDashboardStatisticsService>();
}

#endregion
