using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.ShowEstateDashboard;

#region Related declarations

public static class ShowEstateDashboardRegistration
{
    public static IServiceCollection AddShowEstateDashboardFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.MAINFORM>();
}

#endregion
