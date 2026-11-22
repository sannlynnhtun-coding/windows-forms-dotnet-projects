using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.ShowInventoryReports;

#region Related declarations

public static class ShowInventoryReportsRegistration
{
    public static IServiceCollection AddShowInventoryReportsFeature(this IServiceCollection services) => services.AddTransient<InventorySystem.frmReport>();
}

#endregion
