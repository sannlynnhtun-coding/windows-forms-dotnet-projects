using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Home.Dashboard;

#region Related declarations

public static class ShowHumanResourceDashboardRegistration
{
    public static IServiceCollection AddShowHumanResourceDashboardFeature(this IServiceCollection services) => services.AddTransient<HumanResourceManagementSystem.MainMenu>();
}

#endregion
