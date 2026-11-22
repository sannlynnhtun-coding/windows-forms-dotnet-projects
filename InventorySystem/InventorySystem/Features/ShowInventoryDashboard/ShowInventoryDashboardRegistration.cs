using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.ShowInventoryDashboard;

#region Related declarations

public static class ShowInventoryDashboardRegistration
{
    public static IServiceCollection AddShowInventoryDashboardFeature(this IServiceCollection services) => services.AddTransient<InventorySystem.Form1>();
}

#endregion
