using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Home.Dashboard;

#region Related declarations

public static class ShowEstateDashboardRegistration
{
    public static IServiceCollection AddShowEstateDashboardFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.MAINFORM>();
}

#endregion
