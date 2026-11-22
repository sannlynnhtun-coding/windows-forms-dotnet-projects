using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Home.Dashboard;

#region Related declarations

public static class ShowBakeryDashboardRegistration
{
    public static IServiceCollection AddShowBakeryDashboardFeature(this IServiceCollection services) => services.AddTransient<BakeryInventorySystem.Form1>();
}

#endregion
