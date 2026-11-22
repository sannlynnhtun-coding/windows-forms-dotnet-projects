using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.ShowHumanResourceDashboard;

#region Related declarations

public static class ShowHumanResourceDashboardRegistration
{
    public static IServiceCollection AddShowHumanResourceDashboardFeature(this IServiceCollection services) => services.AddTransient<HumanResourceManagementSystem.MainMenu>();
}

#endregion
